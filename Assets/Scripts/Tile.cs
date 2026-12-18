using Network;
using System.Collections.Generic;
using System.Linq.Expressions;
using Unity.Netcode;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

/// <summary>Local object (not networked). Which entity sits on it comes from the server, see NetworkEntity.</summary>
public class Tile : MonoBehaviour
{
    [SerializeField] private EntityType entityType = EntityType.None;
    [Tooltip("Tick only if you do NOT use TileClickInput (legacy OnMouseDown).")]
    [SerializeField] private bool useOnMouseDown = true;

    public int blackHoleSlot;

    private ShopEvent shopEvent;

    private GridManager gridManager;
    private BlackHole blackhole;

    public Vector3Int gridPosition;

    public BlackHole Owner => blackhole;
    /// <summary>The Celestial Object standing on this tile (null if free). Set on every machine by NetworkEntity.</summary>
    public NetworkEntity Entity { get; private set; }

    private void Start()
    {
        shopEvent = ShopEvent.instance;
    }

    public void Initialize(GridManager gridManager, BlackHole blackhole)
    {
        this.gridManager = gridManager;
        this.blackhole = blackhole;
        this.gridPosition = gridManager.GetGridPosition(this);

        Debug.Log(blackhole.Slot.Value);
        Debug.Log(gridPosition);
    }

    public void SetEntity(NetworkEntity entity)
    {
        Entity = entity;
        entityType = entity.Type;
    }

    public void SetEntityType(EntityType entityType)
    {
        this.entityType = entityType;
    }

    public void ClearEntityType()
    {
        Entity = null;
        entityType = EntityType.None;
    }

    public EntityType GetEntityType()
    {
        return entityType;
    }

    public void SpawnEntity(EntityType EntityType)
    {
        // Only the owner of this galaxy can build on it. The server re-validates anyway.
        Debug.Log("shit");
        Debug.Log(blackhole.Slot.Value);
        Debug.Log(blackhole.IsLocalHuman);
        if (blackhole == null || !blackhole.IsLocalHuman) return;

        var manager = NetworkEntityManager.Instance;
        if (EntityType == EntityType.None || manager == null) return;
        Debug.Log("through");

        Debug.Log(EntityType);

        if (EntityType.IsCelestial())
        {
            Debug.Log("celestial");
            Debug.Log(EntityType);
            if (entityType != EntityType.None) return; // already occupied
            Debug.Log("whatever");
            manager.RequestPlaceRpc(EntityType, new Vector2Int(gridPosition.x, gridPosition.y));
            Debug.Log("Already Occupied");
        }
        else if (EntityType.IsPlanet())
        {
            if (entityType != EntityType.StarSystem) return; // planets go on a Star System
            manager.RequestAddPlanetRpc(new NetworkObjectReference(Entity.NetworkObject), EntityType);
            Debug.Log("planets go on a Star System");
        }
    }

    //private void OnMouseDown()
    //{
    //    shopEvent.SetTile(this);
    //    shopEvent.ShowShop();
    //}

    private void OnMouseOver()
    {
        shopEvent.SetTile(this);
    }
}
