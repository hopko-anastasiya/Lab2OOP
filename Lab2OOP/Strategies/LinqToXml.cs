using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Lab2OOP.Strategies
{
    public class LinqToXmlAnalysisStrategy : AnalysisStrategy
    {
        public AnalysisResult Analyze(string xmlFilePath, string searchNodeName, string searchAttributeName, string searchAttributeValue, string keyword)
        {
            var result = new StringBuilder();
            try
            {
                XDocument doc = XDocument.Load(xmlFilePath);

                // 1. Пошук за атрибутом (вибір користувача)
                var attributeSearch = doc.Descendants(searchNodeName)
                                         .Where(e => e.Attribute(searchAttributeName)?.Value == searchAttributeValue);

                result.AppendLine($"--- LINQ to XML: Пошук за атрибутом ({searchAttributeName}='{searchAttributeValue}') ---");
                if (attributeSearch.Any())
                {
                    foreach (var element in attributeSearch)
                    {
                        result.AppendLine($"Знайдено: {element.Attribute("title")?.Value ?? element.Name.LocalName}");
                    }
                }
                else
                {
                    result.AppendLine("Нічого не знайдено.");
                }

                result.AppendLine("\n--- LINQ to XML: Пошук за ключовим словом ---");
                // 2. Пошук за ключовим словом (у всіх елементах)
                var keywordSearch = doc.Descendants()
                                       .Where(e => e.Value.Contains(keyword) || e.Attributes().Any(a => a.Value.Contains(keyword)));

                if (keywordSearch.Any())
                {
                    foreach (var element in keywordSearch.Distinct())
                    {
                        result.AppendLine($"- Елемент <{element.Name.LocalName}> містить '{keyword}'");
                    }
                }
                else
                {
                    result.AppendLine("Ключове слово не знайдено.");
                }
            }
            catch (FileNotFoundException)
            {
                result.AppendLine("Помилка: Файл не знайдено.");
            }
            // ... інші обробки винятків

            return new AnalysisResult
            {
                StrategyName = "LINQ to XML",
                Output = result.ToString()
            };
        }
    }
}
