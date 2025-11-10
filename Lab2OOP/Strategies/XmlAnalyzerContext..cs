using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab2OOP.Strategies
{
    public class XmlAnalyzerContext
    {
        private AnalysisStrategy _strategy;

        // Встановлення конкретної Стратегії
        public void SetStrategy(AnalysisStrategy strategy)
        {
            _strategy = strategy;
        }

        // Виконання операції через обрану Стратегію
        public AnalysisResult ExecuteAnalysis(string xmlFilePath, string searchNodeName, string searchAttributeName, string searchAttributeValue, string keyword)
        {
            if (_strategy == null)
            {
                return new AnalysisResult { StrategyName = "None", Output = "Помилка: Стратегія аналізу не встановлена." };
            }
            return _strategy.Analyze(xmlFilePath, searchNodeName, searchAttributeName, searchAttributeValue, keyword);
        }
    }
}
