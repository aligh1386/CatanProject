
using System;

namespace Catan.Core.Models
{
    public class DevelopmentCard
    {
        // تعریف چند متغیر
        public Guid Id { get; private set; }

        public DevelopmentCardType Type { get; private set; }

        public bool IsPlayed { get; private set; }

        // تابع سازنده
        public DevelopmentCard(DevelopmentCardType type)
        {
            Id = Guid.NewGuid();
            Type = type;
            IsPlayed = false;
        }

        // 	کارت را استفاده‌شده علامت‌گذاری می‌کند
        public void Play()
        {
            IsPlayed = true;
        }
    }
}
