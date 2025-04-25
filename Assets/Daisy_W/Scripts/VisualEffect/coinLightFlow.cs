using DG.Tweening;
using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class coinLightFlow : MonoBehaviour
{
    public Transform lightSource;
    //public Vector3 lightEnd;
    public float distance = 1f;
    public float lightDuration = 3f;
    public float lightIntensity = 1f;

    private static MaterialPropertyBlock _propBlock;//共享PropertyBlock
    private Renderer _renderer;

    void Start()
    {
        if (_propBlock == null)
            _propBlock = new MaterialPropertyBlock();
        _renderer = GetComponent<Renderer>();

        lightSource.position = transform.position - distance * Vector3.up * 0.5f;
        Vector3 lightEnd = transform.position + distance * Vector3.up;
        //目标被销毁时动画自动停止
        lightSource.DOMove(lightEnd, lightDuration).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Restart);
    }

    void Update()
    {
        if (lightSource)
        {
            // 获取当前材质属性
            _renderer.GetPropertyBlock(_propBlock);

            // 设置灯光属性
            Vector4 lightPos = new Vector4(
                lightSource.position.x,
                lightSource.position.y,
                lightSource.position.z,
                lightIntensity
            );

            _propBlock.SetVector("_LightPos", lightPos);

            // 应用属性
            _renderer.SetPropertyBlock(_propBlock);
        }
    }
    private void OnDestroy()
    {
        DOTween.Kill(lightSource);// 终止这个对象上的所有 DOTween 动画
    }
}