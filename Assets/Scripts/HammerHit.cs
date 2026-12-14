
using UnityEngine;

public class HammerHit : MonoBehaviour
{
    public MoleManager moleManager;

    private void OnTriggerEnter(Collider other)
    {
        if (moleManager != null)
        {
            moleManager.HitMole(other.gameObject);
        }
    }
}
