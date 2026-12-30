
using System;

namespace Catan.Core.Models
{
    public class GameBoard
    {
        // تعریف متغیر ها
        public const int TileCount = 19; //  تعداد زمین‌ها ثابت است و در طول اجرای برنامه تغییر نمی‌کند
        public const int VertexCount = 54;
        public const int EdgeCount = 72;

        public Tile?[] Tiles { get; private set; } // ؟ برای ارایه خالی هست

        public Vertex?[] Vertices { get; private set; }

        public Edge?[] Edges { get; private set; }

        // سازنده کلاس
        public GameBoard()
        {
            Tiles = new Tile?[TileCount];

            Vertices = new Vertex?[VertexCount];

            Edges = new Edge?[EdgeCount];
        }

        // اضافه کردن تایل
        public void AddTile(Tile tile)
        {
            if (tile == null)
                throw new ArgumentNullException(nameof(tile));

            if (tile.Id < 0 || tile.Id >= TileCount)
                throw new ArgumentException("Invalid tile ID.");

            Tiles[tile.Id] = tile;
        }

        // اضافه کردن ورتکس
        public void AddVertex(Vertex vertex)
        {
            if (vertex == null)
                throw new ArgumentNullException(nameof(vertex));

            if (vertex.Id < 0 || vertex.Id >= VertexCount)
                throw new ArgumentException("Invalid vertex ID.");

            Vertices[vertex.Id] = vertex;
        }

        // اضافه کردن یال
        public void AddEdge(Edge edge)
        {
            if (edge == null)
                throw new ArgumentNullException(nameof(edge));

            if (edge.Id < 0 || edge.Id >= EdgeCount)
                throw new ArgumentException("Invalid edge ID.");

            if (Vertices[edge.VertexAId] == null ||
                Vertices[edge.VertexBId] == null)
            {
                throw new InvalidOperationException(
                    "Both vertices must exist before adding an edge.");
            }

            Edges[edge.Id] = edge;

            Vertices[edge.VertexAId]!.AddConnectedEdge(edge.Id);

            Vertices[edge.VertexBId]!.AddConnectedEdge(edge.Id);
        }

        // تابع برسی کامل بودن
        public bool IsComplete()
        {
            for (int i = 0; i < TileCount; i++)
            {
                if (Tiles[i] == null)
                    return false;
            }

            for (int i = 0; i < VertexCount; i++)
            {
                if (Vertices[i] == null)
                    return false;
            }

            for (int i = 0; i < EdgeCount; i++)
            {
                if (Edges[i] == null)
                    return false;
            }

            return true;
        }
    }
}
