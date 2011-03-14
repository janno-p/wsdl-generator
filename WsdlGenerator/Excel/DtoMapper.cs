using System;
using System.Reflection;
using WsdlGenerator.Database;

namespace WsdlGenerator.Excel
{
    public class DtoMapper
    {
        private Assembly DtoAssembly { get; set; }

        public DtoMapper()
        {
            DtoAssembly = Assembly.LoadFrom("Etoimik.Web.dll");
        }

        public Type GetParameterType(string excelTypeName)
        {
            var typeInfo = SimpleType.FindByName(excelTypeName);

            if (typeInfo.TypeName.StartsWith("Etoimik.Web.Dto"))
            {
                var dtoType = DtoAssembly.GetType(typeInfo.TypeName);
                if (dtoType == null)
                    throw new Exception(string.Format("Ei leidnud komplekstüüpi: {0}", typeInfo.TypeName));
                return dtoType;
            }

            var simpleType = Type.GetType(typeInfo.TypeName);
            if (simpleType == null)
                throw new Exception(string.Format("Ei leidnud lihttüüpi: {0}", typeInfo.TypeName));

            return simpleType;
        }

        public Type GetComplexType(string excelTypeName)
        {
            var typeInfo = SimpleType.FindByName(excelTypeName);

            if (!typeInfo.TypeName.StartsWith("Etoimik.Web.Dto"))
                throw new Exception(string.Format("Üritati kasutada lihttüüpi {0} komplekstüübina", excelTypeName));

            var dtoType = DtoAssembly.GetType(typeInfo.TypeName);
            if (dtoType == null)
                throw new Exception(string.Format("Ei leidnud komplekstüüpi: {0}", typeInfo.TypeName));

            return dtoType;
        }

        public Type GetPropertyType(Type dtoType, string fieldName, string subclassContext)
        {
            var className = string.Format("{0}.{1}", dtoType.Namespace, subclassContext);
            var type = DtoAssembly.GetType(className);
            if (type == null)
                throw new Exception(string.Format("Tundmatu DTO klass {0}", className));

            #region HACK kuni Excel parandatud

            if (Equals(className, "Etoimik.Web.Dto.Ametikoht") && Equals(fieldName, "LopetatudKlassideArv"))
                return typeof(int);

            #endregion

            var fieldInfo = type.GetField(fieldName);
            if (fieldInfo == null)
                throw new Exception(string.Format("Dto tüübil {0} puudub väli nimega {1}", subclassContext, fieldName));

            return GetBaseType(fieldInfo.FieldType);
        }

        public string GetDtoPropertyName(Type dtoType, string excelName, string subclassContext)
        {
            var className = string.Format("{0}.{1}", dtoType.Namespace, subclassContext);
            var type = DtoAssembly.GetType(className);
            if (type == null)
                throw new Exception(string.Format("Tundmatu DTO klass {0}", className));

            #region HACK kuni Excel parandatud

            if (Equals(className, "Etoimik.Web.Dto.ToiminguOsaline") && Equals(excelName, "TookohtvOppeasutus"))
                return "TookohtvOppeautus";
            if (Equals(className, "Etoimik.Web.Dto.Otsing.IdentifikaatorOtsing") && Equals(excelName, "KlientsysteemiID"))
                return "KLientsysteemiID";
            if (Equals(className, "Etoimik.Web.Dto.Menetlus") && Equals(excelName, "Kulud"))
                return null;

            #endregion

            return excelName;
        }

        private static Type GetBaseType(Type type)
        {
            if (type.IsArray)
                return GetBaseType(type.GetElementType());
            if (type.IsGenericType && type.GetGenericTypeDefinition().Equals(typeof(Nullable<>)))
                return GetBaseType(Nullable.GetUnderlyingType(type));
            return type;
        }

        public static Type GetSimpleType(string excelTypeName)
        {
            var typeInfo = SimpleType.FindByName(excelTypeName);

            var simpleType = Type.GetType(typeInfo.TypeName);
            if (simpleType == null)
                throw new Exception(string.Format("Ei leidnud lihttüüpi: {0}", typeInfo.TypeName));

            return simpleType;
        }
    }
}