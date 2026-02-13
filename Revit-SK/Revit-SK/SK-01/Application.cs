using Nice3point.Revit.Toolkit.External;
using SK_01.Commands;

namespace SK_01
{
    /// <summary>
    ///     Application entry point
    /// </summary>
    [UsedImplicitly]
    public class Application : ExternalApplication
    {
        public override void OnStartup()
        {
            CreateRibbon();
        }

        private void CreateRibbon()
        {
            var panel = Application.CreatePanel("Commands", "SK-01");

            panel.AddPushButton<StartupCommand>("Execute")
                .SetImage("/SK-01;component/Resources/Icons/RibbonIcon16.png")
                .SetLargeImage("/SK-01;component/Resources/Icons/RibbonIcon32.png");
        }
    }
}