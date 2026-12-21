using WorldExplorer.Services;

namespace WorldExplorer.Controls
{
    public partial class ProfileAvatar : ContentView
    {
        private int _refreshVersion;

        public ProfileAvatar()
        {
            InitializeComponent();

            Loaded += Avatar_Loaded;
            Unloaded += Avatar_Unloaded;
        }


        // Load the profile image

        private async void Avatar_Loaded(
            object? sender, EventArgs e)
        {
            ProfileImageService.ImageChanged -=
                ProfileImage_Changed;

            ProfileImageService.ImageChanged +=
                ProfileImage_Changed;

            await RefreshImageAsync();
        }


        // Unsubscribe when the component is removed

        private void Avatar_Unloaded(
            object? sender, EventArgs e)
        {
            ProfileImageService.ImageChanged -=
                ProfileImage_Changed;

            _refreshVersion++;
        }


        // Refresh after selecting or removing an image

        private async void ProfileImage_Changed(
            object? sender, EventArgs e)
        {
            await RefreshImageAsync();
        }


        // Display the image or default initials

        private async Task RefreshImageAsync()
        {
            int version = ++_refreshVersion;

            var image =
                await ProfileImageService.LoadImageAsync();

            if (version != _refreshVersion)
                return;

            AvatarImage.Source = image;

            AvatarImage.IsVisible = image != null;

            InitialsLabel.IsVisible = image == null;
        }
    }
}