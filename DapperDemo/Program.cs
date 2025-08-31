// See https://aka.ms/new-console-template for more information
using System.Data.Common;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

const string ConnStr = "Server=localhost\\SQLEXPRESS;Database=DapperDemoDb;Trusted_Connection=True;TrustServerCertificate=True;";
using var conn = new SqlConnection(ConnStr);

Console.WriteLine("=== Dapper Demo ===");

// 1. Query<T> - multiple rows
var users = conn.Query<User>("SELECT Id, Name FROM Users");
foreach (var u in users)
    Console.WriteLine($"User: {u.Id} - {u.Name}");

// 2. QueryFirst - ensures at least one row
var firstUser = conn.QueryFirst<User>("SELECT TOP 1 Id, Name FROM Users");
Console.WriteLine($"First User: {firstUser.Name}");

// 3. QuerySingle - expects exactly one row
var singleUser = conn.QuerySingle<User>("SELECT Id, Name FROM Users WHERE Id = @Id", new { Id = 1 });
Console.WriteLine($"Single User: {singleUser.Name}");

// 4. QueryMultiple - multiple result sets
using (var multi = conn.QueryMultiple("SELECT * FROM Users; SELECT * FROM Orders"))
{
    var multiUsers = multi.Read<User>().AsList();
    var multiOrders = multi.Read<Order>().AsList();

    Console.WriteLine($"QueryMultiple: {multiUsers.Count} users, {multiOrders.Count} orders");
}

// 5. QueryUnbufferedAsync - streaming rows
var streamUsers = conn.Query<User>("SELECT * FROM Users", buffered: false);
foreach (var u in streamUsers)
    Console.WriteLine($"Streaming user: {u.Name}");

// 6. Execute - insert/update/delete
var rows = conn.Execute("INSERT INTO Users (Name) VALUES (@Name)", new { Name = "New User" });
Console.WriteLine($"Execute inserted {rows} row(s)");

// 7. ExecuteScalar - return single value
var count = conn.ExecuteScalar<int>("SELECT COUNT(1) FROM Users");
Console.WriteLine($"User Count = {count}");

// 8. ExecuteReader - manual access
using (var reader = conn.ExecuteReader("SELECT Id, Name FROM Users"))
{
    while (reader.Read())
    {
        Console.WriteLine($"Reader: {reader["Id"]}, {reader["Name"]}");
    }
}

// 9. Parameters - anonymous
var paramUser = conn.Query<User>(
    "SELECT * FROM Users WHERE Id = @Id", new { Id = 1 });
Console.WriteLine($"Param User: {paramUser.AsList()[0].Name}");

// 10. Dynamic Parameters - multiple values
var dynParams = new DynamicParameters();
dynParams.Add("@Name", "Alice");
var dynUser = conn.Query<User>(
    "SELECT * FROM Users WHERE Name = @Name", dynParams);
Console.WriteLine($"Dynamic Param User: {dynUser.AsList()[0].Name}");

// 11. List parameter
var listUsers = conn.Query<User>(
    "SELECT * FROM Users WHERE Id IN @Ids", new { Ids = new[] { 1, 2, 3 } });
Console.WriteLine($"List Param Users Count: {listUsers.AsList().Count}");

// 12. Results - Anonymous
var anon = conn.Query("SELECT Id, Name FROM Users");
foreach (var row in anon)
    Console.WriteLine($"Anon result: {row.Id} - {row.Name}");

// 13. Results - Strongly Typed
var typed = conn.Query<User>("SELECT Id, Name FROM Users");
foreach (var u in typed)
    Console.WriteLine($"Typed result: {u.Name}");

// 14. Results - Multi-Mapping (User with Address)
var sql = @"SELECT u.Id AS UserId, u.Name, a.Id AS AddressId, a.City
                        FROM Users u
                        JOIN Addresses a ON u.AddressId = a.Id";

var mappedUsers = conn.Query<User, Address, User>(
    sql,
    (user, address) => { user.Address = address; return user; },
    splitOn: "AddressId");

foreach (var u in mappedUsers)
    Console.WriteLine($"User {u.Name} lives in {u.Address.City}");

// 15. Results - Multi-Result
using (var multiRes = conn.QueryMultiple("SELECT * FROM Users; SELECT * FROM Roles"))
{
    var usersRes = multiRes.Read<User>().AsList();
    var rolesRes = multiRes.Read<Role>().AsList();

    Console.WriteLine($"Multi-Result: {usersRes.Count} users, {rolesRes.Count} roles");
}


