using Autodesk.Revit.Attributes;
using Autodesk.Revit.UI;
using Nice3point.Revit.Toolkit.External;

using System;
using System.Speech.Recognition;
using System.Speech.Synthesis;
//using Autodesk.Revit.UI;
using Autodesk.Revit.DB;
//using Autodesk.Revit.Attributes;

namespace SK_01.Commands
{
    /// <summary>
    ///     External command entry point.
    /// </summary>
    [UsedImplicitly]
    [Transaction(TransactionMode.Manual)]
    public class StartupCommand : ExternalCommand
    {
        public override void Execute()
        {
            TaskDialog.Show(Document.Title, "SK-01");
        }
    }
}