using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace TextSize
{
    public partial class TextViewForm : System.Windows.Forms.Form
    {
        private readonly Document _doc;
        //private TextBox 
       // private Button loadButton;

        public TextViewForm(Document doc)
        {
            InitializeComponent();
            _doc = doc;
            
        }

        

        private void LoadButton_Click(object sender, EventArgs e)
        {
            LoadTextNoteData();
        }

        private void LoadTextNoteData()
        {
            textBox.Clear();

            // Collect all views (only those that are printable or relevant)
            var views = new FilteredElementCollector(_doc)
                .OfClass(typeof(Autodesk.Revit.DB.View))
                .Cast<Autodesk.Revit.DB.View>()
                .Where(v => !v.IsTemplate && v.ViewType != ViewType.Schedule)
                .ToList();

            var viewTextTypeUsage = new Dictionary<string, List<string>>();

            foreach (var view in views)
            {
                var textNotes = new FilteredElementCollector(_doc, view.Id)
                    .OfClass(typeof(TextNote))
                    .Cast<TextNote>()
                    .ToList();

                var usedTypes = textNotes
                    .Select(tn => tn.TextNoteType.Name)
                    .Distinct()
                    .ToList();

                if (usedTypes.Any())
                {
                    viewTextTypeUsage[view.Name] = usedTypes;
                }
            }

            if (viewTextTypeUsage.Count == 0)
            {
                textBox.Text = "No text notes found in any view.";
                return;
            }

            foreach (var kvp in viewTextTypeUsage)
            {
                textBox.AppendText($"View: {kvp.Key}\r\n");
                foreach (var tt in kvp.Value)
                {
                    textBox.AppendText($"    - {tt}\r\n");
                }
                textBox.AppendText("\r\n");
            }
        }

        private void TextViewForm_Load(object sender, EventArgs e)
        {
            // Collect all views (only those that are printable or relevant)
            var views = new FilteredElementCollector(_doc)
                .OfClass(typeof(Autodesk.Revit.DB.View))
                .Cast<Autodesk.Revit.DB.View>()
                .Where(v => !v.IsTemplate && v.ViewType != ViewType.Schedule)
                .ToList();

            var viewTextTypeUsage = new Dictionary<string, List<string>>();

            foreach (var view in views)
            {
                var textNotes = new FilteredElementCollector(_doc, view.Id)
                    .OfClass(typeof(TextNote))
                    .Cast<TextNote>()
                    .ToList();

                var usedTypes = textNotes
                    .Select(tn => tn.TextNoteType.Name)
                    .Distinct()
                    .ToList();

                if (usedTypes.Any())
                {
                    viewTextTypeUsage[view.Name] = usedTypes;
                }
            }

            if (viewTextTypeUsage.Count == 0)
            {
                MessageBox.Show("No text notes found in any view.");
                return;
            }

            // Populate your existing TreeView control (assuming you have a TreeView named 'treeView')
            treeView1.Nodes.Clear(); // Clear any existing nodes

            foreach (var kvp in viewTextTypeUsage)
            {
                var viewNode = new TreeNode(kvp.Key); // Parent node for the view name
                foreach (var textType in kvp.Value)
                {
                    viewNode.Nodes.Add(new TreeNode(textType)); // Child nodes for text types
                }
                treeView1.Nodes.Add(viewNode); // Add parent node to TreeView
            }

            // Optionally expand all nodes for better visibility
            treeView1.ExpandAll();
        }
    }
}
