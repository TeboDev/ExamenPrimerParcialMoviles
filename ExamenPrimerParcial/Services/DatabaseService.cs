using ExamenPrimerParcial.Models;
using SQLite;

namespace ExamenPrimerParcial.Services;

public class DatabaseService
{
    public const string NombreArchivo = "postcosecha.db";

    private const SQLiteOpenFlags Flags =
        SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.SharedCache;

    private readonly SemaphoreSlim _initLock = new(1, 1);
    private SQLiteAsyncConnection? _db;

    public static string RutaBaseDatos => Path.Combine(FileSystem.AppDataDirectory, NombreArchivo);

    private async Task<SQLiteAsyncConnection> GetDbAsync()
    {
        if (_db is not null) return _db;

        await _initLock.WaitAsync();
        try
        {
            if (_db is not null) return _db;

            var db = new SQLiteAsyncConnection(RutaBaseDatos, Flags);
            await db.ExecuteAsync("PRAGMA foreign_keys = ON;");
            await db.CreateTableAsync<Variedad>();
            await db.CreateTableAsync<Caja>();
            await db.CreateTableAsync<Bonche>();
            await SembrarVariedadesAsync(db);
            _db = db;
            return db;
        }
        finally
        {
            _initLock.Release();
        }
    }

    private static async Task SembrarVariedadesAsync(SQLiteAsyncConnection db)
    {
        if (await db.Table<Variedad>().CountAsync() > 0) return;

        await db.InsertAllAsync(new[]
        {
            new Variedad { Nombre = "Pasión Andina",     Color = "Rojo",      LongitudMinCm = 50, LongitudMaxCm = 90 },
            new Variedad { Nombre = "Corazón de Cayambe", Color = "Rojo",     LongitudMinCm = 50, LongitudMaxCm = 100 },
            new Variedad { Nombre = "Nevado Cotopaxi",   Color = "Blanco",    LongitudMinCm = 40, LongitudMaxCm = 90 },
            new Variedad { Nombre = "Perla de Imbabura", Color = "Crema",     LongitudMinCm = 40, LongitudMaxCm = 70 },
            new Variedad { Nombre = "Fucsia Pichincha",  Color = "Fucsia",    LongitudMinCm = 50, LongitudMaxCm = 80 },
            new Variedad { Nombre = "Mora de Tabacundo", Color = "Morado",    LongitudMinCm = 40, LongitudMaxCm = 70 },
            new Variedad { Nombre = "Sol de Chimborazo", Color = "Amarillo",  LongitudMinCm = 40, LongitudMaxCm = 60 },
            new Variedad { Nombre = "Aurora Tungurahua", Color = "Rosado",    LongitudMinCm = 50, LongitudMaxCm = 80 },
        });
    }

    public async Task<List<Variedad>> GetVariedadesAsync()
    {
        var db = await GetDbAsync();
        return await db.Table<Variedad>().OrderBy(v => v.Nombre).ToListAsync();
    }

    public async Task<Variedad?> GetVariedadAsync(int id)
    {
        var db = await GetDbAsync();
        return await db.FindAsync<Variedad>(id);
    }

    public async Task GuardarVariedadAsync(Variedad v)
    {
        var db = await GetDbAsync();
        v.Nombre = v.Nombre.Trim();
        v.Color = v.Color.Trim();

        if (string.IsNullOrWhiteSpace(v.Nombre))
            throw new ReglaNegocioException("El nombre de la variedad es obligatorio.");
        if (v.LongitudMinCm <= 0 || v.LongitudMaxCm <= 0)
            throw new ReglaNegocioException("Las longitudes deben ser mayores a cero.");
        if (v.LongitudMinCm > v.LongitudMaxCm)
            throw new ReglaNegocioException("La longitud mínima no puede ser mayor que la máxima.");

        var nombre = v.Nombre.ToLower();
        var duplicada = await db.Table<Variedad>()
            .Where(x => x.Nombre.ToLower() == nombre && x.Id != v.Id).CountAsync();
        if (duplicada > 0)
            throw new ReglaNegocioException($"Ya existe la variedad '{v.Nombre}'.");

        if (v.Id == 0) await db.InsertAsync(v);
        else await db.UpdateAsync(v);
    }

