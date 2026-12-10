using System;
using UnityEngine;

public abstract class GridObject
{
    public enum ObjectType
    {
        Empty,
        Plant,
    }

    public ObjectType currentType;
}

public class Empty : GridObject
{
    public Empty()
    {
        currentType = ObjectType.Empty;
    }
}

