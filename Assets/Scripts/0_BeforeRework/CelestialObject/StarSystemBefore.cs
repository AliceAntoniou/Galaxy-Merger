using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class StarSystemBefore : CelestialObjectBefore
{
    [Header("Planets Prefabs")]
    [SerializeField] public AsteroidBeltBefore asteroidBeltBeforePrefab;
    [SerializeField] private int asteroidPrice;
    [SerializeField] public SllingshotPlanetBeforeSpawerBefore slingshotPlanetBeforeSpawerBeforePrefab;
    [SerializeField] private int slingshotPrice;
    [Space]
    [SerializeField] public int starNbr;
    [SerializeField] public int maxPlanets = 1;
    private List<PlanetBefore> planets = new();

    public bool AddAsteroidBelt()
    {
        if (blackhole.stardust < asteroidPrice) return false;
        if (planets.Count >= maxPlanets) return false;

        Vector3 pos = transform.position + new Vector3(0, 0, planets.Count + 1);
        AsteroidBeltBefore planet = Instantiate(asteroidBeltBeforePrefab, pos, transform.rotation);
        planet.transform.localScale = new Vector3(1 + 0.2f * planets.Count, 1 + 0.2f * planets.Count, 1);
        planet.blackhole = blackhole;
        planet.SetTeam(team);

        planets.Add(planet);
        blackhole.stardust -= asteroidPrice;
        asteroidPrice += asteroidPrice / 10;
        return true;
    }
    public bool AddSlingshotPlanetSpawer()
    {
        if (blackhole.stardust < slingshotPrice) return false;
        if (planets.Count >= maxPlanets) return false;

        Vector3 pos = transform.position + new Vector3(0, 0, planets.Count + 1);
        SllingshotPlanetBeforeSpawerBefore planetBefore = Instantiate(slingshotPlanetBeforeSpawerBeforePrefab, pos, transform.rotation);
        planetBefore.transform.localScale = new Vector3(1 + 0.2f * planets.Count, 1 + 0.2f * planets.Count, 1);
        planetBefore.blackhole = blackhole;
        planetBefore.SetTeam(team);

        planets.Add(planetBefore);
        blackhole.stardust -= slingshotPrice;
        slingshotPrice += slingshotPrice / 10;
        return true;
    }
    public bool AddPlanet(PlanetBefore.Type type)
    {
        switch (type)
        {
            case PlanetBefore.Type.asteroidBelt:
                return AddAsteroidBelt();
            case PlanetBefore.Type.iceBelt:
                return false;
            case PlanetBefore.Type.slingshotPlanet:
                return AddSlingshotPlanetSpawer();
        }
        return false;
    }

    void Start()
    {

    }
    private new void Update()
    {
        base.Update();
    }
    private void OnDestroy()
    {
        foreach (var planet in planets)
        {
            if (planet != null)
                Destroy(planet.gameObject);
        }
    }
}
