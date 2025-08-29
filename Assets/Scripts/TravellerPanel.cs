using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TravellerPanel : MonoBehaviour
{
    public Transform contentParent;      // Content del scroll
    public GameObject tokenPrefab;       // Prefab con Image + DraggableToken

    private List<GameObject> spawnedTokens = new List<GameObject>();

    public void Clear()
    {
        foreach (var go in spawnedTokens) Destroy(go);
        spawnedTokens.Clear();
    }

    public void AddTravellerToken(Sprite sprite)
    {
        var go = Instantiate(tokenPrefab, contentParent);
        var img = go.GetComponentInChildren<Image>();
        if (img) img.sprite = sprite;

        if (go.GetComponent<DraggableToken>() == null)
            go.AddComponent<DraggableToken>();
    }
}
