using PlataformaReservas.Aplicacion.Abstracciones;

namespace PlataformaReservas.Aplicacion.PruebasUnitarias.Infraestructura;

public sealed class RelojFijo(DateTime ahoraUtc) : IRelojSistema
{
    public DateTime AhoraUtc { get; } = ahoraUtc;
}
