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

    private GridManager gridManager;
    private BlackHole blackhole;

    public Vector3Int gridPosition;

    public BlackHole Owner => blackhole;
    /// <summary>The Celestial Object standing on this tile (null if free). Set on every machine by NetworkEntity.</summary>
    public NetworkEntity Entity { get; private set; }

    public static ShopEvent shop { get; private set; }
    public void Initialize(GridManager gridManager, BlackHole blackhole)
    {
        this.gridManager = gridManager;
        this.blackhole = blackhole;
        this.gridPosition = gridManager.GetGridPosition(this);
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

    public void SpawnEntity(EntityType entityType)
    {
        // Only the owner of this galaxy can build on it. The server re-validates anyway.
        if (blackhole == null || !blackhole.IsLocalHuman) return;

        var manager = NetworkEntityManager.Instance;
        if (entityType == EntityType.None || manager == null) return;

        if (entityType.IsCelestial())
        {
            if (entityType != EntityType.None) return; // already occupied
            manager.RequestPlaceRpc(entityType, new Vector2Int(gridPosition.x, gridPosition.y));
        }
        else if (entityType.IsPlanet())
        {
            if (entityType != EntityType.StarSystem) return; // planets go on a Star System
            manager.RequestAddPlanetRpc(new NetworkObjectReference(Entity.NetworkObject), entityType);
        }
    }

    private void OnMouseDown()
    {
        shop.ShowShop();
    }
}
