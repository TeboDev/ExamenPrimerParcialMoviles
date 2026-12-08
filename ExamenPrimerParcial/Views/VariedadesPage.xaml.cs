using ExamenPrimerParcial.Models;
using ExamenPrimerParcial.Services;

namespace ExamenPrimerParcial.Views;

public partial class VariedadesPage : ContentPage
{
    private readonly DatabaseService _db;
    private Variedad? _editando;

    public VariedadesPage(DatabaseService db)
    {
        InitializeComponent();
        _db = db;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await this.IntentarAsync(CargarAsync);
    }

    private async Task CargarAsync() => Lista.ItemsSource = await _db.GetVariedadesAsync();

    private void Limpiar()
    {
        _editando = null;
        EntNombre.Text = EntColor.Text = EntMin.Text = EntMax.Text = string.Empty;
        LblFormulario.Text = "Nueva variedad";
        BtnEliminar.IsVisible = false;
    }

    private void OnSeleccion(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not Variedad v) return;
        Lista.SelectedItem = null;
        _editando = v;
        EntNombre.Text = v.Nombre;
        EntColor.Text = v.Color;
        EntMin.Text = v.LongitudMinCm.ToString();
        EntMax.Text = v.LongitudMaxCm.ToString();
        LblFormulario.Text = $"Editar {v.Nombre}";
        BtnEliminar.IsVisible = true;
    }

    private async void OnGuardarClicked(object? sender, EventArgs e)
    {
        var v = new Variedad
        {
            Id = _editando?.Id ?? 0,
            Nombre = EntNombre.Text ?? string.Empty,
            Color = EntColor.Text ?? string.Empty,
            LongitudMinCm = int.TryParse(EntMin.Text, out var min) ? min : 0,
            LongitudMaxCm = int.TryParse(EntMax.Text, out var max) ? max : 0,
        };
        if (await this.IntentarAsync(() => _db.GuardarVariedadAsync(v)))
        {
            Limpiar();
            await CargarAsync();
        }
    }

    private async void OnEliminarClicked(object? sender, EventArgs e)
    {
        if (_editando is null) return;
        if (!await DisplayAlertAsync("Eliminar", $"¿Eliminar la variedad {_editando.Nombre}?", "Eliminar", "Cancelar"))
            return;
        if (await this.IntentarAsync(() => _db.EliminarVariedadAsync(_editando)))
        {
            Limpiar();
            await CargarAsync();
        }
    }

    private void OnLimpiarClicked(object? sender, EventArgs e) => Limpiar();
}
