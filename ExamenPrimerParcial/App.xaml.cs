using ExamenPrimerParcial.Services;
using ExamenPrimerParcial.Views;

namespace ExamenPrimerParcial;

public partial class App : Application
{
    private readonly DatabaseService _db;

    public App(DatabaseService db)
    {
        InitializeComponent();
        UserAppTheme = AppTheme.Light;
        _db = db;
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var navegacion = new NavigationPage(new CajasPage(_db))
        {
            BarBackgroundColor = Color.FromArgb("#2E1247"),
            BarTextColor = Colors.White
        };
        return new Window(navegacion) { Title = "Empaque de Rosas" };
    }
}
