using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace practycode22
{
    internal class HtmlElement
    {
        public String Id { get; set; }
        public string Name { get; set; }
        public List<string> Attributes { get; set; }
        public List<string> Classes { get; set; }
        public string InnerHtml { get; set; }
        public HtmlElement Parent { get; set; }
        public List<HtmlElement> Children { get; set; }

        public IEnumerable<HtmlElement> Descendants()
        {
            HtmlElement current;
            Queue<HtmlElement> queue = new Queue<HtmlElement>();
            queue.Enqueue(this);
            while (queue.Count > 0)
            {
                current = queue.Dequeue();
                if (current.Children != null)
                    foreach (HtmlElement child in current.Children)
                        queue.Enqueue(child);
                yield return current;
            }
        }
        public IEnumerable<HtmlElement> Ancestors()
        {
            HtmlElement tmp = this;
            while (tmp.Parent != null)
            {
                yield return tmp;
                tmp = tmp.Parent;
            }
        }

        public IEnumerable<HtmlElement> FindBySelector(Selector selector)
        {
            HashSet<HtmlElement> results = new HashSet<HtmlElement>();
            FindBySelectorRecursive(this, selector, results);
            return results;
        }

        private void FindBySelectorRecursive(HtmlElement element ,Selector selector, HashSet<HtmlElement> result)
        {
            if (selector == null) return;

            var candidates = element.Descendants()
                                 .Where(e => e.Matches(selector))
                                 .ToList();

            if (selector.Child == null)
            {
                foreach (var e in candidates)
                {
                    
                    result.Add(e);
                    Console.WriteLine($"Added: {e.Name} ({e.Id})");
                }// HashSet מונע כפילויות
            }
            else
            {
                foreach (var e in candidates)
                    FindBySelectorRecursive(e,selector.Child, result);
            }
        }
        private bool Matches(Selector selector)
        {
            if (selector == null) return false;

            // בדיקת תגית
            if (!string.IsNullOrEmpty(selector.TagName) &&
                !string.Equals(this.Name, selector.TagName, StringComparison.OrdinalIgnoreCase))
                return false;

            // בדיקת id
            if (!string.IsNullOrEmpty(selector.Id) && this.Id != selector.Id)
                return false;

            // בדיקת class
            if (selector.Classes != null && selector.Classes.Count > 0)
            {
                if (this.Classes == null) return false;
                foreach (var cls in selector.Classes)
                {
                    if (!this.Classes.Contains(cls))
                        return false;
                }
            }

            return true;
        }

        public override string ToString()
        {
            var sb = new System.Text.StringBuilder();

            // פותחים תגית עם השם
            sb.Append('<').Append(Name);

            // מוסיפים id אם קיים
            if (!string.IsNullOrEmpty(Id))
                sb.Append($" id=\"{Id}\"");

            // מוסיפים class אם קיימות מחלקות
            if (Classes != null && Classes.Count > 0)
                sb.Append($" class=\"{string.Join(" ", Classes)}\"");

            // מוסיפים אטריבוטים נוספים
            if (Attributes != null)
            {
                foreach (var attr in Attributes)
                    sb.Append(' ').Append(attr);
            }

            // סוגרים את התגית
            sb.Append('>');

            return sb.ToString();
        }


        public override bool Equals(object obj)
        {
            if (obj is not HtmlElement other)
                return false;

            return string.Equals(this.Name, other.Name, StringComparison.OrdinalIgnoreCase)
                && string.Equals(this.Id, other.Id)
                && Enumerable.SequenceEqual(this.Classes ?? new List<string>(), other.Classes ?? new List<string>())
                && Enumerable.SequenceEqual(this.Attributes ?? new List<string>(), other.Attributes ?? new List<string>())
                && string.Equals(this.InnerHtml, other.InnerHtml);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(
                Name?.ToLower(),
                Id,
                string.Join(" ", Classes ?? new List<string>()),
                string.Join(" ", Attributes ?? new List<string>()),
                InnerHtml
            );
        }

    }

}
