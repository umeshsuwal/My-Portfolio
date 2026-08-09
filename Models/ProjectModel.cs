namespace MyPortfolio.Models
{
    public class ProjectModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;

        // Shown as pill tags on the Projects list card
        public List<string> Tags { get; set; } = new();

        // Shown on the Details page
        public string Frameworks { get; set; } = string.Empty;
        public string Tech { get; set; } = string.Empty;
        public string ProjectType { get; set; } = string.Empty;
        public string? WebsiteUrl { get; set; }
        public string? RepoUrl { get; set; }

        // Set true on exactly one project to feature it on the Home page
        public bool IsFeatured { get; set; }
    }
}