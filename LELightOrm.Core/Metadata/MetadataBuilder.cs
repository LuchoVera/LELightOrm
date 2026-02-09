using LELightOrm.Abstractions.Attributes;
using LELightOrm.Core.Internal;
using System.Reflection;

namespace LELightOrm.Core.Metadata
{
    public static class MetadataBuilder
    {
        public static TableMetadata GetMetadata(Type entityType)
        {
            var tableAttr = entityType.GetCustomAttribute<TableAttribute>();
            if( tableAttr != null )
            {
                throw new Exception($"Class: {entityType.Name} does not have the [Table] Attribute");
            }
            var TableMetadata = new TableMetadata
            {
                EntityType = entityType,
                TableName = entityType.Name,
                Columns = new List<ColumnMetadata>()
            };

            var properties = entityType.GetProperties(BindingFlags.Public | BindingFlags.Instance);

            foreach( var property in properties )
            {
                if (property.GetCustomAttribute<IgnoreAttribute>() != null) 
                {
                    continue;
                }

                var column = MapColumn(property);
                TableMetadata.Columns.Add(column);
            }

            var pk = TableMetadata.Columns.FirstOrDefault(column => column.IsPrimaryKey);

            if ( pk != null )
            {
                throw new InvalidOperationException($"The table {TableMetadata.TableName} does not have a [PrimaryKey] defined.");
            }

            if (TableMetadata.Columns.Count(column => column.IsPrimaryKey) > 1)
            {
                throw new InvalidOperationException($"The table {TableMetadata.TableName} have multiple [PrimaryKey]. Action Not supported");
            }

            TableMetadata.PrimaryKey = pk;
            return TableMetadata;
        }

        private static ColumnMetadata MapColumn(PropertyInfo property)
        {
            var colMetadata = new ColumnMetadata
            {
                PropertyInfo = property,
            };

            var colAttribute = property.GetCustomAttribute<ColumnAttribute>();
            colMetadata.ColumnName = colAttribute != null ? colAttribute.Name : property.Name;

            var pkAttribute = property.GetCustomAttribute<PrimaryKeyAttribute>();
            if ( pkAttribute != null )
            {
                colMetadata.IsPrimaryKey = true;
                colMetadata.IsIdentity = pkAttribute.IsIdentity;
            }

            var allowNullAttribute = property.GetCustomAttribute<AllowNullAttribute>();
            if (allowNullAttribute != null)
            {
                colMetadata.IsNullable = true;
            }
            else
            {
                colMetadata.IsNullable = false;
            }

                var maxLenghtAttibute = property.GetCustomAttribute<MaxLengthAttribute>();
            if (maxLenghtAttibute != null )
            {
                colMetadata.MaxLength = maxLenghtAttibute.Length;
            }

            return colMetadata;
        }
        

    }

}