    public async Task EliminarVariedadAsync(Variedad v)
    {
        var db = await GetDbAsync();
        var usos = await db.Table<Bonche>().Where(b => b.VariedadId == v.Id).CountAsync();
        if (usos > 0)
            throw new ReglaNegocioException($"No se puede eliminar '{v.Nombre}': está usada en {usos} bonche(s).");
        await db.DeleteAsync(v);
    }

    public async Task<List<Caja>> GetCajasAsync()
    {
        var db = await GetDbAsync();
        var cajas = await db.Table<Caja>().OrderByDescending(c => c.FechaCreacion).ToListAsync();
        var bonches = await db.Table<Bonche>().ToListAsync();
        var porCaja = bonches.ToLookup(b => b.CajaId);

        foreach (var c in cajas)
        {
            var resumen = ReglasNegocio.CalcularResumen(c.TipoCaja, porCaja[c.Id]);
            c.BonchesValidos = resumen.BonchesValidos;
            c.BonchesRechazados = resumen.BonchesRechazados;
            c.TotalTallos = resumen.TotalTallos;
        }
        return cajas;
    }

    public async Task<Caja?> GetCajaAsync(int id)
    {
        var db = await GetDbAsync();
        return await db.FindAsync<Caja>(id);
    }

    public static string GenerarCodigoEtiqueta() => $"CJ-{DateTime.Now:yyMMdd-HHmmss}";

    public async Task GuardarCajaAsync(Caja caja)
    {
        var db = await GetDbAsync();
        caja.Cliente = caja.Cliente.Trim();
        caja.CodigoEtiqueta = caja.CodigoEtiqueta.Trim().ToUpperInvariant();

        if (string.IsNullOrWhiteSpace(caja.Cliente))
            throw new ReglaNegocioException("El cliente es obligatorio.");
        if (string.IsNullOrWhiteSpace(caja.CodigoEtiqueta))
            throw new ReglaNegocioException("El código de etiqueta es obligatorio.");
        if (!TiposCaja.Todos.Contains(caja.TipoCaja))
            throw new ReglaNegocioException("El tipo de caja debe ser QB o HB.");

        var codigo = caja.CodigoEtiqueta;
        var repetido = await db.Table<Caja>()
            .Where(c => c.CodigoEtiqueta == codigo && c.Id != caja.Id).CountAsync();
        if (repetido > 0)
            throw new ReglaNegocioException($"Ya existe una caja con la etiqueta {codigo}.");

        if (caja.Id == 0)
        {
            caja.Estado = EstadosCaja.Armando;
            caja.FechaCreacion = DateTime.Now;
            await db.InsertAsync(caja);
            return;
        }

        var actual = await db.FindAsync<Caja>(caja.Id)
                     ?? throw new ReglaNegocioException("La caja ya no existe.");
        if (actual.EstaCerrada)
            throw new ReglaNegocioException("La caja está cerrada. Debe reabrirla para editarla.");

        var validos = await db.Table<Bonche>()
            .Where(b => b.CajaId == caja.Id && !b.Rechazado).CountAsync();
        if (ReglasNegocio.ValidarCambioTipo(caja.TipoCaja, validos) is { } error)
            throw new ReglaNegocioException(error);

        caja.Estado = actual.Estado;
        caja.FechaCierre = actual.FechaCierre;
        caja.FechaCreacion = actual.FechaCreacion;
        caja.MotivoReapertura = actual.MotivoReapertura;
        caja.FechaReapertura = actual.FechaReapertura;
        caja.VecesReabierta = actual.VecesReabierta;
        await db.UpdateAsync(caja);
    }

    public async Task EliminarCajaAsync(Caja caja)
    {
        var db = await GetDbAsync();
        var actual = await db.FindAsync<Caja>(caja.Id);
        if (actual is null) return;
        if (actual.EstaCerrada)
            throw new ReglaNegocioException("No se puede eliminar una caja cerrada. Reábrala primero.");

        await db.RunInTransactionAsync(conn =>
        {
            conn.Execute("DELETE FROM Bonche WHERE CajaId = ?", caja.Id);
            conn.Delete(actual);
        });
    }

    public async Task<Caja> CerrarCajaAsync(int cajaId)
    {
        var db = await GetDbAsync();
        var caja = await db.FindAsync<Caja>(cajaId)
                   ?? throw new ReglaNegocioException("La caja no existe.");
        if (caja.EstaCerrada)
            throw new ReglaNegocioException("La caja ya está cerrada.");

        var bonches = await db.Table<Bonche>().Where(b => b.CajaId == cajaId).ToListAsync();
        if (ReglasNegocio.ValidarCierre(bonches) is { } error)
            throw new ReglaNegocioException(error);

        caja.Estado = EstadosCaja.Cerrada;
        caja.FechaCierre = DateTime.Now;
        await db.UpdateAsync(caja);
        return caja;
    }

