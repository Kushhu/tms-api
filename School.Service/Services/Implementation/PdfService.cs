// <copyright file="PdfService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Prerak</author>
// <date>22-02-2025</date>
// <summary>Implementation of pdf operation</summary>
using DinkToPdf;
using DinkToPdf.Contracts;
using School.Data.Constants;
using School.Data.Helpers;
using School.Data.Results;
using School.Tenant.Service.Services.Interface;
using System.Globalization;


namespace School.Tenant.Service.Services.Implementation
{

    /// <summary>
    /// Implementation of the recognition interface
    /// </summary>
    public class PdfService : IPdfService
    {
        #region 'Declaration'
        private readonly IConverter _converterService;

        #endregion

        public PdfService(IConverter converterService)
        {
            _converterService = converterService;

            try
            {
                _converterService = new SynchronizedConverter(new PdfTools());
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        /// <summary>
        /// Get student fee pdf
        /// </summary>
        /// <param name="studentFeeResult">Object</param>
        /// <param name="schoolName">string</param>
        public byte[] GenerateFeeReceiptPdf(StudentFeeResult studentFeeResult, string schoolName)
        {
            string templatePath = Path.Combine(Directory.GetCurrentDirectory(), AppPath.Template, Pdf.FeeTemplateFile);
            string htmlContent = File.ReadAllText(templatePath);
            string formattedAmount = studentFeeResult.Amount.ToString("C", new CultureInfo("en-IN"));

            htmlContent = htmlContent.Replace("{{ReceiptNo}}", Utility.GenerateRandomString(9))
                            .Replace("{{SchoolName}}", schoolName)
                            .Replace("{{Date}}", studentFeeResult.CreatedOn.Value.ToString("dd-mm-yy"))
                            .Replace("{{StudentName}}", studentFeeResult.Student)
                            .Replace("{{Email}}", studentFeeResult.Email)
                            .Replace("{{Phone}}", studentFeeResult.Phone)
                            .Replace("{{ClassName}}", studentFeeResult.Class)
                            .Replace("{{FeeType}}", studentFeeResult.FeeTypeName)
                            .Replace("{{FeeMode}}", studentFeeResult.FeeModeName)
                            .Replace("{{Amount}}", $"{formattedAmount:F2}")
                            .Replace("{{Comments}}", string.IsNullOrEmpty(studentFeeResult.Comment) ? "N/A" : studentFeeResult.Comment)
                            .Replace("{{ReceivedBy}}", studentFeeResult.Student);

            var pdfDoc = new HtmlToPdfDocument()
            {
                GlobalSettings = new GlobalSettings()
                {
                    PaperSize = PaperKind.A4,
                    Orientation = Orientation.Portrait
                },
                Objects =
        {
            new ObjectSettings()
            {
                HtmlContent = htmlContent,
                WebSettings = { DefaultEncoding = "utf-8" } 
            }
        }
            };

            return _converterService.Convert(pdfDoc);
        }

    }
}
