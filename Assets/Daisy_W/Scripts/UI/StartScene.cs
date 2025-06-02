using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using EasyTransition;
using DG.Tweening;
using TMPro;
using UnityEngine.UI;

public class StartScene : MonoBehaviour
{
    public float loadTime;
    public GameObject dice;
    public TextMeshProUGUI enterGame;
    public void EnterMainScene()
    {
        //TransitionManager.Instance.LoadScene(changeSceneName, TransitionName, 0f);
        Sequence seq = DOTween.Sequence();
        AudioManager.Instance.PlaySfx("title_click");


        enterGame.gameObject.SetActive(false);
        var objs = GetComponentsInChildren<Image>();
        var sequence = DOTween.Sequence();
        foreach (var obj in objs)
        {
            sequence.Join(obj.DOFade(0, loadTime).SetEase(Ease.Linear));
        }
        sequence.OnComplete(() =>
        {
            gameObject.SetActive(false);
            AudioManager.Instance.PlaySfx("mouse_zhi");
        });
        //transform.GetComponent<Image>().DOFade(0, 1f).SetEase(Ease.Linear);
    }
    private void Start()
    {
        AudioManager.Instance.PlaySfx("title_sing");
        dice.transform.DORotate(new Vector3(0, 0, -360), 30, RotateMode.LocalAxisAdd)
            .SetSpeedBased(true)
            .SetLoops(-1, LoopType.Restart)
            .SetEase(Ease.Linear);
        enterGame.text = LanguageChange.currentLanguage == Language.Chinese ? "点击任意位置进入游戏" : "Click anywhere to enter the game";
        enterGame.DOFade(0.1f, 0.8f).SetSpeedBased(true).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.Linear);
    }
    private void OnDisable()
    {
        dice.transform.DOKill();
        enterGame.DOKill();
    }
}
