using System;
using System.IO;
using PdfSharp.Fonts;

namespace BookingApp.Domain.Model;

public class MyFontGuest : IFontResolver
{
    public FontResolverInfo ResolveTypeface(string familyName, bool bold, bool italic)
    {
        if (familyName.Equals("Arial", StringComparison.OrdinalIgnoreCase))
        {
            return new FontResolverInfo("Arial#");
        }
        return null;
    }

    public byte[] GetFont(string faceName)
    {
        if (faceName == "Arial#")
            return File.ReadAllBytes(@"C:\Windows\Fonts\arial.ttf");

        return null;
    }


}