using ExamenPrimerParcial.Models;
using ExamenPrimerParcial.Services;

namespace ExamenPrimerParcial.Views;

public partial class ReporteRechazosPage : ContentPage
{
    private const string Todas = "Todas las causas";

    private readonly DatabaseService _db;
    private List<Bonche> _rechazos = [];
    private int _totalBonches;

    public ReporteRechazosPage(DatabaseService db)
    {
        InitializeComponent();
        _db = db;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await this.IntentarAsync(CargarAsync);
    }

    private async Task CargarAsync()
    {
        _rechazos = await _db.GetRechazosAsync();
        _totalBonches = await _db.ContarBonchesAsync();

        var seleccion = PkFiltro.SelectedItem as string;
        var causas = new List<string> { Todas };
        causas.AddRange(_rechazos.Select(b => b.CausaRechazo ?? "Sin causa").Distinct().OrderBy(c => c));
        PkFiltro.ItemsSource = causas;
        PkFiltro.SelectedItem = seleccion is not null && causas.Contains(seleccion) ? seleccion : Todas;
        Mostrar();
    }

    private void Mostrar()
    {
        var filtro = PkFiltro.SelectedItem as string;
        var lista = filtro is null or Todas
            ? _rechazos
            : _rechazos.Where(b => (b.CausaRechazo ?? "Sin causa") == filtro).ToList();

        LblTotal.Text = lista.Count.ToString();
        LblTallos.Text = lista.Sum(b => b.Tallos).ToString("N0");
        LblPorcentaje.Text = _totalBonches == 0 ? "0 %" : $"{100.0 * lista.Count / _totalBonches:0.#} %";

        BindableLayout.SetItemsSource(ListaCausas, Agrupar(lista, b => b.CausaRechazo ?? "Sin causa"));
        BindableLayout.SetItemsSource(ListaVariedades, Agrupar(lista, b => b.VariedadNombre));
        BindableLayout.SetItemsSource(ListaCosechadores, Agrupar(lista, b => b.Cosechador));
        BindableLayout.SetItemsSource(ListaDetalle, lista);
    }

    private static List<GrupoConteo> Agrupar(IEnumerable<Bonche> bonches, Func<Bonche, string> clave)
    {
        var lista = bonches.ToList();
        var total = Math.Max(1, lista.Count);
        return lista.GroupBy(clave)
                    .Select(g => new GrupoConteo(g.Key, g.Count(), g.Sum(b => b.Tallos), (double)g.Count() / total))
                    .OrderByDescending(g => g.Cantidad)
                    .ThenBy(g => g.Nombre)
                    .ToList();
    }

    private void OnFiltroCambiado(object? sender, EventArgs e) => Mostrar();

    private async void OnRechazoTapped(object? sender, TappedEventArgs e)
    {
        if ((sender as BindableObject)?.BindingContext is Bonche b)
            await Navigation.PushAsync(new CajaDetallePage(_db, b.CajaId));
    }
}
