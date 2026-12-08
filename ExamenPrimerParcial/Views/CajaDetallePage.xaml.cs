using ExamenPrimerParcial.Models;
using ExamenPrimerParcial.Services;

namespace ExamenPrimerParcial.Views;

public partial class CajaDetallePage : ContentPage
{
    private readonly DatabaseService _db;
    private Caja _caja;
    private List<Bonche> _bonches = [];

    public CajaDetallePage(DatabaseService db, int? cajaId)
    {
        InitializeComponent();
        _db = db;
        _caja = new Caja { Id = cajaId ?? 0, CodigoEtiqueta = DatabaseService.GenerarCodigoEtiqueta() };
        PkTipo.ItemsSource = TiposCaja.Todos.ToList();
        MostrarCaja();
    }

    private bool EsNueva => _caja.Id == 0;

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await this.IntentarAsync(CargarAsync);
    }

    private async Task CargarAsync()
    {
        if (!EsNueva)
        {
            _caja = await _db.GetCajaAsync(_caja.Id) ?? _caja;
            _bonches = await _db.GetBonchesAsync(_caja.Id);
        }
        MostrarCaja();
    }

    private void MostrarCaja()
    {
        Title = EsNueva ? "Nueva caja" : $"Caja {_caja.CodigoEtiqueta}";
        EntCliente.Text = _caja.Cliente;
        EntCodigo.Text = _caja.CodigoEtiqueta;
        PkTipo.SelectedItem = _caja.TipoCaja;
        LblCodigoCabecera.Text = EsNueva ? "Nueva caja" : _caja.CodigoEtiqueta;
        LblEstado.Text = EsNueva ? "SIN GUARDAR" : _caja.Estado.ToUpperInvariant();

        var editable = !_caja.EstaCerrada;
        EntCliente.IsEnabled = EntCodigo.IsEnabled = PkTipo.IsEnabled = editable;
        BtnGuardar.IsVisible = editable;
        BtnAgregar.IsVisible = editable;
        BtnCerrar.IsVisible = editable && !EsNueva;
        BtnEliminar.IsVisible = editable && !EsNueva;
        BtnReabrir.IsVisible = _caja.EstaCerrada;

        AvisoCerrada.IsVisible = _caja.EstaCerrada;
        LblFechaCierre.Text = _caja.FechaCierre is { } f ? $"Cerrada el {f:dd/MM/yyyy HH:mm}" : string.Empty;

        AvisoReapertura.IsVisible = _caja.VecesReabierta > 0;
        LblReapertura.Text = _caja.VecesReabierta > 0
            ? $"Reabierta {_caja.VecesReabierta} {(_caja.VecesReabierta == 1 ? "vez" : "veces")}. Última: {_caja.FechaReapertura:dd/MM/yyyy HH:mm}\nMotivo: {_caja.MotivoReapertura}"
            : string.Empty;

        BindableLayout.SetItemsSource(ListaBonches, _bonches);
        ActualizarResumen();
    }

    private void ActualizarResumen()
    {
        var tipo = PkTipo.SelectedItem as string ?? _caja.TipoCaja;
        var r = ReglasNegocio.CalcularResumen(tipo, _bonches);

        LblNumBonches.Text = $"{r.BonchesValidos} / {r.MaxBonches}";
        LblNumBonches.TextColor = r.BonchesValidos > r.MaxBonches ? Color.FromArgb("#FFC9D4") : Colors.White;
        LblTotalTallos.Text = r.TotalTallos.ToString();
        LblNumVariedades.Text = r.VariedadesDistintas.ToString();
        DibujarRanuras(r.MaxBonches);
        LblVariedades.Text = r.VariedadesDistintas == 0
            ? "Sin variedades todavía."
            : "Variedades: " + string.Join(", ", r.Variedades);
        LblRechazados.Text = r.BonchesRechazados > 0
            ? $"{r.BonchesRechazados} bonche(s) rechazado(s) — no cuentan para el límite ni para los tallos."
            : string.Empty;
        LblRechazados.IsVisible = r.BonchesRechazados > 0;
        LblTipoAyuda.Text = $"{tipo} ({TiposCaja.Nombre(tipo)}) admite máximo {r.MaxBonches} bonches."
                            + (ReglasNegocio.ValidarCambioTipo(tipo, r.BonchesValidos) is { } err ? "\n⚠ " + err : string.Empty);

        var errorCierre = EsNueva ? null : ReglasNegocio.ValidarCierre(_bonches);
        LblMensajeCierre.Text = errorCierre ?? string.Empty;
        LblMensajeCierre.IsVisible = errorCierre is not null && !_caja.EstaCerrada;
    }

    private void DibujarRanuras(int max)
    {
        Ranuras.Children.Clear();
        var validos = _bonches.Where(b => !b.Rechazado).ToList();
        var total = Math.Max(max, validos.Count);
        for (var i = 0; i < total; i++)
        {
            var ocupada = i < validos.Count;
            var excedida = i >= max;
            var ranura = new Border
            {
                WidthRequest = 34,
                HeightRequest = 34,
                Margin = new Thickness(0, 0, 8, 8),
                StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = 10 },
                StrokeThickness = ocupada ? 2 : 1.5,
                Stroke = excedida ? Paleta.Rojo : ocupada ? Colors.White : Color.FromArgb("#80FFFFFF"),
                StrokeDashArray = ocupada ? null : new DoubleCollection { 3, 2 },
                BackgroundColor = ocupada ? Paleta.DeVariedad(validos[i].VariedadColor) : Color.FromArgb("#1AFFFFFF"),
                Content = new Label
                {
                    Text = ocupada ? validos[i].Tallos.ToString() : (i + 1).ToString(),
                    FontSize = 11,
                    FontFamily = "OpenSansSemibold",
                    HorizontalOptions = LayoutOptions.Center,
                    VerticalOptions = LayoutOptions.Center,
                    TextColor = ocupada ? Paleta.TextoSobre(Paleta.DeVariedad(validos[i].VariedadColor)) : Color.FromArgb("#B3FFFFFF")
                }
            };
            Ranuras.Children.Add(ranura);
        }
    }

    private void OnTipoCambiado(object? sender, EventArgs e) => ActualizarResumen();

    private async Task<bool> GuardarCajaAsync()
    {
        var copia = new Caja
        {
            Id = _caja.Id,
            Cliente = EntCliente.Text ?? string.Empty,
            CodigoEtiqueta = EntCodigo.Text ?? string.Empty,
            TipoCaja = PkTipo.SelectedItem as string ?? string.Empty,
        };
        var ok = await this.IntentarAsync(() => _db.GuardarCajaAsync(copia));
        if (ok)
        {
            _caja.Id = copia.Id;
            await CargarAsync();
        }
        return ok;
    }

    private async void OnGuardarClicked(object? sender, EventArgs e)
    {
        if (await GuardarCajaAsync())
            await DisplayAlertAsync("Caja guardada", $"La caja {_caja.CodigoEtiqueta} se guardó correctamente.", "Aceptar");
    }

    private async void OnAgregarBoncheClicked(object? sender, EventArgs e)
    {
        if (!await GuardarCajaAsync()) return;
        await Navigation.PushAsync(new BoncheFormPage(_db, _caja.Id, null));
    }

    private async void OnBoncheTapped(object? sender, TappedEventArgs e)
    {
        if ((sender as BindableObject)?.BindingContext is Bonche bonche)
            await Navigation.PushAsync(new BoncheFormPage(_db, _caja.Id, bonche.Id));
    }

    private async void OnCerrarClicked(object? sender, EventArgs e)
    {
        if (ReglasNegocio.ValidarCierre(_bonches) is { } error)
        {
            await DisplayAlertAsync("No se puede cerrar", error, "Entendido");
            return;
        }

        var r = ReglasNegocio.CalcularResumen(_caja.TipoCaja, _bonches);
        var confirmar = await DisplayAlertAsync("Cerrar caja",
            $"¿Cerrar la caja {_caja.CodigoEtiqueta}?\n\n{r.BonchesValidos} bonches · {r.TotalTallos} tallos · {r.VariedadesDistintas} variedad(es).\n\nYa no podrá editarse sin reabrirla.",
            "Cerrar", "Cancelar");
        if (!confirmar) return;

        if (await this.IntentarAsync(() => _db.CerrarCajaAsync(_caja.Id)))
            await CargarAsync();
    }

    private async void OnReabrirClicked(object? sender, EventArgs e)
    {
        while (true)
        {
            var motivo = await DisplayPromptAsync("Reabrir caja",
                "Indique obligatoriamente el motivo de la reapertura:",
                "Reabrir", "Cancelar", "Ej. Cambio de pedido del cliente", maxLength: 200);

            if (motivo is null) return;
            if (string.IsNullOrWhiteSpace(motivo))
            {
                await DisplayAlertAsync("Motivo obligatorio", "Debe escribir el motivo para reabrir la caja.", "Aceptar");
                continue;
            }

            if (await this.IntentarAsync(() => _db.ReabrirCajaAsync(_caja.Id, motivo)))
                await CargarAsync();
            return;
        }
    }

    private async void OnEliminarClicked(object? sender, EventArgs e)
    {
        var confirmar = await DisplayAlertAsync("Eliminar caja",
            $"¿Eliminar la caja {_caja.CodigoEtiqueta} y sus {_bonches.Count} bonche(s)?", "Eliminar", "Cancelar");
        if (!confirmar) return;

        if (await this.IntentarAsync(() => _db.EliminarCajaAsync(_caja)))
            await Navigation.PopAsync();
    }
}
