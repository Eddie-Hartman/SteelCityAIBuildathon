using System.Globalization;
using System.IO.Compression;
using System.Xml.Linq;

namespace SteelCityAIBuildathon.Shared.Services;

internal static class WorkshopExcelExport
{
    private static readonly XNamespace Sheet = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
    private static readonly XNamespace Rel = "http://schemas.openxmlformats.org/officeDocument/2006/relationships";
    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

    internal static byte[] Orders(IEnumerable<WorkshopOrder> rows) =>
        Create("Orders", ["Order", "Date", "Product", "Qty", "Total (USD)", "Status"], [16, 15, 24, 10, 18, 16],
            rows.Select(order => new[]
            {
                Text(order.Id), Date(order.Date), Text(order.Product), Number(order.Quantity), Number(order.Total, 2), Text(order.Status)
            }));

    internal static byte[] Messages(IEnumerable<WorkshopMessage> rows) =>
        Create("Messages", ["Subject", "Channel", "Queue"], [42, 16, 22],
            rows.Select(message => new[] { Text(message.Subject), Text(message.Channel), Text(message.Queue) }));

    private static byte[] Create(string title, string[] headers, int[] widths, IEnumerable<XElement[]> rows)
    {
        using var output = new MemoryStream();
        using (var book = new ZipArchive(output, ZipArchiveMode.Create, leaveOpen: true))
        {
            Write(book, "[Content_Types].xml", """
                <Types xmlns="http://schemas.openxmlformats.org/package/2006/content-types">
                  <Default Extension="rels" ContentType="application/vnd.openxmlformats-package.relationships+xml"/>
                  <Default Extension="xml" ContentType="application/xml"/>
                  <Override PartName="/xl/workbook.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml"/>
                  <Override PartName="/xl/worksheets/sheet1.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml"/>
                  <Override PartName="/xl/styles.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.styles+xml"/>
                </Types>
                """);
            Write(book, "_rels/.rels", """
                <Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships">
                  <Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument" Target="xl/workbook.xml"/>
                </Relationships>
                """);
            Write(book, "xl/_rels/workbook.xml.rels", """
                <Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships">
                  <Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet" Target="worksheets/sheet1.xml"/>
                  <Relationship Id="rId2" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles" Target="styles.xml"/>
                </Relationships>
                """);
            Write(book, "xl/workbook.xml", new XElement(Sheet + "workbook",
                new XElement(Sheet + "sheets",
                    new XElement(Sheet + "sheet", new XAttribute("name", title), new XAttribute("sheetId", 1), new XAttribute(Rel + "id", "rId1")))));
            Write(book, "xl/styles.xml", """
                <styleSheet xmlns="http://schemas.openxmlformats.org/spreadsheetml/2006/main">
                  <numFmts count="1"><numFmt numFmtId="164" formatCode="&quot;$&quot;#,##0.00"/></numFmts>
                  <fonts count="2"><font><sz val="11"/><name val="Calibri"/></font><font><b/><sz val="11"/><name val="Calibri"/></font></fonts>
                  <fills count="2"><fill><patternFill patternType="none"/></fill><fill><patternFill patternType="gray125"/></fill></fills>
                  <borders count="1"><border><left/><right/><top/><bottom/><diagonal/></border></borders>
                  <cellStyleXfs count="1"><xf numFmtId="0" fontId="0" fillId="0" borderId="0"/></cellStyleXfs>
                  <cellXfs count="4">
                    <xf numFmtId="0" fontId="0" fillId="0" borderId="0" xfId="0"/>
                    <xf numFmtId="14" fontId="0" fillId="0" borderId="0" xfId="0" applyNumberFormat="1"/>
                    <xf numFmtId="164" fontId="0" fillId="0" borderId="0" xfId="0" applyNumberFormat="1"/>
                    <xf numFmtId="0" fontId="1" fillId="0" borderId="0" xfId="0" applyFont="1"/>
                  </cellXfs>
                  <cellStyles count="1"><cellStyle name="Normal" xfId="0" builtinId="0"/></cellStyles>
                </styleSheet>
                """);

            var data = new XElement(Sheet + "sheetData", Row(1, headers.Select(header => Text(header, 3))));
            var index = 1;
            foreach (var cells in rows)
            {
                data.Add(Row(++index, cells));
            }

            Write(book, "xl/worksheets/sheet1.xml", new XElement(Sheet + "worksheet",
                new XElement(Sheet + "sheetViews", new XElement(Sheet + "sheetView", new XAttribute("workbookViewId", 0),
                    new XElement(Sheet + "pane", new XAttribute("ySplit", 1), new XAttribute("topLeftCell", "A2"),
                        new XAttribute("activePane", "bottomLeft"), new XAttribute("state", "frozen")))),
                new XElement(Sheet + "cols", widths.Select((width, i) =>
                    new XElement(Sheet + "col", new XAttribute("min", i + 1), new XAttribute("max", i + 1),
                        new XAttribute("width", width), new XAttribute("customWidth", 1)))),
                data,
                new XElement(Sheet + "autoFilter", new XAttribute("ref", $"A1:{(char)('A' + headers.Length - 1)}{index}"))));
        }

        return output.ToArray();
    }

    private static XElement Row(int number, IEnumerable<XElement> cells) =>
        new(Sheet + "row", new XAttribute("r", number), cells.Select((cell, index) =>
        {
            cell.SetAttributeValue("r", $"{(char)('A' + index)}{number}");
            return cell;
        }));

    private static XElement Text(string value, int style = 0) =>
        new(Sheet + "c", new XAttribute("s", style), new XAttribute("t", "inlineStr"),
            new XElement(Sheet + "is", new XElement(Sheet + "t", new XAttribute(XNamespace.Xml + "space", "preserve"), XmlText(value))));

    private static string XmlText(string value) => string.Concat(value.EnumerateRunes().Where(r =>
        r.Value is 9 or 10 or 13 or (>= 32 and <= 0xD7FF) or (>= 0xE000 and <= 0xFFFD) or (>= 0x10000 and <= 0x10FFFF))
        .Select(r => r.ToString()));

    private static XElement Number(decimal value, int style = 0) =>
        new(Sheet + "c", new XAttribute("s", style), new XElement(Sheet + "v", value.ToString(Invariant)));

    private static XElement Date(string value) => DateOnly.TryParseExact(value, "yyyy-MM-dd", Invariant, DateTimeStyles.None, out var date)
        && date >= new DateOnly(1900, 3, 1)
        ? Number((decimal)date.ToDateTime(TimeOnly.MinValue).ToOADate(), 1)
        : Text(value);

    private static void Write(ZipArchive book, string name, XElement xml) => Write(book, name, xml.ToString(SaveOptions.DisableFormatting));

    private static void Write(ZipArchive book, string name, string content)
    {
        using var part = book.CreateEntry(name, CompressionLevel.Fastest).Open();
        using var writer = new StreamWriter(part);
        writer.Write(content);
    }
}
