using System;

[Serializable]
public struct PlantData : IEquatable<PlantData>
{
    public enum Shape
    {
        Shapeless,
        NotHeart,
        Heart
    }

    public enum Color
    {
        Colorless,
        Red,
        Black
    }

    public int number;
    public Shape shape;
    public Color color;

    public PlantData(int n, Color c, Shape s)
    {
        number = n;
        color = c;
        shape = s;
    }

    public bool Equals(PlantData other)
    {
        return number == other.number && shape == other.shape && color == other.color;
    }
    public override bool Equals(object? obj)
    {
        return obj is PlantData other && Equals(other);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(number, shape, color);
    }

    public static bool operator ==(PlantData left, PlantData right) => left.Equals(right);
    public static bool operator !=(PlantData left, PlantData right) => !left.Equals(right);
}
