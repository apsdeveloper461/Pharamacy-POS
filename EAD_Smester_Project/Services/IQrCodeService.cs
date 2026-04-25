using System.IO;
using QRCoder;

namespace EAD_Smester_Project.Services;

public interface IQrCodeService
{
    byte[] GenerateQrCode(string data, int size = 200);
}
