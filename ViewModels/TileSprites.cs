using System.Collections.Generic;
using game.Models;

namespace game.ViewModels;

public static class TileSprites
{
    // определение стены/пола/лицевой стены
    private static bool IsFloor(Dungeon d, int x, int y) =>
        d[x, y] is TileKind.Floor or TileKind.Finish;
    private static bool IsWall(Dungeon d, int x, int y) =>
        d[x, y] is TileKind.Wall;
    private static bool IsFace(Dungeon d, int x, int y) =>
        IsWall(d, x, y) && IsFloor(d, x, y + 1);

    // определение левой/правой/открытой стороны (пол, части лицевой)
    private static bool IsLeftSide(Dungeon d, int x, int y) =>
        IsWall(d, x, y) && !IsFace(d, x, y) 
        && (IsFloor(d, x + 1, y) || IsFloor(d, x + 1, y + 1));
    private static bool IsRightSide(Dungeon d, int x, int y) =>
        IsWall(d, x, y) && !IsFace(d, x, y) 
        && (IsFloor(d, x - 1, y) || IsFloor(d, x - 1, y + 1));
    private static bool IsOpenSide(Dungeon d, int x, int y) =>
        IsFloor(d, x, y) || IsFace(d, x, y) || IsFace(d, x, y + 1);

    // определение толстой стены (толстые стены бывают только вертикальными)
    private static bool IsThick(Dungeon d, int x, int y) =>
        IsWall(d, x, y) && !IsFace(d, x, y) 
        && IsOpenSide(d, x - 1, y) && IsOpenSide(d, x + 1, y);

    // определение стыка стен
    private static bool IsJunction(Dungeon d, int x, int y) =>
        IsThick(d, x, y) && IsWall(d, x, y + 1) && !IsWall(d, x, y - 1)
        && (IsFace(d, x - 1, y) || IsFace(d, x + 1, y))
        && d[x - 1, y] != TileKind.Void && d[x + 1, y] != TileKind.Void;

    // определение угла толстой стены
    private static bool IsCornerTop(Dungeon d, int x, int y)
    {
        if (!IsWall(d, x, y) || !IsFloor(d, x, y - 1) || !IsWall(d, x, y + 1) || IsFace(d, x, y + 1))
            return false;
        if (!IsFloor(d, x - 1, y) || !IsFloor(d, x + 1, y))
            return false;
        return IsFace(d, x - 1, y + 1) != IsFace(d, x + 1, y + 1);
    }

    // определение верха толстой стены
    private static bool IsFreeColumnTop(Dungeon d, int x, int y) =>
        IsThick(d, x, y) && IsFloor(d, x, y - 1) && IsWall(d, x, y + 1) && !IsFace(d, x, y + 1)
        && IsFloor(d, x - 1, y) && IsFloor(d, x + 1, y)
        && !IsFace(d, x - 1, y + 1) && !IsFace(d, x + 1, y + 1);

    // выбор крышечки для корректного стыка стен
    private static string? JunctionCap(Dungeon d, int x, int y)
    {
        if (!IsJunction(d, x, y + 1)) return null;

        var faceLeft = IsFace(d, x - 1, y + 1);
        var faceRight = IsFace(d, x + 1, y + 1);

        return faceLeft && faceRight ? "walls/wall_thick_connector" 
            : faceRight ? "walls/wall_thick_top_left_corner"
            : "walls/wall_thick_top_right_corner";
    }

    //верхние части лицевых стен (двухслойная сверху, двухслойные внутренние)
    private static string FaceSprite(Dungeon d, int x, int y)
    {
        var floorLeft = IsFloor(d, x - 1, y);
        var floorRight = IsFloor(d, x + 1, y);
        var columnAbove = IsThick(d, x, y - 1) && IsFloor(d, x - 1, y - 1) 
                          && IsFloor(d, x + 1, y - 1) || IsJunction(d, x, y - 1);

        if (floorLeft && floorRight)
            return columnAbove ? "walls/wall_vert_top" : "walls/wall_top_single"; //одиночная вертикальная стенка
        if (floorLeft)
            return columnAbove ? "walls/wall_left_inner_corner_top" : "walls/wall_left_corner"; //левая часть
        if (floorRight)
            return columnAbove ? "walls/wall_right_inner_corner_top" : "walls/wall_right_corner"; //правая часть
        return columnAbove ? "walls/wall_thick_connector_top" : "walls/wall_top_middle"; //центральная часть
    }

    //нижние части лицевых стен
    private static string FaceLowerSprite(Dungeon d, int x, int y)
    {
        var floorLeft = IsFloor(d, x - 1, y);
        var floorRight = IsFloor(d, x + 1, y);

        return floorLeft && floorRight ? "walls/wall_bottom_single"
            : floorLeft ? "walls/wall_left_corner_2"
            : floorRight ? "walls/wall_right_corner_2"
            : "walls/wall_top_middle_2";
    }

