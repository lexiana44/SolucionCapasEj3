using System.Collections.Generic;
using System.Linq;

namespace SolucionCapas.Datos
{
    public class VehiculoDatos
    {
        private List<(string Patente, string Modelo, bool TieneDeuda)> _vehiculos =
            new List<(string, string, bool)>
            {
                ("AA123CD", "Toyota Corolla", false),
                ("AB456EF", "Ford Focus", true),
                ("AC789GH", "Volkswagen Gol", false)
            };
        public (string Patente, string Modelo, bool TieneDeuda)? BuscarPorPatente(string patente)
        {
            var resultado = _vehiculos.FirstOrDefault(v => v.Patente == patente);

            if (resultado.Patente == null)
                return null;

            return resultado;
        }
    }
}