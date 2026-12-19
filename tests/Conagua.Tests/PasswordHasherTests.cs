using Conagua.Security;
using Xunit;

namespace Conagua.Tests;

public class PasswordHasherTests
{
    private const string AdminSeedHash =
        "PBKDF2-SHA256$600000$rU8al8G6iTc+EQ9rCnVzXw==$" +
        "rAum1449kyXoHaXySty2BTcrknOoHQl9KBx8STrr3Sk=";

    private const string OperadorSeedHash =
        "PBKDF2-SHA256$600000$wdLj9AUWJzhJWmt8jZ4PEQ==$" +
        "E65VPAbGQT9rY6+mogJ4qf0Prr09vb3Qh3Ogoe3AH40=";

    [Fact]
    public void Hash_ThenVerify_WorksAndUsesRandomSalt()
    {
        const string password = "Clave-Segura-2026";

        string first = PasswordHasher.Hash(password);
        string second = PasswordHasher.Hash(password);

        Assert.NotEqual(first, second);
        Assert.StartsWith("PBKDF2-SHA256$600000$", first);
        Assert.True(PasswordHasher.Verify(password, first));
        Assert.True(PasswordHasher.Verify(password, second));
        Assert.False(PasswordHasher.Verify("otra-clave", first));
        Assert.False(PasswordHasher.Verify(password, second[..^4] + "AAAA"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("123")]
    [InlineData("texto-plano")]
    [InlineData("PBKDF2-SHA256$600000$no-es-base64$tampoco")]
    [InlineData(
        "PBKDF2-SHA256$1000$AAAAAAAAAAAAAAAAAAAAAA==$" +
        "AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA=")]
    [InlineData("PBKDF2-SHA256$600000$AAAA$AAAA")]
    [InlineData("OTRO$600000$jzwqcbbZTgWhx/II1OazmQ==$" +
        "VFPKZOUaRUmiuZ+XY+64kfdEo7bJzE6MemD+DceifZM=")]
    public void Verify_MalformedOrWeakHash_ReturnsFalse(string storedHash)
    {
        Assert.False(PasswordHasher.Verify("Clave-Segura-2026", storedHash));
    }

    [Fact]
    public void Hash_NullPassword_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => PasswordHasher.Hash(null!));
    }

    [Fact]
    public void Verify_DemoSeedHashes_MatchDocumentedPasswords()
    {
        Assert.True(PasswordHasher.Verify("admin123", AdminSeedHash));
        Assert.True(PasswordHasher.Verify("operador123", OperadorSeedHash));
        Assert.False(PasswordHasher.Verify("admin", AdminSeedHash));
        Assert.False(PasswordHasher.Verify("operador", OperadorSeedHash));
    }
}
