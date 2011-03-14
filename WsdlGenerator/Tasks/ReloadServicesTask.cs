using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using System.Windows.Forms;
using Castle.ActiveRecord;
using WsdlGenerator.Database;
using WsdlGenerator.Excel;

namespace WsdlGenerator.Tasks
{
    public class ReloadServicesTask : Task
    {
        private readonly HyperlinkManager hyperlinkManager;
        private readonly DtoMapper dtoMapper = new DtoMapper();

        public IDictionary<string, string> ServiceNameList { private get; set; }
        public IList<ServiceParameterPair> HyperlinkNameList { private get; set; }

        public ReloadServicesTask(HyperlinkManager hyperlinkManager) : base("Loading service info ...", "Starting ...")
        {
            this.hyperlinkManager = hyperlinkManager;
        }

        public override void Run(BackgroundWorker worker)
        {
            ServiceNameList = ServiceNameList ?? new Dictionary<string, string>();
            HyperlinkNameList = HyperlinkNameList ?? new List<ServiceParameterPair>();

            var current = 1;
            var total = ServiceNameList.Count + HyperlinkNameList.Count;

            foreach (var hyperlinkName in HyperlinkNameList)
            {
                SubtaskName = hyperlinkName.ToString();
                worker.ReportProgress((int)((float)current / total * 100.0f));

                try
                {
                    if (hyperlinkName.Item1 != null)
                    {
                        var st1 = hyperlinkManager.GetServiceType(hyperlinkName.Item1.Address, hyperlinkName.Item1.IsInput);
                        using (new SessionScope())
                            UpdateHyperlink(st1, hyperlinkName.Item1.IsInput);
                    }

                    if (hyperlinkName.Item2 != null)
                    {
                        var st2 = hyperlinkManager.GetServiceType(hyperlinkName.Item2.Address, hyperlinkName.Item2.IsInput);
                        using (new SessionScope())
                            UpdateHyperlink(st2, hyperlinkName.Item2.IsInput);
                    }
                }
                catch (Exception e)
                {
                    MessageBox.Show(e.ToString(), "Viga teenuse lugemisel");
                }

                current++;
            }

            foreach (var serviceName in ServiceNameList)
            {
                var name = serviceName.Key;
                var address = serviceName.Value;

                SubtaskName = name;
                worker.ReportProgress((int)((float)current / total * 100.0f));

                try
                {
                    var range = hyperlinkManager.Application.Range[address, Missing.Value];

                    var serviceReader = new ServiceReader(range.Worksheet.GetCells(6, range.Column), hyperlinkManager);
                    serviceReader.ReadAll();

                    using (new SessionScope())
                        SaveServiceStructure(serviceReader, name);
                }
                catch (Exception e)
                {
                    MessageBox.Show(e.ToString(), "Viga teenuse lugemisel");
                }

                current++;
            }

            IsFinished = true;
        }

        private void SaveServiceStructure(ServiceReader serviceReader, string name)
        {
            if (name.EndsWith("Kinnitamine"))
                name = name.Substring(0, name.LastIndexOf("Kinnitamine"));

            var webService = WebService.FindByName(name);
            webService.Parameters.Clear();
            webService.Save();

            SaveServiceParameters(serviceReader, webService, true);
            SaveServiceParameters(serviceReader, webService, false);
        }

        private void SaveServiceParameters(ServiceReader serviceReader, WebService webService, bool isInput)
        {
            var serviceTypes = isInput ? serviceReader.Input : serviceReader.Output;
            foreach (var serviceType in serviceTypes)
            {
                var dtoType = dtoMapper.GetParameterType(serviceType.TypeName);

                var property = new Property { Name = serviceType.Name, Position = serviceType.Position };
                AddHyperlink(serviceType, property, isInput);
                property.Save();

                AddSubProperties(serviceType, property, isInput, dtoType);

                var parameter = new ServiceParameter
                {
                    IsInput = isInput,
                    Name = serviceType.Name,
                    Property = property,
                    Service = webService,
                };
                parameter.Save();

                webService.Parameters.Add(parameter);
            }
        }

