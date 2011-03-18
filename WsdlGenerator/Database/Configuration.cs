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

        [Property("system_value", NotNull = true, Default = "0")]
        public bool IsSystemValue { get; set; }
        
        public static string GetOptionValue(string name, string defaultValue = null)
        {
            var option = FindOne(Restrictions.Eq("Name", name));
            return option != null ? option.Value : defaultValue;
        }

        public static string GetSystemValue(string name, string defaultValue = null)
        {
            var option = FindOne(Restrictions.Eq("IsSystemValue", true), Restrictions.Eq("Name", name));
            return option != null ? option.Value : defaultValue;
        }

        public static void SetSystemValue(string name, string value)
        {
            var option = FindOne(Restrictions.Eq("IsSystemValue", true), Restrictions.Eq("Name", name)) ?? new Configuration { Name = name, IsSystemValue = true };
            option.Value = value;
            option.Save();
        }
    }
}