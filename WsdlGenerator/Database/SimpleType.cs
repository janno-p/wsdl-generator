using System;
using Castle.ActiveRecord;
using NHibernate.Criterion;

namespace WsdlGenerator.Database
{
    [ActiveRecord("simple_types")]
    public class SimpleType : ActiveRecordBase<SimpleType>
    {
        [PrimaryKey("id", SequenceName = "simple_types_sequence")]
        private int Id { get; set; }

        [Property("name", NotNull = true, Unique = true)]
        public string Name { get; set; }

        [Property("type_name", NotNull = true)]
        public string TypeName { get; set; }

        [Property("type_dimension")]
        public decimal? TypeDimension { get; set; }

        [Property("nullable", NotNull = true)]
        public bool? Nullable { get; set; }

        public static SimpleType FindByName(string name)
        {
            var typeInfo = FindOne(Restrictions.Eq("Name", name));
            if (typeInfo != null)
                return typeInfo;
            throw new Exception(string.Format("Ei leidnud klassi, mille nimi oleks {0}. Kontrolli mapinguid!", name));
        }
    }
}