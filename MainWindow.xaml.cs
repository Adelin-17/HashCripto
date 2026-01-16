using System;
using System.IO;
using System.Security.Cryptography;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;

namespace TemaCriptografieHash
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void BtnBrowse_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog
            {
                Filter = "All files (*.*)|*.*"
            };

            if (dlg.ShowDialog() == true)
            {
                txtFilePath.Text = dlg.FileName;
                txtHashResult.Clear();
                txtStatus.Text = "File selected";
            }
        }

        private async void BtnCalculate_Click(object sender, RoutedEventArgs e)
        {
            string path = txtFilePath.Text.Trim();

            if (string.IsNullOrEmpty(path) || !File.Exists(path))
            {
                MessageBox.Show("Please select a valid file.", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string algorithm =
                (cmbAlgorithm.SelectedItem as ComboBoxItem)?.Content.ToString();

            SetUIBusy(true);
            txtStatus.Text = $"Calculating {algorithm}...";

            try
            {
                string hash = await Task.Run(() => ComputeHash(path, algorithm));
                txtHashResult.Text = hash;
                txtStatus.Text = "Calculation completed";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                txtStatus.Text = "Error occurred";
            }
            finally
            {
                SetUIBusy(false);
            }
        }

        private string ComputeHash(string path, string algorithmName)
        {
            using FileStream fs = File.OpenRead(path);
            using HashAlgorithm algo = algorithmName switch
            {
                "MD5" => MD5.Create(),
                "SHA1" => SHA1.Create(),
                "SHA-256" => SHA256.Create(),
                "SHA-384" => SHA384.Create(),
                "SHA-512" => SHA512.Create(),
                _ => throw new NotImplementedException()
            };

            byte[] hash = algo.ComputeHash(fs);
            return BitConverter.ToString(hash)
                .Replace("-", "")
                .ToLower();
        }

        private void BtnCopy_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(txtHashResult.Text))
            {
                Clipboard.SetText(txtHashResult.Text);
                txtStatus.Text = "Copied to clipboard";
            }
        }

        private void SetUIBusy(bool busy)
        {
            btnCalculate.IsEnabled = !busy;
            btnBrowse.IsEnabled = !busy;
            btnCopy.IsEnabled = !busy;
            cmbAlgorithm.IsEnabled = !busy;
            txtFilePath.IsEnabled = !busy;

            progressBar.Visibility = busy
                ? Visibility.Visible
                : Visibility.Collapsed;
        }
    }
}