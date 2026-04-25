using QRCoder;

namespace EAD_Smester_Project.Services;

public sealed class QrCodeService : IQrCodeService
{
    public byte[] GenerateQrCode(string data, int size = 200)
    {
        using var qrGenerator = new QRCodeGenerator();
        var qrCodeData = qrGenerator.CreateQrCode(data, QRCodeGenerator.ECCLevel.Q);
        using var qrCode = new PngByteQRCode(qrCodeData);

        return qrCode.GetGraphic(size / 10);
    }
}
