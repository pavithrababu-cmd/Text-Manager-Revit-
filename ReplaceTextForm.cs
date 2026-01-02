using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;  // This is for System.Windows.Forms.Form
using Autodesk.Revit.DB;  // For Revit DB classes
using Autodesk.Revit.UI;
using Autodesk.Revit.DB;
using MongoDB.Bson;// For Revit UI classes

namespace TextSize
{
    public partial class ReplaceTextForm : System.Windows.Forms.Form  // Use fully qualified name here
    {
        private readonly Document _doc;

        public ReplaceTextForm(Document doc)
        {
            InitializeComponent();
            _doc = doc;
        }

        private void ReplaceTextSizeTypesForm_Load(object sender, EventArgs e)
        {
            PopulateUsedTextTypes();
            PopulateAllTextTypes();
        }

        private void PopulateUsedTextTypes()
        {
            var allTextNoteTypes = new FilteredElementCollector(_doc)
                .OfClass(typeof(TextNoteType))
                .Cast<TextNoteType>()
                .ToList();

            var usedTextTypeIds = new FilteredElementCollector(_doc)
                .OfClass(typeof(TextNote))
                .Cast<TextNote>()
                .Select(tn => tn.TextNoteType.Id)
                .Distinct()
                .ToList();


            var usedTextTypes = allTextNoteTypes.Where(tt => usedTextTypeIds.Contains(tt.Id)).ToList();

            // All text styles (including unused)
            var availableTextTypes = allTextNoteTypes;


            checkedListBox1.Items.AddRange(usedTextTypes.Select(tt => $"{tt.Name} (Id: {tt.Id})").ToArray());

           
        }

        private void PopulateAllTextTypes()
        {


            // Collect all text note types in the project
            var allTextTypes = new FilteredElementCollector(_doc)
                .OfClass(typeof(TextNoteType))
                .Cast<TextNoteType>()
                .ToList();

            // Find used text types (those applied in existing text notes)
            var usedTextTypeIds = new FilteredElementCollector(_doc)
                .OfClass(typeof(TextNote))
                .Cast<TextNote>()
                .Select(tn => tn.TextNoteType.Id)
                .Distinct()
                .ToList();

            // Used text styles
            var usedTextTypes = allTextTypes.Where(tt => usedTextTypeIds.Contains(tt.Id)).ToList();

            // All text styles (including unused)
            var availableTextTypes = allTextTypes;

            listBox1.Items.AddRange(allTextTypes.Select(tt => $"{tt.Name} (Id: {tt.Id})").ToArray());


        }



        //You have to  write the Function below method
        //private void button_replace_Click(object sender, EventArgs e)
        //{
        //        if (checkedListBox1.CheckedItems.Count == 0 || listBox1.SelectedItem == null)
        //        {
        //            System.Windows.Forms.MessageBox.Show("Please select at least one source text size and a target text size.");
        //            return;
        //        }

        //        // Extract target Id
        //        string allItem = listBox1.SelectedItem.ToString();
        //        int targetId = int.Parse(allItem.Substring(allItem.LastIndexOf("Id: ") + 4).TrimEnd(')'));

        //        List<int> sourceIds = new List<int>();
        //        foreach (var item in checkedListBox1.CheckedItems)
        //        {
        //            string usedItem = item.ToString();
        //            int sourceId = int.Parse(usedItem.Substring(usedItem.LastIndexOf("Id: ") + 4).TrimEnd(')'));
        //            sourceIds.Add(sourceId);
        //        }

        //        if (sourceIds.Contains(targetId))
        //        {
        //            System.Windows.Forms.MessageBox.Show("Target text size cannot be the same as the selected source text sizes.");
        //            return;
        //        }

        //        // Replace text notes
        //        using (Transaction trans = new Transaction(_doc, "Replace Text Sizes"))
        //        {
        //            trans.Start();

        //        var textNotes = new FilteredElementCollector(_doc)
        //            .OfClass(typeof(TextNote))
        //            .Cast<TextNote>()
        //            .Where(tn => sourceIds.Contains((tn.GetTypeId())
        //            .ToList();


        //        foreach (var textNote in textNotes)
        //            {
        //                textNote.ChangeTypeId(new ElementId(targetId));
        //            }

        //            trans.Commit();
        //        }

        //        System.Windows.Forms.MessageBox.Show("Selected text sizes replaced successfully!");

        //        //Copy the functions above 
        //        this.Close();
        //}


        private void button_replace_Click(object sender, EventArgs e)
        {
            if (checkedListBox1.CheckedItems.Count == 0 || listBox1.SelectedItem == null)
            {
                System.Windows.Forms.MessageBox.Show("Please select at least one source text size and a target text size.");
                return;
            }

            // Extract target Id
            string allItem = listBox1.SelectedItem.ToString();
            int targetId = int.Parse(allItem.Substring(allItem.LastIndexOf("Id: ") + 4).TrimEnd(')'));

            List<int> sourceIds = new List<int>();
            foreach (var item in checkedListBox1.CheckedItems)
            {
                string usedItem = item.ToString();
                int sourceId = int.Parse(usedItem.Substring(usedItem.LastIndexOf("Id: ") + 4).TrimEnd(')'));
                sourceIds.Add(sourceId);
            }

            if (sourceIds.Contains(targetId))
            {
                System.Windows.Forms.MessageBox.Show("Target text size cannot be the same as the selected source text sizes.");
                return;
            }

            // Replace text notes
            using (Transaction trans = new Transaction(_doc, "Replace Text Sizes"))
            {
                trans.Start();

                var textNotes = new FilteredElementCollector(_doc)
                    .OfClass(typeof(TextNote))
                    .Cast<TextNote>()
                    .Where(tn => sourceIds.Contains((int)tn.GetTypeId().Value))
                    .ToList(); 

                foreach (var textNote in textNotes)
                {
                    textNote.ChangeTypeId(new ElementId(targetId));
                }

                trans.Commit();
            }

            System.Windows.Forms.MessageBox.Show("Selected text sizes replaced successfully!");
            this.Close();
        }

    }
}

