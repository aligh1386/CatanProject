
using System;

namespace Catan.Core.Models
{
    public class Edge
    {
        // تعریف متغیر ها
        public int Id { get; private set; }

        public int VertexAId { get; private set; } // یک سر یال

        public int VertexBId { get; private set; } // یک دیگر سر یال

        public Guid? OwnerId { get; private set; }

        public bool IsOccupied // تعیین میکنه یال اشغاله یا نه
        {
            get
            {
                return OwnerId != null;
            }
        }

        // سازنده تابع
        public Edge(int id, int vertexAId, int vertexBId)
        {
            if (vertexAId == vertexBId)
            {
                throw new ArgumentException(
                    "An edge must connect two different vertices.");
            }

            Id = id;

            VertexAId = vertexAId;

            VertexBId = vertexBId;

            OwnerId = null;
        }
    }
}
