namespace WanderPaws.Application.Interfaces
{
    public interface IQrCodeService
    {
        byte[] GenerateQrCode(string data, int pixelsPerModule = 20);
        string GenerateQrCodeBase64(string data, int pixelsPerModule = 20);
    }
}
