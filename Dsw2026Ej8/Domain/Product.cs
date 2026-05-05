using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8.Domain
{
    public class Product
    {
        public string Description { get; set; }

        public void CambiarDescripcion(string nuevaDescripcion)
        {
            Description = nuevaDescripcion;
        }
    }
}
