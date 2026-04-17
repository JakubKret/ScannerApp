using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;

namespace ScannerApp
{
    public partial class MainForm : Form
    {
        private readonly ScannerEngine _scannerEngine;
        private Image _currentImage;

        public MainForm()
        {
            InitializeComponent();
            _scannerEngine = new ScannerEngine();
            this.Load += MainForm_Load;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            ConfigureUI();
            LoadScanners();
        }

        private void ConfigureUI()
        {
            if (cbDpi != null) 
            {
                cbDpi.Items.Clear();
                cbDpi.Items.AddRange(new object[] { "150", "300", "600" });
                cbDpi.SelectedIndex = 1; 
            }

            if (cbColor != null)
            {
                cbColor.Items.Clear();
                cbColor.Items.AddRange(new object[] { "Kolor", "Szary" }); 
                cbColor.SelectedIndex = 0; 
            }
            if (pbPreview != null) pbPreview.SizeMode = PictureBoxSizeMode.Zoom;
        }

        private void LoadScanners()
        {
            try
            {
                var devices = _scannerEngine.GetAvailableDevices();
                cbScanners.DisplayMember = "Name";
                cbScanners.DataSource = devices; 
                if (devices.Count == 0) btnScan.Enabled = false;
            }
            catch (Exception ex) { MessageBox.Show("Błąd: " + ex.Message); }
        }

        private void btnScan_Click(object sender, EventArgs e)
        {
            if (cbScanners.SelectedItem == null) return;
            var selectedScanner = (ScannerInfo)cbScanners.SelectedItem;
            
            int targetDpi = 300;
            if (cbDpi != null) int.TryParse(cbDpi.SelectedItem.ToString(), out targetDpi);
            int scanDpi = targetDpi;
            Console.WriteLine("SKAN O DPI " + scanDpi);
            try
            {
                Cursor = Cursors.WaitCursor;
                Image rawScan = _scannerEngine.ScanImage(selectedScanner, scanDpi, ScannerEngine.COLOR_MODE_COLOR);
                Console.WriteLine(rawScan.Height);
                Console.WriteLine(rawScan.Width);
                Console.WriteLine(rawScan.VerticalResolution);
                if (rawScan == null) throw new Exception("Pusty obraz.");

                Image colorProcessed;
                if (cbColor != null && cbColor.SelectedItem.ToString() == "Szary")
                {
                    colorProcessed = ImageProcessor.ConvertToGrayscale(rawScan);
                    rawScan.Dispose();
                }
                else
                {
                    colorProcessed = rawScan;
                }

                Image finalImage = ImageProcessor.RescaleImage(colorProcessed, targetDpi);
                //Image finalImage = new Bitmap(rawScan);
                if (finalImage != colorProcessed) colorProcessed.Dispose();
                Console.WriteLine(finalImage.Height);

                if (_currentImage != null) _currentImage.Dispose();
                _currentImage = finalImage;
                
                pbPreview.Image = null; 
                pbPreview.Image = _currentImage;
            }
            catch (Exception ex) { MessageBox.Show("Błąd: " + ex.Message); }
            finally { Cursor = Cursors.Default; }
        }
        
        private void btnRotate_Click(object sender, EventArgs e)
        {
            if (_currentImage == null) return;
            
            Image rotatedImage = ImageProcessor.RotateImage(_currentImage);
            
            _currentImage.Dispose();
            _currentImage = rotatedImage;
            
            pbPreview.Image = null;
            pbPreview.Update();
            pbPreview.Image = _currentImage;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_currentImage == null) return;
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "JPEG|*.jpg|PNG|*.png";
                sfd.FileName = "Skan_" + DateTime.Now.ToString("HHmmss");
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    var fmt = sfd.FileName.EndsWith(".png") ? ImageFormat.Png : ImageFormat.Jpeg;
                    ImageProcessor.SaveImage(_currentImage, sfd.FileName, fmt);
                    MessageBox.Show("Zapisano!");
                }
            }
        }
    }
}