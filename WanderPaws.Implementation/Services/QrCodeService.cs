using QRCoder;
using WanderPaws.Application.Interfaces;

namespace WanderPaws.Implementation.Services
{
    public class QrCodeService : IQrCodeService
    {
        public byte[] GenerateQrCode(string data, int pixelsPerModule = 20)
        {
            using var qrGenerator = new QRCodeGenerator();
            using var qrCodeData = qrGenerator.CreateQrCode(data, QRCodeGenerator.ECCLevel.Q);
            using var qrCode = new PngByteQRCode(qrCodeData);

            return qrCode.GetGraphic(pixelsPerModule);
        }

        public string GenerateQrCodeBase64(string data, int pixelsPerModule = 20)
        {
            var qrCodeBytes = GenerateQrCode(data, pixelsPerModule);
            return Convert.ToBase64String(qrCodeBytes);

            //return $"data:image/png;base64,{Convert.ToBase64String(qrCodeBytes)}";
        }
    }
}
