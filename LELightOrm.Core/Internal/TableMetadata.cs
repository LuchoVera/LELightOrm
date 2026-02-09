namespace LELightOrm.Core.Internal
{
    public class TableMetadata
    {
        public Type EntityType { get; set; }
        public string TableName { get; set; }
        public List<ColumnMetadata> Columns { get; set; } = new List<ColumnMetadata>();
        public ColumnMetadata PrimaryKey { get; set; }

        public IEnumerable<ColumnMetadata> ColumnsWithoutPrimaryKey =>
            Columns.Where(column => !column.IsPrimaryKey);
    }
}
