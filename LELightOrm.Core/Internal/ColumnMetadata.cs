using System.Reflection;

namespace LELightOrm.Core.Internal
{
    public class ColumnMetadata
    {
        public string ColumnName { get; set; }
        public bool IsPrimaryKey { get; set; }
        public bool IsIdentity { get; set; }
        public bool IsNullable { get; set; }
        public int MaxLength { get; set; }
        public PropertyInfo PropertyInfo { get; set; }
        public bool ShouldInsert => !IsIdentity;
    }
}
