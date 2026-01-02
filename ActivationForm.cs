using System;
using System.Diagnostics;
using System.Management;
using System.Net.Mail;
using System.Net.NetworkInformation;
using System.Windows.Forms;
using MongoDB.Driver;
using MongoDB.Bson;
using System.Configuration;
using MongoDB.Driver.Core;

namespace TextSize
{
    public partial class ActivationForm : Form
    {
        public ActivationForm()
        {
            InitializeComponent();
        }
        private bool CheckIfAlreadyActivated(string deviceName, string processorId)
        {
            bool isActivated = false;

            try
            {
                string connectionString = "mongodb://192.168.1.37:27017";
                var client = new MongoClient(connectionString);
                var database = client.GetDatabase("ActivationDB");
                var collection = database.GetCollection<BsonDocument>("ActivationRequests");

                var filter = Builders<BsonDocument>.Filter.Eq("DeviceName", deviceName) &
                             Builders<BsonDocument>.Filter.Eq("ProcessorId", processorId);

                var result = collection.Find(filter).FirstOrDefault();

                if (result != null && result.Contains("IsActivated") && result["IsActivated"].AsBoolean)
                {
                    isActivated = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error checking activation status: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return isActivated;
        }

        private string GetProcessorId()
        {
            string processorId = string.Empty;
            ManagementObjectSearcher searcher = new ManagementObjectSearcher("SELECT ProcessorId FROM Win32_Processor");
            foreach (ManagementObject obj in searcher.Get())
            {
                processorId = obj["ProcessorId"]?.ToString();
                break;
            }
            return processorId;
        }
        private void MarkLicenseAsActivated(string deviceName, string processorId)
        {
            try
            {
                DateTime activationDate = DateTime.Now;
                DateTime expiryDate = activationDate.AddYears(1);

                var client = new MongoClient("mongodb://192.168.1.37:27017");
                var database = client.GetDatabase("ActivationDB");
                var collection = database.GetCollection<BsonDocument>("ActivationRequests");

                var filter = Builders<BsonDocument>.Filter.Eq("DeviceName", deviceName) &
                             Builders<BsonDocument>.Filter.Eq("ProcessorId", processorId);

                var update = Builders<BsonDocument>.Update
                    .Set("IsActivated", true)
                    .Set("ActivationDate", activationDate)
                    .Set("ExpiryDate", expiryDate);

                var result = collection.UpdateOne(filter, update);

                if (result.MatchedCount == 0)
                {
                    MessageBox.Show("Device not found to update activation.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating activation status: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GenerateActivationKey(string macAddress, string processorId)
        {
            // Create a unique activation key based on system-specific information
            string combinedInfo = macAddress + processorId + DateTime.Now.Ticks.ToString();
            return Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(combinedInfo));
        }

        private bool SaveActivationRequest(string clientName, string clientEmail, string deviceName, string macAddress, string processorId, string activationKey)
        {
            try
            {
                var client = new MongoClient("mongodb://192.168.1.37:27017");
                var database = client.GetDatabase("ActivationDB");
                var collection = database.GetCollection<BsonDocument>("ActivationRequests");

                // Check for duplicates using DeviceName and ProcessorId
                var filter = Builders<BsonDocument>.Filter.Eq("DeviceName", deviceName) &
                             Builders<BsonDocument>.Filter.Eq("ProcessorId", processorId);

                long duplicateCount = collection.CountDocuments(filter);
                if (duplicateCount > 10)
                {
                    MessageBox.Show("Activation Key already generated for Provided Information! A new activation cannot be performed.",
                                    "Duplicate Request", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                // Insert new activation request
                var newRequest = new BsonDocument
                {
                         { "ClientName", clientName },
                         { "ClientEmail", clientEmail },
                         { "DeviceName", deviceName },
                         { "MacAddress", macAddress },
                         { "ProcessorId", processorId },
                         { "ActivationKey", activationKey },
                         { "InstallationDate", DateTime.Now },
                         { "IsActivated", false } 
                };

                collection.InsertOne(newRequest);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving activation request: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private bool ValidateActivationKey(string licenseKey, string deviceName, string processorId)
        {
            try
            {
                var client = new MongoClient("mongodb://192.168.1.37:27017");
                var database = client.GetDatabase("ActivationDB");
                var collection = database.GetCollection<BsonDocument>("ActivationRequests");

                var filter = Builders<BsonDocument>.Filter.Eq("ActivationKey", licenseKey) &
                             Builders<BsonDocument>.Filter.Eq("DeviceName", deviceName) &
                             Builders<BsonDocument>.Filter.Eq("ProcessorId", processorId);

                long count = collection.CountDocuments(filter);
                return count == 1;

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error validating activation key: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
        private static string GetMacAddress()
        {
            try
            {
                foreach (NetworkInterface ni in NetworkInterface.GetAllNetworkInterfaces())
                {
                    if (ni.OperationalStatus == OperationalStatus.Up)
                    {
                        return BitConverter.ToString(ni.GetPhysicalAddress().GetAddressBytes()).Replace("-", ":");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error fetching MAC address: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return string.Empty;
        }
        private void Form1_Load(object sender, EventArgs e)
        {
  

        }

        private void GroupBox1_Enter(object sender, EventArgs e)
        {

        }
        private void ActivationForm_Load(object sender, EventArgs e)
        {


        }
        
        private void txtClientName_TextChanged(object sender, EventArgs e)
        {

        }

        private void Label1_Click(object sender, EventArgs e)
        {

        }

        private void PictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void GroupBox1_Enter_1(object sender, EventArgs e)
        {


        }

        private void btnRequestActivation_Click_Click_1(object sender, EventArgs e)
        {
            string clientName = txtClientName.Text;
            string clientEmail = txtClientEmail.Text;
            string deviceName = SystemInfo.GetDeviceName();
            string macAddress = GetMacAddress().Replace(":", "");
            string processorId = SystemInfo.GetProcessorId();

            if (string.IsNullOrWhiteSpace(clientName) || string.IsNullOrWhiteSpace(clientEmail))
            {
                MessageBox.Show("Please fill in all the details.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Generate Activation Key (example, hash system details)
            string activationKey = GenerateActivationKey(macAddress, processorId);

            string connectionString = "mongodb://192.168.1.37:27017";
            var client = new MongoClient(connectionString);
            var database = client.GetDatabase("ActivationDB");
            var collection = database.GetCollection<BsonDocument>("ActivationRequests");

            var filter = Builders<BsonDocument>.Filter.Eq("ClientEmail", clientEmail);

            var existingRequest = collection.Find(filter).FirstOrDefault();

            if (existingRequest != null)
            {
                MessageBox.Show("Already requested. Please wait for approval.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                // Save activation request to SQL
                SaveActivationRequest(clientName, clientEmail, deviceName, macAddress, processorId, activationKey);
                this.Close();

                System.Windows.Forms.MessageBox.Show($"You have successfully activated for 7 days.",
                       "Trial Period", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnActivate_Click_1(object sender, EventArgs e)
        {
            string licenseKey = txtLicenseKey.Text;
            string deviceName = Environment.MachineName;
            string processorId = GetProcessorId();

            if (!string.IsNullOrEmpty(licenseKey))
            {
                try
                {
                    // Check if the device is already activated
                    bool isAlreadyActivated = CheckIfAlreadyActivated(deviceName, processorId);

                    if (isAlreadyActivated)
                    {
                        MessageBox.Show("This device is already activated. No further activation is required.",
                                        "Already Activated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Close();  // Close the form if already activated
                        return;
                    }

                    // Validate the license key
                    bool isValidKey = ValidateActivationKey(licenseKey, deviceName, processorId);

                    if (isValidKey)
                    {
                        // Mark the license as activated
                        MarkLicenseAsActivated(deviceName, processorId);
                        MessageBox.Show("Activation successful! Application is now activated. Kindly restart the application.",
                                        "Activated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Close();  // Close the form immediately after successful activation
                    }
                    else
                    {
                        MessageBox.Show("Invalid license key or device information.", "Activation Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error during activation: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Please enter a license key.", "Activation Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }
    }
}
