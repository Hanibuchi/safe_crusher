using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;

public class MapGenerator : MonoBehaviour
{
    public static MapGenerator Instance { get; private set; }

    [Header("tilemap")]
    public TileBase roadTile;
    public TileBase landTile;
    public Tilemap tilemap;

    [Header("building")]
    public GameObject unbreakableBuildingPrefab;

    private const int BlockCount = 9;
    private const int BlockSize = 5;
    private const int TileSize = BlockCount * (BlockSize + 1) + 1; // = 55
    private const int CellSize = 12;

    private TileBase[,] tileMapData = new TileBase[TileSize, TileSize];
    private BlockData[,] blockMap = new BlockData[BlockCount, BlockCount];
    private GameObject[,] buildingMap = new GameObject[TileSize, TileSize];

    private Transform playerTransform;

    private void Awake()
    {
        if (Instance != null && Instance != this) Destroy(Instance);
        Instance = this;

    }
    private void Start()
    {

        playerTransform = CarController.Instance.gameObject.transform;

        CreateTileMapData();
        ApplyTileMap();
        CreateBlockMap();
        GenerateInitialBuildings();
    }

    // -------------------- タイルマップ生成 --------------------
    private void CreateTileMapData()
    {
        for (int y = 0; y < TileSize; y++)
        {
            for (int x = 0; x < TileSize; x++)
            {
                if (x % (BlockSize + 1) == 0 || y % (BlockSize + 1) == 0)
                {
                    tileMapData[x, y] = roadTile;
                }
                else
                {
                    tileMapData[x, y] = landTile;
                }
            }
        }
    }
    private void ApplyTileMap()
    {
        for (int y = 0; y < TileSize; y++)
        {
            for (int x = 0; x < TileSize; x++)
            {
                tilemap.SetTile(new Vector3Int(x, y, 0), tileMapData[x, y]);
            }
        }
    }

    [Header("blockBlock")]
    public BlockBlock centerBlockBlock;
    public BlockBlock crossBlockBlock;
    public BlockBlock diagonal1BlockBlock; // 右上、左下
    public BlockBlock diagonal2BlockBlock; // 左上、右下
    // -------------------- ブロックマップの生成 --------------------
    private void CreateBlockMap()
    {
        for (int j = 0; j < 3; j++)
        {
            for (int i = 0; i < 3; i++)
            {
                BlockBlock blockBlock = GetBlockBlockType(i, j);

                for (int k = 0; k < 3; k++)
                {
                    for (int l = 0; l < 3; l++)
                    {
                        int x_block = 3 * i + l;
                        int y_block = 3 * j + k;
                        if (k == 1 && l == 1)
                            blockMap[x_block, y_block] = blockBlock.centerBlock;
                        else
                            blockMap[x_block, y_block] = blockBlock.outerBlock;
                    }
                }
            }
        }
    }

    private BlockBlock GetBlockBlockType(int x, int y)
    {
        if (x == 1 && y == 1)
            return centerBlockBlock;

        if ((x == 0 && y == 0) || (x == 2 && y == 2))
            return diagonal1BlockBlock;

        if ((x == 0 && y == 2) || (x == 2 && y == 0))
            return diagonal2BlockBlock;

        return crossBlockBlock;
    }

    // -------------------- 初期建物の生成 --------------------
    private void GenerateInitialBuildings()
    {
        for (int blockY = 0; blockY < BlockCount; blockY++)
        {
            for (int blockX = 0; blockX < BlockCount; blockX++)
            {
                BlockData block = blockMap[blockX, blockY];

                if (block.mode == BlockData.Mode.Fixed)
                {
                    foreach (var item in block.fixedBuildings)
                    {
                        int globalX = blockX * (BlockSize + 1) + item.position.x + 1;
                        int globalY = blockY * (BlockSize + 1) + item.position.y + 1;
                        buildingMap[globalX, globalY] = item.prefab;
                    }
                }
                else if (block.mode == BlockData.Mode.Random)
                {
                    float totalWeight = 0f;
                    foreach (var item in block.randomBuildings)
                        totalWeight += item.weight;

                    for (int localY = 0; localY < BlockSize; localY++)
                    {
                        for (int localX = 0; localX < BlockSize; localX++)
                        {
                            int globalX = blockX * (BlockSize + 1) + localX + 1;
                            int globalY = blockY * (BlockSize + 1) + localY + 1;

                            float rand = Random.Range(0f, totalWeight);
                            foreach (var item in block.randomBuildings)
                            {
                                rand -= item.weight;
                                if (rand <= 0f)
                                {
                                    buildingMap[globalX, globalY] = item.prefab;
                                    break;
                                }
                            }
                        }
                    }
                }
            }
        }

        // 壁の作成
        for (int y = 0; y < TileSize; y++)
        {
            if (y == 0 || y == TileSize - 1)
            {
                for (int x = 0; x < TileSize; x++)
                {
                    buildingMap[x, y] = unbreakableBuildingPrefab;
                }
            }
            else
            {
                buildingMap[0, y] = unbreakableBuildingPrefab;
                buildingMap[TileSize - 1, y] = unbreakableBuildingPrefab;
            }
        }
    }

    [Header("generation")]
    [SerializeField] private int spawnRadius = 5;
    private Dictionary<Vector2Int, GameObject> activeBuildingInstances = new();
    private Vector2Int previousCenter = new(-1, -1);
    HashSet<Vector2Int> newActiveSet = new();

    private void Update()
    {
        Vector3 playerPos = playerTransform.position;

        int centerX = Mathf.RoundToInt(playerPos.x / CellSize) + TileSize / 2;
        int centerY = Mathf.RoundToInt(playerPos.z / CellSize) + TileSize / 2;
        Vector2Int currentCenter = new(centerX, centerY);

        if (currentCenter == previousCenter)
            return;

        previousCenter = currentCenter;

        newActiveSet.Clear();
        for (int y = centerY - spawnRadius; y <= centerY + spawnRadius; y++)
        {
            for (int x = centerX - spawnRadius; x <= centerX + spawnRadius; x++)
            {
                if (x < 0 || x >= TileSize || y < 0 || y >= TileSize)
                    continue;

                Vector2Int pos = new(x, y);
                newActiveSet.Add(pos);

                if (!activeBuildingInstances.ContainsKey(pos))
                {
                    GenerateBuildingAt(x, y);
                }
            }
        }

        // 範囲外の建物を削除
        var toRemove = activeBuildingInstances.Keys.Except(newActiveSet).ToList();
        foreach (var pos in toRemove)
        {
            if (activeBuildingInstances.TryGetValue(pos, out var obj))
            {
                Destroy(obj);
                activeBuildingInstances.Remove(pos);
            }
        }
    }

    private void GenerateBuildingAt(int x, int y)
    {
        GameObject prefab = buildingMap[x, y];
        if (prefab == null) return;

        // 中心補正
        int centerOffset = TileSize / 2;
        float posX = (x - centerOffset) * CellSize;
        float posZ = (y - centerOffset) * CellSize;
        Vector3 worldPos = new Vector3(posX, 0f, posZ);

        GameObject obj = Instantiate(prefab, worldPos, Quaternion.identity);

        var building = obj.GetComponent<Building>();
        if (building != null)
        {
            building.SetMapPosition(x, y);
        }
        activeBuildingInstances.Add(new(x, y), obj);
    }




    // 建物が破壊されたときに呼ぶ（Buildingクラスから）
    public void ClearBuildingAt(int x, int y)
    {
        buildingMap[x, y] = null;
    }
}
