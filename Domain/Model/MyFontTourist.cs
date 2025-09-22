using System;
using System.IO;
using PdfSharp.Fonts;

namespace BookingApp.Domain.Model
{
    public class MyFontTourist : IFontResolver
    {
        public FontResolverInfo ResolveTypeface(string familyName, bool bold, bool italic)
        {
            if (familyName.Equals("Arial", StringComparison.OrdinalIgnoreCase))
            {
                return new FontResolverInfo("ArialTourist#");
            }
            return null;
        }

        public byte[] GetFont(string faceName)
        {
            if (faceName == "ArialTourist#")
                return File.ReadAllBytes(@"C:\Windows\Fonts\arial.ttf");

            return null;
        }
    }
}
