using System.Collections.Generic;
using MyPortfolio.Models;

namespace MyPortfolio.Data
{
    public static class ProjectData
    {
        public static readonly List<ProjectModel> All = new()
        {
            new ProjectModel
            {
                Id = 1,
                Title = "Dictionary App",
                Description = "An English dictionary app that looks up word meanings and lets you save favorites for quick reference.",
                ImageUrl = "/img/projects/dictionary.png",
                Tags = new() { "React", "Tailwind", "Dictionary API" },
                Frameworks = "React, Tailwind CSS",
                Tech = "Vite + Dictionary API",
                ProjectType = "Dictionary App, English Dictionary",
                WebsiteUrl = "https://dictionary-app-english.netlify.app",
                RepoUrl = "https://github.com/umeshsuwal/Dictionary-App",
                IsFeatured = false
            },
            new ProjectModel
            {
                Id = 2,
                Title = "Calculatoria",
                Description = "A calculator app with unit converter and currency converter features.",
                ImageUrl = "/img/projects/calculatoria.png",
                Tags = new() { "React", "Tailwind" },
                Frameworks = "React, Tailwind CSS",
                Tech = "Vite",
                ProjectType = "Calculator App, Utility Tool",
                WebsiteUrl = "https://calculatoria.vercel.app",
                RepoUrl = "https://github.com/umeshsuwal/Calculatoria",
                IsFeatured = false
            },
            new ProjectModel
            {
                Id = 3,
                Title = "Word Bomb Game",
                Description = "A real-time multiplayer word-chain game with AI mode — play in live rooms with friends.",
                ImageUrl = "/img/projects/wordGame.png",
                Tags = new() { "NextJS", "TypeScript", "Tailwind", "Socket.io", "Firebase", "Dictionary API" },
                Frameworks = "NextJS, Tailwind CSS, Socket.io, Firebase",
                Tech = "Next.js + Socket.io + Firebase + TypeScript",
                ProjectType = "Real-time Multiplayer Word Game, AI Practice Tool",
                WebsiteUrl = "https://word-bomb-game.vercel.app",
                RepoUrl = "https://github.com/umeshsuwal/word-game",
                IsFeatured = true
            },
            new ProjectModel
            {
                Id = 4,
                Title = "Portfolio Website",
                Description = "This very website — built with ASP.NET Core MVC and Razor.",
                ImageUrl = "/img/projects/portfolio.png",
                Tags = new() { "C#", "ASP.NET Core", "Bootstrap" },
                Frameworks = "ASP.NET Core MVC, Bootstrap",
                Tech = "Razor Views + Bootstrap Icons",
                ProjectType = "Portfolio Website",
                WebsiteUrl = null,
                RepoUrl = "https://github.com/yourusername/portfolio",
                IsFeatured = false
            }
        };
    }
}
