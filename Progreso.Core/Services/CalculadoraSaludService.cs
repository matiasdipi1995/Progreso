namespace Progreso.Core.Services;

public enum EstadoSemaforoImc { BajoPeso, Normal, Sobrepeso, Obesidad }

public record ResultadoImc(
    double Imc,
    EstadoSemaforoImc Semaforo,
    double KilosHastaPesoIdeal,
    double PorcentajeProgresoInvertido // 0 a 100% desde PesoInicial hacia PesoObjetivo
);

public class CalculadoraSaludService
{
    public ResultadoImc CalcularProgresoPeso(double alturaCm, double pesoInicial, double pesoActual, double pesoObjetivo)
    {
        double alturaMetros = alturaCm / 100.0;
        double imc = Math.Round(pesoActual / (alturaMetros * alturaMetros), 1);

        var semaforo = imc switch
        {
            < 18.5 => EstadoSemaforoImc.BajoPeso,
            >= 18.5 and < 25.0 => EstadoSemaforoImc.Normal,
            >= 25.0 and < 30.0 => EstadoSemaforoImc.Sobrepeso,
            _ => EstadoSemaforoImc.Obesidad
        };

        // Peso ideal máximo saludable (IMC 24.9) o el objetivo definido por el usuario
        double metaKg = pesoObjetivo > 0 ? pesoObjetivo : Math.Round(24.9 * (alturaMetros * alturaMetros), 1);
        double kilosFaltantes = Math.Max(0, Math.Round(pesoActual - metaKg, 1));

        // Barra invertida: si empezaste en 95kg, tu meta es 80kg y vas 90kg -> bajaste 5 de 15 -> 33.3%
        double totalABajar = pesoInicial - metaKg;
        double bajadoHastaAhora = pesoInicial - pesoActual;
        double porcentaje = totalABajar <= 0 ? 100.0 : Math.Clamp((bajadoHastaAhora / totalABajar) * 100.0, 0.0, 100.0);

        return new ResultadoImc(imc, semaforo, kilosFaltantes, Math.Round(porcentaje, 1));
    }
}