using ClosedXML.Excel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using WhatsAppBulkSender.Mobile.Services.Interfaces;
using Contact = WhatsAppBulkSender.Mobile.Models.Contact;
namespace WhatsAppBulkSender.Mobile.Services
{
    public class ExcelService : IExcelService
    {
        public async Task<string> ExportContactsToExcelAsync(List<Contact> validContacts, List<Contact> invalidContacts)
        {
            try
            {
                var fileName = $"WhatsApp_Contacts_Export_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
                var filePath = Path.Combine(FileSystem.CacheDirectory, fileName);

                await Task.Run(() =>
                {
                    using var workbook = new XLWorkbook();
                    var worksheet = workbook.Worksheets.Add("Contacts");

                    int currentRow = 1;

                    // Add valid contacts
                    if (validContacts.Any())
                    {
                        // Header for valid numbers
                        worksheet.Cell(currentRow, 1).Value = "VALID_NUMBERS_START";
                        worksheet.Cell(currentRow, 1).Style.Font.FontColor = XLColor.Green;
                        worksheet.Cell(currentRow, 1).Style.Font.Bold = true;
                        currentRow++;

                        // Add valid contacts data
                        foreach (var contact in validContacts)
                        {
                            //foreach (var mobile in contact.Phone) {
                                
                            //}
                            worksheet.Cell(currentRow, 1).Value = contact.PhoneNumber;
                            worksheet.Cell(currentRow, 2).Value = contact.DisplayName;
                            worksheet.Cell(currentRow, 1).Style.Font.FontColor = XLColor.Green;
                            worksheet.Cell(currentRow, 2).Style.Font.FontColor = XLColor.Green;
                            currentRow++;
                        }

                        // End marker
                        worksheet.Cell(currentRow, 1).Value = "VALID_NUMBERS_END";
                        worksheet.Cell(currentRow, 1).Style.Font.FontColor = XLColor.Green;
                        worksheet.Cell(currentRow, 1).Style.Font.Bold = true;
                        currentRow++;
                    }

                    // Add invalid contacts
                    if (invalidContacts.Any())
                    {
                        // Header for invalid numbers
                        worksheet.Cell(currentRow, 1).Value = "INVALID_NUMBERS_START";
                        worksheet.Cell(currentRow, 1).Style.Font.FontColor = XLColor.Red;
                        worksheet.Cell(currentRow, 1).Style.Font.Bold = true;
                        currentRow++;

                        // Add invalid contacts data
                        foreach (var contact in invalidContacts)
                        {
                            //foreach (var mobile in contact.Phones)
                            //{
                                
                            //}
                            worksheet.Cell(currentRow, 1).Value = contact.PhoneNumber;//OriginalPhoneNumber
                            worksheet.Cell(currentRow, 2).Value = contact.DisplayName;
                            worksheet.Cell(currentRow, 1).Style.Font.FontColor = XLColor.Red;
                            worksheet.Cell(currentRow, 2).Style.Font.FontColor = XLColor.Red;
                            currentRow++;
                        }

                        // End marker
                        worksheet.Cell(currentRow, 1).Value = "INVALID_NUMBERS_END";
                        worksheet.Cell(currentRow, 1).Style.Font.FontColor = XLColor.Red;
                        worksheet.Cell(currentRow, 1).Style.Font.Bold = true;
                        currentRow++;
                    }

                    // Auto-fit columns
                    worksheet.Column(1).AdjustToContents();
                    worksheet.Column(2).AdjustToContents();

                    workbook.SaveAs(filePath);
                });

                return filePath;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error exporting to Excel: {ex.Message}");
                throw;
            }
        }
    }
}
