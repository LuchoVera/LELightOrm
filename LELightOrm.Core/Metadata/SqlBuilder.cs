using LELightOrm.Core.Internal;

namespace LELightOrm.Core.Metadata
{
    public static class SqlBuilder
    {
        public static string GetInsertQuery(TableMetadata table)
        {
            var insertTableColumns = table.Columns
                .Where(c => !c.IsIdentity)
                .ToList();
            
            var columnNames = string.Join(", ", insertTableColumns.Select(c => $"[{c.ColumnName}]"));
            var paramNames = string.Join(", ", insertTableColumns.Select(c => $"@{c.PropertyInfo.Name}"));

            return $"INSERT INTO [{table.TableName}] ({columnNames}) VALUES ({paramNames}); SELECT SCOPE_IDENTITY();";
        }

        public static string GetSelectAllQuery(TableMetadata table)
        {
            var columns = string.Join(", ", table.Columns.Select(c => $"[{c.ColumnName}]"));
            return $"SELECT {columns} FROM [{table.TableName}]";
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="table"></param>
        /// <returns></returns>
        public static string GetSelectByIdQuery(TableMetadata table)
        {
            var baseQuery = GetSelectAllQuery(table);
            return $"{baseQuery} WHERE [{table.PrimaryKey.ColumnName}] = @{table.PrimaryKey.PropertyInfo.Name}";
        }

        public static string GetUpdateQuery(TableMetadata table)
        {
            var updateTableColumns = table.Columns
                .Where(c => !c.IsPrimaryKey)
                .Select(c => $"[{c.ColumnName}] = @{c.PropertyInfo.Name}");

            var setClause = string.Join(", ", updateTableColumns);

            return $"UPDATE [{table.TableName}] SET {setClause} WHERE [{table.PrimaryKey.ColumnName}] = @{table.PrimaryKey.PropertyInfo.Name}";
        }

        public static string GetDeleteQuery(TableMetadata table)
        {
            return $"DELETE FROM [{table.TableName}] WHERE [{table.PrimaryKey.ColumnName}] = @{table.PrimaryKey.PropertyInfo.Name}";
        }
    }
}
