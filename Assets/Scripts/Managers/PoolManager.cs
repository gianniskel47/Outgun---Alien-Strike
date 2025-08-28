using NUnit.Framework;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;


[System.Serializable]
public class PoolItem
{
    public GameObject prefab;
    public int amount;
    public bool expandable;

}
public class PoolManager : MonoBehaviour
{
    public static PoolManager Instance;
    public List<PoolItem> Items;
    public List<GameObject> PooledItems;

    private void Awake()
    {
        Instance = this;
    }
    // Use this for initialization
    void Start()
    {
        PooledItems = new List<GameObject>();
        foreach (PoolItem item in Items)
        {
            for (int i = 0; i < item.amount; i++)
            {
                GameObject obj = Instantiate(item.prefab);
                obj.SetActive(false);
                PooledItems.Add(obj);
            }
        }
    }

    public GameObject Get(string tag)
    {
        for (int i = 0; i < PooledItems.Count; i++)
        {
            if (!PooledItems[i].activeInHierarchy &&PooledItems[i].tag == tag)
            {
                return PooledItems[i];
            }
        }

        foreach (PoolItem item in Items)
        {
            if (item.prefab.tag == tag && item.expandable)
            {
                GameObject obj = Instantiate(item.prefab);
                obj.SetActive(false);
                PooledItems.Add(obj);
                return obj;
            }
        }

        return null;
    }
}
