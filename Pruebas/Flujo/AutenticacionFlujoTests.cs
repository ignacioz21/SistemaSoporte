using Abstracciones.Seguridad;
using Flujo.Seguridad;
using Moq;

namespace Pruebas;

public class AutenticacionFlujoTests
{
    private const String Correo = "yukiko@ibm.com";
    private const String Password = "yukiko123";

    private readonly Mock<IUsuarioDA> _usuarios = new();
    private readonly Mock<IGeneradorToken> _generador = new();
    private readonly IAutenticacionFlujo _flujo;

    public AutenticacionFlujoTests()
    {
        _flujo = new AutenticacionFlujo(_usuarios.Object, _generador.Object);
    }

    private static Usuario CrearUsuario(bool activo = true) => new()
    {
        Id = 1,
        Correo = Correo,
        Nombre = "Yukiko Karusho",
        ClaveHash = HasherPassword.Hashear(Password),
        Rol = RolUsuario.Admin,
        Activo = activo
    };

    [Fact]
    public async Task LoginCorrecto_DevuelveSesionConTokenYRol()
    {
        _usuarios.Setup( u => u.ObtenerPorCorreoAsync(Correo, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CrearUsuario());
        _generador.Setup(g => g.Generar(It.IsAny<Usuario>()))
            .Returns(("token-yukiko", DateTime.UtcNow.AddHours(1)));
        
        var dto = new LoginDto { Correo = Correo, Password = Password };
        var sesion = await _flujo.IniciarSesionAsync(dto);
        
        Assert.Equal("token-yukiko", sesion.Token);
        Assert.Equal("Admin", sesion.Rol);
        _generador.Verify(g => g.Generar(It.IsAny<Usuario>()), Times.Once);
    }

    [Fact]
    public async Task Login_CorreoInexistente_LanzaCredencialesInvalidasYNoGeneraToken()
    {
        _usuarios.Setup(u => u.ObtenerPorCorreoAsync(Correo, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Usuario?)null);

        var dto = new LoginDto { Correo = Correo, Password = Password };

        await Assert.ThrowsAsync<CredencialesInvalidasException>(() => _flujo.IniciarSesionAsync(dto));
        _generador.Verify(g => g.Generar(It.IsAny<Usuario>()), Times.Never);
    }

    [Fact]
    public async Task Login_ClaveIncorrecta_LanzaCredencialesInvalidas()
    {
        _usuarios.Setup(u => u.ObtenerPorCorreoAsync(Correo, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CrearUsuario());

        var dto = new LoginDto { Correo = Correo, Password = "clave-incorrecta" };

        await Assert.ThrowsAsync<CredencialesInvalidasException>(() => _flujo.IniciarSesionAsync(dto));
    }

    [Fact]
    public async Task Login_UsuarioInactivo_LanzaCredencialesInvalidas()
    {
        _usuarios.Setup(u => u.ObtenerPorCorreoAsync(Correo, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CrearUsuario(activo: false));

        var dto = new LoginDto { Correo = Correo, Password = Password };

        await Assert.ThrowsAsync<CredencialesInvalidasException>(() => _flujo.IniciarSesionAsync(dto));
    }

    [Fact]
    public async Task Login_NormalizaCorreoAntesDeConsultarAlDA()
    {
        var dto = new LoginDto { Correo = "  YUKIKO@IBM.com  ", Password = Password };

        await Assert.ThrowsAsync<CredencialesInvalidasException>(() => _flujo.IniciarSesionAsync(dto));

        _usuarios.Verify(u => u.ObtenerPorCorreoAsync(Correo, It.IsAny<CancellationToken>()), Times.Once);
    }
}