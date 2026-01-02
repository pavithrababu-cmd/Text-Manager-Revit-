using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using RevitView = Autodesk.Revit.DB.View;


namespace TextSize
{
    public partial class TextChangesForm : System.Windows.Forms.Form
    {
        private readonly Document _doc;
        private readonly UIDocument _uidoc;
        private readonly List<TextNoteType> _textTypes;
        private List<TextNoteType> _textTypes1 = new List<TextNoteType>();

        public TextChangesForm(Document doc, List<TextNoteType> textTypes)
        {
            InitializeComponent();
            _doc = doc;
            _uidoc = new UIDocument(doc);
            _textTypes = textTypes;
            
            //Add text size display in both dropdowns
            foreach (var t in _textTypes)
            {
                string displayName = $"{t.Name} (Size: {Math.Round(t.get_Parameter(BuiltInParameter.TEXT_SIZE).AsDouble() * 304.8, 2)} mm)";
                //_comboPurge.Items.Add(displayName);
                //_comboHighlight.Items.Add(displayName);
                comboBox_highlight.Items.Add(displayName);
            }
        }

        private void PurgeTextSizeForm_Load(object sender, EventArgs e)
        {
            // Clear combo box if needed
            comboBox_highlight.Items.Clear();




            // Get all text note types in the project
            var collector = new FilteredElementCollector(_doc)
                .OfClass(typeof(TextNoteType))
                .Cast<TextNoteType>()
                .OrderBy(t => t.get_Parameter(BuiltInParameter.TEXT_SIZE).AsDouble())
                .ToList();

            _textTypes1 = collector;

            // Populate combo box
            foreach (var type in _textTypes)
            {
                double textSizeFeet = type.get_Parameter(BuiltInParameter.TEXT_SIZE).AsDouble();
                double textSizeMM = UnitUtils.ConvertFromInternalUnits(textSizeFeet, UnitTypeId.Millimeters);
                comboBox_highlight.Items.Add($"{type.Name} - {textSizeMM:F1} mm");
            }
        }

        private void ShowUnusedTextNoteTypesPurgeForm()
        {
            // Step 1: Collect all text styles
            var allTextNoteTypes = new FilteredElementCollector(_doc)
                .OfClass(typeof(TextNoteType))
                .Cast<TextNoteType>()
                .ToList();

            // Step 2: Collect used text styles
            var usedTextTypeIds = new FilteredElementCollector(_doc)
                .OfClass(typeof(TextNote))
                .Cast<TextNote>()
                .Select(tn => tn.GetTypeId())
                .Distinct()
                .ToList();

            // Step 3: Filter unused text styles
            var unusedTextNoteTypes = allTextNoteTypes
                .Where(tnt => !usedTextTypeIds.Contains(tnt.Id))
                .ToList();

            if (unusedTextNoteTypes.Count == 0)
            {
                MessageBox.Show("No unused text styles found.");
                return;
            }

           

            foreach (var tnt in unusedTextNoteTypes)
            {
                string displayName = tnt.Name;
                //listBoxUnused.Items.Add(displayName);
            }

        }
        private void lbl_highlight_Click(object sender, EventArgs e)
        {

        }

        private void label_replace_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button_text_per_view_Click(object sender, EventArgs e)
        {
            TextViewForm viewForm = new TextViewForm(_doc);
            viewForm.ShowDialog();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        //Original Highlight Button
        private void button_Highlight_Click(object sender, EventArgs e)
        {
            int index = comboBox_highlight.SelectedIndex;
            if (index < 0 || index >= _textTypes.Count)
            {
                MessageBox.Show("Please select a text size to highlight.");
                return;
            }

            var selectedTextType = _textTypes[index];

            var textNotes = new FilteredElementCollector(_doc, _doc.ActiveView.Id)
                            .OfClass(typeof(TextNote))
                            .Cast<TextNote>()
                            .Where(tn => tn.TextNoteType.Id == selectedTextType.Id)
                            .Select(tn => tn.Id)
                            .ToList();

            if (textNotes.Count == 0)
            {
                MessageBox.Show("No text notes found using this text size in the current view.");
                return;
            }

            _uidoc.Selection.SetElementIds(textNotes);
            MessageBox.Show("Highlighted all text notes using this text size in the current view.");
        }


        //Orignal ReplaceText
        private void button_replace_Click(object sender, EventArgs e)
        {
            ReplaceTextForm ReplaceForm = new ReplaceTextForm(_doc);
            ReplaceForm.ShowDialog();
        }

        //Open new purge form
        private void button_purge_Click(object sender, EventArgs e)
        {
            PurgeForm purgeForm = new PurgeForm(_doc);
            purgeForm.ShowDialog();
            purgeForm.Close();
        }

        private void highlight_description_Click(object sender, EventArgs e)
        {

        }
    }

}