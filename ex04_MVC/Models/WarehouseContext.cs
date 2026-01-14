using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Warehouse.Models
{
    public class WarehouseContext
    {
        public List<Entrepot> Warehouses { get; } = new List<Entrepot>();

        public WarehouseContext()
        {
            Entrepot PARIS = new Entrepot { Id ="1", Name = "Entrepot de Paris", Address = "10 rue du csharp", PostalCode = "75000" };
            Entrepot NANTES = new Entrepot { Id = "2", Name = "Entrepot de Nantes", Address = "15 rue du .net", PostalCode = "44300" };

            Warehouses.Add(PARIS);
            Warehouses.Add(NANTES);
        }
    }
}
