using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace EventPlanner.Api.Services.TemplateHelpers
{
    public class TemplateRenderer
    {
        private readonly string _templatesFolder;
        public TemplateRenderer(string templatesFolder)
        {
            _templatesFolder = templatesFolder;
        }

        public async Task<string> RenderAsync(string templateFileName, IDictionary<string, string> tokens, string baseTemplateFileName = "BaseTemplate.html")
        {
            var templatePath = Path.Combine(_templatesFolder, templateFileName);
            var basePath = Path.Combine(_templatesFolder, baseTemplateFileName);

            var content = File.Exists(templatePath) ? await File.ReadAllTextAsync(templatePath) : string.Empty;
            var baseTemplate = File.Exists(basePath) ? await File.ReadAllTextAsync(basePath) : "{{BODY}}";

            // Replace tokens in content
            if (tokens != null)
            {
                foreach (var kv in tokens)
                {
                    content = content.Replace("{{" + kv.Key + "}}", kv.Value ?? string.Empty);
                }
            }

            // Inject into base
            var combined = baseTemplate.Replace("{{BODY}}", content);

            // Replace anything left in base template (company name, unsub link)
            if (tokens != null)
            {
                foreach (var kv in tokens)
                {
                    combined = combined.Replace("{{" + kv.Key + "}}", kv.Value ?? string.Empty);
                }
            }

            return combined;
        }
    }
}
