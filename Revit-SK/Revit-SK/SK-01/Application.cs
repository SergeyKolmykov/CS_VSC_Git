using Nice3point.Revit.Toolkit.External;
using SK_01.Commands1;
using SK_01.Commands2;
using SK_01.RevitVoiceCommands1;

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
            Console.WriteLine("VS: плагин запущен в Ревит!");
            //File.AppendAllText(@"C:\log.txt", сообщение);

            CreateRibbon();
        }

        private void CreateRibbon()
        {
            var panel = Application.CreatePanel("Commands", "SK-автоматизация");

            panel.AddPushButton<StartupCommand>("Execute")
                .SetImage("/SK-01;component/Resources/Icons/RibbonIcon16.png")
                .SetLargeImage("/SK-01;component/Resources/Icons/RibbonIcon32.png");

            panel.AddPushButton<StartupCommand2>("Выполни2")
                .SetImage("/SK-01;component/Resources/Icons/RibbonIcon16.png")
                .SetLargeImage("/SK-01;component/Resources/Icons/RibbonIcon32.png");

            panel.AddPushButton<VoiceCommandPlugin>("ГолосRevit")
                .SetImage("/SK-01;component/Resources/Icons/RibbonIcon16.png")
                .SetLargeImage("/SK-01;component/Resources/Icons/RibbonIcon32.png");
        }
    }
}

