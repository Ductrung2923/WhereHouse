using PdfSharp.Drawing;
using PdfSharp.Pdf;
using project_V3.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Microsoft.Win32;


namespace project_V3
{
    /// <summary>
    /// Interaction logic for BillInbound.xaml
    /// </summary>
    public partial class BillInbound : Window
    {
        public BillInbound(string productName, string description, string quantity, string unitPrice, string zonename, string partnerName, string contactName, string phoneNumber, string address, string createdAt)
        {
            InitializeComponent();


            ProductNameTextBox.Text = productName;
            DescriptionTextBox.Text = description;
            QuantityTextBox.Text = quantity;
            UnitPriceTextBox.Text = unitPrice;
            parnerNametb.Text = partnerName;
            contactnamtb.Text = contactName;
            phone.Text = phoneNumber;
            addresstb.Text = address;
            CreatedAttb.Text = createdAt;
            Zone.Text = zonename;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "PDF file (*.pdf)|*.pdf";
            if (saveFileDialog.ShowDialog() == true)
            {
                string filePath = saveFileDialog.FileName;


                RenderTargetBitmap rtb = new RenderTargetBitmap((int)this.ActualWidth, (int)this.ActualHeight, 96, 96, PixelFormats.Pbgra32);
                rtb.Render(this);


                string tempImagePath = Path.GetTempFileName() + ".png";
                PngBitmapEncoder png = new PngBitmapEncoder();
                png.Frames.Add(BitmapFrame.Create(rtb));

                using (FileStream imageStream = new FileStream(tempImagePath, FileMode.Create))
                {
                    png.Save(imageStream);
                }


                PdfDocument pdfDocument = new PdfDocument();
                PdfPage pdfPage = pdfDocument.AddPage();
                XGraphics gfx = XGraphics.FromPdfPage(pdfPage);


                XImage xImage = XImage.FromFile(tempImagePath);
                gfx.DrawImage(xImage, 0, 0, pdfPage.Width, pdfPage.Height);


                pdfDocument.Save(filePath);
            }
        }
    }
}