using UnityEngine;

public class CollectibleUI : MonoBehaviour
{
    private Collectible collectible;

    [SerializeField] private RectTransform fillTransform;

    void Awake()
    {
        collectible = GetComponent<Collectible>();
    }

    void Update()
    {
        HandleLifeTimeBar();
    }

    void HandleLifeTimeBar()
    {
        fillTransform.localScale = new Vector3(collectible.LifetimeRatio, 1, 1);
    }
}
