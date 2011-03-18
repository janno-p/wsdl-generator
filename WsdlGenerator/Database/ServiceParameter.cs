using System;
using System.Collections.Generic;
using System.Text;
using Castle.ActiveRecord;
using NHibernate.Criterion;

namespace WsdlGenerator.Database
{
    [ActiveRecord("service_parameters")]
    public class ServiceParameter : ActiveRecordBase<ServiceParameter>
    {
        [PrimaryKey("id", SequenceName = "service_parameters_sequence")]
        private int Id { get; set; }

        [Property("name")]
        public string Name { get; set; }

        [Property("excel_address")]
        public string Address { get; set; }

        [Property("is_input", NotNull = true)]
        public bool IsInput { get; set; }

        [BelongsTo("service_id")]
        public WebService Service { get; set; }

        [BelongsTo("property_id", NotNull = true, Cascade = CascadeEnum.Delete)]
        public Property Property { get; set; }

        public override string ToString()
        {
            return Service != null ? Name : string.Format("{0} ({1})", Name, Address);
        }

        public static ServiceParameter FindByDocumentAddress(string documentAddress, bool isInput)
        {
            return FindOne(
                Restrictions.Eq("Address", documentAddress),
                Restrictions.Eq("IsInput", isInput)
                );
        }

        public static ServiceParameterPair[] GetHyperlinks()
        {
            var resultSet = new Dictionary<string, ServiceParameterPair>();

            foreach (var item in FindAll(Order.Asc("Name"), Restrictions.IsNull("Service")))
            {
                var pair = resultSet.ContainsKey(item.Address) ? resultSet[item.Address] : null;
                if (pair == null)
                {
                    resultSet.Add(item.Address, new ServiceParameterPair(
                        item.IsInput ? item : null,
                        item.IsInput ? null : item));
                    continue;
                }

                if (item.IsInput && pair.Item1 != null || !item.IsInput && pair.Item2 != null)
                    throw new Exception("To many choices.. aargh...");

                resultSet[item.Address] = new ServiceParameterPair(
                    item.IsInput ? item : pair.Item1,
                    item.IsInput ? pair.Item2 : item);
            }

            return new List<ServiceParameterPair>(resultSet.Values).ToArray();
        }

        public bool IsSame(ServiceParameter parameter)
        {
            return parameter != null && Id == parameter.Id;
        }
    }

    public class ServiceParameterPair : Tuple<ServiceParameter, ServiceParameter>
    {
        public ServiceParameterPair(ServiceParameter parameter1, ServiceParameter parameter2)
            : base(parameter1, parameter2)
        {}

        public void Refresh()
        {
            if (Item1 != null)
                Item1.Refresh();
            if (Item2 != null)
                Item2.Refresh();
        }

        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append(Item1 != null ? Item1.ToString() : Item2.ToString());
            return sb.ToString();
        }
    }
}