using ExamenPrimerParcial.Models;
using ExamenPrimerParcial.Services;

namespace ExamenPrimerParcial.Views;

public partial class CajasPage : ContentPage
{
    private readonly DatabaseService _db;
    private List<Caja> _cajas = [];

    public CajasPage(DatabaseService db)
    {
        InitializeComponent();
        _db = db;
        var fecha = DateTime.Now.ToString("dddd d 'de' MMMM", new System.Globalization.CultureInfo("es-EC"));
        LblFecha.Text = char.ToUpper(fecha[0]) + fecha[1..];
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await this.IntentarAsync(CargarAsync);
    }

    private async Task CargarAsync()
    {
        _cajas = await _db.GetCajasAsync();
        LblArmando.Text = _cajas.Count(c => !c.EstaCerrada).ToString();
        LblCerradas.Text = _cajas.Count(c => c.EstaCerrada).ToString();
        LblTallos.Text = _cajas.Where(c => c.EstaCerrada).Sum(c => c.TotalTallos).ToString("N0");
        Filtrar();
    }

    private void Filtrar()
    {
        var texto = Buscador.Text?.Trim() ?? string.Empty;
        ListaCajas.ItemsSource = string.IsNullOrEmpty(texto)
            ? _cajas
            : _cajas.Where(c => c.Cliente.Contains(texto, StringComparison.OrdinalIgnoreCase)
                             || c.CodigoEtiqueta.Contains(texto, StringComparison.OrdinalIgnoreCase)).ToList();
    }

    private void OnBuscarTextChanged(object? sender, TextChangedEventArgs e) => Filtrar();

    private async void OnCajaSeleccionada(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not Caja caja) return;
        ListaCajas.SelectedItem = null;
        await Navigation.PushAsync(new CajaDetallePage(_db, caja.Id));
    }

    private async void OnNuevaCajaClicked(object? sender, EventArgs e) =>
        await Navigation.PushAsync(new CajaDetallePage(_db, null));

    private async void OnReporteClicked(object? sender, EventArgs e) =>
        await Navigation.PushAsync(new ReporteRechazosPage(_db));

    private async void OnVariedadesClicked(object? sender, EventArgs e) =>
        await Navigation.PushAsync(new VariedadesPage(_db));
}
