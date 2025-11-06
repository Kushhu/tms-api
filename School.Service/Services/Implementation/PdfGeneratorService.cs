// <copyright file="FeeReceiptPdfService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>16-04-2025</date>
// <summary>Implementation of Pdf service operation</summary>

using PdfSharpCore.Drawing;
using PdfSharpCore.Pdf;
using School.Tenant.Service.Services.Interface;
using School.Data.Results;

namespace School.Tenant.Service.Services.Implementation
{
    public class PdfGeneratorService : IPdfGeneratorService
    {
        #region 'Student fee Creation'
        /// <summary>
        /// Create pdf content and return in byte
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public byte[] GeneratePdf(StudentFeeResult model, string schoolName)
        {
            var document = new PdfDocument();
            var page = document.AddPage();
            var gfx = XGraphics.FromPdfPage(page);

            var fonts = GetFonts();
            int y = 40;
            int margin = 60;

            y = DrawHeader(gfx, page, fonts, schoolName, y);
            y = DrawStudentInfo(gfx, page, fonts, model, y, margin);
            y = DrawFeeTable(gfx, page, fonts, model, y, margin);
            y = DrawCommentsAndFooter(gfx, page, fonts, model, y, margin);

            using var stream = new MemoryStream();
            document.Save(stream, false);
            return stream.ToArray();
        }

        #endregion

        #region 'Helper Function'
        /// <summary>
        /// Get font style
        /// </summary>
        /// <returns></returns>
        private (XFont header, XFont subHeader, XFont body, XFont bold) GetFonts()
        {
            return (
                new XFont("Arial", 16, XFontStyle.Bold),
                new XFont("Arial", 12, XFontStyle.Regular),
                new XFont("Arial", 10, XFontStyle.Regular),
                new XFont("Arial", 10, XFontStyle.Bold)
            );
        }

        /// <summary>
        /// Draw header - header font style, title
        /// </summary>
        /// <param name="gfx"></param>
        /// <param name="page"></param>
        /// <param name="fonts"></param>
        /// <param name="title"></param>
        /// <param name="y"></param>
        /// <returns></returns>
        private int DrawHeader(XGraphics gfx, PdfPage page, (XFont header, XFont subHeader, XFont body, XFont bold) fonts, string? title, int y)
        {
            gfx.DrawString(title ?? "", fonts.header, XBrushes.Black, new XRect(0, y, page.Width, 30), XStringFormats.TopCenter);
            y += 30;
            gfx.DrawString("Fee Receipt", fonts.subHeader, XBrushes.Black, new XRect(0, y, page.Width, 20), XStringFormats.TopCenter);
            return y + 40;
        }

        /// <summary>
        /// Draw Student info part
        /// </summary>
        /// <param name="gfx"></param>
        /// <param name="page"></param>
        /// <param name="fonts"></param>
        /// <param name="fonts"></param>
        /// <param name="y"></param>
        /// <param name="margin"></param>
        /// <returns></returns>
        private int DrawStudentInfo(XGraphics gfx, PdfPage page, (XFont header, XFont subHeader, XFont body, XFont bold) fonts, StudentFeeResult model, int y, int margin)
        {
            gfx.DrawString($"Student Name: {model.Student}", fonts.body, XBrushes.Black, new XPoint(margin, y));
            gfx.DrawString($"Date: {DateTime.Now:dd-MM-yyyy}", fonts.body, XBrushes.Black,
                new XRect(0, y, page.Width - margin, 20), XStringFormats.TopRight);

            y += 20;
            gfx.DrawString($"Email: {model.Email}", fonts.body, XBrushes.Black, new XPoint(margin, y));
            y += 20;
            gfx.DrawString($"Phone: {model.Phone}", fonts.body, XBrushes.Black, new XPoint(margin, y));
            y += 20;
            gfx.DrawString($"Class: {model.Class}", fonts.body, XBrushes.Black, new XPoint(margin, y));
            return y + 40;
        }

        /// <summary>
        /// Draw Fee Table info part
        /// </summary>
        /// <param name="gfx"></param>
        /// <param name="page"></param>
        /// <param name="fonts"></param>
        /// <param name="fonts"></param>
        /// <param name="y"></param>
        /// <param name="margin"></param>
        /// <returns></returns>
        private int DrawFeeTable(XGraphics gfx, PdfPage page, (XFont header, XFont subHeader, XFont body, XFont bold) fonts, StudentFeeResult model, int y, int margin)
        {
            gfx.DrawString("Fee Details:", fonts.body, XBrushes.Black, new XPoint(margin, y));
            y += 20;

            int rowHeight = 20;
            int totalWidth = (int)(page.Width - (2 * margin));
            int colWidth = totalWidth / 3;

            int col1X = margin;
            int col2X = col1X + colWidth;
            int col3X = col2X + colWidth;

            DrawTableCell(gfx, col1X, y, colWidth, rowHeight, "Type", fonts.body);
            DrawTableCell(gfx, col2X, y, colWidth, rowHeight, "Mode", fonts.body);
            DrawTableCell(gfx, col3X, y, colWidth, rowHeight, "Amount", fonts.body);
            y += rowHeight;

            DrawTableCell(gfx, col1X, y, colWidth, rowHeight, model.FeeTypeName ?? "", fonts.body);
            DrawTableCell(gfx, col2X, y, colWidth, rowHeight, model.FeeModeName ?? "", fonts.body);
            DrawTableCell(gfx, col3X, y, colWidth, rowHeight, $"Rs {model.Amount:N2}", fonts.body);
            return y + rowHeight + 30;
        }

        /// <summary>
        /// Draw table cell
        /// </summary>
        /// <param name="gfx"></param>
        /// <param name="x"></param>
        /// <param name="y"></param>
        /// <param name="width"></param>
        /// <param name="height"></param>
        /// <param name="text"></param>
        /// <param name="font"></param>
        /// <returns></returns>
        private void DrawTableCell(XGraphics gfx, int x, int y, int width, int height, string text, XFont font)
        {
            gfx.DrawRectangle(XPens.Black, x, y, width, height);
            gfx.DrawString(text, font, XBrushes.Black, new XRect(x + 5, y + 3, width, height), XStringFormats.TopLeft);
        }

        /// <summary>
        /// Draw footer
        /// </summary>
        /// <param name="gfx"></param>
        /// <param name="page"></param>
        /// <param name="y"></param>
        /// <param name="model"></param>
        /// <param name="fonts"></param>
        /// <param name="margin"></param>
        /// <returns></returns>
        private int DrawCommentsAndFooter(XGraphics gfx, PdfPage page, (XFont header, XFont subHeader, XFont body, XFont bold) fonts, StudentFeeResult model, int y, int margin)
        {
            if (!string.IsNullOrWhiteSpace(model.Comment))
            {
                gfx.DrawString($"Comments: {model.Comment}", fonts.bold, XBrushes.Black, new XPoint(margin, y));
                y += 20;
            }

            if (!string.IsNullOrWhiteSpace(model.ReceiverName))
            {
                gfx.DrawString($"Received By: {model.ReceiverName}", fonts.bold, XBrushes.Black, new XPoint(margin, y));
            }

            gfx.DrawString("Authorized Signature", fonts.bold, XBrushes.Black,
                new XRect(0, y, page.Width - margin, 20), XStringFormats.TopRight);

            y += 40;
            gfx.DrawString("Thank you for your payment!", fonts.body, XBrushes.Gray,
                new XRect(0, y, page.Width, 20), XStringFormats.Center);

            return y;
        }
        #endregion
    }
}
