using ExamenPrimerParcial.Models;
using ExamenPrimerParcial.Services;

namespace ExamenPrimerParcial.Views;

public partial class BoncheFormPage : ContentPage
{
    private const string CausaOtra = "Otra";

    private readonly DatabaseService _db;
    private readonly int _cajaId;
    private readonly int? _boncheId;

    private Caja _caja = new();
    private Bonche _bonche = new();
    private List<Bonche> _otrosBonches = [];
    private List<Variedad> _variedades = [];
    private bool _cargando = true;

    public BoncheFormPage(DatabaseService db, int cajaId, int? boncheId)
    {
        InitializeComponent();
        _db = db;
        _cajaId = cajaId;
        _boncheId = boncheId;
        Title = boncheId is null ? "Nuevo bonche" : "Editar bonche";
        PkCausa.ItemsSource = ReglasNegocio.CausasRechazo.ToList();
        Loaded += async (_, _) => await this.IntentarAsync(CargarAsync);
    }

    private async Task CargarAsync()
    {
        _caja = await _db.GetCajaAsync(_cajaId) ?? throw new ReglaNegocioException("La caja no existe.");
        _variedades = await _db.GetVariedadesAsync();
        var bonches = await _db.GetBonchesAsync(_cajaId);
        _bonche = bonches.FirstOrDefault(b => b.Id == _boncheId) ?? new Bonche { CajaId = _cajaId };
        _otrosBonches = bonches.Where(b => b.Id != _bonche.Id).ToList();

        PkVariedad.ItemsSource = _variedades;
        PkVariedad.SelectedItem = _variedades.FirstOrDefault(v => v.Id == _bonche.VariedadId);
        EntBloque.Text = _bonche.Bloque;
        EntCosechador.Text = _bonche.Cosechador;
        EntLongitud.Text = _bonche.LongitudCm > 0 ? _bonche.LongitudCm.ToString() : string.Empty;
        StpLongitud.Value = _bonche.LongitudCm;
        SwRechazado.IsToggled = _bonche.Rechazado;

        if (_bonche.Rechazado && !string.IsNullOrWhiteSpace(_bonche.CausaRechazo))
        {
            if (ReglasNegocio.CausasRechazo.Contains(_bonche.CausaRechazo))
                PkCausa.SelectedItem = _bonche.CausaRechazo;
            else
            {
                PkCausa.SelectedItem = CausaOtra;
                EntCausaOtra.Text = _bonche.CausaRechazo;
            }
        }

        var editable = !_caja.EstaCerrada;
        AvisoCerrada.IsVisible = !editable;
        PkVariedad.IsEnabled = EntBloque.IsEnabled = EntCosechador.IsEnabled = EntLongitud.IsEnabled =
            StpLongitud.IsEnabled = SwRechazado.IsEnabled = PkCausa.IsEnabled = EntCausaOtra.IsEnabled = editable;
        BtnGuardar.IsVisible = editable;
        BtnEliminar.IsVisible = editable && _bonche.Id != 0;

        LblCaja.Text = $"Caja {_caja.CodigoEtiqueta} · {_caja.TipoCaja} · {_caja.Cliente}";
        _cargando = false;
        ActualizarVista();
    }

    private int LeerLongitud() => int.TryParse(EntLongitud.Text, out var cm) ? cm : 0;

    private string? LeerCausa()
    {
        var causa = PkCausa.SelectedItem as string;
        return causa == CausaOtra ? EntCausaOtra.Text?.Trim() : causa;
    }

    private Bonche LeerFormulario()
    {
        var longitud = LeerLongitud();
        return new Bonche
        {
            Id = _bonche.Id,
            CajaId = _cajaId,
            FechaRegistro = _bonche.FechaRegistro,
            VariedadId = (PkVariedad.SelectedItem as Variedad)?.Id ?? 0,
            Bloque = EntBloque.Text ?? string.Empty,
            Cosechador = EntCosechador.Text ?? string.Empty,
            LongitudCm = longitud,
            Tallos = ReglasNegocio.CalcularTallos(longitud),
            Rechazado = SwRechazado.IsToggled,
            CausaRechazo = SwRechazado.IsToggled ? LeerCausa() : null,
        };
    }

    private void ActualizarVista()
    {
        if (_cargando) return;

        var variedad = PkVariedad.SelectedItem as Variedad;
        var form = LeerFormulario();

        LblTallos.Text = form.Tallos.ToString();

        var errorLongitud = form.LongitudCm > 0 ? ReglasNegocio.ValidarLongitud(variedad, form.LongitudCm) : null;
        LblRango.Text = variedad is null
            ? "Seleccione una variedad para ver el rango permitido."
            : $"Rango permitido para {variedad.Nombre}: {variedad.Rango}";
        LblRango.TextColor = errorLongitud is null ? Paleta.Gris : Paleta.Rojo;

        var max = ReglasNegocio.MaxBonches(_caja.TipoCaja);
        var ocupados = _otrosBonches.Count(b => !b.Rechazado);
        var llena = ocupados >= max && !form.Rechazado;
        LblCupo.Text = $"Cupo: {ocupados} de {max} bonches válidos ocupados"
                       + (llena ? " — caja llena: solo puede registrar bonches rechazados." : string.Empty);
        LblCupo.TextColor = llena ? Color.FromArgb("#FFC9D4") : Colors.White;

        var errores = ReglasNegocio.ValidarBonche(_caja, form, variedad, _otrosBonches);
        var mostrar = form.LongitudCm > 0 || form.VariedadId != 0 || form.Rechazado;
        LblErrores.Text = string.Join("\n", errores.Select(e => "• " + e));
        LblErrores.IsVisible = mostrar && errores.Count > 0 && !_caja.EstaCerrada;
    }

    private void OnCampoCambiado(object? sender, EventArgs e)
    {
        if (sender == EntLongitud && !_cargando)
            StpLongitud.Value = Math.Clamp(LeerLongitud(), StpLongitud.Minimum, StpLongitud.Maximum);
        ActualizarVista();
    }

    private void OnStepperCambiado(object? sender, ValueChangedEventArgs e)
    {
        var valor = (int)e.NewValue;
        if (valor != LeerLongitud())
            EntLongitud.Text = valor.ToString();
    }

    private void OnRechazadoToggled(object? sender, ToggledEventArgs e)
    {
        PanelRechazo.IsVisible = e.Value;
        ActualizarVista();
    }

    private void OnCausaCambiada(object? sender, EventArgs e)
    {
        EntCausaOtra.IsVisible = PkCausa.SelectedItem as string == CausaOtra;
        ActualizarVista();
    }

    private async void OnGuardarClicked(object? sender, EventArgs e)
    {
        var bonche = LeerFormulario();
        if (await this.IntentarAsync(() => _db.GuardarBoncheAsync(bonche)))
            await Navigation.PopAsync();
    }

    private async void OnEliminarClicked(object? sender, EventArgs e)
    {
        if (!await DisplayAlertAsync("Eliminar bonche", "¿Desea eliminar este bonche?", "Eliminar", "Cancelar"))
            return;
        if (await this.IntentarAsync(() => _db.EliminarBoncheAsync(_bonche)))
            await Navigation.PopAsync();
    }

    private async void OnVolverClicked(object? sender, EventArgs e) => await Navigation.PopAsync();
}
