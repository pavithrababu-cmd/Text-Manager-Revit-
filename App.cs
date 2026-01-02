using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Net.NetworkInformation;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace TextSize
{
    [Transaction(TransactionMode.Manual)]
    [Guid("50182345-3818-463B-A62C-48AF46AACC0B")]
    public class App : IExternalApplication
    {
        private const string RegistryKeyPath = @"SOFTWARE\TextManager";
        private const int TrialPeriodDays = 7;
        private static string connectionString = "mongodb://192.168.1.37:27017";
        public static int i = 0;
        public static bool check = true;

        public Result OnStartup(UIControlledApplication application)
        {
            i++;
            //string tabName = "Add-Ins";

           // try { application.CreateRibbonTab(); }
            //catch (Autodesk.Revit.Exceptions.ArgumentException) { }
            //string tabName = "Add-Ins";
            RibbonPanel panel = application.CreateRibbonPanel("Text");

            string assemblyPath = Assembly.GetExecutingAssembly().Location;

            PushButtonData buttonData = new PushButtonData(
                "OpenYouTubeHelp",
                "Text Manager",
                assemblyPath,
                "TextSize.PurgeTextSizesCommand"
            );

            PushButton button = panel.AddItem(buttonData) as PushButton;

            button.ToolTip = "Click to clean up unused text styles.\n\nFor help, visit our YouTube tutorial.";
            ContextualHelp help = new ContextualHelp(ContextualHelpType.Url, "https://youtu.be/2X3FOIClmZ0");
            button.SetContextualHelp(help);

            //code for image:
            Bitmap iconBitmap = TextSize.Properties.Resources.image; // Replace with your actual resource name
            ImageSource icon = LoadImage(iconBitmap);
            button.LargeImage = icon;

            return Result.Succeeded;
        }


        public Result OnShutdown(UIControlledApplication application)
        {
            return Result.Succeeded;
        }

        private static void SaveInstallationDateToRegistry(DateTime InstallationDate)
        {
            try
            {
                using (var key = Microsoft.Win32.Registry.CurrentUser.CreateSubKey(RegistryKeyPath))
                {
                    key.SetValue("InstallationDate", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving installation date: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static DateTime? GetInstallationDateFromRegistry()
        {
            try
            {
                using (var key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(RegistryKeyPath))
                {
                    string dateString = key?.GetValue("InstallationDate")?.ToString();
                    if (DateTime.TryParse(dateString, out DateTime installationDate))
                    {
                        return installationDate;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error fetching installation date: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return null;
        }

        public static void CheckActivationStatus(params PushButtonData[] buttons)
        {
            try
            {
                string macAddress = GetMacAddress().Replace(":", "");
                DateTime InstallationDate = GetInstallationDateFromRegistry() ?? DateTime.MinValue;

                if (InstallationDate == DateTime.MinValue)
                {
                    InstallationDate = DateTime.Now;
                    SaveInstallationDateToRegistry(InstallationDate);
                    ShowActivationForm(buttons);
                    return;
                }

                var client = new MongoClient(connectionString);
                var database = client.GetDatabase("ActivationDB");
                var collection = database.GetCollection<BsonDocument>("ActivationRequests");

                var filter = Builders<BsonDocument>.Filter.Eq("MacAddress", macAddress);
                var document = collection.Find(filter).FirstOrDefault();
                MessageBox.Show("DB connected successfully");

                if (document == null)
                {
                    MessageBox.Show("No activation record found for this MAC address.", "No Record Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    ShowActivationForm(buttons);
                    return;
                }

                bool isActivated = document.GetValue("IsActivated", false).AsBoolean;

                DateTime? ExpiryDate = document.TryGetValue("ExpiryDate", out BsonValue expiryVal) && expiryVal.IsValidDateTime
                ? (DateTime?)expiryVal.ToUniversalTime()
                : null;

                if (ExpiryDate.HasValue && ExpiryDate.Value <= DateTime.Now)
                {
                    MessageBox.Show("Your license has expired. Please renew your license.", "License Expired", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    ShowActivationForm(buttons);
                    return;
                }

                if (isActivated) return;

                int remainingTrialDays = TrialPeriodDays - (DateTime.Now - InstallationDate).Days;

                if (remainingTrialDays > 0)
                {
                    MessageBox.Show($"You have {remainingTrialDays} days remaining in your trial period.", "Trial Period", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Trial period has expired. Please activate.", "Activation Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                ShowActivationForm(buttons);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string GetMacAddress()
        {
            foreach (NetworkInterface ni in NetworkInterface.GetAllNetworkInterfaces())
            {
                if (ni.OperationalStatus == OperationalStatus.Up)
                {
                    return BitConverter.ToString(ni.GetPhysicalAddress().GetAddressBytes()).Replace("-", ":");
                }
            }
            return string.Empty;
        }

        private static void ShowActivationForm(PushButtonData[] buttons)
        {
            ActivationForm activationForm = new ActivationForm();
            if (activationForm.ShowDialog() == DialogResult.OK)
            {
                string macAddress = GetMacAddress().Replace(":", "");

                var client = new MongoClient(connectionString);
                var database = client.GetDatabase("ActivationDB");
                var collection = database.GetCollection<BsonDocument>("ActivationRequests");

                var filter = Builders<BsonDocument>.Filter.Eq("MacAddress", macAddress);
                var update = Builders<BsonDocument>.Update
                    .Set("IsActivated", true)
                    .Set("ActivationDate", DateTime.Now);

                var result = collection.UpdateOne(filter, update);

                if (result.ModifiedCount == 0)
                {
                    MessageBox.Show("Activation update failed. No matching record found.", "Update Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Activation successful.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }


        //method for icon:
        private BitmapImage LoadImage(Bitmap bitmap)
        {
            using (MemoryStream stream = new MemoryStream())
            {
                bitmap.Save(stream, ImageFormat.Png);
                stream.Position = 0;

                BitmapImage bmp = new BitmapImage();
                bmp.BeginInit();
                bmp.CacheOption = BitmapCacheOption.OnLoad;
                bmp.StreamSource = stream;
                bmp.EndInit();
                bmp.Freeze(); // make it cross-thread safe

                return bmp;
            }
        }
    }
}
