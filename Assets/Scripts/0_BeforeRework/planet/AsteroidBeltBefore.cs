using System.Collections;
using UnityEngine;

public class AsteroidBeltBefore : PlanetBefore
{
    [SerializeField] private float spawnRate;
    [SerializeField] private AsteroidBefore asteroidBeforePrefab;

    private void Start()
    {
        InvokeRepeating("SpawnAsteroid", spawnRate, spawnRate);
    }
    private void SpawnAsteroid()
    {
        AsteroidBefore aster = Instantiate(asteroidBeforePrefab);
        aster.blackhole = blackhole;
        if (GetTeam() == Team.player)
        {
            aster.transform.position = new Vector2(blackhole.transform.position.x + blackhole.GetSize(), blackhole.transform.position.y + Random.Range(-2, 2));
            aster.SetTeam(Team.player);
        }   
        else
        {
            aster.transform.position = new Vector2(blackhole.transform.position.x - blackhole.GetSize(), blackhole.transform.position.y + Random.Range(-2, 2));
            aster.SetTeam(Team.enemy);
        }
    }
    private void FixedUpdate()
    {
    }
}
