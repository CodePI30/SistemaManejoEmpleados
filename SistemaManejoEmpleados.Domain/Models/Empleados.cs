using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaManejoEmpleados.Domain.Models
{
    public class Empleados
    {
        public int EmpleadoID { get; set; }
        public string Nombre { get; set; }
        public int DepartamentoID { get; set; }
        public int CargoID { get; set; }
        public DateTime FechaInicio { get; set; }
        public decimal Salario { get; set; }
        public string Estado { get; set; }
        public int TiempoAnios { get; set; }
        public int TiempoMeses { get; set; }
        public decimal AFPImporte { get; set; }
        public decimal ARSImporte { get; set; }
        public decimal ISRImporte { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime FechaModificacion { get; set; }
    }
}
