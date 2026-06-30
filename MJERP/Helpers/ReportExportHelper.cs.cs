using ClosedXML.Excel;
using System;
using System.Diagnostics;
using System.Windows.Forms;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;
using System.Drawing;
using System.Drawing.Printing;

namespace MJERP.Helpers
{
    public static class ReportExportHelper
    {
        private static DataGridView _printDGV;
        private static int _currentRow;

        public static void ExportToExcel(
            DataGridView dgv,
            string reportName = "Report")
        {
            try
            {
                if (dgv.Rows.Count == 0)
                {
                    MessageBox.Show(
                        "لا توجد بيانات للتصدير",
                        "تنبيه",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                SaveFileDialog saveFileDialog =
                    new SaveFileDialog();

                saveFileDialog.Filter =
                    "Excel Files|*.xlsx";

                saveFileDialog.Title =
                    "حفظ التقرير";

                saveFileDialog.FileName =
                    $"{reportName}_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                if (saveFileDialog.ShowDialog()
                    != DialogResult.OK)
                    return;

                using (XLWorkbook workbook =
                    new XLWorkbook())
                {
                    var worksheet =
                        workbook.Worksheets.Add(
                            "Report");

                    int excelColumn = 1;

                    foreach (
                        DataGridViewColumn column
                        in dgv.Columns)
                    {
                        if (!column.Visible)
                            continue;

                        worksheet.Cell(
                            1,
                            excelColumn)
                            .Value =
                            column.HeaderText;

                        excelColumn++;
                    }

                    for (int i = 0;
                         i < dgv.Rows.Count;
                         i++)
                    {
                        excelColumn = 1;

                        foreach (
                            DataGridViewColumn column
                            in dgv.Columns)
                        {
                            if (!column.Visible)
                                continue;

                            worksheet.Cell(
                                i + 2,
                                excelColumn)
                                .Value =
                                dgv.Rows[i]
                                .Cells[column.Name]
                                .Value?
                                .ToString()
                                ?? "";

                            excelColumn++;
                        }
                    }

                    worksheet.Columns()
                        .AdjustToContents();

                    workbook.SaveAs(
                        saveFileDialog.FileName);
                }

                MessageBox.Show(
                    "تم تصدير التقرير بنجاح",
                    "نجاح",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                Process.Start(
                    saveFileDialog.FileName);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "خطأ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        public static void ExportToPdf(
       DataGridView dgv,
       string reportName = "Report")
        {
            try
            {
                if (dgv.Rows.Count == 0)
                {
                    MessageBox.Show(
                        "لا توجد بيانات للتصدير",
                        "تنبيه",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                SaveFileDialog saveFileDialog =
                    new SaveFileDialog();

                saveFileDialog.Filter =
                    "PDF Files|*.pdf";

                saveFileDialog.Title =
                    "حفظ التقرير";

                saveFileDialog.FileName =
                    $"{reportName}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";

                if (saveFileDialog.ShowDialog()
                    != DialogResult.OK)
                    return;

                Document document =
                    new Document(
                        PageSize.A4.Rotate(),
                        10f,
                        10f,
                        10f,
                        10f);

                PdfWriter.GetInstance(
                    document,
                    new FileStream(
                        saveFileDialog.FileName,
                        FileMode.Create));

                document.Open();

                // Arabic Font
                string fontPath =
                    @"C:\Windows\Fonts\arial.ttf";

                BaseFont baseFont =
                    BaseFont.CreateFont(
                        fontPath,
                        BaseFont.IDENTITY_H,
                        BaseFont.EMBEDDED);

                iTextSharp.text.Font arabicFont =
                    new iTextSharp.text.Font(
                        baseFont,
                        11f,
                        iTextSharp.text.Font.NORMAL);

                // Title
                Paragraph title =
                    new Paragraph(
                        reportName,
                        arabicFont);

                title.Alignment =
                    Element.ALIGN_CENTER;

                document.Add(title);

                document.Add(
                    new Paragraph(" "));

                int visibleColumns =
                    dgv.Columns
                    .GetColumnCount(
                        DataGridViewElementStates.Visible);

                PdfPTable table =
                    new PdfPTable(
                        visibleColumns);

                table.WidthPercentage =
                    100f;

                table.RunDirection =
                    PdfWriter.RUN_DIRECTION_RTL;

                // Headers
                foreach (
                    DataGridViewColumn column
                    in dgv.Columns)
                {
                    if (!column.Visible)
                        continue;

                    PdfPCell headerCell =
                        new PdfPCell(
                            new Phrase(
                                column.HeaderText,
                                arabicFont));

                    headerCell.HorizontalAlignment =
                        Element.ALIGN_CENTER;

                    table.AddCell(
                        headerCell);
                }

                // Rows
                foreach (
                    DataGridViewRow row
                    in dgv.Rows)
                {
                    if (row.IsNewRow)
                        continue;

                    foreach (
                        DataGridViewColumn column
                        in dgv.Columns)
                    {
                        if (!column.Visible)
                            continue;

                        string value =
                            row.Cells[column.Name]
                            .Value?
                            .ToString()
                            ?? "";

                        PdfPCell cell =
                            new PdfPCell(
                                new Phrase(
                                    value,
                                    arabicFont));

                        cell.HorizontalAlignment =
                            Element.ALIGN_CENTER;

                        table.AddCell(
                            cell);
                    }
                }

                document.Add(table);

                document.Close();

                MessageBox.Show(
                    "تم تصدير التقرير PDF بنجاح",
                    "نجاح",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                Process.Start(
                    saveFileDialog.FileName);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "خطأ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        public static void PrintDataGridView(
    DataGridView dgv)
        {
            try
            {
                if (dgv.Rows.Count == 0)
                {
                    MessageBox.Show(
                        "لا توجد بيانات للطباعة",
                        "تنبيه",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                _printDGV = dgv;
                _currentRow = 0;

                PrintDocument printDocument =
                    new PrintDocument();

                printDocument.DefaultPageSettings
                    .Landscape = true;

                printDocument.PrintPage +=
                    PrintDocument_PrintPage;

                PrintPreviewDialog preview =
                    new PrintPreviewDialog();

                preview.Document =
                    printDocument;

                preview.WindowState =
                    FormWindowState.Maximized;

                preview.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "خطأ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        private static void PrintDocument_PrintPage(
         object sender,
         PrintPageEventArgs e)
        {
            System.Drawing.Font font =
                new System.Drawing.Font(
                    "Arial",
                    10f);

            int startX = 50;
            int startY = 50;

            int rowHeight = 30;
            int columnWidth = 150;

            int x = startX;
            int y = startY;

            // Headers
            foreach (
                DataGridViewColumn column
                in _printDGV.Columns)
            {
                if (!column.Visible)
                    continue;

                e.Graphics.DrawRectangle(
                    Pens.Black,
                    x,
                    y,
                    columnWidth,
                    rowHeight);

                e.Graphics.DrawString(
                    column.HeaderText,
                    font,
                    Brushes.Black,
                    x + 5,
                    y + 5);

                x += columnWidth;
            }

            y += rowHeight;

            // Rows
            while (_currentRow
                < _printDGV.Rows.Count)
            {
                x = startX;

                DataGridViewRow row =
                    _printDGV.Rows[
                        _currentRow];

                if (row.IsNewRow)
                {
                    _currentRow++;

                    continue;
                }

                foreach (
                    DataGridViewColumn column
                    in _printDGV.Columns)
                {
                    if (!column.Visible)
                        continue;

                    e.Graphics.DrawRectangle(
                        Pens.Black,
                        x,
                        y,
                        columnWidth,
                        rowHeight);

                    string value =
                        row.Cells[
                            column.Name]
                        .Value?
                        .ToString()
                        ?? "";

                    e.Graphics.DrawString(
                        value,
                        font,
                        Brushes.Black,
                        x + 5,
                        y + 5);

                    x += columnWidth;
                }

                y += rowHeight;

                _currentRow++;

                // Page break
                if (y + rowHeight >
                    e.MarginBounds.Bottom)
                {
                    e.HasMorePages =
                        true;

                    return;
                }
            }

            e.HasMorePages =
                false;
        }
    }
}
