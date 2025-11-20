using Microsoft.Maui.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
namespace DDs_Cards
{
    internal class Card
    {
        public string Name { get; set; }
        public Brush Background { get; set; }
        public Color BorderColor { get; set; }
        public string ImagePath { get; set; }
        public Image SelectedImage { get; set; }
        public Card(string name,Image selectedImage, string imagePath = null)
        {
            Name = name;
            ImagePath = imagePath;
            SelectedImage = selectedImage;

            var random = new Random();
            int r = random.Next(10, 20);
            int g = 10;
            int b = random.Next(10, 20);

            //Color = Color.FromRgb(r, g, b);
            Background = new SolidColorBrush (Color.FromRgb(r, g, b));
            BorderColor = Color.FromRgb(r - 10, g - 10, b - 10);
        }

        // Конвертация В
        public CardDTO ToDto()
        {
            return new CardDTO
            {
                Name = this.Name,
                ImagePath = this.ImagePath,
                BackgroundColor = ((SolidColorBrush)this.Background).Color.ToHex(),
                BorderColor = this.BorderColor.ToHex()
            };
        }


        // Конвертация ИЗ
        public static Card FromDto(CardDTO dto)
        {
            var card = new Card(dto.Name, null, dto.ImagePath);
            card.Background = new SolidColorBrush(Color.FromArgb(dto.BackgroundColor));
            card.BorderColor = Color.FromArgb(dto.BorderColor);
            if (!string.IsNullOrEmpty(dto.ImagePath))
            {
                card.SelectedImage = new Image { Source = ImageSource.FromFile(dto.ImagePath) };
            }
            return card;
        }

    }
}
