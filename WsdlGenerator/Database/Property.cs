using System.Collections.Generic;
using System.Linq;
using Castle.ActiveRecord;

namespace WsdlGenerator.Database
{
    [ActiveRecord("properties")]
    public class Property : ActiveRecordBase<Property>
    {
        private int? position;

        [PrimaryKey("id", SequenceName = "properties_sequence")]
        private int Id { get; set; }

        [Property("name", NotNull = true)]
        public string Name { get; set; }

        [Property("position")]
        public int? Position { get { return position; } set { position = value == 0 ? null : value; } }

        [BelongsTo("parent_id")]
        public Property Parent { get; set; }

        [BelongsTo("hyperlink_id")]
        public ServiceParameter Hyperlink { get; set; }

        [HasMany(ColumnKey = "parent_id", Cascade = ManyRelationCascadeEnum.AllDeleteOrphan, Lazy = true, OrderBy = "position, name")]
        public IList<Property> SubProperties { get; private set; }

        public Property()
        {
            SubProperties = new List<Property>();
        }

        public bool IsSame(Property property)
        {
            return property != null && Id == property.Id;
        }

        public Property AsOutputProperty()
        {
            var property = new Property { Name = Name };

            if (Hyperlink != null)
                foreach (var hyperlinkProperty in Hyperlink.Property.SubProperties)
                    property.SubProperties.Add(hyperlinkProperty.AsOutputProperty());

            foreach (var subProperty in SubProperties)
            {
                var subPropertyName = subProperty.Name;
                var existingSubProperty = property.SubProperties
                    .Where(currentSubProperty => Equals(currentSubProperty.Name, subPropertyName))
                    .FirstOrDefault();

                if (existingSubProperty == null)
                {
                    property.SubProperties.Add(subProperty.AsOutputProperty());
                    continue;
                }

                existingSubProperty.Merge(subProperty.AsOutputProperty());
            }

            return property;
        }

        private void Merge(Property property)
        {
            foreach (var subProperty in property.SubProperties)
            {
                var subPropertyName = subProperty.Name;
                var existingSubProperty = SubProperties
                    .Where(currentSubProperty => Equals(currentSubProperty.Name, subPropertyName))
                    .FirstOrDefault();

                if (existingSubProperty == null)
                {
                    SubProperties.Add(subProperty);
                    continue;
                }

                existingSubProperty.Merge(subProperty);
            }
        }
    }
}