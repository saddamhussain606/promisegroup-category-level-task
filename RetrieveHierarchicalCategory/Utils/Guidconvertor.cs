using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RetrieveHierarchicalCategory.Utils
{
    public static class Guidconvertor
    {
        public static bool TryParseBase64UrlGuid(ReadOnlySpan<char> base64Url, out Guid guid)
        {
            guid = default;

            int len = base64Url.Length;
            if (len == 0 || len > 24)
                return false;

            // Add '=' padding if needed (Base64 requires multiple of 4 chars)
            int pad = (4 - (len & 3)) & 3;
            int targetLen = len + pad;

            Span<char> normalized = stackalloc char[targetLen];

            // Convert URL-safe Base64 → regular Base64
            for (int i = 0; i < len; i++)
            {
                char c = base64Url[i];
                normalized[i] =
                    c == '-' ? '+' :
                    c == '_' ? '/' : c;
            }

            // Add '=' padding
            for (int i = 0; i < pad; i++)
                normalized[len + i] = '=';

            // Decode GUID bytes
            Span<byte> bytes = stackalloc byte[16];
            if (!Convert.TryFromBase64Chars(normalized, bytes, out int written))
                return false;

            if (written != 16)
                return false;

            guid = new Guid(bytes);
            return true;
        }

    }
}
