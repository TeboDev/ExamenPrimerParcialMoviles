using SQLite;

namespace ExamenPrimerParcial.Models;

public static class TiposCaja
{
    public const string QB = "QB";
    public const string HB = "HB";

    public static readonly IReadOnlyList<string> Todos = [QB, HB];

    public static string Nombre(string tipo) => tipo == HB ? "media caja" : "cuarto de caja";
}

public static class EstadosCaja
{
    public const string Armando = "Armando";
    public const string Cerrada = "Cerrada";
}

[Table("Caja")]
public class Caja
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [NotNull]
    public string Cliente { get; set; } = string.Empty;

    [NotNull]
    public string TipoCaja { get; set; } = TiposCaja.QB;

    [NotNull, Unique]
    public string CodigoEtiqueta { get; set; } = string.Empty;

    [NotNull]
    public string Estado { get; set; } = EstadosCaja.Armando;

    public DateTime? FechaCierre { get; set; }

    public DateTime FechaCreacion { get; set; } = DateTime.Now;

    public string? MotivoReapertura { get; set; }

    public DateTime? FechaReapertura { get; set; }

    public int VecesReabierta { get; set; }

    [Ignore]
    public bool EstaCerrada => Estado == EstadosCaja.Cerrada;

    [Ignore] public int BonchesValidos { get; set; }
    [Ignore] public int BonchesRechazados { get; set; }
    [Ignore] public int TotalTallos { get; set; }

    [Ignore]
    public bool EstaArmando => !EstaCerrada;

    [Ignore]
    public string TipoNombre => TiposCaja.Nombre(TipoCaja);

    [Ignore]
    public double Ocupacion => Math.Min(1.0, (double)BonchesValidos / Services.ReglasNegocio.MaxBonches(TipoCaja));

    [Ignore]
    public string ResumenLista =>
        $"{BonchesValidos}/{Services.ReglasNegocio.MaxBonches(TipoCaja)} bonches · {TotalTallos} tallos" +
        (BonchesRechazados > 0 ? $" · {BonchesRechazados} rechazado(s)" : string.Empty);

    [Ignore]
    public string FechaTexto => EstaCerrada && FechaCierre is { } f
        ? $"Cerrada el {f:dd/MM/yyyy HH:mm}"
        : $"Creada el {FechaCreacion:dd/MM/yyyy HH:mm}";
}
