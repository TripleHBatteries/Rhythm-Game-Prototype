using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Note : MonoBehaviour
{
    protected double timeInstantiated;
    public float assignedTime;
    protected Lane lane;
    protected bool isHit = false;
    protected SpriteRenderer sr;

    protected virtual void Start()
    {
        timeInstantiated = SongManager.GetAudioSourceTime();
        lane = GetComponentInParent<Lane>();
        sr = GetComponent<SpriteRenderer>();
    }

    protected virtual void Update()
    {
        if (isHit) return;

        double timeSinceInstantiated = SongManager.GetAudioSourceTime() - timeInstantiated;
        float t = (float)(timeSinceInstantiated / (SongManager.Instance.noteTime * 2));

        sr.enabled = true;

        if (t > 1)
        {
            Destroy(gameObject);
        }
        else
        {
            float yPos = Mathf.Lerp(SongManager.Instance.noteSpawnY, SongManager.Instance.noteDespawnY, t);
            float xPos = transform.parent.position.x;
            transform.position = new Vector3(xPos, yPos, 0);
        }
    }

    public void TriggerHitAnimation()
    {
        isHit = true;
        StartCoroutine(AnimateAndDestroy());
    }

    protected IEnumerator AnimateAndDestroy()
    {
        float duration = 0.3f;
        float time = 0f;
        Vector3 originalScale = transform.localScale;
        Color originalColor = sr.color;

        while (time < duration)
        {
            float t = time / duration;
            transform.localScale = Vector3.Lerp(originalScale, originalScale * 1.5f, t);
            sr.color = new Color(originalColor.r, originalColor.g, originalColor.b, 1f - t);
            time += Time.deltaTime;
            yield return null;
        }

        Destroy(gameObject);
    }

    public virtual void TriggerHit() { }
}