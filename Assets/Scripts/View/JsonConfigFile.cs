using System;
using System.IO;
using System.Security;
using System.Text;
using UnityEngine;

namespace Murim.View
{
    /// <summary>
    /// Safe reader and JSON parser for untrusted configuration files under <c>StreamingAssets/Data/</c>.
    /// </summary>
    public static class JsonConfigFile
    {
        public const long MaxConfigBytes = 65536;

        /// <summary>
        /// Reads <paramref name="fileName"/> from <paramref name="dataDirectory"/> after enforcing
        /// bare-filename and 64 KiB size limits, returning a path-free failure <paramref name="reason"/>.
        /// </summary>
        public static bool TryReadText(string dataDirectory, string fileName, out string text, out string reason)
        {
            text = null;
            reason = null;

            if (!IsSafeBareFileName(fileName))
            {
                reason = "unreadable";
                return false;
            }

            if (string.IsNullOrWhiteSpace(dataDirectory))
            {
                reason = "missing";
                return false;
            }

            try
            {
                string filePath = Path.Combine(dataDirectory, fileName);
                if (!File.Exists(filePath))
                {
                    reason = "missing";
                    return false;
                }

                var fileInfo = new FileInfo(filePath);
                if (fileInfo.Length > MaxConfigBytes)
                {
                    reason = "too large";
                    return false;
                }

                string content = File.ReadAllText(filePath, Encoding.UTF8);
                if (string.IsNullOrWhiteSpace(content))
                {
                    reason = "malformed";
                    return false;
                }

                text = content;
                return true;
            }
            catch (IOException)
            {
                reason = "unreadable";
                return false;
            }
            catch (UnauthorizedAccessException)
            {
                reason = "unreadable";
                return false;
            }
            catch (SecurityException)
            {
                reason = "unreadable";
                return false;
            }
            catch (ArgumentException)
            {
                reason = "unreadable";
                return false;
            }
            catch (NotSupportedException)
            {
                reason = "unreadable";
                return false;
            }
        }

        /// <summary>
        /// Parses <paramref name="jsonText"/> into <typeparamref name="T"/> via <see cref="JsonUtility"/>.
        /// </summary>
        public static bool TryParse<T>(string jsonText, out T dto, out string reason)
            where T : class
        {
            dto = null;
            reason = null;

            if (string.IsNullOrWhiteSpace(jsonText))
            {
                reason = "malformed";
                return false;
            }

            try
            {
                dto = JsonUtility.FromJson<T>(jsonText);
            }
            catch (ArgumentException)
            {
                reason = "malformed";
                return false;
            }

            if (dto == null)
            {
                reason = "malformed";
                return false;
            }

            return true;
        }

        private static bool IsSafeBareFileName(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
            {
                return false;
            }

            if (fileName.IndexOf("..", StringComparison.Ordinal) >= 0)
            {
                return false;
            }

            if (fileName.IndexOf('/') >= 0 || fileName.IndexOf('\\') >= 0)
            {
                return false;
            }

            return Path.GetFileName(fileName) == fileName;
        }
    }
}
