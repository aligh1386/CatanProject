
namespace Catan.Core.Models
{
    public class Tile
    {
        // تعریف متغیر ها
        public int Id { get; private set; }

        public ResourceType? Resource { get; private set; }

        public int NumberToken { get; private set; }

        public bool IsDesert
        {
            get
            {
                return Resource == null;
            }
        }

        // سازنده تابع ورودی ها ایدی + تایپ ریسورس | عدد توکن
        // علت گذاشتن علامت سوال برای ریسورس تایپ این هست حالت نال رو درنظر بگیره فرض بیابان هست
        public Tile(int id, ResourceType? resource, int numberToken)
        {
            Id = id;
            Resource = resource;
            NumberToken = numberToken;
        }
    }
}
