using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace TextSize
{
    public partial class PurgeForm : System.Windows.Forms.Form
    {
        private Document _doc;
        private List<TextNoteType> unusedTextNoteTypes;

        public PurgeForm(Document doc)
        {
            InitializeComponent();
            _doc = doc;
        }

        private void PurgeForm_Load(object sender, EventArgs e)
        {
            LoadUnusedTextStyles();
        }

        private void LoadUnusedTextStyles()
        {
            // Collect all text styles
            var allTextNoteTypes = new FilteredElementCollector(_doc)
                .OfClass(typeof(TextNoteType))
                .Cast<TextNoteType>()
                .ToList();

            // Collect used text styles
            var usedTextTypeIds = new FilteredElementCollector(_doc)
                .OfClass(typeof(TextNote))
                .Cast<TextNote>()
                .Select(tn => tn.GetTypeId())
                .Distinct()
                .ToList();

            // Filter unused text styles
            unusedTextNoteTypes = allTextNoteTypes
                .Where(tnt => !usedTextTypeIds.Contains(tnt.Id))
                .ToList(); 

            if (unusedTextNoteTypes.Count == 0)
            {
                MessageBox.Show("No unused text styles found.");
                return;
            }

            foreach (var tnt in unusedTextNoteTypes)
            {
                listBox_unused.Items.Add(tnt.Name);
            }
        }


        private void button_increase_Click_1(object sender, EventArgs e)
        {
            var selectedItems = listBox_unused.SelectedItems.Cast<string>().ToList();
            foreach (var item in selectedItems)
            {
                listBox_unused1.Items.Add(item);
            }
        }
        

        private void button_decrease_Click_1(object sender, EventArgs e)
        {
            var selectedItems = listBox_unused1.SelectedItems.Cast<string>().ToList();
            foreach (var item in selectedItems)
            {
                //listBox_unused.Items.Add(item);
                listBox_unused1.Items.Remove(item);
            }
        }
       
        private void button_purge_Click(object sender, EventArgs e)
        {
            button_purge.Click += (s, e1) =>
            {
                if (listBox_unused1.Items.Count == 0)
                {
                    MessageBox.Show("No text styles selected for purging.");
                    return;
                }

                var confirm = MessageBox.Show("Are you sure you want to purge the selected text styles?", "Confirm Purge", MessageBoxButtons.YesNo);
                if (confirm == DialogResult.No)
                    return;

                using (var t = new Transaction(_doc, "Purge Unused Text Styles"))
                {
                    t.Start();
                    List<ElementId> elementsToDelete = new List<ElementId>();

                    foreach (var styleName in listBox_unused1.Items.Cast<string>())
                    {
                        var tntToDelete = unusedTextNoteTypes.FirstOrDefault(tnt => tnt.Name == styleName);
                        if (tntToDelete != null && _doc.GetElement(tntToDelete.Id) != null)  // Ensure element exists
                        {
                            elementsToDelete.Add(tntToDelete.Id);
                        }
                    }

                    try
                    {
                        if (elementsToDelete.Count > 0)
                        {
                            _doc.Delete(elementsToDelete);
                        }
                        t.Commit();
                        MessageBox.Show("Purge completed.");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error during purge: {ex.Message}");
                        t.RollBack();
                    }
                }

                // Refresh UI after purge
                listBox_unused1.Items.Clear();
                
            };

        }

        private void listBox_unused_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}

