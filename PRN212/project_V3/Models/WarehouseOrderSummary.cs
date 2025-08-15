using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace project_V3.Models
{
    class WarehouseOrderSummary
    {
        public WarehouseOrderSummary()
        {
        }

        public string WarehouseName { get; set; }
        public string ZoneName { get; set; }
        public int CompletedOrderCount { get; set; }

        public WarehouseOrderSummary(string warehouseName, string zoneName, int completedOrderCount)
        {
            WarehouseName = warehouseName;
            ZoneName = zoneName;
            CompletedOrderCount = completedOrderCount;
        }
    }
}