        private void UpdateHyperlink(ServiceType serviceType, bool isInput)
        {
            var hyperlink = ServiceParameter.FindByDocumentAddress(serviceType.DocumentAddress, isInput);
            if (hyperlink == null)
            {
                AddHyperlinkParameter(serviceType, isInput);
                return;
            }

            var dtoType = dtoMapper.GetComplexType(serviceType.TypeName);
            var hyperlinkType = hyperlinkManager.GetHyperlinkType(serviceType.DocumentAddress, isInput);

            hyperlink.Property.SubProperties.Clear();
            AddSubProperties(hyperlinkType, hyperlink.Property, isInput, dtoType);
            hyperlink.Save();
        }

        private void AddHyperlink(ServiceType serviceType, Property property, bool isInput)
        {
            if (string.IsNullOrEmpty(serviceType.DocumentAddress))
                return;

            property.Hyperlink =
                ServiceParameter.FindByDocumentAddress(serviceType.DocumentAddress, isInput)
                ?? AddHyperlinkParameter(serviceType, isInput);
        }

        private ServiceParameter AddHyperlinkParameter(ServiceType serviceType, bool isInput)
        {
            var dtoType = dtoMapper.GetComplexType(serviceType.TypeName);

            var hyperlinkType = hyperlinkManager.GetHyperlinkType(serviceType.DocumentAddress, isInput);

            var property = new Property { Name = hyperlinkType.Name };
            property.Save();

            AddSubProperties(hyperlinkType, property, isInput, dtoType);

            var serviceParameter = new ServiceParameter
            {
                Address = serviceType.DocumentAddress,
                IsInput = isInput,
                Name = hyperlinkType.Name,
                Property = property,
            };

            serviceParameter.Save();

            return serviceParameter;
        }

        private void AddSubProperties(ServiceType serviceType, Property parent, bool isInput, Type dtoType)
        {
            if (isInput)
                AddSimpleTypesToProperty(parent, serviceType.SimpleTypes, dtoType);

            AddComplexTypesToProperty(parent, serviceType.ComplexTypes.Values, isInput, dtoType);
        }

        private void AddSimpleTypesToProperty(Property parent, IEnumerable<ServiceType> simpleTypes, Type dtoType)
        {
            foreach (var simpleServiceType in simpleTypes)
            {
                var name = dtoMapper.GetDtoPropertyName(dtoType, simpleServiceType.Name, simpleServiceType.OwnerTypeName);
                if (string.IsNullOrEmpty(name))
                    continue;

                var realDtoType = dtoMapper.GetPropertyType(dtoType, name, simpleServiceType.OwnerTypeName);
                var requiredDtoType = DtoMapper.GetSimpleType(simpleServiceType.TypeName);

                if (realDtoType != requiredDtoType)
                    throw new Exception(string.Format("Dto viga: {0} peaks olema {1}, aga on {2}", simpleServiceType.Name, requiredDtoType.Name, realDtoType.Name));

                var property = new Property { Name = name, Parent = parent, Position = simpleServiceType.Position };
                AddHyperlink(simpleServiceType, property, true);
                property.Save();

                parent.SubProperties.Add(property);

                AddSubProperties(simpleServiceType, property, true, realDtoType);
            }
        }

        private void AddComplexTypesToProperty(Property parent, IEnumerable<ServiceType> complexTypes, bool isInput, Type dtoType)
        {
            foreach (var complexServiceType in complexTypes)
            {
                var name = dtoMapper.GetDtoPropertyName(dtoType, complexServiceType.Name, complexServiceType.OwnerTypeName);
                if (string.IsNullOrEmpty(name))
                    continue;

                var realDtoType = dtoMapper.GetPropertyType(dtoType, name, complexServiceType.OwnerTypeName);
                var requiredDtoType = dtoMapper.GetComplexType(complexServiceType.TypeName);

                if (realDtoType != requiredDtoType)
                    throw new Exception(string.Format("Dto viga: {0} peaks olema {1}, aga on {2}", complexServiceType.Name, requiredDtoType.Name, realDtoType.Name));

                var property = new Property { Name = name, Parent = parent, Position = complexServiceType.Position };
                AddHyperlink(complexServiceType, property, isInput);
                property.Save();

                parent.SubProperties.Add(property);

                AddSubProperties(complexServiceType, property, isInput, realDtoType);
            }
        }
    }
}