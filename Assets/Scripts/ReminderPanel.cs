using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ReminderPanel : MonoBehaviour
{
    public Transform contentParent;      // Content del scroll
    public GameObject reminderPrefab;    // Prefab con Image + DraggableToken

    private List<GameObject> spawnedTokens = new List<GameObject>();

    public void Clear()
    {
        foreach (var go in spawnedTokens) Destroy(go);
        spawnedTokens.Clear();
    }

    public void AddToken(Sprite sprite)
    {
        var go = Instantiate(reminderPrefab, contentParent);
        var img = go.GetComponentInChildren<Image>();
        if (img) img.sprite = sprite;

        if (go.GetComponent<DraggableToken>() == null)
            go.AddComponent<DraggableToken>();
    }


}
