using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class PlayerAudio : MonoBehaviour
{
    [SerializeField] private AudioClip shootClip;
    [SerializeField] private AudioClip dashClip;
    [SerializeField] private AudioClip bombClip;
    [SerializeField] private AudioClip hitClip;

    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }
    
    public void PlayShoot() => PlayClip(shootClip);
    public void PlayDash() => PlayClip(dashClip);
    public void PlayBomb() => PlayClip(bombClip);
    public void PlayHit() => PlayClip(hitClip);
    public void PlayPickup(AudioClip clip) => PlayClip(clip);

    private void PlayClip(AudioClip clip)
    {
        if (clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }
}
