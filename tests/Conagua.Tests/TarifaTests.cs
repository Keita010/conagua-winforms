using Conagua.Data;
using Xunit;

namespace Conagua.Tests;

public class TarifaTests
{
    private static readonly List<Tarifa> TarifasDemo = new()
    {
        new Tarifa { Id = 1, ServicioId = 1, ConsumoMin = 0, ConsumoMax = 10, Cuota = 85m },
        new Tarifa { Id = 2, ServicioId = 1, ConsumoMin = 11, ConsumoMax = 20, Cuota = 160m },
        new Tarifa { Id = 3, ServicioId = 1, ConsumoMin = 21, ConsumoMax = 40, Cuota = 290m }
    };

    [Theory]
    [InlineData(0, 1, 85)]
    [InlineData(10, 1, 85)]
    [InlineData(11, 2, 160)]
    [InlineData(20, 2, 160)]
    [InlineData(21, 3, 290)]
    [InlineData(40, 3, 290)]
    public void Seleccionar_ReturnsTariffForRangeBoundaries(
        int consumo,
        int expectedId,
        decimal expectedCuota)
    {
        Tarifa tarifa = Tarifa.Seleccionar(TarifasDemo, consumo);

        Assert.Equal(expectedId, tarifa.Id);
        Assert.Equal(expectedCuota, tarifa.Cuota);
    }

    [Theory]
    [InlineData(41)]
    [InlineData(500)]
    public void Seleccionar_WithoutMatchingRange_Throws(int consumo)
    {
        Assert.Throws<InvalidOperationException>(() => Tarifa.Seleccionar(TarifasDemo, consumo));
    }

    [Fact]
    public void Seleccionar_NullList_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => Tarifa.Seleccionar(null!, 5));
    }

    [Fact]
    public void Seleccionar_NegativeConsumption_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => Tarifa.Seleccionar(TarifasDemo, -1));
    }

    [Theory]
    [InlineData(0, 10, 85, true)]
    [InlineData(11, 20, 0, true)]
    [InlineData(-1, 10, 85, false)]
    [InlineData(10, 5, 85, false)]
    [InlineData(0, 10, -1, false)]
    public void RangoValido_ValidatesRangeAndFee(
        int min, int max, decimal cuota, bool expected)
    {
        Assert.Equal(expected, Tarifa.RangoValido(min, max, cuota));
    }

    [Theory]
    [InlineData(0, 10, 10, 20, true)]
    [InlineData(0, 10, 5, 8, true)]
    [InlineData(0, 10, 11, 20, false)]
    [InlineData(11, 20, 0, 10, false)]
    [InlineData(21, 30, 0, 10, false)]
    public void SeSolapa_DetectsOverlaps(int minA, int maxA, int minB, int maxB, bool expected)
    {
        Assert.Equal(expected, Tarifa.SeSolapa(minA, maxA, minB, maxB));
    }

    [Fact]
    public void SeSolapaConAlguna_IgnoresExcludedTariff()
    {
        Assert.True(Tarifa.SeSolapaConAlguna(TarifasDemo, 10, 20));
        Assert.False(Tarifa.SeSolapaConAlguna(TarifasDemo, 11, 20, excluirId: 2));
        Assert.False(Tarifa.SeSolapaConAlguna(TarifasDemo, 41, 60));
    }
}
