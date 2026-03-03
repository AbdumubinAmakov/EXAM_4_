using System;
using System.Data;
using Npgsql;

namespace Infrastructure.Context;

public class DataContext
{
    private readonly string ConnectionString=@"Host=localhost;
                                    Port=5432;
                                    Username=postgres;
                                    Database=EXAM4_db;
                                    Password=12345";
    public IDbConnection GetDbConnection()
    {
        var connection=new NpgsqlConnection(ConnectionString);
        connection.Open();

        return connection;
    }
}
