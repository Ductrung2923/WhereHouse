using project_V3.Models;
using System.Linq;
using System.Windows;

namespace project_V3
{
    /// <summary>
    /// Interaction logic for Zone.xaml
    /// </summary>
    public partial class Zone : Window
    {
        private readonly SwpV12Context _context;

        public Zone()
        {
            InitializeComponent();
            _context = new SwpV12Context();
            LoadData();
        }

        private void LoadData()
        {
            try
            {
               
                var zones = _context.WarehouseZones
                    .Select(z => new
                    {
                        z.ZoneId,
                        z.ZoneName,
                        z.WarehouseId,
                        z.KeeperId
                    })
                    .ToList();

                listOutbound.ItemsSource = zones;
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }
    }
}
