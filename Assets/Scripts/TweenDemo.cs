using UnityEngine;
using System;

/// <summary>
/// 简单的补间动画实现
/// </summary>
public class TweenDemo : MonoBehaviour
{
    void Start()
    {
        // 位置移动
        MoveTo(transform, new Vector3(5, 0, 0), 1f, () =>
        {
            Debug.Log("移动完成!");
        });

        // 缩放
        ScaleTo(transform, Vector3.one * 2f, 0.5f);

        // 旋转
        RotateTo(transform, Quaternion.Euler(0, 180, 0), 0.5f);

        // 颜色
        StartCoroutine(TweenColor(GetComponent<Renderer>(), Color.red, 1f));
    }

    // 移动
    public void MoveTo(Transform target, Vector3 to, float duration, Action onComplete = null)
    {
        StartCoroutine(TweenMove(target, to, duration, onComplete));
    }

    // 缩放
    public void ScaleTo(Transform target, Vector3 to, float duration)
    {
        StartCoroutine(TweenScale(target, to, duration));
    }

    // 旋转
    public void RotateTo(Transform target, Quaternion to, float duration)
    {
        StartCoroutine(TweenRotate(target, to, duration));
    }

    System.Collections.IEnumerator TweenMove(Transform target, Vector3 to, float duration, Action onComplete)
    {
        Vector3 from = target.position;
        float t = 0;
        while (t < 1)
        {
            t += Time.deltaTime / duration;
            target.position = Vector3.Lerp(from, to, t);
            yield return null;
        }
        target.position = to;
        onComplete?.Invoke();
    }

    System.Collections.IEnumerator TweenScale(Transform target, Vector3 to, float duration)
    {
        Vector3 from = target.localScale;
        float t = 0;
        while (t < 1)
        {
            t += Time.deltaTime / duration;
            target.localScale = Vector3.Lerp(from, to, t);
            yield return null;
        }
        target.localScale = to;
    }

    System.Collections.IEnumerator TweenRotate(Transform target, Quaternion to, float duration)
    {
        Quaternion from = target.rotation;
        float t = 0;
        while (t < 1)
        {
            t += Time.deltaTime / duration;
            target.rotation = Quaternion.Lerp(from, to, t);
            yield return null;
        }
        target.rotation = to;
    }

    System.Collections.IEnumerator TweenColor(Renderer rend, Color to, float duration)
    {
        Color from = rend.material.color;
        float t = 0;
        while (t < 1)
        {
            t += Time.deltaTime / duration;
            rend.material.color = Color.Lerp(from, to, t);
            yield return null;
        }
        rend.material.color = to;
    }
}
