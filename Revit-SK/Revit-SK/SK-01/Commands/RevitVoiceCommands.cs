using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Nice3point.Revit.Toolkit.External;
using System;
using System.Speech.Recognition;
using System.Speech.Synthesis;

//namespace SK_01.RevitVoiceCommands1
//{
//    [Transaction(TransactionMode.Manual)]
//      public class VoiceCommandPlugin : IExternalCommand
//    {
//        private static SpeechRecognitionEngine recognizer;
//        private static SpeechSynthesizer synthesizer;
//        private static UIApplication uiApp;

//        public Result Execute(
//            ExternalCommandData commandData,
//            ref string message,
//            ElementSet elements)
//        {
//            uiApp = commandData.Application;

//            // Инициализация распознавания речи
//            //InitializeSpeechRecognition();

//            // Приветственное сообщение
//            synthesizer = new SpeechSynthesizer();
//            //synthesizer.SpeakAsync("Голосовое управление Revit активировано");
//            synthesizer.SpeakAsync("Hello Sergey");

//            return Result.Succeeded;
//        }

//        private void InitializeSpeechRecognition()
//        {
//            recognizer = new SpeechRecognitionEngine();

//            // Создание грамматики команд
//            var commands = new Choices();
//            commands.Add("создать стену");
//            commands.Add("создать окно");
//            commands.Add("создать дверь");
//            commands.Add("сохранить проект");
//            commands.Add("печать");
//            commands.Add("следующий вид");
//            commands.Add("предыдущий вид");
//            commands.Add("зуммировать");
//            commands.Add("удалить");
//            commands.Add("отменить");

//            var grammarBuilder = new GrammarBuilder(commands);
//            grammarBuilder.Culture = new System.Globalization.CultureInfo("ru-RU");

//            var grammar = new Grammar(grammarBuilder);
//            recognizer.LoadGrammar(grammar);

//            recognizer.SpeechRecognized += OnSpeechRecognized;
//            recognizer.SetInputToDefaultAudioDevice();
//            recognizer.RecognizeAsync(RecognizeMode.Multiple);
//        }

//        private void OnSpeechRecognized(object sender, SpeechRecognizedEventArgs e)
//        {
//            string command = e.Result.Text;
//            float confidence = e.Result.Confidence;

//            // Проверяем достоверность распознавания
//            if (confidence < 0.7) return;

//            // Выполняем команду
//            switch (command)
//            {
//                case "создать стену":
//                    CreateWall();
//                    break;
//                case "сохранить проект":
//                    SaveProject();
//                    break;
//                case "отменить":
//                    UndoCommand();
//                    break;
//            }
//        }

//        private void CreateWall()
//        {
//            // Запрос параметров у пользователя
//            synthesizer.SpeakAsync("Укажите начальную и конечную точки стены");

//            // Здесь логика создания стены
//            // Требуется запуск транзакции
//        }

//        private void SaveProject()
//        {
//            uiApp.ActiveUIDocument.Document.Save();
//            synthesizer.SpeakAsync("Проект сохранен");
//        }

//        private void UndoCommand()
//        {
//            // Отмена последнего действия
//        }
//    }
//}

namespace SK_01.RevitVoiceCommands1
{
    [UsedImplicitly]
    [Transaction(TransactionMode.Manual)]
    public class VoiceCommandPlugin : ExternalCommand
    {
        private static SpeechRecognitionEngine recognizer;
        private static SpeechSynthesizer synthesizer;
        private static bool isWarmedUp = false; // Флаг, чтобы разогреть только 1 раз

        public override void Execute()
        {
            //TaskDialog.Show("VoiceCommandPlugin", "Начало выполнения голосового кода");
            // Это ваш метод, который вызывается командой
            // Например, он запускает распознавание
            InitializeVoiceCommands();
        }

        private void InitializeVoiceCommands()
        {
            //TaskDialog.Show("InitializeVoiceCommands", "До условий If");
            if (recognizer == null)
            {
                //TaskDialog.Show("InitializeVoiceCommands", "Инициализация голосовых команд");
                recognizer = new SpeechRecognitionEngine();
                synthesizer = new SpeechSynthesizer();

                // *** ВАЖНО: Разогреваем синтезатор сразу после создания ***
                WarmUpSynthesizer();

                // ... остальная настройка recognizer (грамматика, события)
                SetupGrammar();

                recognizer.SpeechRecognized += OnSpeechRecognized;
                recognizer.SetInputToDefaultAudioDevice();
                recognizer.RecognizeAsync(RecognizeMode.Multiple);
            }
        }

        private void WarmUpSynthesizer()
        {
            if (isWarmedUp) return;

            try
            {
                // Асинхронно произносим очень короткий звук.
                // Лучше всего использовать паузу или пустую фразу.
                // SpeakAsync не блокирует поток, что идеально.
                //synthesizer.SpeakAsync(""); // Попытка произнести пустоту

                // Или еще лучше - произнести тихий, короткий звук.
                synthesizer.SpeakAsync("..."); // Троеточие звучит как пауза

                isWarmedUp = true;
            }
            catch (Exception ex)
            {
                // Логируем ошибку, но не падаем
                TaskDialog.Show("WarmUp", $"Ошибка разогрева: {ex.Message}");
            }
        }

        private void OnSpeechRecognized(object sender, SpeechRecognizedEventArgs e)
        {
            string command = e.Result.Text;
            float confidence = e.Result.Confidence;

            if (confidence < 0.7) return;
            
            // Когда распознали команду - теперь говорим
            switch (command)
            {
                case "Temp":
                    // Теперь этот SpeakAsync сработает быстро, так как движок уже "горячий"
                    synthesizer.SpeakAsync("Hello Sergey");
                    break;
                    // ... другие команды
            }
        }

        private void SetupGrammar()
        {
            // Здесь код создания грамматики из примера
            var commands = new Choices();
            commands.Add("Temp");
            // ... остальные команды
            var grammarBuilder = new GrammarBuilder(commands);
            var grammar = new Grammar(grammarBuilder);
            recognizer.LoadGrammar(grammar);
        }
    }
}