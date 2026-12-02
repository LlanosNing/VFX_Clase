using UnityEngine;

public class RadarExpansion : MonoBehaviour
{
    public float expansionSpeed = 5f;
    public float lifetime = 3f;

    private void Start()
    {
        Destroy(gameObject, lifetime);
    }

    private void Update()
    {
        transform.localScale += Vector3.one * expansionSpeed * Time.deltaTime;
    }
}
