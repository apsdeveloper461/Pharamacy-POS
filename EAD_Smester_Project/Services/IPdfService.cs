namespace EAD_Smester_Project.Services;

public interface IPdfService
{
    string GenerateOrderPdf(int orderId, string outputDirectory);
}
