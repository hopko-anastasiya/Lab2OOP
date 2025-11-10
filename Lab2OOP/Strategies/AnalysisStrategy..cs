using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab2OOP.Strategies
{
    public class AnalysisResult
    {
        public string StrategyName { get; set; }
        public string Output { get; set; }
    }

    // Інтерфейс для всіх методів аналізу
    public interface AnalysisStrategy
    {
        // Метод аналізу
        AnalysisResult Analyze(string xmlFilePath, string searchNodeName, string searchAttributeName, string searchAttributeValue, string keyword);
    }
}
