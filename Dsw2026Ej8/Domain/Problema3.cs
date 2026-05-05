using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8.Domain
{
    public class Problema3
    {
        public string CompararCopias(int originalValue, Product product)
        {
            int copia = originalValue;
            copia++;

            Product productoCopiado = product;
            productoCopiado.CambiarDescripcion("Modificado");

            return $"{originalValue}-{copia}-{product.Description}";
        }
    }
}