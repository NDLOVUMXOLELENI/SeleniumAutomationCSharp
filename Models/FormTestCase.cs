namespace SeleniumTests.Models
{
    public class FormTestCase
    {
        public string PageType { get; set; } = string.Empty;
        public string PageUrl { get; set; } = string.Empty;
        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? ExpectedOutputContains { get; set; }
    }
}
