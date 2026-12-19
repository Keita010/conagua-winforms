using Conagua.Data;
using Conagua.Security;
using Xunit;

namespace Conagua.Tests;

public class SecurityAndValidationTests
{
    [Theory]
    [InlineData("ADMINISTRADOR", true)]
    [InlineData("administrador", true)]
    [InlineData("OPERADOR", true)]
    [InlineData("operador", true)]
    [InlineData("", false)]
    [InlineData("INVITADO", false)]
    public void Roles_EsValido_IsCaseInsensitive(string rol, bool expected)
    {
        Assert.Equal(expected, Roles.EsValido(rol));
    }

    [Theory]
    [InlineData("administrador", "ADMINISTRADOR")]
    [InlineData("operador", "OPERADOR")]
    public void Roles_Normalizar_ReturnsCanonicalName(string rol, string expected)
    {
        Assert.Equal(expected, Roles.Normalizar(rol));
    }

    [Fact]
    public void Roles_Normalizar_InvalidRole_Throws()
    {
        Assert.Throws<ArgumentException>(() => Roles.Normalizar("INVITADO"));
    }

    [Fact]
    public void AppSession_AdminRole_IsRecognizedAndCanBeClosed()
    {
        AppSession.Iniciar(7, "admin", "ADMINISTRADOR");

        Assert.Equal(7, AppSession.UsuarioId);
        Assert.Equal("admin", AppSession.UsuarioActual);
        Assert.Equal("ADMINISTRADOR", AppSession.RolActual);
        Assert.True(AppSession.EsAdministrador);

        AppSession.Cerrar();

        Assert.Equal(0, AppSession.UsuarioId);
        Assert.Equal(string.Empty, AppSession.UsuarioActual);
        Assert.Equal(string.Empty, AppSession.RolActual);
        Assert.False(AppSession.EsAdministrador);
    }

    [Fact]
    public void AppSession_OperadorRole_IsNotAdministrator()
    {
        AppSession.Iniciar(2, "operador", "OPERADOR");

        Assert.False(AppSession.EsAdministrador);
    }

    [Fact]
    public void UsuarioSistema_InvalidInputs_ThrowBeforeConnecting()
    {
        var emptyUser = new UsuarioSistema();
        Assert.Throws<ArgumentException>(() => emptyUser.Guardar());

        var shortPassword = new UsuarioSistema
        {
            Usuario = "tester",
            Clave = "corta",
            Rol = Roles.Operador
        };
        Assert.Throws<ArgumentException>(() => shortPassword.Guardar());

        var invalidRole = new UsuarioSistema
        {
            Usuario = "tester",
            Clave = "ClaveSegura1",
            Rol = "INVITADO"
        };
        Assert.Throws<ArgumentException>(() => invalidRole.Guardar());
    }
}
