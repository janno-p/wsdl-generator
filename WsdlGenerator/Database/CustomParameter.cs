using Castle.ActiveRecord;

namespace WsdlGenerator.Database
{
    [ActiveRecord("custom_parameters")]
    public class CustomParameter
    {
        [PrimaryKey("owner_name")]
        public string OwnerName { get; set; }

        [Property("is_hyperlink", NotNull = true)]
        public bool IsHyperlink { get; set; }

        [BelongsTo("property_id", NotNull = true, Cascade = CascadeEnum.Delete)]
        public Property Property { get; set; }
    }
}