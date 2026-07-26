using Xunit;

namespace A3.PruebasUnitarias;

public class CalculadoraDescuentoTests
{
    [Fact]
    public void Aplicar_100Con10_Retorna90()
    {
        // Arrange
        var calculadora = new CalculadoraDescuento();

        // Act
        var resultado = calculadora.Aplicar(100m, 10m);

        // Assert
        Assert.Equal(90m, resultado);
    }

    [Theory]
    [InlineData(200, 25, 150)]
    [InlineData(80, 50, 40)]
    public void Aplicar_VariosDatos_RetornaResultadoEsperado(
    decimal precio,
    decimal porcentaje,
    decimal esperado)
    {
        var calculadora = new CalculadoraDescuento();

        var resultado = calculadora.Aplicar(precio, porcentaje);

        Assert.Equal(esperado, resultado);
    }

    [Fact]
    public void Aplicar_PorcentajeNegativo_LanzaError()
    {
        var calculadora = new CalculadoraDescuento();

        Action accion = () => calculadora.Aplicar(100m, -5m);

        Assert.Throws<ArgumentOutOfRangeException>(accion);
    }

    // Antipatrón: esta comprobación es demasiado débil.
    [Fact]
    public void Aplicar_Descuento_TestDemasiadoDebil()
    {
        var calculadora = new CalculadoraDescuento();

        var resultado = calculadora.Aplicar(100m, 10m);

        Assert.True(resultado > 0);
    }
}