    //толстые стены
    private static string ThickSprite(Dungeon d, int x, int y)
    {
        var wallLeft = IsFace(d, x - 1, y) || IsFace(d, x - 1, y + 1);
        var wallRight = IsFace(d, x + 1, y) || IsFace(d, x + 1, y + 1);
        var capLeft = IsFace(d, x - 1, y + 1);
        var capRight = IsFace(d, x + 1, y + 1);
        var wallAbove = IsWall(d, x, y - 1);
        var floorLeft = IsFloor(d, x - 1, y) && !wallLeft;
        var floorRight = IsFloor(d, x + 1, y) && !wallRight;

        if (IsCornerTop(d, x, y))
            return IsFace(d, x + 1, y + 1) ? "walls/wall_thick_connector_right" : "walls/wall_thick_connector_left";
        if (IsFreeColumnTop(d, x, y))
            return "walls/wall_thick_middle_vert";
        if (IsJunction(d, x, y))
            return "walls/wall_thick_middle_vert";

        if (wallLeft && wallRight)
        {
            if (wallAbove && IsFace(d, x - 1, y) && IsFace(d, x + 1, y))
                return "walls/wall_thick_middle_vert";
            return wallAbove
                ? "walls/wall_thick_central"
                : "walls/wall_thick_connector";
        }

        if (wallAbove && capRight)
            return "walls/wall_thick_connector_right";
        if (wallAbove && capLeft)
            return "walls/wall_thick_connector_left";

        if (IsFloor(d, x, y - 1))
            return floorLeft && !floorRight ? "walls/wall_thick_top_left_corner"
                : floorRight && !floorLeft ? "walls/wall_thick_top_right_corner"
                : "walls/wall_thick_top";

        return "walls/wall_thick_middle_vert";
    }

    // слои под персонажем
    public static IReadOnlyList<string> Back(Dungeon d, int x, int y)
    {
        var layers = new List<string>
        {
            d[x, y] switch
            {
                TileKind.Floor => $"floors/floor_{(x ^ y) % 3 + 1}",
                TileKind.Finish => "floors/floor_finish",
                _ => IsFace(d, x, y) ? FaceLowerSprite(d, x, y) : "void", //нижняя половина лицевой стены
            },
        };

        var faceBelow = IsFace(d, x, y + 1) ? FaceSprite(d, x, y + 1) : null;
        var junctionCap = JunctionCap(d, x, y);
        var thick = IsThick(d, x, y);

        if (!IsFloor(d, x, y) && faceBelow is not null) layers.Add(faceBelow);
        if (!IsFloor(d, x, y) && !IsWall(d, x, y) && junctionCap is not null) layers.Add(junctionCap);

        if (thick)
        {
            //если под толстой стеной лицевая сторона, то ее верх уже есть
            if (faceBelow is null) layers.Add(ThickSprite(d, x, y));
        }
        else if (IsWall(d, x, y) && !IsFace(d, x, y))
        {
            var floorAbove = IsFloor(d, x, y - 1);
            var floorLeft = IsFloor(d, x - 1, y);
            var floorRight = IsFloor(d, x + 1, y);
            var joinsColumn = IsThick(d, x, y - 1);

            if (floorAbove && floorRight && !floorLeft && faceBelow is null)
            {
                //уголок «Г»
                layers.Add("walls/wall_left_inner_corner");
            }
            else if (floorAbove && floorLeft && !floorRight && faceBelow is null)
            {
                //уголок "Ꞁ"
                layers.Add("walls/wall_right_inner_corner");
            }
            else
            {
                if (floorAbove || joinsColumn)
                    layers.Add("walls/wall_bottom_middle");
                if (IsLeftSide(d, x, y) && faceBelow != "walls/wall_right_corner")
                    layers.Add("walls/wall_middle_left");
                if (IsRightSide(d, x, y) && faceBelow != "walls/wall_left_corner")
                    layers.Add("walls/wall_middle_right");
            }

            //нижние углы комнаты
            if (!floorAbove && !joinsColumn && !floorRight && !IsFace(d, x + 1, y) && IsFloor(d, x + 1, y - 1))
                layers.Add("walls/wall_bottom_left_corner");
            if (!floorAbove && !joinsColumn && !floorLeft && !IsFace(d, x - 1, y) && IsFloor(d, x - 1, y - 1))
                layers.Add("walls/wall_bottom_right_corner");
        }

        //верхние углы комнаты
        if (!thick && junctionCap is null && !IsFloor(d, x, y) && IsWall(d, x, y + 1) && !IsFace(d, x, y + 1))
        {
            if (IsFace(d, x + 1, y + 1) && !IsLeftSide(d, x, y))
                layers.Add("walls/wall_top_left_corner");
            if (IsFace(d, x - 1, y + 1) && !IsRightSide(d, x, y))
                layers.Add("walls/wall_top_right_corner");
        }

        return layers;
    }

    //слой над персонажем (верх внутренних стен)
    public static string? Front(Dungeon d, int x, int y)
    {
        if (!IsFloor(d, x, y)) return null;
        if (IsFace(d, x, y + 1)) return FaceSprite(d, x, y + 1);
        if (IsCornerTop(d, x, y + 1) || IsFreeColumnTop(d, x, y + 1)) return "walls/wall_thick_top";
        return JunctionCap(d, x, y);
    }
}