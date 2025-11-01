using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace practycode22
{
    internal class HtmlHelper
    {
        private readonly static HtmlHelper _tags=new HtmlHelper();
        public static HtmlHelper Tags => _tags;
        public string[] With { get; set; }
        public string[] Without { get; set; }
        private HtmlHelper()
        {
            With = JsonSerializer.Deserialize<string[]>(File.ReadAllText("JSON Files/HtmlTags.json"));
            Without = JsonSerializer.Deserialize<string[]>(File.ReadAllText("JSON Files/HtmlVoidTags.json"));
        }
    }
}
