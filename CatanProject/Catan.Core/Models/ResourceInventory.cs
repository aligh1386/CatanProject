
namespace Catan.Core.Models
{
    //این کلاس موجودی منابع هر بازیکن را نگهداری می‌کند.
    public class ResourceInventory
    {
        public int Wood { get; private set; }

        public int Brick { get; private set; }

        public int Wool { get; private set; }

        public int Grain { get; private set; }

        public int Ore { get; private set; }

        // متد اد کردن
        public void Add(ResourceType type, int amount)
        {
            if (amount <= 0)
                return;

            switch (type)
            {
                case ResourceType.Wood:
                    Wood += amount;
                    break;

                case ResourceType.Brick:
                    Brick += amount;
                    break;

                case ResourceType.Wool:
                    Wool += amount;
                    break;

                case ResourceType.Grain:
                    Grain += amount;
                    break;

                case ResourceType.Ore:
                    Ore += amount;
                    break;
            }
        }

        // متد پاک کردن یا کم کردن
        public bool Remove(ResourceType type, int amount)
        {
            if (amount <= 0)
                return false;

            if (GetAmount(type) < amount)
                return false;

            switch (type)
            {
                case ResourceType.Wood:
                    Wood -= amount;
                    break;

                case ResourceType.Brick:
                    Brick -= amount;
                    break;

                case ResourceType.Wool:
                    Wool -= amount;
                    break;

                case ResourceType.Grain:
                    Grain -= amount;
                    break;

                case ResourceType.Ore:
                    Ore -= amount;
                    break;

                default:
                    return false;
            }

            return true;
        }

        // متد دریافت مقدار
        public int GetAmount(ResourceType type)
        {
            switch (type)
            {
                case ResourceType.Wood:
                    return Wood;

                case ResourceType.Brick:
                    return Brick;

                case ResourceType.Wool:
                    return Wool;

                case ResourceType.Grain:
                    return Grain;

                case ResourceType.Ore:
                    return Ore;

                default:
                    return 0;
            }
        }

        // متد کل منابع
        public int GetTotalResources()
        {
            return Wood + Brick + Wool + Grain + Ore;
        }
    }
}
