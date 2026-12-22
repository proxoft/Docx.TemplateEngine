using System.IO;
using Microsoft.Extensions.Logging.Abstractions;
using Proxoft.TemplateEngine.Docx.Configurations;
using Proxoft.TemplateEngine.Docx.DataModel;

namespace Proxoft.TemplateEngine.Docx.Tests;

internal static class TemplateOperators
{
    public static string ReplacePlaceholders(this string docxSampleFileName, ObjectModel model, FolderConfig folderConfig) =>
        docxSampleFileName.ReplacePlaceholders(model, EngineConfig.Default, folderConfig);

    public static string ReplacePlaceholders(this string docxSampleFileName, ObjectModel model, EngineConfig config, FolderConfig folderConfig)
    {
        if (!Directory.Exists(folderConfig.OutputFolder))
        {
            Directory.CreateDirectory(folderConfig.OutputFolder);
        }

        var outputFileName = $"{folderConfig.OutputFolder}/{docxSampleFileName}.docx";
        if (File.Exists(outputFileName))
        {
            File.Delete(outputFileName);
        }

        var inputFileName = $"{folderConfig.SamplesFolder}/{docxSampleFileName}.docx";
        using FileStream templateStream = File.Open(inputFileName, FileMode.Open, FileAccess.Read);

        DocumentEngine engine = new(NullLogger<DocumentEngine>.Instance);
        byte[] docx = engine.Run(templateStream, model, config);

        Assert.NotEmpty(docx);

        File.WriteAllBytes(outputFileName, docx);

        return outputFileName;
    }
}
