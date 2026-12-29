using EthiopianLegal.Infrastructure.Configuration;
using Npgsql;

namespace EthiopianLegal.UnitTests.Configuration;

public sealed class DatabaseConnectionTests
{
    [Fact]
    public void Normalize_ConvertsPostgresUrl()
    {
        var connectionString = DatabaseConnection.Normalize(
            "postgresql://legal_user:p%40ss@db.example.com:6543/ethiopian_legal?sslmode=require");

        var builder = new NpgsqlConnectionStringBuilder(connectionString);

        Assert.Equal("db.example.com", builder.Host);
        Assert.Equal(6543, builder.Port);
        Assert.Equal("ethiopian_legal", builder.Database);
        Assert.Equal("legal_user", builder.Username);
        Assert.Equal("p@ss", builder.Password);
        Assert.Equal(SslMode.Require, builder.SslMode);
    }

    [Fact]
    public void Normalize_UsesDefaultPortWhenMissing()
    {
        var connectionString = DatabaseConnection.Normalize("postgres://user:secret@localhost/legal");

        var builder = new NpgsqlConnectionStringBuilder(connectionString);

        Assert.Equal(5432, builder.Port);
    }

    [Fact]
    public void Normalize_KeepsPlainConnectionString()
    {
        const string plain = "Host=localhost;Database=legal;Username=postgres";

        Assert.Equal(plain, DatabaseConnection.Normalize(plain));
    }

    [Fact]
    public void Resolve_NormalizesConfiguredUrl()
    {
        var connectionString = DatabaseConnection.Resolve("postgres://url_user:secret@url-host/url_db");

        var builder = new NpgsqlConnectionStringBuilder(connectionString);

        Assert.Equal("url-host", builder.Host);
        Assert.Equal("url_db", builder.Database);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Resolve_ThrowsWhenNothingIsConfigured(string? value)
    {
        var exception = Assert.Throws<InvalidOperationException>(() => DatabaseConnection.Resolve(value));

        Assert.Contains("ConnectionStrings__DefaultConnection", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void DefaultConnectionName_MatchesConfigurationKey()
    {
        Assert.Equal("DefaultConnection", DatabaseConnection.DefaultConnectionName);
    }
}
