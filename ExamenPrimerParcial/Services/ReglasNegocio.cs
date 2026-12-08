using ExamenPrimerParcial.Models;

namespace ExamenPrimerParcial.Services;

public class ReglaNegocioException(string mensaje) : Exception(mensaje);

public static class ReglasNegocio
{
    public const int LongitudTallosReducidos = 80;
    public const int TallosNormal = 25;
    public const int TallosLargos = 20;

    public static readonly IReadOnlyList<string> CausasRechazo =
    [
        "Botritis",
        "Tallo torcido",
        "Botón pequeño",
        "Maltrato en el manipuleo",
        "Plagas (trips y ácaros)",
        "Pétalos quemados",
        "Punto de corte incorrecto",
        "Longitud fuera de rango",
        "Otra"
    ];

    public static int MaxBonches(string tipoCaja) => tipoCaja == TiposCaja.HB ? 8 : 4;

    public static int CalcularTallos(int longitudCm) =>
        longitudCm >= LongitudTallosReducidos ? TallosLargos : TallosNormal;

    public static string? ValidarLongitud(Variedad? variedad, int longitudCm)
    {
        if (variedad is null) return "Seleccione una variedad.";
        if (longitudCm <= 0) return "Ingrese una longitud válida en centímetros.";
        if (longitudCm < variedad.LongitudMinCm || longitudCm > variedad.LongitudMaxCm)
            return $"La longitud de {variedad.Nombre} debe estar entre {variedad.LongitudMinCm} y {variedad.LongitudMaxCm} cm.";
        return null;
    }

    public static ResumenCaja CalcularResumen(string tipoCaja, IEnumerable<Bonche> bonches)
    {
        var lista = bonches.ToList();
        var validos = lista.Where(b => !b.Rechazado).ToList();
        return new ResumenCaja
        {
            BonchesValidos = validos.Count,
            BonchesRechazados = lista.Count - validos.Count,
            MaxBonches = MaxBonches(tipoCaja),
            TotalTallos = validos.Sum(b => b.Tallos),
            Variedades = validos.Select(b => b.VariedadNombre)
                                .Where(n => !string.IsNullOrWhiteSpace(n))
                                .Distinct()
                                .OrderBy(n => n)
                                .ToList()
        };
    }

    public static List<string> ValidarBonche(Caja caja, Bonche bonche, Variedad? variedad, IEnumerable<Bonche> otrosBonches)
    {
        var errores = new List<string>();

        if (caja.EstaCerrada)
            errores.Add("La caja está cerrada. Debe reabrirla para editarla.");

        if (string.IsNullOrWhiteSpace(bonche.Bloque))
            errores.Add("Ingrese el bloque de donde se cortaron las flores.");

        if (string.IsNullOrWhiteSpace(bonche.Cosechador))
            errores.Add("Ingrese el nombre de la persona que cosechó.");

        if (ValidarLongitud(variedad, bonche.LongitudCm) is { } errorLongitud)
            errores.Add(errorLongitud);

        if (bonche.Tallos != CalcularTallos(bonche.LongitudCm))
            errores.Add($"Un bonche de {bonche.LongitudCm} cm debe tener {CalcularTallos(bonche.LongitudCm)} tallos.");

        if (bonche.Rechazado && string.IsNullOrWhiteSpace(bonche.CausaRechazo))
            errores.Add("Indique la causa del rechazo.");

        if (!bonche.Rechazado)
        {
            var max = MaxBonches(caja.TipoCaja);
            var ocupados = otrosBonches.Count(b => !b.Rechazado && b.Id != bonche.Id);
            if (ocupados >= max)
                errores.Add($"La caja {caja.TipoCaja} admite máximo {max} bonches y ya tiene {ocupados}.");
        }

        return errores;
    }

    public static string? ValidarCambioTipo(string tipoNuevo, int bonchesValidos)
    {
        var max = MaxBonches(tipoNuevo);
        return bonchesValidos > max
            ? $"No se puede cambiar a {tipoNuevo}: admite {max} bonches y la caja ya tiene {bonchesValidos}."
            : null;
    }

    public static string? ValidarCierre(IEnumerable<Bonche> bonches)
    {
        var lista = bonches.ToList();
        if (lista.Count == 0)
            return "No se puede cerrar una caja vacía.";
        if (lista.All(b => b.Rechazado))
            return "No se puede cerrar una caja que solo contiene bonches rechazados.";
        return null;
    }
}
