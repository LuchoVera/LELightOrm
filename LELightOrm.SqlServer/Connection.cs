using LELightOrm.Core.Metadata;
using Microsoft.Data.SqlClient;
using System.Data;

namespace LELightOrm.SqlServer
{
    public class LConnection : IDisposable
    {
        private readonly SqlConnection _connection;

        public LConnection(string connectionString)
        {
            _connection = new SqlConnection(connectionString);
        }

        public void Insert<T>(T entity)
        {
            var metadata = MetadataBuilder.GetMetadata(typeof(T));

            var sql = SqlBuilder.GetInsertQuery(metadata);

            using (var command = new SqlCommand(sql, _connection))
            {
                foreach (var col in metadata.Columns)
                {
                    if (!col.IsIdentity)
                    {
                        var value = col.PropertyInfo.GetValue(entity);

                        if (value == null && !col.IsNullable)
                        {
                            throw new InvalidOperationException($"The column {col.PropertyInfo.Name} does not allow null values ([AllowNull] is missing).)");
                        }
                        command.Parameters.AddWithValue($"@{col.PropertyInfo.Name}", value ?? DBNull.Value);
                    }
                }

                if (_connection.State != ConnectionState.Open)
                {
                    _connection.Open();
                }
                var newId = command.ExecuteScalar();

                if (metadata.PrimaryKey.IsIdentity && newId != DBNull.Value)
                {
                    var convertedId = Convert.ChangeType(newId, metadata.PrimaryKey.PropertyInfo.PropertyType);
                    metadata.PrimaryKey.PropertyInfo.SetValue(entity, convertedId);
                }
            }

        }
        public void Update<T>(T entity)
        {
            var metadata = MetadataBuilder.GetMetadata(typeof(T));
            var sql = SqlBuilder.GetUpdateQuery(metadata);
            
            using (var command = new SqlCommand(sql, _connection))
            {
                foreach (var column in metadata.Columns)
                {
                    var value = column.PropertyInfo.GetValue(entity);
                    if(value == null && !column.IsNullable)
                    {
                        throw new InvalidOperationException($"Property {column.PropertyInfo.Name} is null in Update");
                    }
                    command.Parameters.AddWithValue($"@{column.PropertyInfo.Name}", value ?? DBNull.Value);
                }
                if (_connection.State != ConnectionState.Open)
                {
                    _connection.Open();
                }
                int rows = command.ExecuteNonQuery();

                if (rows == 0)
                {
                    throw new Exception("The update could not be executed.");
                }
            }
        }

        public void Delete<T>(T entity)
        {
            var metadata = MetadataBuilder.GetMetadata(typeof(T));
            var sql = SqlBuilder.GetDeleteQuery(metadata);

            using (var command = new SqlCommand(sql, _connection))
            {
                var pkValue = metadata.PrimaryKey.PropertyInfo.GetValue(entity);
                command.Parameters.AddWithValue($"@{metadata.PrimaryKey.PropertyInfo.Name}", pkValue);

                if(_connection.State != ConnectionState.Open)
                {
                    _connection.Open();
                }
                int rows = command.ExecuteNonQuery();
                if(rows == 0)
                {
                    throw new Exception("The record could not be deleted, ID does not exist.");
                }
            }
        }

        public T? GetById<T>(object id) where T : new()
        {
            var metadata = MetadataBuilder.GetMetadata(typeof(T));
            var sql = SqlBuilder.GetSelectByIdQuery(metadata);

            using (var command = new SqlCommand(sql, _connection))
            {
                command.Parameters.AddWithValue($"@{metadata.PrimaryKey.PropertyInfo.Name}", id);

                if (_connection.State != ConnectionState.Open)
                {
                    _connection.Open();
                }

                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        var entity = new T();

                        foreach (var col in metadata.Columns)
                        {
                            if (!reader.IsDBNull(reader.GetOrdinal(col.ColumnName)))
                            {
                                var val = reader[col.ColumnName];
                                col.PropertyInfo.SetValue(entity, val);
                            }
                        }
                        return entity;
                    }
                }
            }
            return default;
        }

        public List<T> GetAll<T>() where T : new()
        {
            var metadata = MetadataBuilder.GetMetadata(typeof(T));
            var sql = SqlBuilder.GetSelectAllQuery(metadata);
            var list = new List<T>();

            using (var command = new SqlCommand(sql, _connection))
            {
                if(_connection.State != ConnectionState.Open)
                {
                    _connection.Open();
                }

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var entity = new T();
                        foreach(var col in metadata.Columns)
                        {
                            if (!reader.IsDBNull(reader.GetOrdinal(col.ColumnName)))
                            {
                                var val = reader[col.ColumnName];
                                col.PropertyInfo.SetValue(entity, val);
                            }
                        }
                        list.Add(entity);
                    }
                }
            }
            return list;
        }

        public void Dispose()
        {
            if (_connection != null)
            {
                _connection.Dispose(); 
            }
        }
    }
}
