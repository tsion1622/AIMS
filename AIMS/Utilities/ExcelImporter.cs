using ClosedXML.Excel;
using System.Data;
using System.Security.Cryptography;
namespace AIMS.Utilities;

public class ExcelImporter
{
    private IWebHostEnvironment _environment;
    public ExcelImporter(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    public DataTable ToBeImportedDataTable(string path, bool preview)
    {
        var absolutePath = $"{_environment.WebRootPath}\\ImportDocuments\\{path.Split("ImportDocuments")[1]}";

        DataTable datatable = new DataTable();
        int j = 0;
        if (absolutePath.EndsWith(".xlsx"))
        {
            //Open the Excel file using ClosedXML.
            using (XLWorkbook workBook = new XLWorkbook(absolutePath))
            {
                //Read the first Sheet from Excel file.
                IXLWorksheet workSheet = workBook.Worksheet(1);

                //Loop through the Worksheet rows.
                bool firstRow = true;
                foreach (IXLRow row in workSheet.Rows())
                {
                    //Use the first row to add columns to DataTable.
                    if (firstRow)
                    {
                        foreach (IXLCell cell in row.Cells())
                        {
                            datatable.Columns.Add(cell.Value.ToString());
                        }
                        firstRow = false;
                    }
                    else
                    {
                        //Add rows to DataTable.
                        datatable.Rows.Add();
                        int i = 0;
                        foreach (IXLCell cell in row.Cells())
                        {
                            datatable.Rows[datatable.Rows.Count - 1][i] = cell.Value.ToString();
                            i++;
                        }
                        if (preview && j == 100) { break; }
                        j++;
                    }

                }
            }

        }
        else if (absolutePath.EndsWith(".csv"))
        {
            //Read the contents of CSV file.
            string csvData = File.ReadAllText(absolutePath);
            bool firstRow = true;
            //Execute a loop over the rows.
            foreach (string row in csvData.Split('\n'))
            {
                if (!string.IsNullOrEmpty(row))
                {
                    if (firstRow)
                    {
                        foreach (string cell in row.Split(','))
                        {
                            datatable.Columns.Add(cell.Replace("\"", ""));
                        }
                        firstRow = false;
                    }
                    else
                    {
                        //Add rows to DataTable.
                        datatable.Rows.Add();
                        int i = 0;
                        foreach (string cell in row.Split(','))
                        {
                            datatable.Rows[datatable.Rows.Count - 1][i] = cell.Replace("\"", "");
                            i++;
                        }
                        if (preview && j == 100) { break; }
                        j++;
                    }
                }
            }
        }

        return datatable;
    }
    
    public DataTable GetExcelColumns(string path)
    {
        var absolutePath = $"{_environment.WebRootPath}\\ImportDocuments\\{path.Split("ImportDocuments")[1]}";
        DataTable datatable = new DataTable();
        if (path.EndsWith(".xlsx"))
        {
            //Open the Excel file using ClosedXML.
            using (XLWorkbook workBook = new XLWorkbook(absolutePath))
            {
                //Read the first Sheet from Excel file.
                IXLWorksheet workSheet = workBook.Worksheet(1);

                //Loop through the Worksheet rows.
                foreach (IXLRow row in workSheet.Rows())
                {
                    foreach (IXLCell cell in row.Cells())
                    {
                        datatable.Columns.Add(cell.Value.ToString());
                    }
                    break;
                }
            }

        }
        else if (absolutePath.EndsWith(".csv"))
        {
            //Read the contents of CSV file.
            string csvData = File.ReadAllText(absolutePath);

            //Execute a loop over the rows.
            foreach (string row in csvData.Split('\n'))
            {
                if (!string.IsNullOrEmpty(row))
                {
                    foreach (string cell in row.Split(','))
                    {
                        datatable.Columns.Add(cell.Replace("\"", ""));
                    }
                    break;
                }
            }
        }
        return datatable;
    }

    public string Documentupload(IFormFile fromFiles, string location, int userId)
    {
        string uploadpath = _environment.WebRootPath;
        string dest_path = Path.Combine(uploadpath, "ImportDocuments", location, userId.ToString());

        if (!Directory.Exists(dest_path))
        {
            Directory.CreateDirectory(dest_path);
        }
        string sourcefile = Path.GetFileName(fromFiles.FileName);
        string path = Path.Combine(dest_path, sourcefile);

        using (FileStream filestream = new FileStream(path, FileMode.Create))
        {
            fromFiles.CopyTo(filestream);
        }
        return path;
    }

    public string GetHash(IFormFile fromFiles)
    {
        string hash = string.Empty;
        string sourcefile = Path.GetFileName(fromFiles.FileName);

        using (Stream fileStream = fromFiles.OpenReadStream())
        {
            try
            {
                fileStream.Position = 0;
                byte[] hashValue = SHA256.Create().ComputeHash(fileStream);
                hash = BitConverter.ToString(hashValue).Replace("-", String.Empty).ToLower();
            }
            catch (IOException e)
            {
                Console.WriteLine($"I/O Exception: {e.Message}");
            }
            catch (UnauthorizedAccessException e)
            {
                Console.WriteLine($"Access Exception: {e.Message}");
            }
        }
        return hash;
    }
}