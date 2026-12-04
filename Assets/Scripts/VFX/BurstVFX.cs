using UnityEngine;

public class BurstVFX : MonoBehaviour
{
    [SerializeField] private GameObject vfx;
    [SerializeField] private float timeUntilDestroy = 2;
    [SerializeField] private Vector3 vfxPosOffset;
    
    public void CreateVisualEffect()
    {
        Vector3 position = new Vector3
        (
            transform.localPosition.x + vfxPosOffset.x,
            transform.localPosition.y + vfxPosOffset.y,
            transform.localPosition.z + vfxPosOffset.z
        );

        GameObject instantiatedVfx = Instantiate(vfx, position, transform.localRotation);
        Destroy(instantiatedVfx, timeUntilDestroy);
    }
}
