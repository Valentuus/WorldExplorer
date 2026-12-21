using System.Diagnostics;
using Microsoft.Maui.Storage;

namespace WorldExplorer.Services
{
    public static class ProfileImageService
    {
        private static readonly string _imagePath =
            Path.Combine(
                FileSystem.AppDataDirectory,
                "profile_image");

        private const int MaxImageSize =
            10 * 1024 * 1024;

        public static event EventHandler? ImageChanged;


        // Check whether a profile image exists

        public static bool HasImage()
        {
            return File.Exists(_imagePath);
        }


        // Select and save a profile image

        public static async Task<bool> PickImageAsync()
        {
            var result = await FilePicker.Default.PickAsync(
                new PickOptions
                {
                    PickerTitle = "Choose a profile picture",
                    FileTypes = FilePickerFileType.Images
                });

            if (result == null)
                return false;

            string extension =
                Path.GetExtension(result.FileName)
                    .ToLowerInvariant();

            if (extension != ".jpg" &&
                extension != ".jpeg" &&
                extension != ".png")
            {
                throw new InvalidDataException(
                    "Please select a JPG or PNG image.");
            }

            await using var inputStream =
                await result.OpenReadAsync();

            using var memoryStream = new MemoryStream();

            byte[] buffer = new byte[81920];

            int bytesRead;

            while ((bytesRead = await inputStream.ReadAsync(
                buffer, 0, buffer.Length)) > 0)
            {
                if (memoryStream.Length + bytesRead >
                    MaxImageSize)
                {
                    throw new InvalidDataException(
                        "The image must be smaller than 10 MB.");
                }

                await memoryStream.WriteAsync(
                    buffer, 0, bytesRead);
            }

            byte[] imageBytes = memoryStream.ToArray();

            if (!IsValidImage(imageBytes))
            {
                throw new InvalidDataException(
                    "The selected file is not a valid JPG or PNG.");
            }

            string temporaryPath = _imagePath + ".tmp";

            await File.WriteAllBytesAsync(
                temporaryPath, imageBytes);

            File.Move(temporaryPath, _imagePath, true);

            ImageChanged?.Invoke(null, EventArgs.Empty);

            return true;
        }


        // Check the image file signature

        private static bool IsValidImage(byte[] data)
        {
            if (data.Length < 8)
                return false;

            bool isJpeg =
                data[0] == 0xFF &&
                data[1] == 0xD8 &&
                data[2] == 0xFF;

            bool isPng =
                data[0] == 0x89 &&
                data[1] == 0x50 &&
                data[2] == 0x4E &&
                data[3] == 0x47 &&
                data[4] == 0x0D &&
                data[5] == 0x0A &&
                data[6] == 0x1A &&
                data[7] == 0x0A;

            return isJpeg || isPng;
        }


        // Load the saved profile image

        public static async Task<ImageSource?> LoadImageAsync()
        {
            try
            {
                if (!File.Exists(_imagePath))
                    return null;

                byte[] imageBytes =
                    await File.ReadAllBytesAsync(_imagePath);

                if (!IsValidImage(imageBytes))
                    return null;

                return ImageSource.FromStream(
                    () => new MemoryStream(imageBytes));
            }
            catch (Exception ex) when (
                ex is IOException ||
                ex is UnauthorizedAccessException)
            {
                Debug.WriteLine(ex.Message);

                return null;
            }
        }


        // Remove the saved profile image

        public static void RemoveImage()
        {
            if (File.Exists(_imagePath))
            {
                File.Delete(_imagePath);
            }

            ImageChanged?.Invoke(null, EventArgs.Empty);
        }
    }
}