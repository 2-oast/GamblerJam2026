using System;
using UnityEngine;

[CreateAssetMenu(fileName = "NewMutation", menuName = "Mutation")]
public class MutationSO : ScriptableObject
{
    public Vector2Int size;
    [Range(0, 1)]
    public float chance;
    public MutationIdentity[] mutationPattern;
    public Function function;
    public PlantData.Shape outputShape;
    public PlantData.Color outputColor;
    public float minNumber;
    [Tooltip("For use when Function is set to 'Locked'")]
    public int outputNumber;

    [Serializable]
    public struct MutationIdentity
    {
        public bool empty;
        public bool target;
        public bool active;
        public PlantData.Shape shape;
        public PlantData.Color color;
    }
    public enum Function
    {
        Addition,
        Subtraction,
        None,
        Locked
    }

}
