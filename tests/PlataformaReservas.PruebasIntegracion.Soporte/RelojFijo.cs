using PlataformaReservas.Aplicacion.Abstracciones;

namespace PlataformaReservas.PruebasIntegracion.Soporte;

public sealed class RelojFijo : IRelojSistema
{
    public DateTime AhoraUtc => DominioPrueba.Ahora;
}
