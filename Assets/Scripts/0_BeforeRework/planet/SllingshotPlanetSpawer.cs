using UnityEngine;

public class SllingshotPlanetBeforeSpawerBefore : PlanetBefore
{
    [SerializeField] private float spawnRate;
    [SerializeField] private SlingshotPlanetBefore slingshotPlanetBeforePrefab;

    void Start()
    {
        InvokeRepeating(nameof(SpawnSlingshotPlanet), spawnRate, spawnRate);
    }

    private void SpawnSlingshotPlanet()
    {
        SlingshotPlanetBefore ssp = Instantiate(slingshotPlanetBeforePrefab);
        ssp.blackhole = blackhole;
        if (GetTeam() == Team.player)
        {
            ssp.transform.position = new Vector2(blackhole.transform.position.x + blackhole.GetSize(), blackhole.transform.position.y + Random.Range(-2, 2));
            ssp.SetTeam(Team.player);
        }
        else
        {
            ssp.transform.position = new Vector2(blackhole.transform.position.x - blackhole.GetSize(), blackhole.transform.position.y + Random.Range(-2, 2));
            ssp.SetTeam(Team.enemy);
        }
    }

    void Update()
    {
        
    }
}
