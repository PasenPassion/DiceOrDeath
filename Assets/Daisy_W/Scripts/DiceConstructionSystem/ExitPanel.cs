using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExitPanel : MonoBehaviour
{
    public GameObject panel;
    DiceConstructionSystem diceConstructionSystem;
    private void Start()
    {
        diceConstructionSystem = FindObjectOfType<DiceConstructionSystem>();
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            ClosePanel();
        }
    }
    public void ClosePanel()
    {
        var sequence = DOTween.Sequence();
        if (diceConstructionSystem)
        {
            diceConstructionSystem.ExitDiceDetailPanel(sequence);
        }
    }
}
