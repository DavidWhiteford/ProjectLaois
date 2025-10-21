using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Laois
{
    public class Tiles : MonoBehaviour
    {
        Vector2Int gridIndex;

        GlobalHelpers.TileType tileType;

        Tile tile;

        public Tiles(Vector2Int gridIndex, GlobalHelpers.TileType tileType, Tile tile)
        {
            this.gridIndex = gridIndex;
            this.tileType = tileType;
            this.tile = tile;
        }

        public void SetTileType(GlobalHelpers.TileType tileType)
        {
            this.tileType = tileType;
        }

        public GlobalHelpers.TileType GetTileType()
        {
            return this.tileType;
        }

        public void SetTileGridIndex(Vector2Int gridIndex)
        {
            this.gridIndex = gridIndex;
        }

        public Vector2Int GetTileGridIndex()
        {
            return gridIndex;
        }

        public Tile GetTile()
        {
            return tile;
        }

        public void SetTile(Tile tile)
        {
            this.tile = tile;
        }
    }
}
