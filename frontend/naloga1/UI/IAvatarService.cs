using System;
using System.IO;
using System.Net.Http;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;

namespace naloga1.UI;

public interface IAvatarService
{
    public void LoadAvatar(Image avatar, string RequestURL);
}

public class AvatarService : IAvatarService
{
    private Color _defaultPlaceholderColor;

    public AvatarService(Color defaultPlaceholderColor)
    {
        _defaultPlaceholderColor = defaultPlaceholderColor;
    }
    
    public async void LoadAvatar(Image avatar, string RequestURL)
    {
        try
        {
            using var client = new HttpClient();
            var bytes = await client.GetByteArrayAsync(RequestURL);
            using var stream = new MemoryStream(bytes);
            avatar.Source = new Bitmap(stream);
        }
        catch (Exception ex)
        {
            // Запасной вариант - цветной прямоугольник
            avatar.Source = CreatePlaceholderImage(40, 40, _defaultPlaceholderColor);
        }
    }
    private Bitmap CreatePlaceholderImage(int width, int height, Color color)
    {
        var writeableBitmap = new WriteableBitmap(
            new PixelSize(width, height), 
            new Vector(96, 96), 
            PixelFormat.Bgra8888);
    
        using (var lockContext = writeableBitmap.Lock())
        {
            // Создаем массив пикселей
            var pixels = new byte[width * height * 4];
        
            // Заполняем массив цветом
            for (int i = 0; i < pixels.Length; i += 4)
            {
                pixels[i] = color.B;     // Blue
                pixels[i + 1] = color.G; // Green
                pixels[i + 2] = color.R; // Red
                pixels[i + 3] = color.A; // Alpha
            }
        
            // Копируем массив в bitmap
            System.Runtime.InteropServices.Marshal.Copy(
                pixels, 0, lockContext.Address, pixels.Length);
        }
    
        return writeableBitmap;
    }
}