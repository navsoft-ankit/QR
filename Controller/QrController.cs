using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QRCoder;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.PixelFormats;
using System.IO;



[ApiController]
[Route("api/qr")]
[Authorize]
public class QrController : ControllerBase
{
    //Using JPEG format for QR code generation
    [HttpGet("jpeg")]
    public IActionResult Getjpeg(string data)
    {
        using var qrGenerator = new QRCodeGenerator();

        var qrCodeData = qrGenerator.CreateQrCode(
            data,
            QRCodeGenerator.ECCLevel.Q
        );

        var pngQr = new PngByteQRCode(qrCodeData);
        byte[] pngBytes = pngQr.GetGraphic(20);

        //for jpeg using this code
        using var inputStream = new MemoryStream(pngBytes);
        using var image = Image.Load<Rgba32>(inputStream);

        using var outputStream = new MemoryStream();

        image.SaveAsJpeg(outputStream, new JpegEncoder
        {
            Quality = 90
        });

        return File(outputStream.ToArray(), "image/jpeg");
    }


    //Using PNG format for QR code generation
    [HttpGet("png")]
    public IActionResult GetPng(string data)
    {
        using var qrGenerator = new QRCodeGenerator();

        var qrCodeData = qrGenerator.CreateQrCode(
            data,
            QRCodeGenerator.ECCLevel.Q
        );

        var qrCode = new PngByteQRCode(qrCodeData);
        byte[] qrCodeBytes = qrCode.GetGraphic(20);

        return File(qrCodeBytes, "image/png");
    }
}

