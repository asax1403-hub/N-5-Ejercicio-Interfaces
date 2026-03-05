using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using N_5_Ejercicio_Interfaces.Interface;

namespace N_5_Ejercicio_Interfaces.Clases
{
    internal class EmailNotificador: INotificable
    {
        /// <summary>
        /// ASA
        /// 05/03/2026
        /// esta clase implementa la interfaz INotificable para enviar notificar mensajes por email
        /// </summary>
        public string DireccionEmail;

        public EmailNotificador(string direccionEmail)
        {
            DireccionEmail = direccionEmail;
        }

        public void EnviarMensaje(string mensaje)
        {
            Console.WriteLine($"[EMAIL] Para: {DireccionEmail} - Mensaje: {mensaje}");
        }

        public void EnviarConfirmacion()
        {
            Console.WriteLine($"[EMAIL] Confirmación enviada a {DireccionEmail}");
        }
    }
}
