using System.Globalization;

namespace Dsw2026Ej8.Domain
{
    public partial class ProductHelper
    {
        private string FormatearPrecio(decimal price)
        {
            return price.ToString("C", CultureInfo.CurrentCulture);
        }
    }
}