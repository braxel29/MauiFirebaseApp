using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MauiFirebaseApp.Models
{
    public class Producto
    {
        public string Id { get; set; }
        public string Nombre { get; set; }
        public string Potencia { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public bool Disponible { get; set; }
        public string Categoria { get; set; }
        public string Descripcion { get; set; }
        public string Dimensiones { get; set; }
        public string ImagenUrl { get; set; }
    }
}
