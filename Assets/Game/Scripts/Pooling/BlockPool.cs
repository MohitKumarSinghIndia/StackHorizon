using UnityEngine;
using System.Collections.Generic;

public class BlockPool : Singleton<BlockPool>
{
    public Block prefab;
    Queue<Block> pool = new Queue<Block>();

    public Block Get()
    {
        if (pool.Count > 0)
        {
            Block block = pool.Dequeue();
            block.gameObject.SetActive(true);
            return block;
        }

        return Instantiate(prefab);
    }

    public void Release(Block block)
    {
        block.gameObject.SetActive(false);
        pool.Enqueue(block);
    }
}
