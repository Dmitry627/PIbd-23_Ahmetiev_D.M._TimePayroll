using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Shapes.Charts;
using MigraDoc.Rendering;

namespace TimePayroll.Builders;

// Собирает и сохраняет PDF-документ
internal class PdfBuilder
{
    private readonly string _filePath;
    private readonly Document _document;
    private readonly Section _section;

    // Создает строитель документа для указанного пути
    public PdfBuilder(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentException("Укажите путь к файлу", nameof(filePath));

        _filePath = filePath;
        _document = new Document();
        _document.Styles["Normal"]!.Font.Name = "Arial";
        _section = _document.AddSection();
    }

    // Добавляет жирный заголовок
    public PdfBuilder AddHeader(string header)
    {
        var paragraph = _section.AddParagraph(header);
        paragraph.Format.Font.Bold = true;
        return this;
    }

    // Добавляет обычный абзац текста
    public PdfBuilder AddParagraph(string text)
    {
        _section.AddParagraph(text);
        return this;
    }

    // Добавляет круговую диаграмму по переданным значениям
    public PdfBuilder AddPieChart(string title, List<(string Caption, double Value)> data)
    {
        if (data is null || data.Count is 0)
            throw new ArgumentException("Добавьте данные для диаграммы", nameof(data));

        if (data.Any(item => string.IsNullOrWhiteSpace(item.Caption)
            || !double.IsFinite(item.Value) || item.Value < 0)
            || !data.Any(item => item.Value > 0))
            throw new ArgumentException("Укажите названия и неотрицательные значения с ненулевой суммой", nameof(data));

        var chart = new Chart(ChartType.Pie2D);
        chart.SeriesCollection.AddSeries().Add(data.Select(item => item.Value).ToArray());
        chart.XValues.AddXSeries().Add(data.Select(item => item.Caption).ToArray());
        chart.DataLabel.Type = DataLabelType.Percent;
        chart.DataLabel.Position = DataLabelPosition.OutsideEnd;
        chart.Width = Unit.FromCentimeter(16);
        chart.Height = Unit.FromCentimeter(12);
        chart.TopArea.AddParagraph(title);
        chart.TopArea.AddLegend();
        _section.Add(chart);
        return this;
    }

    // Сохраняет PDF-документ в файл
    public void Build()
    {
        var renderer = new PdfDocumentRenderer { Document = _document };
        renderer.RenderDocument();
        renderer.PdfDocument.Save(_filePath);
    }
}
