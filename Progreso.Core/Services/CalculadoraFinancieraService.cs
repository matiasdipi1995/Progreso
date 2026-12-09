using Progreso.Core.Models;

namespace Progreso.Core.Services;

public record ResumenBilletera(decimal SaldoCapital, decimal InteresesAcumulados, decimal SaldoTotal);

public class CalculadoraFinancieraService
{
    public ResumenBilletera CalcularEstadoBilletera(Billetera billetera, IEnumerable<MovimientoBilletera> movimientos, DateTime fechaCorteUtc)
    {
        var movsOrdenados = movimientos
            .Where(m => !m.Eliminado && m.FechaMovimientoUtc.Date <= fechaCorteUtc.Date)
            .OrderBy(m => m.FechaMovimientoUtc)
            .ToList();

        if (!movsOrdenados.Any())
            return new ResumenBilletera(0m, 0m, 0m);

        decimal tasaDiaria = (billetera.TnaPorcentaje / 100m) / 365m;
        decimal capitalSinRendir = 0m; // Ingresos con menos de 3 días
        decimal capitalRindiendo = 0m; // Capital activo + intereses generados
        decimal interesesTotales = 0m;

        DateTime diaActual = movsOrdenados.First().FechaMovimientoUtc.Date;
        DateTime diaFin = fechaCorteUtc.Date;

        // Cola de ingresos en espera de cumplir 3 días: (FechaActivacion, Monto)
        var colaCarencia = new Queue<(DateTime FechaActivacion, decimal Monto)>();

        while (diaActual <= diaFin)
        {
            // 1. Activar ingresos que hoy cumplen 3 días
            while (colaCarencia.Count > 0 && colaCarencia.Peek().FechaActivacion <= diaActual)
            {
                var activado = colaCarencia.Dequeue();
                capitalSinRendir -= activado.Monto;
                capitalRindiendo += activado.Monto;
            }

            // 2. Procesar movimientos del día actual
            var movsDelDia = movsOrdenados.Where(m => m.FechaMovimientoUtc.Date == diaActual);
            foreach (var mov in movsDelDia)
            {
                if (mov.Tipo == TipoMovimiento.Ingreso)
                {
                    capitalSinRendir += mov.Monto;
                    colaCarencia.Enqueue((diaActual.AddDays(3), mov.Monto));
                }
                else // Egreso
                {
                    decimal porDescontar = mov.Monto;
                    if (capitalSinRendir >= porDescontar)
                    {
                        capitalSinRendir -= porDescontar;
                    }
                    else
                    {
                        porDescontar -= capitalSinRendir;
                        capitalSinRendir = 0m;
                        capitalRindiendo = Math.Max(0m, capitalRindiendo - porDescontar);
                    }
                }
            }

            // 3. Aplicar interés compuesto diario sobre el capital activo (excepto el día de hoy si aún no cerró)
            if (diaActual < diaFin && capitalRindiendo > 0 && tasaDiaria > 0)
            {
                decimal interesDelDia = Math.Round(capitalRindiendo * tasaDiaria, 4);
                capitalRindiendo += interesDelDia;
                interesesTotales += interesDelDia;
            }

            diaActual = diaActual.AddDays(1);
        }

        decimal saldoTotal = Math.Round(capitalSinRendir + capitalRindiendo, 2);
        decimal interesesRedondeados = Math.Round(interesesTotales, 2);
        decimal capitalPuro = saldoTotal - interesesRedondeados;

        return new ResumenBilletera(capitalPuro, interesesRedondeados, saldoTotal);
    }

    public (int SemanasRestantes, DateTime FechaEstimada) ProyectarMeta(
        decimal saldoActualMeta,
        decimal montoObjetivo,
        decimal aporteSemanal,
        decimal tnaPorcentaje)
    {
        if (saldoActualMeta >= montoObjetivo)
            return (0, DateTime.Today);

        if (aporteSemanal <= 0 && tnaPorcentaje <= 0)
            return (-1, DateTime.MaxValue); // Inalcanzable sin aportes ni tasa

        decimal acumulado = saldoActualMeta;
        decimal tasaSemanal = (tnaPorcentaje / 100m) / 52m;
        int semanas = 0;

        // Simulamos semana a semana (tope de seguridad 520 semanas = 10 años)
        while (acumulado < montoObjetivo && semanas < 520)
        {
            semanas++;
            acumulado += acumulado * tasaSemanal;
            acumulado += aporteSemanal;
        }

        return (semanas, DateTime.Today.AddDays(semanas * 7));
    }
}