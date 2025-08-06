using UnityEngine;

[CreateAssetMenu(menuName = "Map/BlockBlock")]
public class BlockBlock : ScriptableObject
{
    public BlockData centerBlock;
    public BlockData outerBlock;
}