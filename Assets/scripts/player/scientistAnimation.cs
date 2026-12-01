using UnityEngine;

public class ScientistAnimation : MonoBehaviour
{
    [SerializeField] private Sprite idleSprite;
    [SerializeField] private Sprite upSprite;
    [SerializeField] private Sprite downSprite;

    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void UpdatePose(float angle)
    {
        if (angle < -10f)
        {
            spriteRenderer.sprite = upSprite;
        }
        else if (angle > 10f)
        {
            spriteRenderer.sprite = downSprite;
        }
        else
        {
            spriteRenderer.sprite = idleSprite;
        }
    }
}