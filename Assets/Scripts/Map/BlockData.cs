using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(menuName = "Map/BlockData")]
public class BlockData : ScriptableObject
{
    public enum Mode { Fixed, Random }
    public Mode mode = Mode.Fixed;

    [System.Serializable]
    public class FixedBuildingData
    {
        public Vector2Int position; // ブロック内の相対マス位置 (0~4, 0~4)
        public GameObject prefab;
    }

    [System.Serializable]
    public class RandomBuildingData
    {
        public GameObject prefab;
        public float weight; // 出やすさ
    }

    public List<FixedBuildingData> fixedBuildings;
    public List<RandomBuildingData> randomBuildings;
}
