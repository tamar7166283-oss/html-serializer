using practycode22;
using System;
using System.Text.RegularExpressions;


var html = await LoadAsync("https://www.example.com");
List<string> htmlLines = CleanAndSplitHtml(html);
HtmlElement root = BuildTree(htmlLines);
Selector selector = Selector.ConvertToSelector("#section p .alert");
var results = root.FindBySelector(selector);
foreach (var e in results)
{
    Console.WriteLine(e.ToString());
}


async Task<string> LoadAsync(string url)
{
    using HttpClient client = new HttpClient();
    var response = await client.GetAsync(url);
    response.EnsureSuccessStatusCode(); // אם יש שגיאת שרת, תזרוק חריגה
    return await response.Content.ReadAsStringAsync();
}


// --- פונקציה לניקוי והפרדת HTML ---
List<string> CleanAndSplitHtml(string html)
{
    // ניקוי רווחים מיותרים בתוך תגיות
    string cleaned = Regex.Replace(html, @"<\s*(.*?)\s*>", m =>
    {
        string inner = m.Groups[1].Value;
        inner = Regex.Replace(inner, @"\s+", " "); // לנקות רווחים מיותרים בתוך התגית
        return $"<{inner}>";
    });

    // פיצול לפי תגיות – שורה נפרדת לכל תגית או טקסט פנימי
    var parts = Regex.Split(cleaned, "<([^>]+)>")
                     .Where(s => !string.IsNullOrWhiteSpace(s))
                     .Select(s => s.Trim())
                     .ToList();

    return parts;
}


bool IsSelfClosing(string tag)
{
    if (string.IsNullOrWhiteSpace(tag))
        return false;

    string tagName = tag.Split(' ')[0].Trim().ToLower();

    // אם מסתיימת ב־/ או אם מדובר ב־void tag
    return tag.EndsWith("/") || HtmlHelper.Tags.Without.Contains(tagName);
}

bool IsRegularTag(string tag)
{
    if (string.IsNullOrWhiteSpace(tag))
        return false;

    string tagName = tag.Split(' ')[0].Trim().ToLower();

    return HtmlHelper.Tags.With.Contains(tagName);
}

void PartAttributes(HtmlElement element, string tagString)
{
    // קח את החלק אחרי שם התגית
    string[] parts = tagString.Split(' ', 2); // [0] = שם תגית, [1] = שאר המחרוזת
    if (parts.Length < 2) return; // אין attributes

    string attrString = parts[1];

    // רג'קס למציאת attributes בצורה name="value"
    var matches = Regex.Matches(attrString, @"(\w+)\s*=\s*""(.*?)""");

    element.Attributes = new List<string>();
    element.Classes = new List<string>();

    foreach (Match match in matches)
    {
        string attrName = match.Groups[1].Value.ToLower();
        string attrValue = match.Groups[2].Value;

        // אם זה לא class ולא id, הוסף ל-Attributes
        if (attrName != "class" && attrName != "id")
        {
            element.Attributes.Add($"{attrName}=\"{attrValue}\"");
        }

        // אם זה class, עדכן את Classes
        if (attrName == "class")
        {
            var classes = attrValue.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            element.Classes.AddRange(classes);
        }

        // אם זה id, עדכן את Id
        if (attrName == "id")
        {
            element.Id = attrValue;
        }
    }
}

HtmlElement BuildTree(List<string> htmlLines)
{
    // יצירת שורש העץ
    HtmlElement root = new HtmlElement()
    {
        Name = "root",
        Children = new List<HtmlElement>()
    };

    HtmlElement current = root;

    foreach (string part in htmlLines)
    {
        if (part.StartsWith("/")) // תגית סגירה
        {
            if (current.Parent != null)
                current = current.Parent; // חזרה לרמה העליונה
        }
        else if (IsSelfClosing(part) || IsRegularTag(part)) // תגית פתיחה
        {
            var element = new HtmlElement
            {
                Name = part.Split(' ')[0], // שם התגית בלבד
                Parent = current,
                Children = new List<HtmlElement>()
            };

            current.Children.Add(element);

            PartAttributes(element, part); // עדכון Attributes, Classes, Id

            if (IsRegularTag(part)) // אם זו תגית רגילה (לא self-closing)
            {
                current = element; // כניסה לעומק העץ
            }
        }
        else // טקסט פנימי
        {
            current.InnerHtml = (current.InnerHtml ?? "") + part;
        }
    }

    return root;
}





