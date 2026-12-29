
using System;

namespace Catan.Core.Models
{
    public class Player
    {
        public List<DevelopmentCard> DevelopmentCards { get; private set; }

        // تعیین 5 متغیر برای کلاس پلیر
        public Guid Id { get; set; }

        public string Name { get; set; }

        public string ColorCode { get; set; }

        public int PublicPoints { get; set; }

        public ResourceInventory Resources { get; private set; }

        /*
         * تابع سازنده کلاس پلیر 2 متغیر دریافت کرده 
         * ایدی جدید ساخته میشه 
        */
        public Player(string name, string colorCode)
        {
            Id = Guid.NewGuid();

            Name = name;

            ColorCode = colorCode;

            PublicPoints = 0;

            Resources = new ResourceInventory(); // این باعث میشه هر بازیکن موجودی مخصوص خودشو داشته باشه

            DevelopmentCards = new List<DevelopmentCard>(); // تصال کارت‌ها به Player
        }

        public void AddDevelopmentCard(DevelopmentCard card)
        {
            if (card != null)
            {
                DevelopmentCards.Add(card);
            }
        }

        public bool RemoveDevelopmentCard(DevelopmentCard card)
        {
            return DevelopmentCards.Remove(card);
        }
    }
}
