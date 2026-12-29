
using System;
using System.Collections.Generic;

namespace Catan.Core.Models
{
    // هر Vertex یک تقاطع در نقشه است که بازیکنان می‌توانند روی آن روستا یا شهر بسازند.
    public class Vertex
    {
        // تعریف متغیر ها
        public int Id { get; private set; }

        public List<int> ConnectedEdgeIds { get; private set; }

        public List<int> AdjacentTileIds { get; private set; }

        public Guid? OwnerId { get; private set; }

        public BuildingType Building { get; private set; }

        // سانزنده تابع
        public Vertex(int id)
        {
            Id = id;

            ConnectedEdgeIds = new List<int>();

            AdjacentTileIds = new List<int>();

            OwnerId = null;

            Building = BuildingType.None;
        }

        //متد اضافه کردن یال متصل
        public void AddConnectedEdge(int edgeId)
        {
            if (!ConnectedEdgeIds.Contains(edgeId))
            {
                ConnectedEdgeIds.Add(edgeId);
            }
        }

        // متد افزودن تایل های مجاور
        public void AddAdjacentTile(int tileId)
        {
            if (!AdjacentTileIds.Contains(tileId))
            {
                AdjacentTileIds.Add(tileId);
            }
        }
    }
}
