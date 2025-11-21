using CommunityToolkit.Maui;
using CommunityToolkit.Maui.Views;
using Microsoft.Maui.Controls.Shapes;
using CommunityToolkit.Maui.Extensions;
using Microsoft.Maui.Media;
using System.ComponentModel.Design;

namespace DDs_Cards
{
    // Класс попапа добавления карты
    internal class AddCardPopup : Popup
    {
        private readonly MainPage _mainPage;
        private bool _isClosing = false;
        private Image _selectedImage;
        private string _selectedImagePath;

        public AddCardPopup(int width, int height, MainPage page)
        {
            CanBeDismissedByTappingOutsideOfPopup = true;
            _mainPage = page;
            BackgroundColor = Colors.Transparent;
            Padding = 20;

            // Анимация вызова
            Opened += (s, e) =>
            {
                Content.Opacity = 0;
                Content.TranslationY = 200;
                Content.FadeTo(1, 500);
                Content.TranslateTo(0, 0, 300);

            };

            var textBox = new Entry
            {
                Placeholder = "Введите название карты",
                TextColor = Colors.White,
                BackgroundColor = Colors.Black,
                WidthRequest = width - 100,
                Margin = 20
            };

            // Кнопка добавления карты
            Button button = new Button
            {
                Margin = 20,
                Text = "Добавить",
                IsEnabled = false,
                Command = new Command(async () =>
                {
                    CanBeDismissedByTappingOutsideOfPopup = false;
                    
                    // Системное предупреждение об отсутствии изображения
                    if (_selectedImage.Source == null)
                    {
                        await Application.Current.MainPage.DisplayAlert("Предупреждение","Нужно выбрать изображение!","ОК");
                        CanBeDismissedByTappingOutsideOfPopup = true;
                        return;
                    }

                    // Копируем изображение во внутренее хранилище
                    await SaveToAppFolderAsync(_selectedImagePath);
                    
                    // Добавляем на страницу
                    _mainPage.AddCard(null, null, textBox.Text.Trim(), _selectedImage, _selectedImagePath);
                    IsEnabled = false;
                    await CloseWithAnimation();
                })
            };

            Image previewImage = new Image 
            { 
                HeightRequest = 200,
                Aspect = Aspect.AspectFill
            };

            _selectedImage = new Image
            {
                HeightRequest = 200,
                Aspect = Aspect.AspectFill
            };

            textBox.TextChanged += (s, e) => {
                button.IsEnabled = !string.IsNullOrWhiteSpace(e.NewTextValue) ? true : false;
            };

            Content = new Border
            {
                BackgroundColor = Colors.Black,
                StrokeShape = new RoundRectangle { CornerRadius = new CornerRadius(40, 20, 20, 40) },
                WidthRequest = width,
                HeightRequest = height,

                Content = new VerticalStackLayout
                {
                    Padding = 20,
                    Children = {
                    new Label
                    {
                        Text = "Добавить новую карту",
                        FontSize = 18,
                        VerticalOptions=LayoutOptions.Center,
                        HorizontalOptions=LayoutOptions.Center
                    },
                    textBox,
                    new Button
                    {
                        Text = "Выбрать фото",
                        Margin = 5,
                        Command = new Command (() => OpenGalleryAndGetPhoto(previewImage))
                    },
                    new Label
                    {
                        Text = "Предпросмотр фото",
                        TextColor = Colors.Gray,
                        FontSize = 12,
                        Margin = 5,
                        HorizontalOptions = LayoutOptions.Center
                    },
                    previewImage,
                    button
                }
                }
            };

        }

        /* Анимация закрытия, работает криво, ибо при CanBeDismissedByTappingOutsideOfPopup = true
        попапа уничтожается быстрее чем проигрывается анимация, подписка на Closed не даёт результата
        На будущее: юзать sfPopup, а не Communitytoolkit.Popup
         */
        private async Task CloseWithAnimation()
        {
            if (_isClosing) return;

            _isClosing = true;

            await Task.WhenAll(
                Content.FadeTo(0, 250),
                Content.TranslateTo(0, -200, 300)
            );
            await CloseAsync();
        }

        // Функция выбора изображения из галереи
        public async void OpenGalleryAndGetPhoto(Image PreviewImage) 
        {
            string action = await Application.Current.MainPage.DisplayActionSheet(
                "Что вы хотите сделать?",
                "Отмена", null,
                "Сделать фото",
                "Выбрать из галереи");

            FileResult result = null;
            
            if (action == "Сделать фото")
            {
                result = await MediaPicker.CapturePhotoAsync();
            }
            else if (action == "Выбрать из галереи")
            {
                result = await MediaPicker.PickPhotoAsync(new MediaPickerOptions
                {
                    Title = "Выберите изображение"
                });
            }
            
            if (result == null) return;
            
            PreviewImage.Source = ImageSource.FromFile(result.FullPath);
            _selectedImage.Source = ImageSource.FromFile(result.FullPath);


            _selectedImagePath = result.FullPath;
        }

        // Функция сохранения во внутреннюю папку проекта
        private async Task SaveToAppFolderAsync(string sourcePath)
        {
            // Папка приложения
            string destFolder = FileSystem.AppDataDirectory;

            // Имя файла
            string fileName = System.IO.Path.GetFileName(sourcePath);

            // Путь, куда копировать
            string destPath = System.IO.Path.Combine(destFolder, fileName);

            // Копируем файл
            using var sourceStream = File.OpenRead(sourcePath);
            using var destStream = File.Create(destPath);

            await sourceStream.CopyToAsync(destStream);

            _selectedImagePath = destPath;

            Console.WriteLine("Image saved to: " + destPath);
        }
    }
}