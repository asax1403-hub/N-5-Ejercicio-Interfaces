using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using N_5_Ejercicio_Interfaces.Interface;

namespace N_5_Ejercicio_Interfaces.Clases
{
    /// <summary>
    /// ASA
    /// 05/03/2026
    /// esta clase implementa la interfaz INotificable para enviar notificar mensajes por sms
    /// </summary>
    internal class SMSNotificador: INotificable
    {
        public string NumeroTelefono { get; set; }

        public SMSNotificador(string numeroTelefono)
        {
            NumeroTelefono = numeroTelefono;
        }

        public void EnviarMensaje(string mensaje)
        {
            Console.WriteLine($"[SMS] Para: {NumeroTelefono} - Mensaje: {mensaje}");
        }

        public void EnviarConfirmacion()
        {
            Console.WriteLine($"[SMS] Confirmación enviada a {NumeroTelefono}");
        }
    }
}
