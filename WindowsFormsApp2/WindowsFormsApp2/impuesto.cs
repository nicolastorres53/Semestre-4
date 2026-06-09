using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp2
{
    public class impuesto
    {
        public string Placa  { get; set; }
        public string Tipo { get; set; }
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public string Nombre { get; set; }
        public string Fecha { get; set; }
        public string Fechapago { get; set; }
        public int Identificacion { get; set; }
        public decimal Avaluocomercial { get; set; }
        public int Periodo { get; set; }
        public decimal ValorImpuesto { get; set; }


        public decimal CalcularImpuesto(decimal avaluocomercial, int periodo)
        {
            Decimal valorpagar = 0;
            if (Avaluocomercial <= 39000000)
            {
                valorpagar = (avaluocomercial * 0.025m);
            }
            if (avaluocomercial > 39000000)
            {
                valorpagar = (avaluocomercial * 0.04m);
            }
            return valorpagar;
        }
    }
}
