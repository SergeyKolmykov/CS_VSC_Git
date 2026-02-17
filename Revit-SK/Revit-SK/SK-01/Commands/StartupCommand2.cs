using Autodesk.Revit.Attributes;
using Autodesk.Revit.UI;
using Nice3point.Revit.Toolkit.External;

namespace SK_01.Commands2
{
    /// <summary>
    ///     External command entry point.
    /// </summary>
    [UsedImplicitly]
    [Transaction(TransactionMode.Manual)]
    public class StartupCommand2 : ExternalCommand
    {
        public override void Execute()
        {
            TaskDialog.Show(Document.Title, "Команда 2");
        }
    }
}
