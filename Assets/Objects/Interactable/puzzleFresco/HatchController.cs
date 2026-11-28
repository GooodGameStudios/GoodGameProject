using System.Collections;
using UnityEngine;

public class HatchController : MonoBehaviour
{
    [SerializeField] private float fallDistance = 5f;
    [SerializeField] private float fallDuration = 1.5f;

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
        Vector3 end = start + Vector3.down * fallDistance;
        float timer = 0f;

        while (timer < fallDuration)
        {
            timer += Time.deltaTime;
            float t = Mathf.SmoothStep(0, 1, timer / fallDuration);

            transform.position = Vector3.Lerp(start, end, t);
            yield return null;
        }

        Destroy(gameObject);
    }
}