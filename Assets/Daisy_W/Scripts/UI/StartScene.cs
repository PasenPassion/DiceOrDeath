using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using EasyTransition;
using DG.Tweening;
using TMPro;

public class StartScene : MonoBehaviour
{
    public string TransitionName;
    public int changeSceneIndex;
    public GameObject dice;
    public TextMeshProUGUI enterGame;
    public void StartGame()
    {
        TransitionManager.Instance.LoadScene(changeSceneIndex, TransitionName, 0f);
    }
    private void Start()
    {
        dice.transform.DORotate(new Vector3(0, 0, -360), 30, RotateMode.LocalAxisAdd)
            .SetSpeedBased(true)
            .SetLoops(-1, LoopType.Restart)
            .SetEase(Ease.Linear);
        enterGame.DOFade(0.1f, 0.8f).SetSpeedBased(true).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.Linear);
    }
    private void OnDestroy()
    {
        dice.transform.DOKill();
        enterGame.DOKill();
    }
}
