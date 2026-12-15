using UnityEngine;

public class PlanetBefore : ATeamBefore
{
    private Type type;
    public enum Type
    {
        asteroidBelt,
        iceBelt,
        slingshotPlanet
    }
    public Type GetPlanetType()
    {
        return type;
    }
    public void SetPlanetType(Type newType)
    {
        type = newType;
    }
}
