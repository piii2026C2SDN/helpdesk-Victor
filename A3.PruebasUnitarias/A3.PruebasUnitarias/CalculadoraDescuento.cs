namespace A3.PruebasUnitarias;

public class CalculadoraDescuento
{
    public decimal Aplicar(decimal precio, decimal porcentaje)
    {
        if (porcentaje < 0)
            throw new ArgumentOutOfRangeException(nameof(porcentaje));

        return precio - (precio * porcentaje / 100);
    }
}