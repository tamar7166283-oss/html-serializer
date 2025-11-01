using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace practycode22
{
    internal class Selector
    {
        public string TagName { get; set; }
        public string Id { get; set; }
        public Selector Parent { get; set; }
        public Selector Child { get; set; }
        public List<string> Classes { get; set; } = new List<string>();

        public static Selector ConvertToSelector(string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                throw new ArgumentException("Selector string cannot be null or empty");

            Selector root = new Selector();
            Selector current = root;
            var levels = str.Split(' ', StringSplitOptions.RemoveEmptyEntries).ToList();

            for (int i = 0; i < levels.Count; i++)
            {
                string level = levels[i].Trim();

                // Id
                current.Id = Regex.Match(level, @"#([A-Za-z0-9\-_]+)").Groups[1].Value;

                // Classes
                var classMatches = Regex.Matches(level, @"\.([A-Za-z0-9_-]+)");
                foreach (Match c in classMatches)
                    current.Classes.Add(c.Groups[1].Value);

                // Tag name
                string tagName = Regex.Match(level, @"^[A-Za-z][A-Za-z0-9]*").Value;
                if (HtmlHelper.Tags.Without.Contains(tagName) || HtmlHelper.Tags.With.Contains(tagName))
                    current.TagName = tagName;

                // Create next level only if needed
                if (i < levels.Count - 1)
                {
                    current.Child = new Selector { Parent = current };
                    current = current.Child;
                }
            }

            return root;
        }
    }
}
