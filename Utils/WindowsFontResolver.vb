Imports PdfSharp.Fonts
Imports System.IO

''' <summary>
''' Custom font resolver for PDFsharp on .NET 7+.
''' PDFsharp on .NET Core cannot access system fonts automatically,
''' so this resolver reads font files directly from the Windows Fonts folder.
''' </summary>
Public Class WindowsFontResolver
    Implements IFontResolver

    Private Shared ReadOnly FontsFolder As String =
        Environment.GetFolderPath(Environment.SpecialFolder.Fonts)

    ' Maps PDFsharp face names to actual Windows font filenames
    Private Shared ReadOnly FontFileMap As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase) From {
        {"Courier New",     "cour.ttf"},
        {"Courier New#b",   "courbd.ttf"},
        {"Courier New#i",   "couri.ttf"},
        {"Courier New#bi",  "courbi.ttf"},
        {"Arial",           "arial.ttf"},
        {"Arial#b",         "arialbd.ttf"},
        {"Arial#i",         "ariali.ttf"},
        {"Arial#bi",        "arialbi.ttf"},
        {"Segoe UI",        "segoeui.ttf"},
        {"Segoe UI#b",      "segoeuib.ttf"},
        {"Segoe UI#i",      "segoeuii.ttf"},
        {"Segoe UI#bi",     "segoeuiz.ttf"}
    }

    ''' <summary>
    ''' Returns the raw bytes of the font file for the given face name.
    ''' Called by PDFsharp after ResolveTypeface returns a FontResolverInfo.
    ''' </summary>
    Public Function GetFont(faceName As String) As Byte() Implements IFontResolver.GetFont
        Dim fileName As String = Nothing

        If FontFileMap.TryGetValue(faceName, fileName) Then
            Dim fullPath As String = Path.Combine(FontsFolder, fileName)
            If File.Exists(fullPath) Then
                Return File.ReadAllBytes(fullPath)
            End If
        End If

        ' Fallback: try to strip the style suffix and use the base font
        Dim baseName As String = faceName.Split("#"c)(0)
        Dim fallbackKey As String = baseName
        If FontFileMap.TryGetValue(fallbackKey, fileName) Then
            Dim fullPath As String = Path.Combine(FontsFolder, fileName)
            If File.Exists(fullPath) Then
                Return File.ReadAllBytes(fullPath)
            End If
        End If

        ' Last resort: Arial regular
        Dim arialPath As String = Path.Combine(FontsFolder, "arial.ttf")
        If File.Exists(arialPath) Then
            Return File.ReadAllBytes(arialPath)
        End If

        Throw New FileNotFoundException($"Could not locate font file for '{faceName}' in {FontsFolder}")
    End Function

    ''' <summary>
    ''' Maps a font family + style combination to a face name key.
    ''' PDFsharp calls this when you use New XFont("Courier New", size, style).
    ''' </summary>
    Public Function ResolveTypeface(familyName As String, isBold As Boolean, isItalic As Boolean) As FontResolverInfo Implements IFontResolver.ResolveTypeface
        Dim faceName As String = familyName

        Select Case True
            Case isBold AndAlso isItalic : faceName &= "#bi"
            Case isBold                  : faceName &= "#b"
            Case isItalic                : faceName &= "#i"
        End Select

        ' Check if we have a mapping for this exact face
        If FontFileMap.ContainsKey(faceName) Then
            Return New FontResolverInfo(faceName)
        End If

        ' Fall back to the base family name (no style)
        If FontFileMap.ContainsKey(familyName) Then
            Return New FontResolverInfo(familyName)
        End If

        ' Fall back to Arial
        Return New FontResolverInfo("Arial")
    End Function
End Class
