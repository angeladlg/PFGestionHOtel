using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HOTEL.CapaDatos
{
    //Clase para manejar la tabla hash de habitaciones
    public class HabitacionHash
    {
        //Diccionario para guardar habitaciones
        private Dictionary<string, Habitacion> habitaciones = new Dictionary<string, Habitacion>();

        //Metodo para agregar habitaciones
        public void AgregarHabitacion(Habitacion habitacion)
        {
            string numero = habitacion.Numero.Trim().ToLower();
            if (!habitaciones.ContainsKey(numero))
            {
                habitaciones.Add(numero, habitacion);
            }
        }

        //Método para buscar habitaciones
        public bool BuscarHabitacion(string numero)
        {
            numero = numero.Trim().ToLower();

            return habitaciones.ContainsKey(numero);
        }
    }
}
