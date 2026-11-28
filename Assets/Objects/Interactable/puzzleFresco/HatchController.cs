using System.Collections;
using UnityEngine;

public class HatchController : MonoBehaviour
{
    private bool opened;

    public void Open()
    {
        if (!opened)
        {
            opened = true;
            StartCoroutine(Fall());
        }
    }

    private IEnumerator Fall()
    {
        Vector3 start = transform.position;
        Vector3 end = start + Vector3.down * 5f;
        float timer = 0f;

        while (timer < 3.0f)
        {
            timer += Time.deltaTime;
            float t = Mathf.SmoothStep(0, 1, timer / 3.0f);

            transform.position = Vector3.Lerp(start, end, t);
            yield return null;
        }

        Destroy(gameObject);
    }
}