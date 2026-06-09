using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BallStretch : MonoBehaviour
{
    public Material stretchMat;
    SpriteRenderer spriteRenderer;
    public float duration = 0.5f;
    private Coroutine routine;
    // Start is called before the first frame update
    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.material = new Material(stretchMat);
    }

    public void Trigger(Vector3 contactDirection)
    {
        //need to completed
        Vector3 dir = contactDirection.normalized;
        spriteRenderer.material.SetVector("_direction", dir);
        if(routine != null)
        {
            StopCoroutine(routine);
        }
        routine = StartCoroutine(PlayStretchAnim(duration));
    }   
    
    IEnumerator PlayStretchAnim(float duration = 1f)
    {
        float a = 0f;
        while(a < duration)
        {
            a += Time.deltaTime;
            float b = a / duration;
            float valua = Mathf.Sin(b * Mathf.PI);
            spriteRenderer.material.SetFloat("_stretch", valua);
            yield return null;
        }
        spriteRenderer.material.SetFloat("_stretch", 0f);
        routine = null;
    }    
}
