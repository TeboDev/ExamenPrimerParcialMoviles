namespace ExamenPrimerParcial.Models;

public static class Paleta
{
    public static readonly Color MoradoOscuro = Color.FromArgb("#2E1247");
    public static readonly Color Morado = Color.FromArgb("#4A1F73");
    public static readonly Color MoradoMedio = Color.FromArgb("#6D3BA8");
    public static readonly Color Lila = Color.FromArgb("#B39DDB");
    public static readonly Color LilaClaro = Color.FromArgb("#EDE4F7");
    public static readonly Color Verde = Color.FromArgb("#2E9E6B");
    public static readonly Color Rojo = Color.FromArgb("#D64560");
    public static readonly Color Gris = Color.FromArgb("#6B6280");

    public static Color DeVariedad(string? color) => (color ?? string.Empty).Trim().ToLowerInvariant() switch
    {
        "rojo" => Color.FromArgb("#C62845"),
        "blanco" => Color.FromArgb("#E8E4EE"),
        "crema" => Color.FromArgb("#F1DDB0"),
        "fucsia" => Color.FromArgb("#D61F8A"),
        "morado" => Color.FromArgb("#7B2FBE"),
        "amarillo" => Color.FromArgb("#F2C230"),
        "rosado" => Color.FromArgb("#F29BC0"),
        "naranja" => Color.FromArgb("#F08A3C"),
        "lila" => Color.FromArgb("#B39DDB"),
        "verde" => Color.FromArgb("#7CB66A"),
        _ => Color.FromArgb("#9575CD")
    };

    public static Color TextoSobre(Color fondo) => fondo.GetLuminosity() > 0.6f ? MoradoOscuro : Colors.White;
}
