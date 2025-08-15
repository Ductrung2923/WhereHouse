using project_V3.Models;
using System;
using System.Linq;
using System.Windows;

namespace project_V3
{
    /// <summary>
    /// Interaction logic for ListOutboundPart.xaml
    /// </summary>
    public partial class ListOutboundPart : Window
    {
        private int? _partnerId;
        private readonly SwpV12Context _context;

        public ListOutboundPart(int? partnerId)
        {
            InitializeComponent();
            _partnerId = partnerId;
            _context = new SwpV12Context();

            LoadData();
        }

        // ------------------ Load Data ------------------
        private void LoadData()
        {
            try
            {
                var outboundOrders = _context.Orders
                    .Where(o => o.OrderType == "Xuất kho"
                                && o.PartnerId == (_partnerId ?? 0))
                    .Select(o => new
                    {
                        o.PartnerId,
                        o.ProductId,
                        ProductName = o.Product!.ProductName,
                        Description = o.Product.Description,
                        o.Product.Quantity,
                        o.Product.UnitPrice,
                        o.CreatedAt,
                        o.OrderType,
                        o.OrderStatus,
                        o.ZoneId
                    })
                    .ToList();

                listOutbound.ItemsSource = outboundOrders;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading outbound orders: {ex.Message}");
            }
        }
    }
}
