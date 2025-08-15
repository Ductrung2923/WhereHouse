using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace project_V3.Models
{
    public class ProOrCenter
    {
        public int PartnerID { get; set; }
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public string Description { get; set; }
        public int Quantity { get; set; }
        public double UnitPrice { get; set; }
        public DateTime CreatedAt { get; set; }
        public string OrderType { get; set; }
        public string OrderStatus { get; set; }

        public int ZoneID { get; set; }

        public ProOrCenter(int partnerID, int productID, string productName, string description, int quantity, double unitPrice, DateTime createdAt, string orderType, string orderStatus, int zoneId)
        {
            PartnerID = partnerID;
            ProductID = productID;
            ProductName = productName;
            Description = description;
            Quantity = quantity;
            UnitPrice = unitPrice;
            CreatedAt = createdAt;
            OrderType = orderType;
            OrderStatus = orderStatus;
            ZoneID = zoneId;
        }
    }
}
