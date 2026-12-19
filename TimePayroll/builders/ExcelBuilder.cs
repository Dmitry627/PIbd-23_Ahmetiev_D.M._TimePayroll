using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using Font = DocumentFormat.OpenXml.Spreadsheet.Font;

namespace TimePayroll.Builders;

// Собирает таблицы и сохраняет их в документ Excel
internal class ExcelBuilder
{
    private readonly string _filePath;
    private readonly SheetData _sheetData = new();
    private readonly Columns _columns = new();
    private uint _rowIndex = 1;
    private bool _hasTable;

    // Создает строитель документа для указанного пути
    public ExcelBuilder(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentException("Укажите путь к файлу", nameof(filePath));

        _filePath = filePath;
    }

    // Добавляет заголовок документа
    public ExcelBuilder AddHeader(string header)
    {
        AddRow(new[] { header }, 1);
        return this;
    }

    // Добавляет абзац текста
    public ExcelBuilder AddParagraph(string text)
    {
        AddRow(new[] { text }, 0);
        return this;
    }

    // Добавляет таблицу с заголовками и последней строкой итогов
    public ExcelBuilder AddTable(int[] widths, List<string[]> data)
    {
        if (widths is null || widths.Length is 0 || widths.Any(width => width <= 0))
            throw new ArgumentException("Укажите положительную ширину каждой колонки", nameof(widths));

        if (data is null || data.Count < 2)
            throw new ArgumentException("Добавьте заголовки и строку итогов", nameof(data));

        if (data.Any(row => row is null || row.Length != widths.Length))
            throw new ArgumentException("Число ячеек должно совпадать с числом колонок", nameof(data));

        _columns.RemoveAllChildren();
        for (var index = 0; index < widths.Length; index++) {
            _columns.Append(new Column {
                Min = (uint)index + 1,
                Max = (uint)index + 1,
                Width = widths[index],
                CustomWidth = true
            });
        }

        AddRow(data.First(), 3);
        foreach (var row in data.Skip(1).SkipLast(1))
            AddRow(row, 2);
        AddRow(data.Last(), 3);
        _hasTable = true;

        return this;
    }

    // Сохраняет Excel-документ в файл
    public void Build()
    {
        using var spreadsheet = SpreadsheetDocument.Create(_filePath, SpreadsheetDocumentType.Workbook);
        var workbookPart = spreadsheet.AddWorkbookPart();
        workbookPart.Workbook = new Workbook();

        var stylesPart = workbookPart.AddNewPart<WorkbookStylesPart>();
        stylesPart.Stylesheet = CreateStyles();

        var worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
        worksheetPart.Worksheet = new Worksheet();
        if (_hasTable)
            worksheetPart.Worksheet.Append(_columns);
        worksheetPart.Worksheet.Append(_sheetData);

        var sheets = workbookPart.Workbook.AppendChild(new Sheets());
        sheets.Append(new Sheet {
            Id = workbookPart.GetIdOfPart(worksheetPart),
            SheetId = 1,
            Name = "Отчет"
        });
        workbookPart.Workbook.Save();
    }

    // Добавляет строку ячеек с указанным стилем
    private void AddRow(IEnumerable<string> values, uint styleIndex)
    {
        var row = new Row { RowIndex = _rowIndex++ };
        foreach (var value in values) {
            row.Append(new Cell {
                DataType = CellValues.InlineString,
                InlineString = new InlineString(new Text(value ?? string.Empty) {
                    Space = SpaceProcessingModeValues.Preserve
                }),
                StyleIndex = styleIndex
            });
        }
        _sheetData.Append(row);
    }

    // Создает шрифты, границы и форматы ячеек
    private static Stylesheet CreateStyles()
    {
        return new Stylesheet(
            new Fonts(
                new Font(),
                new Font(new Bold())
            ) { Count = 2 },
            new Fills(
                new Fill(new PatternFill { PatternType = PatternValues.None }),
                new Fill(new PatternFill { PatternType = PatternValues.Gray125 })
            ) { Count = 2 },
            new Borders(
                new Border(),
                new Border(
                    new LeftBorder { Style = BorderStyleValues.Thin },
                    new RightBorder { Style = BorderStyleValues.Thin },
                    new TopBorder { Style = BorderStyleValues.Thin },
                    new BottomBorder { Style = BorderStyleValues.Thin },
                    new DiagonalBorder()
                )
            ) { Count = 2 },
            new CellStyleFormats(new CellFormat()) { Count = 1 },
            new CellFormats(
                new CellFormat { FontId = 0, FillId = 0, BorderId = 0 },
                new CellFormat { FontId = 1, FillId = 0, BorderId = 0, ApplyFont = true },
                new CellFormat(new Alignment { Vertical = VerticalAlignmentValues.Center }) {
                    FontId = 0, FillId = 0, BorderId = 1, ApplyBorder = true, ApplyAlignment = true
                },
                new CellFormat(new Alignment { Vertical = VerticalAlignmentValues.Center }) {
                    FontId = 1, FillId = 0, BorderId = 1, ApplyFont = true,
                    ApplyBorder = true, ApplyAlignment = true
                }
            ) { Count = 4 }
        );
    }
}
