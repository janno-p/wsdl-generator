using Castle.ActiveRecord;
using NHibernate.Criterion;

namespace WsdlGenerator.Database
{
    [ActiveRecord("configurations")]
    public class Configuration : ActiveRecordBase<Configuration>
    {
        [PrimaryKey("name")]
        public string Name { get; set; }

        [Property("value")]
        public string Value { get; set; }

        public static string GetOptionValue(string name, string defaultValue = null)
        {
            var option = FindOne(Restrictions.Eq("Name", name));
            return option != null ? option.Value : defaultValue;
        }
    }
}