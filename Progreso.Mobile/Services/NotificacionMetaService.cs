using Plugin.LocalNotification;
using Plugin.LocalNotification.Core.Models;
using Progreso.Core.Models;

namespace Progreso.Mobile.Services;

public class NotificacionMetaService
{
    public async Task ProgramarRecordatorioSemanalAsync(MetaAhorro meta)
    {
        await LocalNotificationCenter.Current.RequestNotificationPermission();

        DateTime proximaFecha = CalcularProximaFechaDiaSemana(meta.DiaRecordatorio).AddHours(9); // 09:00 AM
        int notificationId = Math.Abs(meta.Id.GetHashCode());

        var request = new NotificationRequest
        {
            NotificationId = notificationId,
            Title = $"Meta: {meta.Nombre}",
            Description = $"Recordatorio de aporte semanal: ${meta.AporteSemanalComprometido:N0}",
            Schedule = new NotificationRequestSchedule
            {
                NotifyTime = proximaFecha,
                RepeatType = NotificationRepeat.Weekly
            }
        };

        await LocalNotificationCenter.Current.Show(request);
    }

    private static DateTime CalcularProximaFechaDiaSemana(DayOfWeek diaObjetivo)
    {
        DateTime hoy = DateTime.Today;
        int diferencia = ((int)diaObjetivo - (int)hoy.DayOfWeek + 7) % 7;
        if (diferencia == 0) diferencia = 7;
        return hoy.AddDays(diferencia);
    }
}