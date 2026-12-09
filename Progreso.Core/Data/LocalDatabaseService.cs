using SQLite;
using Progreso.Core.Models;

namespace Progreso.Core.Data;

public class LocalDatabaseService
{
    private readonly SQLiteAsyncConnection _db;
    private bool _inicializada;

    public LocalDatabaseService(string dbPath)
    {
        var flags = SQLiteOpenFlags.ReadWrite |
                    SQLiteOpenFlags.Create |
                    SQLiteOpenFlags.SharedCache;

        _db = new SQLiteAsyncConnection(dbPath, flags);
    }

    public async Task InicializarAsync()
    {
        if (_inicializada) return;

        await _db.CreateTableAsync<Billetera>();
        await _db.CreateTableAsync<MovimientoBilletera>();
        await _db.CreateTableAsync<MetaAhorro>();

        await _db.CreateTableAsync<TareaTemporal>();
        await _db.CreateTableAsync<PasoTarea>();
        await _db.CreateTableAsync<RutinaFija>();
        await _db.CreateTableAsync<RegistroRutinaDiaria>();

        await _db.CreateTableAsync<PerfilSalud>();
        await _db.CreateTableAsync<RegistroPeso>();
        await _db.CreateTableAsync<RegistroHabitoTiempo>();
        await _db.CreateTableAsync<LibroLectura>();

        _inicializada = true;
    }

    public SQLiteAsyncConnection Conexion => _db;
}