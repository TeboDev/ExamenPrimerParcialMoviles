using SQLite;

namespace ExamenPrimerParcial.Models;

[Table("Variedad")]
public class Variedad
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [NotNull, Unique]
    public string Nombre { get; set; } = string.Empty;

    public string Color { get; set; } = string.Empty;

    public int LongitudMinCm { get; set; }

    public int LongitudMaxCm { get; set; }

    [Ignore]
    public string Rango => $"{LongitudMinCm} – {LongitudMaxCm} cm";

    [Ignore]
    public string Descripcion => $"{Nombre} ({Color}) · {Rango}";

    [Ignore]
    public Microsoft.Maui.Graphics.Color Muestra => Paleta.DeVariedad(Color);

    [Ignore]
    public Microsoft.Maui.Graphics.Color TextoMuestra => Paleta.TextoSobre(Muestra);

    [Ignore]
    public string Inicial => string.IsNullOrWhiteSpace(Nombre) ? "?" : Nombre.Trim()[..1].ToUpperInvariant();

    public override string ToString() => Descripcion;
}
