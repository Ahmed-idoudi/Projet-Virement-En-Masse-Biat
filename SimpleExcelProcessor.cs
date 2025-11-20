using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace ProjetBiat
{
    public class SimpleExcelProcessor
    {
        static SimpleExcelProcessor()
        {
            // EPPlus 4.5.3.3 doesn't require explicit licensing
        }

        public static List<string[]> ReadExcelFile(string filePath)
        {
            List<string[]> data = new List<string[]>();

            try
            {
                using (var package = new OfficeOpenXml.ExcelPackage(new FileInfo(filePath)))
                {
                    if (package.Workbook.Worksheets.Count == 0)
                    {
                        MessageBox.Show("Error: The Excel file contains no worksheets.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return data;
                    }
                    var worksheet = package.Workbook.Worksheets[1]; // 1-based index for EPPlus
                    int rowCount = worksheet.Dimension.Rows;
                    int colCount = worksheet.Dimension.Columns;
                    for (int row = 2; row <= rowCount; row++) // Start from 2 to skip header
                    {
                        string[] rowData = new string[colCount];
                        for (int col = 1; col <= colCount; col++)
                        {
                            rowData[col - 1] = worksheet.Cells[row, col].Value?.ToString() ?? "";
                        }
                        data.Add(rowData);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error reading Excel file: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return data;
        }

        public static void GenerateTextFile(List<string[]> excelData, CompanyInfo companyInfo, string outputPath)
        {
            try
            {
                using (StreamWriter writer = new StreamWriter(outputPath, false, Encoding.UTF8))
                {
                    // Generate header line
                    string headerLine = GenerateHeaderLine(companyInfo, excelData);
                    writer.WriteLine(headerLine);

                    // Generate data lines
                    for (int i = 0; i < excelData.Count; i++)
                    {
                        string dataLine = GenerateDataLine(excelData[i], i + 1, companyInfo);
                        writer.WriteLine(dataLine);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error writing file: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string PadNum(string value, int length)
        {
            if (string.IsNullOrEmpty(value)) value = "";
            return value.PadLeft(length, '0').Substring(0, length);
        }

        private static string PadAlpha(string value, int length)
        {
            if (string.IsNullOrEmpty(value)) value = "";
            return value.PadRight(length, ' ').Substring(0, length);
        }

        private static string GenerateHeaderLine(CompanyInfo companyInfo, List<string[]> excelData)
        {
            StringBuilder header = new StringBuilder();
            decimal totalAmount = 0;
            foreach (string[] row in excelData)
            {
                if (row.Length > 0 && decimal.TryParse(row[0], out decimal amount))
                {
                    totalAmount += amount;
                }
            }
            string[] fields = new string[] {
                "1", // Sens (1 NUM)
                "10", // Code valeur (2 NUM)
                PadNum(companyInfo.RibSociete, 20), // RIB donneur d'ordre (20 NUM)
                DateTime.Now.ToString("yyyyMMdd"), // Date d'échéance (8 NUM)
                "0001", // N° du lot (4 NUM)
                "11", // Code enregistrement (2 NUM)
                "788", // Code devise (3 NUM)
                "00000", // Rang (5 NUM)
                PadNum(totalAmount.ToString("F0"), 12), // Montant total (12 NUM)
                PadNum(excelData.Count.ToString(), 10), // Nombre total (10 NUM)
                PadAlpha(companyInfo.RaisonSociale, 30), // Raison sociale (30 ALPHANUM)
                PadAlpha("SAL OCTOBRE 2013", 20), // Référence d'envoi (20 ALPHANUM)
                DateTime.Now.ToString("yyyyMMdd"), // Date de création (8 NUM)
                PadAlpha("", 155) // Filler (155 ALPHANUM)
            };
            int total = 0;
            for (int i = 0; i < fields.Length; i++)
            {
                Console.WriteLine($"Header field {i + 1} length: {fields[i].Length}");
                total += fields[i].Length;
                header.Append(fields[i]);
            }
            Console.WriteLine($"Header total length: {total}");
            return header.ToString();
        }

        private static string GenerateDataLine(string[] rowData, int sequenceNumber, CompanyInfo companyInfo)
        {
            StringBuilder line = new StringBuilder();
            string[] fields = new string[16];
            fields[0] = "1"; // Sens (1 NUM)
            fields[1] = "10"; // Code valeur (2 NUM)
            fields[2] = PadNum(companyInfo.RibSociete, 20); // RIB donneur d'ordre (20 NUM)
            fields[3] = DateTime.Now.ToString("yyyyMMdd"); // Date d'échéance (8 NUM)
            fields[4] = "0001"; // N° du lot (4 NUM)
            fields[5] = "21"; // Code enregistrement (2 NUM)
            fields[6] = "788"; // Code devise (3 NUM)
            fields[7] = "00000"; // Rang (5 NUM)
            string montant = rowData.Length > 4 ? rowData[4] : "0";
            if (decimal.TryParse(montant, out decimal montantVal))
                fields[8] = PadNum(montantVal.ToString("F0"), 12); // Montant (12 NUM)
            else
                fields[8] = "000000000000";
            fields[9] = PadNum(sequenceNumber.ToString(), 7); // N° virement (7 NUM)
            string rib = rowData.Length > 3 ? rowData[3] : "";
            fields[10] = PadNum(rib, 20); // RIB bénéficiaire (20 NUM)
            string nom = rowData.Length > 1 ? rowData[1] : "";
            string prenom = rowData.Length > 2 ? rowData[2] : "";
            string nomComplet = (nom + " " + prenom).Trim();
            fields[11] = PadAlpha(nomComplet, 30); // Nom Bénéficiaire (30 ALPHANUM)
            string matricule = rowData.Length > 0 ? rowData[0] : "";
            fields[12] = PadAlpha(matricule, 20); // Référence Benef (20 ALPHANUM)
            fields[13] = "000"; // FILLER (3 NUM)
            string mois = rowData.Length > 5 ? rowData[5] : "";
            string annee = rowData.Length > 6 ? rowData[6] : "";
            string motif = ($"SAL {mois.ToUpper()} {annee}").Trim();
            fields[14] = PadAlpha(motif, 30); // Motif opération (30 ALPHANUM)
            fields[15] = PadAlpha("", 113); // Filler (113 ALPHANUM)
            int total = 0;
            for (int i = 0; i < fields.Length; i++)
            {
                Console.WriteLine($"Detail field {i + 1} length: {fields[i].Length}");
                total += fields[i].Length;
                line.Append(fields[i]);
            }
            Console.WriteLine($"Detail total length: {total}");
            return line.ToString();
        }
    }

    public class CompanyInfo
    {
        public string RaisonSociale { get; set; }
        public string Adresse { get; set; }
        public string Activite { get; set; }
        public string RibSociete { get; set; }
        public string MatriculeFiscal { get; set; }
        public string Categorie { get; set; }
    }
}