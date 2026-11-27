using Abstracciones.Etiquetas;
using Abstracciones.Excepciones;
using Flujo.Etiquetas;
using Moq;

namespace Pruebas;

public class EtiquetaFlujoTests
{
    private const string Nombre = "Urgente";

    private readonly Mock<IEtiquetaDA> _da = new();
    private readonly EtiquetaFlujo _flujo;

    public EtiquetaFlujoTests()
    {
        _flujo = new EtiquetaFlujo(_da.Object);
    }

    [Fact]
    public async Task Crear_RecortaNombreYPoneColorEnMinuscula()
    {
        _da.Setup(d => d.ObtenerPorNombreAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Etiqueta?)null);
        _da.Setup(d => d.AgregarAsync(It.IsAny<Etiqueta>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Etiqueta e, CancellationToken _) => e);

        var dto = new EtiquetaCrearDto { Nombre = "  Urgente  ", Color = "#FF0000" };
        var resultado = await _flujo.CrearAsync(dto, CancellationToken.None);

        Assert.Equal(Nombre, resultado.Nombre);
        Assert.Equal("#ff0000", resultado.Color);
    }

    [Fact]
    public async Task Crear_ConNombreRepetido_LanzaConflictoYNoAgrega()
    {
        _da.Setup(d => d.ObtenerPorNombreAsync(Nombre, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Etiqueta { Id = 1, Nombre = Nombre });

        var dto = new EtiquetaCrearDto { Nombre = Nombre, Color = "#ff0000" };

        await Assert.ThrowsAsync<ConflictoException>(() => _flujo.CrearAsync(dto, CancellationToken.None));
        _da.Verify(d => d.AgregarAsync(It.IsAny<Etiqueta>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Obtener_EtiquetaInexistente_LanzaNoEncontrado()
    {
        _da.Setup(d => d.ObtenerPorIdAsync(99, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Etiqueta?)null);

        await Assert.ThrowsAsync<NoEncontradoException>(() => _flujo.ObtenerAsync(99, CancellationToken.None));
    }
}
