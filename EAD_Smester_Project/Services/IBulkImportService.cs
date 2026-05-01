using EAD_Smester_Project.Models;

namespace EAD_Smester_Project.Services;

public interface IBulkImportService
{
    int ImportProductsFromCsv(string csvFilePath);
}
