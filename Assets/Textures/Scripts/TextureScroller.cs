using UnityEngine;

public class TextureScroller : MonoBehaviour
{
    [SerializeField] private Vector2 scrollSpeed = new Vector2(0.2f, 0f);
    private Renderer meshRenderer;
    private Vector2 currentOffset;

    private void Awake()
    {
        meshRenderer = GetComponent<Renderer>();
    }

    private void Update()
    {
        currentOffset += scrollSpeed * Time.deltaTime;
        meshRenderer.material.mainTextureOffset = currentOffset;
    }
}