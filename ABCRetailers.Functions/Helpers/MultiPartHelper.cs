using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace ABCRetailers.Functions.Helpers;

public class MultipartHelper
{
    public async Task<Dictionary<string, string>> ParseMultipartFormData(Stream body, string contentType)
    {
        var formData = new Dictionary<string, string>();

        if (string.IsNullOrEmpty(contentType) || !contentType.StartsWith("multipart/form-data"))
        {
            return formData;
        }

        var boundary = GetBoundary(contentType);
        if (string.IsNullOrEmpty(boundary))
        {
            return formData;
        }

        using var reader = new StreamReader(body);
        var content = await reader.ReadToEndAsync();
        var parts = content.Split(new[] { boundary }, StringSplitOptions.RemoveEmptyEntries);

        foreach (var part in parts)
        {
            if (part.Contains("Content-Disposition"))
            {
                var lines = part.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                string fieldName = string.Empty;
                string fieldValue = string.Empty;

                foreach (var line in lines)
                {
                    if (line.StartsWith("Content-Disposition:"))
                    {
                        var nameStart = line.IndexOf("name=\"") + 6;
                        var nameEnd = line.IndexOf("\"", nameStart);
                        if (nameStart > 5 && nameEnd > nameStart)
                        {
                            fieldName = line.Substring(nameStart, nameEnd - nameStart);
                        }
                    }
                    else if (!line.StartsWith("--") && !line.StartsWith("Content-"))
                    {
                        fieldValue = line.Trim();
                    }
                }

                if (!string.IsNullOrEmpty(fieldName))
                {
                    formData[fieldName] = fieldValue;
                }
            }
        }

        return formData;
    }

    private static string GetBoundary(string contentType)
    {
        var parts = contentType.Split(';');
        foreach (var part in parts)
        {
            var trimmed = part.Trim();
            if (trimmed.StartsWith("boundary="))
            {
                return "--" + trimmed.Substring(9).Trim('"');
            }
        }
        return string.Empty;
    }
}