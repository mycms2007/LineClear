using UnityEngine;

public class TestVFXButton : MonoBehaviour
{
    public ParticleSystem explosion;

    public void PlayVFX()
    {        
        explosion.Play();
    }
}
