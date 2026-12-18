using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Wordprocessing;
using DocumentFormat.OpenXml.Packaging;

namespace TimePayroll.Builders;

// Собирает и сохраняет Word-документ
internal class WordBuilder
{
    // Хранит путь для сохранения документа
    private readonly string _filePath;

    // Хранит структуру документа
    private readonly Document _document;

    // Хранит содержимое документа
    private readonly Body _body;

    // Создает строитель документа для указанного пути
    public WordBuilder(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentException("Укажите путь к файлу", nameof(filePath));

        _filePath = filePath;
        _document = new Document();
        _body = _document.AppendChild(new Body());
    }

    // Сохраняет документ в файл
    public void Build()
    {
        using var wordDocument = WordprocessingDocument.Create(
            _filePath,
            WordprocessingDocumentType.Document
        );
        var mainPart = wordDocument.AddMainDocumentPart();
        mainPart.Document = _document;
    }

    // Добавляет жирный заголовок
    public WordBuilder AddHeader(string header)
    {
        var paragraph = _body.AppendChild(new Paragraph());
        var run = paragraph.AppendChild(new Run());
        run.PrependChild(new RunProperties(new Bold()));
        run.AppendChild(new Text(header));
        return this;
    }

    // Добавляет абзац текста
    public WordBuilder AddParagraph(string text)
    {
        var paragraph = _body.AppendChild(new Paragraph());
        var run = paragraph.AppendChild(new Run());
        run.AppendChild(new Text(text));
        return this;
    }

    // Добавляет таблицу с указанными ширинами колонок
    public WordBuilder AddTable(int[] widths, List<string[]> data)
    {
        if (widths is null || widths.Length is 0)
            throw new ArgumentException("Укажите ширину колонок", nameof(widths));

        if (data is null || data.Count is 0)
            throw new ArgumentException("Добавьте строки таблицы", nameof(data));

        if (data.Any(row => row.Length != widths.Length))
            throw new ArgumentException("Число ячеек должно совпадать с числом колонок", nameof(data));

        var table = new Table();

        table.AppendChild(new TableProperties(
            new TableBorders(
                new TopBorder
                {
                    Val = new EnumValue<BorderValues>(BorderValues.Single),
                    Size = 12
                },
                new LeftBorder
                {
                    Val = new EnumValue<BorderValues>(BorderValues.Single),
                    Size = 12
                },
                new BottomBorder
                {
                    Val = new EnumValue<BorderValues>(BorderValues.Single),
                    Size = 12
                },
                new RightBorder
                {
                    Val = new EnumValue<BorderValues>(BorderValues.Single),
                    Size = 12
                },
                new InsideHorizontalBorder
                {
                    Val = new EnumValue<BorderValues>(BorderValues.Single),
                    Size = 12
                },
                new InsideVerticalBorder
                {
                    Val = new EnumValue<BorderValues>(BorderValues.Single),
                    Size = 12
                }
            )
        ));

        table.AppendChild(new TableGrid(
            widths.Select(width => new GridColumn { Width = width.ToString() })
        ));

        var headerRow = new TableRow();

        for (var index = 0; index < widths.Length; index++) {
            var cell = new TableCell(
                new TableCellProperties(
                    new TableCellWidth
                    {
                        Width = widths[index].ToString(),
                        Type = TableWidthUnitValues.Dxa
                    }),
                new Paragraph(
                    new Run(
                        new RunProperties(new Bold()),
                        new Text(data.First()[index])
                    )
                )
            );
            headerRow.Append(cell);
        }
        table.Append(headerRow);

        table.Append(
            data.Skip(1).Select(row =>
                new TableRow(
                    row.Select(value =>
                        new TableCell(
                            new Paragraph(
                                new Run(
                                    new Text(value)
                                )
                            )
                        )
                    )
                )
            )
        );
        _body.Append(table);

        return this;
    }
}
