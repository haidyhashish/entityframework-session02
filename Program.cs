using Microsoft.EntityFrameworkCore;
using EventHub.Data;

using var context = new EventHubDbContext();

bool created = context.Database.EnsureCreated();
Console.WriteLine(created ? "Database created.\n" : "Database already exists.\n");

var columns = context.Database.SqlQueryRaw<ColumnInfo>("""
    SELECT TABLE_NAME AS TableName,
           COLUMN_NAME AS ColumnName,
           CAST(CONCAT(DATA_TYPE,
                CASE
                  WHEN CHARACTER_MAXIMUM_LENGTH = -1 THEN '(max)'
                  WHEN CHARACTER_MAXIMUM_LENGTH IS NOT NULL
                       THEN CONCAT('(', CHARACTER_MAXIMUM_LENGTH, ')')
                  WHEN DATA_TYPE = 'decimal'
                       THEN CONCAT('(', NUMERIC_PRECISION, ',', NUMERIC_SCALE, ')')
                END) AS nvarchar(100)) AS SqlType,
           IS_NULLABLE AS IsNullable
    FROM INFORMATION_SCHEMA.COLUMNS
    ORDER BY TABLE_NAME, ORDINAL_POSITION
    """).ToList();

foreach (var table in columns.GroupBy(c => c.TableName))
{
    Console.WriteLine($"Table: {table.Key}");
    foreach (var c in table)
        Console.WriteLine($"  {c.ColumnName,-18}{c.SqlType,-16}Nullable: {c.IsNullable}");
    Console.WriteLine();
}

record ColumnInfo(string TableName, string ColumnName, string SqlType, string IsNullable);
