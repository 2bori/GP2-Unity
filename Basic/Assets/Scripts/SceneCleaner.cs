using UnityEngine;

public class SceneCleaner : MonoBehaviour
{
    public void ClearAllObjectsAndScripts()
    {
        foreach (var p in FindObjectsByType<Player>(FindObjectsSortMode.None)) Destroy(p);
        foreach (var c in FindObjectsByType<Coin>(FindObjectsSortMode.None)) Destroy(c);
        foreach (var s in FindObjectsByType<SpeedItem>(FindObjectsSortMode.None)) Destroy(s);

        GameObject[] allObjects = FindObjectsByType<GameObject>(FindObjectsSortMode.None);
        foreach (GameObject obj in allObjects)
        {
            if (obj != this.gameObject)
            {
                Destroy(obj);
            }
        }
        Destroy(this.gameObject);
    }
}
