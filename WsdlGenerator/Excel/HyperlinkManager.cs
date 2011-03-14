using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Microsoft.Office.Interop.Excel;

namespace WsdlGenerator.Excel
{
    public class HyperlinkManager
    {
        private readonly IDictionary<string, ServiceReader> serviceReaders = new Dictionary<string, ServiceReader>();
        private readonly IDictionary<string, ServiceType> inputServiceTypes = new Dictionary<string, ServiceType>();
        private readonly IDictionary<string, ServiceType> outputServiceTypes = new Dictionary<string, ServiceType>();
        private readonly Application application;

        public Application Application { get { return application; } }

        public HyperlinkManager(Application application)
        {
            this.application = application;
        }

        public ServiceType GetServiceType(string documentAddress, bool isInput)
        {
            var range = application.Range[documentAddress, Missing.Value];
            var index = string.Format("{0}:{1}", range.Worksheet.Name, range.Column);

            if (!serviceReaders.ContainsKey(index))
            {
                var serviceReader = new ServiceReader(range, this);
                serviceReaders.Add(index, serviceReader);
                serviceReader.ReadAll();
            }

            var serviceTypes = isInput ? inputServiceTypes : outputServiceTypes;

            if (!serviceTypes.ContainsKey(documentAddress))
            {
                var column = range.Column + (isInput ? 0 : 6);
                var cell = range.Worksheet.GetCells(range.Row, column);

                var positionIndex = Util.GetIndex(cell.GetValue())[0];
                var serviceReader = serviceReaders[index];

                var foundServiceType = (isInput ? serviceReader.Input : serviceReader.Output)
                    .Where(serviceType => serviceType.Position == positionIndex)
                    .FirstOrDefault();

                if (foundServiceType == null)
                    throw new Exception(string.Format("Ei leidnud hüperlingi objekti: {0}", documentAddress));

                serviceTypes.Add(documentAddress, foundServiceType);
            }
            
            var selectedServiceType = (ServiceType)serviceTypes[documentAddress].Clone();
            selectedServiceType.DocumentAddress = documentAddress;
            return selectedServiceType;
        }

        public ServiceType GetHyperlinkType(string documentAddress, bool isInput)
        {
            var serviceTypes = isInput ? inputServiceTypes : outputServiceTypes;

            if (!serviceTypes.ContainsKey(documentAddress))
                throw new Exception(string.Format("Ei leidnud hüperlingi objekti: {0}", documentAddress));

            return serviceTypes[documentAddress];
        }
    }
}