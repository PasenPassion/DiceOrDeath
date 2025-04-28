using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class XinShouGridMap : MonoBehaviour
{
    public ProcessManager processManager;
    public ProcessState nextState;
    public GridMapGenerator gridMapGenerator;
    public int[,] grid; // 地图网格，先行再列
    public List<Vector2Int> occupiedPositions = new List<Vector2Int>();
    public virtual void Start()
    {
        processManager = ProcessManager.Instance;
        if (!processManager.isNewGame)
        {
            processManager.changeState(ProcessState.GenerateMap, ProcessState.GameStart);
        }
    }
    public void Generator()
    {
        grid = new int[12, 9]
        {
            { 1,1,0,0,0,0,0,0,0},
            { 1,1,4,0,0,0,0,0,0},
            { 0,4,4,1,0,0,0,0,0},
            { 0,0,1,1,1,0,0,0,0},
            { 0,0,1,4,4,0,0,0,0},
            { 0,0,4,1,1,1,0,0,0},
            { 0,0,0,1,1,4,0,0,0},
            { 0,0,0,0,4,1,1,0,0},
            { 0,0,0,0,0,1,4,0,0},
            { 0,0,0,0,0,1,1,4,0},
            { 0,0,0,0,0,0,1,1,1},
            { 0,0,0,0,0,0,0,1,4},
        };
        for (int i = 0; i < grid.GetLength(0); i++)
        {
            for (int j = 0; j < grid.GetLength(1); j++)
            {
                if (grid[i, j] != 0)
                    occupiedPositions.Add(new Vector2Int(i, j));
            }
        }
    }
    public virtual void StartGenerate(ProcessState nextState)
    {
        AudioManager.Instance.PlaySfx("grid_appear");
        this.nextState = nextState;
        Generator();
        gridMapGenerator.InstantiateGridObjects();
    }
}
