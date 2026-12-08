using System;
using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Enum;

namespace AmazonKinesisFirehose.Models.Enums;

/// <summary>
/// The type of database engine. This can be one of the following values. MySQL PostgreSQL Amazon Data Firehose is in preview release and is subject to change.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeMySql>))]
public sealed class TypeMySql : OpenStringEnum<TypeMySql>
{
    private TypeMySql(string value) : base(value)
    {
    }

    public static readonly TypeMySql MySql = new("MySQL");

    public static readonly TypeMySql PostgreSql = new("PostgreSQL");

    public TResult Match<TResult>(Func<TResult> onMySql, Func<TResult> onPostgreSql, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == MySql => onMySql(),
            _ when this == PostgreSql => onPostgreSql(),
            _ => otherwise(Value)
        };

    public void Match(Action onMySql, Action onPostgreSql, Action<string> otherwise)
    {
        if (this == MySql) onMySql();
        else if (this == PostgreSql) onPostgreSql();
        else otherwise(Value);
    }
}
