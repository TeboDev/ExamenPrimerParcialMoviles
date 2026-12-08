namespace ExamenPrimerParcial.Models;

public class ResumenCaja
{
    public int BonchesValidos { get; init; }
    public int BonchesRechazados { get; init; }
    public int MaxBonches { get; init; }
    public int TotalTallos { get; init; }
    public IReadOnlyList<string> Variedades { get; init; } = [];

    public int VariedadesDistintas => Variedades.Count;
    public double Ocupacion => MaxBonches == 0 ? 0 : Math.Min(1.0, (double)BonchesValidos / MaxBonches);
    public bool EstaLlena => BonchesValidos >= MaxBonches;
}

public record GrupoConteo(string Nombre, int Cantidad, int Tallos, double Proporcion = 0)
{
    public string Texto => $"{Cantidad} bonche(s) · {Tallos} tallos";
}
