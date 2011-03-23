using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Windows.Forms;
using Castle.ActiveRecord;
using Microsoft.Office.Interop.Excel;
using WsdlGenerator.Database;
using WsdlGenerator.Excel;
using Application = Microsoft.Office.Interop.Excel.Application;

namespace WsdlGenerator.Workers
{
    public class ReloadServicesWorker : Worker
    {
        private readonly DtoMapper dtoMapper = new DtoMapper();

        private HyperlinkManager hyperlinkManager;

        public string FileName { private get; set; }
        public IDictionary<string, string> ServiceNameList { private get; set; }
        public IList<ServiceParameterPair> HyperlinkNameList { private get; set; }

        public override void Run()
        {
            var currentCulture = Thread.CurrentThread.CurrentCulture;

            ServiceNameList = ServiceNameList ?? new Dictionary<string, string>();
            HyperlinkNameList = HyperlinkNameList ?? new List<ServiceParameterPair>();

            Application application = null;
            Workbook workbook = null;

            try
            {
                Thread.CurrentThread.CurrentCulture = new CultureInfo("en-us");
                application = new ApplicationClass();

                workbook = application.Workbooks.Open(FileName, false, true, 5, string.Empty, string.Empty, true, XlPlatform.xlWindows, string.Empty, false, false, 0, true, true, false);

                hyperlinkManager = new HyperlinkManager(application);

                UpdateHyperlinks();
                UpdateServices();
            }
            finally
            {
                hyperlinkManager = null;

                if (workbook != null)
                    workbook.Close(false, Missing.Value, Missing.Value);
                ComUtil.Release(workbook);

                if (application != null)
                    application.Quit();
                ComUtil.Release(application);

                Thread.CurrentThread.CurrentCulture = currentCulture;
            }
        }

        private void UpdateHyperlinks()
        {
            var count = 0;
            var total = HyperlinkNameList.Count + ServiceNameList.Count;

            foreach (var hyperlinkName in HyperlinkNameList.TakeWhile(hyperlinkName => !Cancelled))
            {
                ReportProgress(hyperlinkName.ToString(), (decimal)count++ / total * 100);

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
            }
        }

        private void UpdateServices()
        {
            var count = HyperlinkNameList.Count;
            var total = HyperlinkNameList.Count + ServiceNameList.Count;

            foreach (var serviceName in ServiceNameList.TakeWhile(serviceName => !Cancelled))
            {
                var name = serviceName.Key;
                var address = serviceName.Value;

                ReportProgress(name, (decimal)count++ / total * 100);

                try
                {
                    var range = hyperlinkManager.Application.GetHyperlinkRange(address);

                    var serviceReader = new ServiceReader(range.Worksheet.GetCells(6, range.Column), hyperlinkManager);
                    serviceReader.ReadAll();

                    using (new SessionScope())
                        SaveServiceStructure(serviceReader, name);
                }
                catch (Exception e)
                {
                    MessageBox.Show(e.ToString(), "Viga teenuse lugemisel");
                }
            }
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