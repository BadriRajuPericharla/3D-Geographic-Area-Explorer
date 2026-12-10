
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using UnityEngine.EventSystems;

public class UiManager : MonoBehaviour
{
    public List<LocationData> locations;
    public GameObject locationPanel;
    public TMP_Text locationName;
    public TMP_Text locationDescription;
    public Image locationImage;

    Dictionary<string, LocationData> locationDictionary = new Dictionary<string, LocationData>();

    void Start()
    {
        foreach (LocationData location in locations)
        {
            locationDictionary.Add(location.locationKey, location);
        }

        locationPanel.SetActive(false);
    }
    void Update()
    {
        if (Input.touchCount > 0)
        {
            if (!EventSystem.current.IsPointerOverGameObject(Input.GetTouch(0).fingerId))
            {
                CloseLocation();
            }
        }

        if (Input.GetMouseButtonDown(0))
        {
            if (!EventSystem.current.IsPointerOverGameObject())
            {
                CloseLocation();
            }
        }
    }

    public void ShowLocation(string key)
    {
        LocationData data = locationDictionary[key];

        locationName.text = data.locationName;
        locationDescription.text = data.description;
        locationImage.sprite = data.locationImage;

        locationPanel.SetActive(true);
    }

    public void CloseLocation()
    {
        locationPanel.SetActive(false);
    }
}
