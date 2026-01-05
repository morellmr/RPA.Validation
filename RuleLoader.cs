using Json.Schema;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace RPA.Validation
{
    public class RuleLoader
    {
        private static IEnumerable<string> CollectErrors(EvaluationResults result)
        {
            var errors = new List<string>();
            
            if (result.Errors != null && result.Errors.Any())
            {
                errors.AddRange(result.Errors.Select(e => $"{result.InstanceLocation}: {e.Value}"));
            }
            
            foreach (var detail in result.Details)
            {
                errors.AddRange(CollectErrors(detail));
            }
            
            return errors;
        }
        
        public static List<ExcelValidationRule> LoadAndValidate(string jsonRules, string schemaPath)
        {
            var schemaText = File.ReadAllText(schemaPath);
            
            var json = JsonDocument.Parse(jsonRules);
            var schema = JsonSchema.FromText(schemaText);
            
            var result = schema.Evaluate(json.RootElement, new EvaluationOptions{ OutputFormat = OutputFormat.List });
            
            if (!result.IsValid)
            {
                var allErrors = CollectErrors(result).ToList();                
                throw new Exception("JSON validation failed: " + string.Join("\n", allErrors));
            }
            
            return JsonSerializer.Deserialize<List<ExcelValidationRule>>(jsonRules)!;
        }
    }
}