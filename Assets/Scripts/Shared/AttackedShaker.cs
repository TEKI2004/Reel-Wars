using System.Collections;
using UnityEngine;

public class AttackedShaker : MonoBehaviour
{
    [SerializeField] private float shakeDuration = 0.08f;
    [SerializeField] private float shakeStrength = 0.06f;

    private Coroutine shakeCoroutine;
    private Vector3 originalPosition;

    public void Shake()
    {
        if (!isActiveAndEnabled || shakeDuration <= 0f)
            return;

        if (shakeCoroutine == null)
            originalPosition = transform.localPosition;
        else
            StopCoroutine(shakeCoroutine);

        shakeCoroutine = StartCoroutine(ShakeRoutine());
    }

    private IEnumerator ShakeRoutine()
    {
        float elapsed = 0f;

        while (elapsed < shakeDuration)
        {
            if (Time.deltaTime <= 0f)
            {
                yield return null;
                continue;
            }

            float x = Random.Range(-shakeStrength, shakeStrength);
            float y = Random.Range(-shakeStrength, shakeStrength);

            transform.localPosition = originalPosition + new Vector3(x, y, 0f);

            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.localPosition = originalPosition;
        shakeCoroutine = null;
    }

    private void OnDisable()
    {
        if (shakeCoroutine == null)
            return;

        StopCoroutine(shakeCoroutine);
        transform.localPosition = originalPosition;
        shakeCoroutine = null;
    }
}