using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Direction
{
    public Vector2Int direction;
    public Direction(int x ,int y)
    {
        direction.x = x;
        direction.y = y;
    }
    public static implicit operator Vector2Int(Direction direction)
    {
        return direction.direction;
    }
    public static Direction getDirectionFromV2I(Vector2Int vector)
    {
        return GetCardinalAndIntercardinalDirection.DefaultIfEmpty(none).FirstOrDefault(direction => direction == vector);
    }
    Vector2Int GetDirection()
    {
        return direction;
    }

    public static readonly Direction none = new Direction(0, 0);
    public static Direction north = new Direction(0, 1);
    public static Direction south = new Direction(0, -1);
    public static Direction east = new Direction(1, 0);
    public static Direction west = new Direction(-1, 0);
    public static Direction northEast = new Direction(1, 1);
    public static Direction northWest = new Direction(-1, 1);
    public static Direction southEast = new Direction(1, -1);
    public static Direction southWest = new Direction(-1, -1);


    public static List<Direction> GetCardinalDirection = new List<Direction>
    {
        north,
        south,
        east,
        west
    };
    public static List<Direction> GetCardinalAndIntercardinalDirection = new List<Direction>
    {
        north,
        south,
        east,
        west,
        northWest,
        northEast,
        southEast,
        southWest
    };
    public static List<Direction> GetAllDirections = new List<Direction>
    {
        none,
        north,
        south,
        east,
        west,
        northWest,
        northEast,
        southEast,
        southWest
    };
}
