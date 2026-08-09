using System;
using System.Collections.Generic;
using MyPortfolio.Models;

namespace MyPortfolio.Data
{
    public static class BlogData
    {
        public static readonly List<BlogPostModel> All = new()
        {
            new BlogPostModel
            {
                Id = 1,
                Title = "Why I Chose Bento Grid Design for My .NET Portfolio",
                Summary = "How a late-night Dribbble and Pinterest scroll turned into the layout for my " +
                          "student portfolio, and why bento grid ended up being the perfect fit.",
                Content = "<p>I'll be honest, this wasn't some deep, calculated UX decision. It started with me " +
                          "doom-scrolling Dribbble and Pinterest at 1 AM, and I kept stopping on the same kind " +
                          "of layout: little boxes of content, different sizes, snapped together like a puzzle. " +
                          "It's called <strong>bento grid design</strong>, named after the Japanese lunch box " +
                          "where every item gets its own neat little compartment. I thought it looked really " +
                          "cool, and I couldn't stop thinking about how good my own portfolio would look built " +
                          "that way. So I built it. Here's the story of why it stuck.</p>" +

                          "<h3>It started with 'wait, this looks sick'</h3>" +
                          "<p>No shame in admitting it, as a frontend dev, I'm a sucker for good visual design, " +
                          "and bento grids just hit different. The mix of big and small cards, the clean gaps " +
                          "between them, the way everything feels intentional even when it's asymmetric, it " +
                          "scratched an itch that a boring one-column layout never did. Half my inspiration " +
                          "board is just screenshots of bento portfolios I saved thinking 'I want mine to feel " +
                          "like that.'</p>" +

                          "<h3>As a student, my portfolio isn't huge — and bento grid hides that well</h3>" +
                          "<p>You've got a handful of class projects, maybe one or two personal projects you're " +
                          "proud of, a couple certifications, your GitHub, maybe a hackathon. A traditional " +
                          "layout makes that feel thin, long sections with not much to say in each one. Bento " +
                          "grid flips that. Instead of empty-feeling sections, you get a compact grid where " +
                          "every piece of content, no matter how small, still looks like it belongs.</p>" +

                          "<h3>It's basically a playground for frontend skills</h3>" +
                          "<p>My portfolio is also kind of my resume for CSS skills specifically. Bento grid " +
                          "gave me an actual reason to get deep into:</p>" +
                          "<ul>" +
                          "<li>grid-template-areas and grid-template-columns for the asymmetric layout</li>" +
                          "<li>Hover states and subtle transitions on each card</li>" +
                          "<li>Responsive breakpoints</li>" +
                          "<li>Little details like rounded corners and soft shadows</li>" +
                          "</ul>" +
                          "<p>It didn't feel like building a portfolio, it felt like a fun side project where " +
                          "the portfolio was just the excuse.</p>" +

                          "<h3>The not-so-fun parts</h3>" +
                          "<p>Mobile responsiveness was genuinely annoying, empty cards look bad if a section " +
                          "doesn't have enough content, and it's easy to over-decorate if every card has a " +
                          "different gradient just for the sake of it.</p>" +

                          "<p>At the end of the day, I chose bento grid design because it looked cool, I was " +
                          "inspired by what I saw on Dribbble and Pinterest, and it turned out to genuinely fit " +
                          "where I am as a student and frontend dev, still building my portfolio one project " +
                          "and one card at a time.</p>",
                ImageUrl = "/img/blog/bentogrid.png",
                PublishedOn = new DateTime(2026, 3, 12),
                Tags = new() { "Design", "CSS", "Frontend", "Portfolio" }
            },
            new BlogPostModel
            {
                Id = 2,
                Title = "The Project That Made Me Want to Quit CS (And Why I Didn't)",
                Summary = "There was a project that nearly broke me. Here's what happened, and why " +
                          "I stuck around anyway.",
                Content = "<p>There's always one project. For me, it was the one where nothing worked, " +
                          "nothing made sense, and I genuinely sat there at 2 AM asking myself why I picked " +
                          "this major in the first place. I'm not going to pretend it was some minor " +
                          "inconvenience, it wrecked my confidence for a solid week.</p>" +

                          "<h3>What actually happened</h3>" +
                          "<p>I was building something that should have been simple, and it just refused to " +
                          "cooperate. Every fix created two new bugs. I'd close my laptop, come back the next " +
                          "day, and somehow it was worse. At some point I stopped debugging code and started " +
                          "debugging whether I even wanted to keep doing this.</p>" +

                          "<h3>The low point</h3>" +
                          "<p>I remember staring at an error message that made zero sense, googling it, finding " +
                          "nothing useful, and just closing the lid. Not dramatically, just quietly done for the " +
                          "night. That happened more than once. I started wondering if the people around me who " +
                          "seemed to 'get it' just had something I didn't.</p>" +
        
                          "<h3>What actually changed</h3>" +
                          "<p>Eventually the bug wasn't even the thing that fixed itself, I was. I stepped away, " +
                          "came back with a clearer head, and fixed something small. Not the whole project, just " +
                          "one tiny piece. That was enough. It reminded me that I didn't actually hate coding, I " +
                          "hated feeling stuck, and those are two very different things.</p>" +

                          "<h3>Why I didn't quit</h3>" +
                          "<p>Honestly? Stubbornness, mostly. But also the realization that every dev I looked " +
                          "up to had a version of this same story. Nobody skips the part where it feels " +
                          "impossible. I just hadn't gotten far enough yet to know that.</p>" +

                          "<p>If you're in your own version of this right now, I'm not going to tell you it gets " +
                          "easy. It doesn't, not really. But the moments where something finally clicks make the " +
                          "rest of it worth it, and those moments come more often than the bad nights make it " +
                          "feel like they will.</p>",
                ImageUrl = "/img/blog/quitcs.png",
                PublishedOn = new DateTime(2026, 4, 2),
                Tags = new() { "Student Life", "Personal", "CS" }
            },
            new BlogPostModel
            {
                Id = 3,
                Title = "The Moment I Realized I Actually Like Frontend Dev",
                Summary = "I didn't set out to fall for frontend. It kind of just happened, one small " +
                          "moment at a time.",
                Content = "<p>I didn't walk into CS thinking 'I'm going to be a frontend dev.' Honestly, I " +
                          "wasn't even sure what that meant at first. But looking back, there was a specific " +
                          "moment where something clicked and I realized this was the part of coding I actually " +
                          "looked forward to.</p>" +

                          "<h3>Before the moment</h3>" +
                          "<p>Up until then, coding mostly felt like a means to an end. I'd finish an assignment, " +
                          "move on, and not think about it again. It worked, sure, but it didn't feel like " +
                          "*mine*. Nothing about it made me want to keep tweaking it after the grade was in.</p>" +

                          "<h3>The moment itself</h3>" +
                          "<p>Then I built something small, just a basic page, nothing fancy. But I changed one " +
                          "hover effect, adjusted some spacing, swapped a color, and suddenly it looked good. Not " +
                          "'assignment submitted' good, actually good. I kept refreshing the page just to look at " +
                          "it. That was the moment. I wasn't fixing a bug or chasing a grade, I was just having " +
                          "fun making something look right.</p>" +

                          "<h3>What pulled me in after that</h3>" +
                          "<p>Once I noticed that feeling, I started chasing it on purpose. I'd open Dribbble or " +
                          "Pinterest not for inspiration for a specific assignment, but just because I wanted to " +
                          "see cool layouts. I started caring about spacing, alignment, and little animations in " +
                          "a way I never cared about a for-loop.</p>" +

                          "<h3>Why it stuck</h3>" +
                          "<p>Frontend dev gave me something backend logic never quite did for me, an instant, " +
                          "visual reward. Change a value, see the result immediately. That feedback loop is " +
                          "addictive in the best way, and it's the reason I keep coming back to rebuild things " +
                          "that already technically work, just because I think I can make them look better.</p>" +
                          
                          "<p>I don't know if that makes me a 'real' developer in some traditional sense, but I've " +
                          "stopped worrying about that. I like what I like, and what I like is making things look " +
                          "good and feel good to use. Turns out that's a whole career path, so I'll take it.</p>",
                ImageUrl = "/img/blog/frontend.png",
                PublishedOn = new DateTime(2026, 4, 18),
                Tags = new() { "Personal", "Frontend", "CSS" }
            },
        };
    }
}
