using UnityEngine;
using System.Collections.Generic;

public class BlockPool : MonoBehaviour
{
    public static BlockPool Instance;

    public Block prefab;
    public int preloadCount = 10;

    Queue<Block> pool = new Queue<Block>();

    void Awake()
    {
        Instance = this;

        for (int i = 0; i < preloadCount; i++)
        {
            CreateNew();
        }
    }

    Block CreateNew()
    {
        Block b = Instantiate(prefab);
        b.gameObject.SetActive(false);
        b.transform.SetParent(transform);
        pool.Enqueue(b);
        return b;
    }

    public Block Get()
    {
        if (pool.Count == 0)
            CreateNew();

        Block b = pool.Dequeue();
        b.gameObject.SetActive(true);
        b.transform.SetParent(null);
        return b;
    }

    public void Return(Block b)
    {
        if (b == null) return;

        b.gameObject.SetActive(false);
        b.transform.SetParent(transform);

        pool.Enqueue(b);
    }

    public void ClearAll()
    {
        Block[] allBlocks = FindObjectsByType<Block>(
            FindObjectsInactive.Include,
            FindObjectsSortMode.None
        );

        pool.Clear();

        foreach (Block block in allBlocks)
        {
            block.gameObject.SetActive(false);
            block.transform.SetParent(transform);
            pool.Enqueue(block);
        }
    }
}
