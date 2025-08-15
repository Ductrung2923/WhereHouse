using project_V3.Models;
using System;
using System.Linq;
using System.Windows;

namespace project_V3
{
    /// <summary>
    /// Interaction logic for ListinboundPart.xaml
    /// </summary>
    public partial class ListinboundPart : Window
    {
        private int? _partnerId;
        private readonly SwpV12Context _context;

        public ListinboundPart(int? partnerId)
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
                var inboundOrders = _context.Orders
                    .Where(o => o.OrderType == "Nhập kho"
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

                listInbound.ItemsSource = inboundOrders;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading inbound orders: {ex.Message}");
            }
        }
    }
}
