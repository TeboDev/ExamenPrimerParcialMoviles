using ExamenPrimerParcial.Services;

namespace ExamenPrimerParcial.Views;

internal static class PageHelpers
{
    public static async Task<bool> IntentarAsync(this Page page, Func<Task> accion)
    {
        try
        {
            await accion();
            return true;
        }
        catch (ReglaNegocioException ex)
        {
            await page.DisplayAlertAsync("Regla de negocio", ex.Message, "Entendido");
        }
        catch (Exception ex)
        {
            await page.DisplayAlertAsync("Error", ex.Message, "Cerrar");
        }
        return false;
    }
}
