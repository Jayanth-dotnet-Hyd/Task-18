using System;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

class Program
{
    static void Main()
    {
        
        string inputFolder = @"C:\Images\Inputs";   
        string outputFolder = @"C:\Images\Outputs"; 

       
        if (!Directory.Exists(outputFolder))
        {
            Directory.CreateDirectory(outputFolder);
        }

        
        string[] imageFiles = Directory.GetFiles(inputFolder, "*.*", SearchOption.TopDirectoryOnly);
        var supportedExtensions = new[] { ".jpg", ".jpeg", ".png", ".bmp", ".gif" };

       
        var validImages = imageFiles.Where(file =>
            supportedExtensions.Contains(Path.GetExtension(file).ToLower())).ToList();

        Console.WriteLine($"Found {validImages.Count} images. Processing...");

       
        Parallel.ForEach(validImages, (currentFile) =>
        {
            try
            {
                using (System.Drawing.Image image = System.Drawing.Image.FromFile(currentFile))
                {
                   
                    int thumbWidth = 150;
                    int thumbHeight = 150;

                    using (System.Drawing.Image thumbnail = image.GetThumbnailImage(thumbWidth, thumbHeight, () => false, IntPtr.Zero))
                    {
                        string fileName = Path.GetFileNameWithoutExtension(currentFile);
                        string outputPath = Path.Combine(outputFolder, fileName + "_thumb" + Path.GetExtension(currentFile));

                        thumbnail.Save(outputPath);
                        Console.WriteLine($"Processed: {fileName}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error processing {currentFile}: {ex.Message}");
            }
        });

        Console.WriteLine("All images have been resized to thumbnails successfully!");
    }
}

