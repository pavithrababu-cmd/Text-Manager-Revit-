using Autodesk.Revit.UI;
using Autodesk.Revit.DB;
using System;
using System.Linq;
using System.Windows.Forms;
using System.Collections.Generic;
using TextSize;
using System.Runtime.InteropServices;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB.Plumbing;

namespace TextSize 
{
    [Transaction(TransactionMode.Manual)]
    [Guid("DE330B1A-5A90-4E97-A06E-69880B104DAD")]
    public class PurgeTextSizesCommand : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            //App.CheckActivationStatus();

            //if (App.check)
            //{
                UIDocument uidoc = commandData.Application.ActiveUIDocument;
                Document doc = uidoc.Document;

                // Collect all text sizes (TextNoteTypes)
                var collector = new FilteredElementCollector(doc)
                    .OfClass(typeof(TextNoteType))
                    .Cast<TextNoteType>()
                    .ToList();

                TextChangesForm textChangesForm = new TextChangesForm(doc, collector);
                textChangesForm.ShowDialog();

            //}
            //else
            //{
            //    TaskDialog.Show("Activation Required", "Plugin not activated. Please activate to proceed.");
            //}

            //  App.i = 2;
            return Result.Succeeded;
        }
    }
}
