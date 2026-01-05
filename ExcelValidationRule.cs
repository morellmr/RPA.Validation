namespace RPA.Validation
{
    public class ExcelValidationRule
    {
        public string Match { get; set; }
        public string Sheet { get; set; }
        public string Cell { get; set; }
        public string Value { get; set; }
        public string? Description { get; set; }
    }
}