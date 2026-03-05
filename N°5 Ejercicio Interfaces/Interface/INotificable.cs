using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace N_5_Ejercicio_Interfaces.Interface
{
    /// <summary>
    /// ASA
    /// 05/03/2026
    /// define la interfaz INotificable con dos métodos: EnviarMensaje y EnviarConfirmacion
    /// </summary>
    public interface INotificable
    {
        void EnviarMensaje(string mensaje);

        void EnviarConfirmacion();
    }
}
