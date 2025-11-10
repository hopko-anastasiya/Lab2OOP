using System.Collections.ObjectModel;
using System.Xml.Xsl;
using System.Xml;
using System.Text;
using Lab2OOP.Strategies;
using Microsoft.Maui;
using System.Xml.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.IO;
using System;
using System.Threading.Tasks;

namespace Lab2OOP
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly XmlAnalyzerContext _analyzerContext = new XmlAnalyzerContext();

        private const string TARGET_NODE_NAME = "Material";

        [ObservableProperty]
        private string xmlFilePath; // Зверніть увагу: приватне поле починається з малої літери

        // 2. Аналогічно для інших полів, які ви використовуєте
        [ObservableProperty]
        private string xslFilePath;

        [ObservableProperty]
        private string searchNodeName = "Material";

        [ObservableProperty]
        private string keyword;

        [ObservableProperty]
        private string outputText;

        [ObservableProperty]
        private ObservableCollection<string> availableAttributes = new();

        [ObservableProperty]
        private string selectedAttributeName;

        [ObservableProperty]
        private ObservableCollection<string> availableAttributeValues = new();

        [ObservableProperty]
        private string selectedAttributeValue;

        public MainViewModel()
        {
            // Ініціалізація, якщо потрібно
        }

        partial void OnSelectedAttributeNameChanged(string value)
        {
            if (!string.IsNullOrEmpty(value) && !string.IsNullOrEmpty(XmlFilePath))
            {
                // При зміні вибраного атрибута оновлюємо доступні значення
                LoadAvailableAttributeValues(XmlFilePath, value);
            }
        }

        partial void OnXmlFilePathChanged(string value)
        {
            // При зміні файлу завантажуємо доступні атрибути
            if (!string.IsNullOrEmpty(value) && File.Exists(value))
            {
                LoadAvailableAttributes(value);
            }
            else
            {
                AvailableAttributes.Clear();
                AvailableAttributeValues.Clear();
                SelectedAttributeName = null;
                SelectedAttributeValue = null;
            }
        }

        // --- Допоміжні методи для динамічного пошуку (Вимога 1) ---

        private void LoadAvailableAttributes(string xmlPath)
        {
            AvailableAttributes.Clear();
            AvailableAttributeValues.Clear();
            SelectedAttributeName = null;
            SelectedAttributeValue = null;

            try
            {
                XDocument doc = XDocument.Load(xmlPath);

                // Знаходимо всі вузли, по яких здійснюється пошук
                var targetNodes = doc.Descendants(SearchNodeName);

                // Збираємо унікальні імена атрибутів
                var uniqueAttrNames = targetNodes
                    .SelectMany(e => e.Attributes())
                    .Select(a => a.Name.LocalName)
                    .Distinct()
                    .OrderBy(n => n)
                    .ToList();

                foreach (var name in uniqueAttrNames)
                {
                    AvailableAttributes.Add(name);
                }
            }
            catch (Exception ex)
            {
                OutputText = $"Помилка завантаження атрибутів: {ex.Message}";
            }
        }

        private void LoadAvailableAttributeValues(string xmlPath, string attributeName)
        {
            AvailableAttributeValues.Clear();
            SelectedAttributeValue = null;

            try
            {
                XDocument doc = XDocument.Load(xmlPath);

                // Знаходимо всі унікальні значення обраного атрибута у цільових вузлах
                var uniqueAttrValues = doc.Descendants(SearchNodeName)
                    .Attributes(attributeName)
                    .Where(a => !string.IsNullOrEmpty(a.Value))
                    .Select(a => a.Value)
                    .Distinct()
                    .OrderBy(v => v)
                    .ToList();

                foreach (var value in uniqueAttrValues)
                {
                    AvailableAttributeValues.Add(value);
                }
            }
            catch (Exception ex)
            {
                OutputText = $"Помилка завантаження значень атрибутів: {ex.Message}";
            }
        }

        // --- Команди ---

        [RelayCommand]
        public async Task AnalyzeXmlAsync(string strategyType)
        {
            if (string.IsNullOrEmpty(XmlFilePath) || string.IsNullOrEmpty(SelectedAttributeName) || string.IsNullOrEmpty(SelectedAttributeValue))
            {
                OutputText = "Помилка: Оберіть XML файл, атрибут та його значення для пошуку.";
                return;
            }

            // Визначення конкретної Стратегії
            AnalysisStrategy strategy = strategyType switch
            {
                //"SAX" => new SaxAnalysisStrategy(),
                "DOM" => new DomAnalysisStrategy(),
                "LINQ" => new LinqToXmlAnalysisStrategy(),
                _ => null
            };

            if (strategy == null)
            {
                OutputText = "Помилка: Невідома стратегія аналізу.";
                return;
            }

            // Встановлення та виконання Стратегії
            _analyzerContext.SetStrategy(strategy);

            OutputText = $"Виконання аналізу: {strategyType}...";

            // Передача параметрів для пошуку (динамічний запит + ключове слово)
            var result = _analyzerContext.ExecuteAnalysis(
                XmlFilePath,
                TARGET_NODE_NAME,
                SelectedAttributeName,
                SelectedAttributeValue,
                Keyword ?? string.Empty // Забезпечення, що Keyword не null
            );

            OutputText = $"*** Результат аналізу за допомогою {result.StrategyName} ***\n\n{result.Output}";
        }

        [RelayCommand]
        public void TransformToHtml()
        {
            if (string.IsNullOrEmpty(XmlFilePath) || string.IsNullOrEmpty(XslFilePath))
            {
                OutputText = "Помилка: Оберіть XML та XSLT файли для трансформації.";
                return;
            }

            try
            {
                var xslt = new XslCompiledTransform();
                // Запобігання XSLT-атакам:
                var settings = new XsltSettings(enableScript: true, enableDocumentFunction: true);
                xslt.Load(XslFilePath, settings, new XmlUrlResolver());

                // Виконуємо трансформацію
                using var xmlReader = XmlReader.Create(XmlFilePath);
                using var htmlWriter = new StringWriter();

                // null для аргументів
                xslt.Transform(xmlReader, null, htmlWriter);

                // Зберігаємо результат
                string htmlContent = htmlWriter.ToString();
                string htmlFileName = Path.Combine(Path.GetDirectoryName(XmlFilePath), Path.GetFileNameWithoutExtension(XmlFilePath) + ".html");

                File.WriteAllText(htmlFileName, htmlContent, Encoding.UTF8);

                OutputText = $"Трансформація успішна. HTML-файл збережено:\n{htmlFileName}\n\nПочаток HTML-коду:\n{htmlContent.Substring(0, Math.Min(htmlContent.Length, 800))}...";
            }
            catch (Exception ex)
            {
                OutputText = $"Помилка трансформації: {ex.Message}";
            }
        }

        [RelayCommand]
        public void Clear() // Вимога 3: Кнопка Clear
        {
            OutputText = string.Empty;
            Keyword = string.Empty;
            // Не очищуємо шляхи до файлів, але скидаємо параметри пошуку
            SelectedAttributeName = null;
            SelectedAttributeValue = null;
            AvailableAttributeValues.Clear();

            // Запускаємо LoadAvailableAttributes, щоб відновити список атрибутів, якщо файл обрано
            if (!string.IsNullOrEmpty(XmlFilePath))
            {
                LoadAvailableAttributes(XmlFilePath);
            }
        }

        [RelayCommand]
        private async Task SelectXmlFile()
        {
            var xmlFileTypes = new FilePickerFileType(
        new Dictionary<DevicePlatform, IEnumerable<string>>
        {
            // Використовуйте DevicePlatform.UWP для Windows та Mobile/Mac
            { DevicePlatform.WinUI, new[] { ".xml" } },
            { DevicePlatform.Android, new[] { "text/xml" } },
            { DevicePlatform.iOS, new[] { "public.xml" } },
            // Якщо потрібна універсальність, можна спробувати просто опустити цей рівень:
        });

            var options = new PickOptions
            {
                // ПРОСТЕ ВИРІШЕННЯ: Використовуйте FilePickerFileType.New
                FileTypes = new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>>
        {
            { DevicePlatform.WinUI, new[] { ".xml" } },
            { DevicePlatform.Android, new[] { "text/xml" } },
            { DevicePlatform.iOS, new[] { "public.xml" } },
            { DevicePlatform.MacCatalyst, new[] { "public.xml" } }
        }),

                // АБО ЯКЩО ВАМ ПОТРІБЕН ПРОСТИЙ СПИСОК РОЗШИРЕНЬ (якщо не потрібні MIME типи):
                // FileTypes = new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>>
                // {
                //     { DevicePlatform.WinUI, new[] { ".xml" } },
                //     { DevicePlatform.Android, new[] { ".xml" } },
                //     // ... і так далі для всіх платформ
                // }),

                // Title = "Оберіть XML Файл"
            };

            var result = await FilePicker.Default.PickAsync(options);

            if (result != null)
            {
                XmlFilePath = result.FullPath;
            }
        }

        [RelayCommand]
        private async Task SelectXslFile()
        {
            var customFileType = new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>>
    {
        { DevicePlatform.WinUI, new[] { ".xsl", ".xslt" } },
        { DevicePlatform.MacCatalyst, new[] { ".xsl", ".xslt" } },
        { DevicePlatform.Android, new[] { "text/xml", "application/xml" } },
        { DevicePlatform.iOS, new[] { "public.xml" } }
    });

            var options = new PickOptions
            {
                FileTypes = customFileType
            };

            var result = await FilePicker.Default.PickAsync(options);

            if (result != null)
            {
                XslFilePath = result.FullPath;
            }
        }
    }
}