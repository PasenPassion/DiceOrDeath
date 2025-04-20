using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestRefGridSO : MonoBehaviour
{
    public ProcessManager processManager;
    public static Dictionary<GridType, GridSO> AllActiveGrids = new();
    private void Start()
    {
        //因为暂时无法运行，不添加这个逻辑了
        //processManager = ProcessManager.Instance;
        //if (processManager.isNewGame)
        {
            AllActiveGrids.Add(GridType.HolyMother, Resources.Load("GridSO/HolyMother") as GridSO);
        }
        foreach (var so in AllActiveGrids)
        {
            var data = so.Value;
            var name = data.name;
            Debug.Log($"so.name={name}");
        }
    }
}