    public async Task<Caja> ReabrirCajaAsync(int cajaId, string? motivo)
    {
        var db = await GetDbAsync();
        if (string.IsNullOrWhiteSpace(motivo))
            throw new ReglaNegocioException("Debe indicar el motivo de la reapertura.");

        var caja = await db.FindAsync<Caja>(cajaId)
                   ?? throw new ReglaNegocioException("La caja no existe.");
        if (!caja.EstaCerrada)
            throw new ReglaNegocioException("La caja no está cerrada.");

        caja.Estado = EstadosCaja.Armando;
        caja.FechaCierre = null;
        caja.MotivoReapertura = motivo.Trim();
        caja.FechaReapertura = DateTime.Now;
        caja.VecesReabierta++;
        await db.UpdateAsync(caja);
        return caja;
    }

    private async Task CompletarDatosAsync(SQLiteAsyncConnection db, IEnumerable<Bonche> bonches)
    {
        var variedades = (await db.Table<Variedad>().ToListAsync()).ToDictionary(v => v.Id);
        var cajas = (await db.Table<Caja>().ToListAsync()).ToDictionary(c => c.Id);
        foreach (var b in bonches)
        {
            if (variedades.TryGetValue(b.VariedadId, out var v))
            {
                b.VariedadNombre = v.Nombre;
                b.VariedadColor = v.Color;
            }
            if (cajas.TryGetValue(b.CajaId, out var c))
            {
                b.CajaCodigo = c.CodigoEtiqueta;
                b.CajaCliente = c.Cliente;
            }
        }
    }

    public async Task<List<Bonche>> GetBonchesAsync(int cajaId)
    {
        var db = await GetDbAsync();
        var bonches = await db.Table<Bonche>()
            .Where(b => b.CajaId == cajaId)
            .OrderBy(b => b.FechaRegistro)
            .ToListAsync();
        await CompletarDatosAsync(db, bonches);
        return bonches;
    }

    public async Task<List<Bonche>> GetRechazosAsync()
    {
        var db = await GetDbAsync();
        var bonches = await db.Table<Bonche>()
            .Where(b => b.Rechazado)
            .OrderByDescending(b => b.FechaRegistro)
            .ToListAsync();
        await CompletarDatosAsync(db, bonches);
        return bonches;
    }

    public async Task<int> ContarBonchesAsync()
    {
        var db = await GetDbAsync();
        return await db.Table<Bonche>().CountAsync();
    }

    public async Task GuardarBoncheAsync(Bonche bonche)
    {
        var db = await GetDbAsync();
        var caja = await db.FindAsync<Caja>(bonche.CajaId)
                   ?? throw new ReglaNegocioException("La caja no existe.");
        var variedad = await db.FindAsync<Variedad>(bonche.VariedadId);

        bonche.Bloque = bonche.Bloque.Trim().ToUpperInvariant();
        bonche.Cosechador = bonche.Cosechador.Trim();
        bonche.CausaRechazo = bonche.Rechazado ? bonche.CausaRechazo?.Trim() : null;
        bonche.Tallos = ReglasNegocio.CalcularTallos(bonche.LongitudCm);

        var otros = await db.Table<Bonche>()
            .Where(b => b.CajaId == bonche.CajaId && b.Id != bonche.Id).ToListAsync();

        var errores = ReglasNegocio.ValidarBonche(caja, bonche, variedad, otros);
        if (errores.Count > 0)
            throw new ReglaNegocioException(string.Join("\n", errores));

        if (bonche.Id == 0) await db.InsertAsync(bonche);
        else await db.UpdateAsync(bonche);
    }

    public async Task EliminarBoncheAsync(Bonche bonche)
    {
        var db = await GetDbAsync();
        var caja = await db.FindAsync<Caja>(bonche.CajaId);
        if (caja is { EstaCerrada: true })
            throw new ReglaNegocioException("La caja está cerrada. Debe reabrirla para editarla.");
        await db.DeleteAsync<Bonche>(bonche.Id);
    }
}
