using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using N_5_Ejercicio_Interfaces.Clases;

namespace N_5_Ejercicio_Interfaces
{
    internal class Program
    {
        /// <summary>
        /// ASA
        /// 05/03/2026
        /// Mi programa elige el tipo de mensaje 
        /// si por mail o por sms
        /// me pide los datos necesarios para cada tipo de mensaje
        /// </summary>
        /// <param name="args"></param>
        static void Main(string[] args)
        {
            int opcion = 0;

            while (opcion != 3)
            {
                Console.WriteLine("Menú");
                Console.WriteLine("1. Enviar notificación mail");
                Console.WriteLine("2. Enviar notificación sms");
                Console.WriteLine("3. Salir");
                Console.Write("Seleccione una opción: ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.WriteLine("Opción inválida. Intente nuevamente.");
                    continue;
                }

                switch (opcion)
                {
                    case 1:
                        Console.Write("Ingrese la dirección de email: ");
                        string email = Console.ReadLine();

                        Console.Write("Ingrese el mensaje a enviar: ");
                        string mensajeEmail = Console.ReadLine();

                        EmailNotificador emailNotificador = new EmailNotificador(email);
                        emailNotificador.EnviarMensaje(mensajeEmail);
                        emailNotificador.EnviarConfirmacion();

                        Console.WriteLine("Operación completada.");
                        break;

                    case 2:
                        Console.Write("Ingrese el número de teléfono: ");
                        string numero = Console.ReadLine();

                        Console.Write("Ingrese el mensaje a enviar: ");
                        string mensajeSMS = Console.ReadLine();

                        SMSNotificador smsNotificador = new SMSNotificador(numero);
                        smsNotificador.EnviarMensaje(mensajeSMS);
                        smsNotificador.EnviarConfirmacion();

                        Console.WriteLine("Operación completada.");
                        break;

                    case 3:
                        Console.WriteLine("");
                        break;

                    default:
                        Console.WriteLine("Opción inválida. Intente nuevamente.");
                        break;
                }
            }
        }
    }
 }

