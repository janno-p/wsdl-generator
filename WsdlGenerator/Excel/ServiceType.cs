using System;
using System.Collections.Generic;

namespace WsdlGenerator.Excel
{
    public class ServiceType : ICloneable
    {
        private readonly IList<ServiceType> simpleTypes = new List<ServiceType>();
        private readonly IDictionary<int, ServiceType> complexTypes = new Dictionary<int, ServiceType>();

        public int Position { get; set; }
        public string CustomName { get; private set; }
        public string Name { get; private set; }
        public string TypeName { get; private set; }
        public string DocumentAddress { get; set; }
        public string OwnerTypeName { get; private set; }
        public IList<ServiceType> SimpleTypes { get { return simpleTypes; } }
        public IDictionary<int, ServiceType> ComplexTypes { get { return complexTypes; } }

        public ServiceType(int position, string name, string type, string customName, string ownerTypeName)
        {
            Position = position;
            CustomName = Util.FixName(customName);
            Name = Util.FixName(name);
            TypeName = Util.FixName(string.IsNullOrEmpty(type) ? name : type);
            OwnerTypeName = ownerTypeName;

            if (TypeName.StartsWith("inherits"))
                TypeName = Name;
        }

        public bool AddSimple(int[] index, int depth, string[] data, TypeManager typeManager)
        {
            if (index.Length < depth)
                return false;

            if (index.Length == depth)
            {
                if (!typeManager.IsA(TypeName, data[4]) && !typeManager.IsA(data[4], TypeName))
                    throw new Exception(string.Format("Vale tüüpide vaheline seos, peaks olema {0}, aga on {1}", TypeName, data[4]));

                simpleTypes.Add(new ServiceType(0, data[0], data[1], data[3], data[4]));
                return true;
            }

            return complexTypes.ContainsKey(index[depth]) && complexTypes[index[depth]].AddSimple(index, depth + 1, data, typeManager);
        }

        public bool AddComplex(int[] index, int depth, string[] data, ServiceType hyperlinkType, TypeManager typeManager)
        {
            if (index.Length <= depth)
                return false;

            if (index.Length - 1 == depth)
            {
                if (!typeManager.IsA(TypeName, data[4]) && !typeManager.IsA(data[4], TypeName))
                    throw new Exception(string.Format("Vale tüüpide vaheline seos, peaks olema {0}, aga on {1}", TypeName, data[4]));

                if (hyperlinkType != null)
                    hyperlinkType.OwnerTypeName = data[4];

                if (complexTypes.ContainsKey(index[depth]))
                {
                    if (hyperlinkType == null)
                        return false;
                    hyperlinkType.Merge(complexTypes[index[depth]], typeManager);
                    complexTypes[index[depth]] = hyperlinkType;
                    return true;
                }
                var createdType = new ServiceType(index[depth], data[0], data[1], data[3], data[4]);
                if (hyperlinkType != null)
                    hyperlinkType.Merge(createdType, typeManager);
                complexTypes.Add(index[depth], hyperlinkType ?? createdType);
                return true;
            }

            return complexTypes.ContainsKey(index[depth]) && complexTypes[index[depth]].AddComplex(index, depth + 1, data, hyperlinkType, typeManager);
        }

        private void Merge(ServiceType serviceType, TypeManager typeManager, bool checkNames = false)
        {
            if (!Equals(TypeName, serviceType.TypeName) && !typeManager.IsA(TypeName, serviceType.TypeName))
                throw new Exception(string.Format("Tüüpide liitmine ei ole võimalik, oodati {0}, aga saadi {1}", serviceType.TypeName, TypeName));

            if (checkNames && !Equals(Name, serviceType.Name))
                throw new Exception(string.Format("Nimed ei klapi: {0} vs. {1}", Name, serviceType.Name));

            Position = serviceType.Position;
            CustomName = serviceType.CustomName;
            Name = serviceType.Name;
            TypeName = serviceType.TypeName;

            if (TypeName.StartsWith("inherits"))
                TypeName = Name;

            foreach (var simpleType in serviceType.SimpleTypes)
                simpleTypes.Add(simpleType);

            foreach (var complexType in serviceType.ComplexTypes)
            {
                if (complexTypes.ContainsKey(complexType.Key))
                {
                    complexTypes[complexType.Key].Merge(complexType.Value, typeManager, true);
                    continue;
                }
                complexTypes.Add(complexType);
            }
        }

        public object Clone()
        {
            return new ServiceType(Position, Name, TypeName, CustomName, OwnerTypeName);
        }

        public override string ToString()
        {
            return string.Format("{0}.) {1} [{2}]", Position, Name ?? string.Empty, TypeName ?? string.Empty);
        }
    }
}