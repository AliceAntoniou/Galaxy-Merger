using Network;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class ShopEvent : MonoBehaviour
{
    public static ShopEvent instance;
    
    private UIDocument _document;

    private List<Button> _shopButtons = new List<Button>();

    public static Tile Tile { get; private set; } = null;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(this);
        }

        _document = GetComponent<UIDocument>();

        //to check if document is really the right one.
        Debug.Log("UI is" + _document);

        _shopButtons = _document.rootVisualElement.Query<Button>().ToList();
        for (int i = 0; i < _shopButtons.Count; i++)
        {
            _shopButtons[i].RegisterCallback<ClickEvent, int>(SelectedUnit, i);
        }

        HideShop();
    }

    public void SetTile(Tile tile)
    {
        Tile = tile;
    }

    private void OnDisable()
    {

        for (int i = 0; i < _shopButtons.Count; i++)
        {
            _shopButtons[i].UnregisterCallback<ClickEvent, int>(SelectedUnit);
        }
    }

    private void SelectedUnit(ClickEvent ev, int index)
    {
        if (ev.currentTarget is VisualElement element)
        {
            switch (element.name)
            {
                case "AsteroidBeltBuyButton":
                    Tile.SpawnEntity(EntityType.AsteroidBelt);
                    Debug.Log("placed AsteroidBelt");
                    HideShop();
                    break;
                case "FrozenBeltBuyButton":
                    Tile.SpawnEntity(EntityType.FrozenBelt);
                    Debug.Log("placed FrozenBelt");
                    HideShop();
                    break;
                case "SlingshotBuyButton":
                    Tile.SpawnEntity(EntityType.SlingshotPlanetSpawner);
                    Debug.Log("placed SlingShot");
                    HideShop();
                    break;
                case "StellarNurseryBuyButton":
                    Tile.SpawnEntity(EntityType.StellarNursery);
                    Debug.Log("placed StellarNursery");
                    HideShop();
                    break;
                case "StarSystemBuyButton":
                    Tile.SpawnEntity(EntityType.StarSystem);
                    Debug.Log("placed StarSystem");
                    HideShop();
                    break;
                case "NebulaBuyButton":
                    Debug.Log(Tile.transform.position);
                    Tile.SpawnEntity(EntityType.Nebula);
                    Debug.Log("placed Nebula");
                    HideShop();
                    break;
            }

            /* this switchcase is to select the right entity to spawn with the right button
            it should be modified later  with a proper get of each unit (maybe through a list
            of unit that contains their description, name, ect).
            currently, the first part spawns the entity while the second part serves to disable/hide
            the shop after the button is pressed, yes i wrote this for you Julien in 1 month or so,
            be grateful ! */
        }
    }

    public void ShowShop()
    {
        _document.rootVisualElement.style.display = DisplayStyle.Flex;
    }

    public void HideShop()
    {
        _document.rootVisualElement.style.display = DisplayStyle.None;
    }
}
