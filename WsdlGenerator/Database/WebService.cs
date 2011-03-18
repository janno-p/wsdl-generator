using System;
using System.Collections.Generic;
using System.Linq;
using Castle.ActiveRecord;
using NHibernate.Criterion;
using NHibernate.SqlCommand;

namespace WsdlGenerator.Database
{
    [ActiveRecord("webservices")]
    public class WebService : ActiveRecordBase<WebService>
    {
        [PrimaryKey("id", SequenceName = "webservices_sequence")]
        private int Id { get; set; }

        [Property("name", NotNull = true, Unique = true)]
        public string Name { get; set; }

        [Property("input_id", NotNull = true, Unique = true)]
        public int? InputId { get; set; }

        [Property("output_id")]
        public int? OutputId { get; set; }

        [HasMany(ColumnKey = "service_id", Cascade = ManyRelationCascadeEnum.AllDeleteOrphan, Lazy = true)]
        public IList<ServiceParameter> Parameters { get; private set; }

        public IEnumerable<ServiceParameter> InputParameters { get { return OrderedByPosition(Parameters.Where(parameter => parameter.IsInput)); } }
        public IEnumerable<ServiceParameter> OutputParameters { get { return Parameters.Where(parameter => !parameter.IsInput); } }

        public WebService()
        {
            Parameters = new List<ServiceParameter>();
        }

        public override string ToString()
        {
            return Name;
        }

        public static WebService[] GetLoadedWebServices()
        {
            var serviceCriteria = DetachedCriteria.For<WebService>()
                .SetProjection(Projections.Distinct(Projections.Property("Id")))
                .CreateCriteria("Parameters", JoinType.InnerJoin);
            return FindAll(Order.Asc("Name"), Subqueries.PropertyIn("Id", serviceCriteria));
        }

        public static IEnumerable<WebService> GetLoadedWebServicesWithOutput()
        {
            var serviceCriteria = DetachedCriteria.For<WebService>()
                .SetProjection(Projections.Distinct(Projections.Property("Id")))
                .CreateCriteria("Parameters", JoinType.InnerJoin);
            return FindAll(Order.Asc("Name"), Subqueries.PropertyIn("Id", serviceCriteria), Restrictions.IsNotNull("OutputId"));
        }

        public static IEnumerable<WebService> GetLoadedWebServicesWithInput()
        {
            var serviceCriteria = DetachedCriteria.For<WebService>()
                .SetProjection(Projections.Distinct(Projections.Property("Id")))
                .CreateCriteria("Parameters", JoinType.InnerJoin);
            return FindAll(Order.Asc("Name"), Subqueries.PropertyIn("Id", serviceCriteria), Restrictions.IsNotNull("InputId"));
        }

        public static WebService FindByName(string name)
        {
            var result = FindOne(Restrictions.Eq("Name", name));
            if (result == null)
                throw new Exception(string.Format("Ei leidnud teenust nimega {0}", name));
            return result;
        }

        private IEnumerable<ServiceParameter> OrderedByPosition(IEnumerable<ServiceParameter> parameters)
        {
            var parameterList = new List<ServiceParameter>(parameters);

            var currentPosition = 1;
            while (parameterList.Count > 0)
            {
                var startCount = parameterList.Count;
                for (var i = parameterList.Count - 1; i >= 0; i--)
                    if (parameterList[i].Property.Position == currentPosition)
                    {
                        yield return parameterList[i];
                        parameterList.RemoveAt(i);
                        break;
                    }
                if (parameterList.Count == startCount)
                    throw new Exception(string.Format("Could not find parameter in position {0}:{1}", Name, currentPosition));
                currentPosition++;
            }
        }
    }
}