namespace CodeBase.Editor.Models
{
  public struct StatModifiers
  {
    public float Flat;
    public float Additive;
    public float Multiplicative;

    public static StatModifiers Default => new()
    {
      Flat = 0f,
      Additive = 0f,
      Multiplicative = 1f
    };
  }
}