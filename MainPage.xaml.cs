using CommunityToolkit.Maui;
using CommunityToolkit.Maui.Extensions;
using CommunityToolkit.Maui.Views;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Devices;
using Plugin.Maui.ScreenBrightness;
using System.Text.Json;
using System.Threading.Tasks;


namespace DDs_Cards
{
    public partial class MainPage : ContentPage
    {
        private List<Card> _cards = new List<Card>();
        public MainPage()
        {
            InitializeComponent();

            string[] files = Directory.GetFiles(FileSystem.AppDataDirectory);

            _cards = LoadCards();

            // Загрузка карт
            foreach (var card in _cards.ToList())
            {
                AddCard(null, null, null, null, null, card);
            }
        }


        // Функция добавления карт
        internal async Task AddCard(object sender, EventArgs e, string cardName, Image image, string selectedImagePath = null, Card card = null)
        {
            if (card == null)
            {
                card = new Card(cardName, image, selectedImagePath);

                _cards.Add(card);
                SaveCards(_cards);
            }
            var CardGrid = new Grid
            {
                HeightRequest = 200,
                Margin = new Thickness(0, 0, 0, 10),
                BindingContext = card
            };

            var label = new Label
            {
                Text = card.Name,
                Shadow = new Shadow
                {
                    Offset = new Point(1, 1),
                    Opacity = 1,
                    Radius = 0
                },
                FontSize = 30,
                Margin = 10,
                TextColor = Colors.White,
                HorizontalOptions = LayoutOptions.Start,
                VerticalOptions = LayoutOptions.Start,
            };

            var displayInfo = DeviceDisplay.Current.MainDisplayInfo;
            var cardButton = new ImageButton
            {
                HeightRequest = 200,
                Source = card.SelectedImage.Source,
                BorderColor = card.BorderColor,
                Aspect = Aspect.AspectFill,
                BorderWidth = 0,
                Command = new Command(() => ShowCard(card.SelectedImage))
            };

            cardButton.SizeChanged += (s, e) =>
            {
                var button = (ImageButton)s;
                button.Clip = new RoundRectangleGeometry
                {
                    CornerRadius = new CornerRadius(10),
                    Rect = new Rect(0, 0, button.Width, button.Height)
                };
            };

            cardButton.Pressed += async (s, e) =>
            {
                await cardButton.FadeTo(0.5, 100);
            };

            cardButton.Released += async (s, e) =>
            {
                await cardButton.FadeTo(1.0, 100);
            };

            var closeButton = new Button
            {
                Text = "X",
                TextColor = Colors.White,
                FontSize = 20,
                HeightRequest = 15,
                WidthRequest = 15,
                VerticalOptions = LayoutOptions.Start,
                HorizontalOptions = LayoutOptions.End,
                Margin = 10,
                BackgroundColor = Color.FromRgba(0, 0, 0, 0)
            };

            closeButton.Clicked += async (s, e) =>
            {
                var button = s as Button;
                var cardGrid = button.Parent as Grid;
                var isUserAgree = await Application.Current.MainPage.DisplayAlert($"Удалить карту \"{label.Text}\"?",
                                                                                  "Вы уверены что хотите удалить карту?",
                                                                                  "Да",
                                                                                  "Нет");
               
                if (isUserAgree) await RemoveCardAsync(card, cardGrid);
            };

            var overlay = new BoxView
            {
                CornerRadius = 10,
                Background = new RadialGradientBrush
                {
                    GradientStops = new GradientStopCollection
                    {
                        new GradientStop(Colors.Transparent, 0.3f),
                        new GradientStop(Colors.Black, 1f)
                    }
                },
                Opacity = 0.5,
                InputTransparent = true
            };

            CardGrid.Children.Add(cardButton);
            CardGrid.Children.Add(overlay);
            CardGrid.Children.Add(closeButton);
            CardGrid.Children.Add(label);

            CardList.Children.Add(CardGrid);
        }

        // Функция вызова попапа для введения данных карты
        public async void ShowPopup(object sender, EventArgs e)
        {
            AddCardPopup popup = new AddCardPopup(400, 500, this);

            await this.ShowPopupAsync(popup, new PopupOptions
            {
                Shape = null,
                Shadow = null
            });
        }


        // Функция отображения карты
        public async Task ShowCard(Image image)
        {

            var displayInfo = DeviceDisplay.Current.MainDisplayInfo; 

            float primalBrightness = ScreenBrightness.Default.Brightness; // Начальная яркость
            Console.WriteLine(primalBrightness);
            ScreenBrightness.Default.Brightness = 1;
            
            // Попап для самой карты
            Popup popup = new Popup
            {
                BackgroundColor = Colors.Transparent,
                Content = new Border
                {
                    Stroke = Colors.Transparent,
                    WidthRequest = displayInfo.Width / displayInfo.Density+50,
                    HeightRequest = displayInfo.Height / displayInfo.Density,
                    Content = new Image
                    {
                        Margin = 0,
                        Rotation = 90,
                        Source = image.Source,
                        HorizontalOptions = LayoutOptions.Fill,
                        VerticalOptions = LayoutOptions.Fill,
                        Aspect = Aspect.AspectFit
                    }
                }
            };
            await this.ShowPopupAsync(popup, new PopupOptions
            {
                CanBeDismissedByTappingOutsideOfPopup = true,
                Shape = null,
                Shadow = null
            });
            ScreenBrightness.Default.Brightness = primalBrightness;
        }

        // Удалить карту
        private async Task RemoveCardAsync(Card card, Grid cardGrid)
        {
            File.Delete(card.ImagePath);
            
            _cards.Remove(card);

            SaveCards(_cards);

            CardList.Children.Remove(cardGrid);
        }

        // Сохранение карты
        internal void SaveCards(List<Card> cards)
        {
            var dtoList = cards.Select(c => c.ToDto()).ToList();
            string json = JsonSerializer.Serialize(dtoList);

            string filePath = System.IO.Path.Combine(FileSystem.AppDataDirectory, "cards.json");
            File.WriteAllText(filePath, json);
        }

        // Загрузка карты
        internal List<Card> LoadCards()
        {
            string filePath = System.IO.Path.Combine(FileSystem.AppDataDirectory, "cards.json");
            if (!File.Exists(filePath))
                return new List<Card>();

            string json = File.ReadAllText(filePath);
            var dtoList = JsonSerializer.Deserialize<List<CardDTO>>(json);
            return dtoList.Select(dto => Card.FromDto(dto)).ToList();
        }
    }
}