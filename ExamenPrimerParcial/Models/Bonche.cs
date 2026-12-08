using SQLite;

namespace ExamenPrimerParcial.Models;

[Table("Bonche")]
public class Bonche
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Indexed, NotNull]
    public int CajaId { get; set; }

    [Indexed, NotNull]
    public int VariedadId { get; set; }

    [NotNull]
    public string Bloque { get; set; } = string.Empty;

    [NotNull]
    public string Cosechador { get; set; } = string.Empty;

    public int Tallos { get; set; }

    public int LongitudCm { get; set; }

    public bool Rechazado { get; set; }

    public string? CausaRechazo { get; set; }

    public DateTime FechaRegistro { get; set; } = DateTime.Now;

    [Ignore] public string VariedadNombre { get; set; } = string.Empty;
    [Ignore] public string VariedadColor { get; set; } = string.Empty;
    [Ignore] public string CajaCodigo { get; set; } = string.Empty;
    [Ignore] public string CajaCliente { get; set; } = string.Empty;

    [Ignore]
    public Color ColorVariedad => Paleta.DeVariedad(VariedadColor);

    [Ignore]
    public Color TextoVariedad => Paleta.TextoSobre(ColorVariedad);

    [Ignore]
    public bool Aprobado => !Rechazado;

    [Ignore]
    public string Detalle => $"Bloque {Bloque} · {Cosechador}";

    [Ignore]
    public string Medidas => $"{LongitudCm} cm · {Tallos} tallos";

    [Ignore]
    public string EstadoTexto => Rechazado ? $"RECHAZADO: {CausaRechazo}" : "Aprobado";
}
