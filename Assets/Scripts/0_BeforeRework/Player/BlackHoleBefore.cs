using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;
using UnityEngine.Serialization;

public class BlackHoleBefore : ATeamBefore, IDamageable
{
    [SerializeField] private BlackHoleBefore enemyBlackHoleBefore;
    [SerializeField] private int size;
    [Header("Resources")]
    [SerializeField] public int stardust;
    [SerializeField] public int protoStars;
    [Space]
    [SerializeField] public CelestialObjectBefore.Type interfaceType;
    [SerializeField] public PlanetBefore.Type interfacePlanettype;
    [Space]
    [SerializeField] private int starSystemStardustPrice;
    [SerializeField] private int stellarNurseryStardustPrice;
    [SerializeField] private int nebulaStardustPrice;
    [Space]
    [SerializeField] private int[] blackholeUpgradePrice = { };
    [Space]
    [SerializeField] private float stardustProductionRate;
    [SerializeField] private float priceAugmentation;
    [SerializeField] private float downgradeRefund;
    [SerializeField] private float celestialObjectAutodestructionTime;
    [Space]
    [Header("Celestial Objects Prefab")]
    [SerializeField] public StarSystemBefore starSystemBeforePrefab;
    [SerializeField] public StellarNurseryBefore stellarNurseryBeforePrefab;
    [FormerlySerializedAs("nebulaPrefab")] [SerializeField] public NebulaBefore nebulaBeforePrefab;


    public List<CelestialObjectBefore> celestialObjects = new();

    public int GetMaxStardust()
    {
        return (int)(GetUpgradePrice() + GetUpgradePrice() * (size / 10f));
    }
    private int GetUpgradePrice()
    {
        return blackholeUpgradePrice[size - 1];
    }
    public int GetSize() { return size; }
    public float GetCelestialObjectAutodestructionTime() { return celestialObjectAutodestructionTime; }
    private void UpdateWordlSize()
    {
        float scale = (size - 1 + stardust * size / (float)(size * GetUpgradePrice())) * 2;
        transform.localScale = new Vector3(scale, scale, 1);
    }
    public BlackHoleBefore GetEnemyBlackHole() { return enemyBlackHoleBefore; }
    public bool RemoveCelestialObject(CelestialObjectBefore obj)
    {
        return blackhole.celestialObjects.Remove(obj);
    }

    public StarSystemBefore SpawnStarSystem(Vector2 pos)
    {
        if (protoStars < 1 || starSystemStardustPrice >= stardust) return null;

        StarSystemBefore star = Instantiate(starSystemBeforePrefab);
        star.transform.position = pos;
        star.starNbr = 1;
        star.blackhole = this;
        star.SetTeam(team);
        star.SetCelestialType(CelestialObjectBefore.Type.StarSystem);

        celestialObjects.Add(star);
        protoStars -= 1;
        stardust -= starSystemStardustPrice;
        starSystemStardustPrice += (int)(starSystemStardustPrice * priceAugmentation);
        return star;
    }
    public NebulaBefore SpawnNebula(Vector2 pos)
    {
        if (nebulaStardustPrice >= stardust) return null;
        NebulaBefore nebulaBefore = Instantiate(nebulaBeforePrefab);
        nebulaBefore.transform.position = pos;
        nebulaBefore.blackhole = this;
        nebulaBefore.SetTeam(team);
        nebulaBefore.SetCelestialType(CelestialObjectBefore.Type.Nebula);

        celestialObjects.Add(nebulaBefore);
        stardust -= nebulaStardustPrice;
        nebulaStardustPrice += (int)(nebulaStardustPrice * priceAugmentation);
        return nebulaBefore;
    }
    public StellarNurseryBefore SpawnStellarNursery(Vector2 pos)
    {
        if (stellarNurseryStardustPrice >= stardust) return null;
        StellarNurseryBefore stellarNurseryBefore = Instantiate(stellarNurseryBeforePrefab);
        stellarNurseryBefore.transform.position = pos;
        stellarNurseryBefore.blackhole = this;
        stellarNurseryBefore.SetTeam(team);
        stellarNurseryBefore.SetCelestialType(CelestialObjectBefore.Type.Nebula);

        celestialObjects.Add(stellarNurseryBefore);
        stardust -= stellarNurseryStardustPrice;
        stellarNurseryStardustPrice += (int)(stellarNurseryStardustPrice * priceAugmentation);
        return stellarNurseryBefore;
    }

    public CelestialObjectBefore SpawnCelestialObject(CelestialObjectBefore.Type type, Vector2 pos)
    {
        switch (type)
        {
            case CelestialObjectBefore.Type.StarSystem:
                return SpawnStarSystem(pos);
            case CelestialObjectBefore.Type.Nebula:
                return SpawnNebula(pos);
            case CelestialObjectBefore.Type.StellarNurseries:
                return SpawnStellarNursery(pos);
        }
        return null;
    }
    public bool Upgrade()
    {
        if (stardust < GetUpgradePrice()) return false;
        stardust -= GetUpgradePrice();
        size++;
        return true;
    }
    public void Downgrade()
    {
        size--;
        stardust = (int)(GetUpgradePrice() * downgradeRefund);
    }
    private void Awake()
    {
    }
    private void StardustProduction()
    {
        if (stardust >= GetMaxStardust()) return;
        stardust += size;
    }
    private void Start()
    {
        InvokeRepeating("StardustProduction", stardustProductionRate, stardustProductionRate);
    }
    private void Update()
    {
        UpdateWordlSize();
        if (size <= 0)
        {
            //end
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if ((1 << collision.gameObject.layer) == GetMask())
        {
            return;
        }

        IDamageable target = collision.gameObject.GetComponent<IDamageable>();
        if (target == null) return;

        TakeDamage(target.GetHp());
        target.TakeDamage(size);
    }

    public void HealHp(int heal)
    {
    }

    public void TakeDamage(int dmg)
    {
        stardust -= dmg;
        if (stardust <= 0)
        {
            Downgrade();
        }
    }
    public int GetHp()
    {
        return stardust;
    }

    public bool IsPlayer()
    {
        throw new NotImplementedException();
    }
}
