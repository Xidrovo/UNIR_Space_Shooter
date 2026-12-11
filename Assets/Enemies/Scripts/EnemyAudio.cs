using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class EnemyAudio : MonoBehaviour
{
    [SerializeField] private AudioClip shootClip;
    [SerializeField] private AudioClip hitClip;
    [SerializeField] private AudioClip deathClip;

    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void PlayShoot() => PlayClip(shootClip);
    public void PlayHit() => PlayClip(hitClip);

    public void PlayDeath()
    {
        if (deathClip == null) return;

        GameObject tempAudio = new GameObject("EnemyDeathAudio");
        tempAudio.transform.position = transform.position;

        AudioSource tempSource = tempAudio.AddComponent<AudioSource>();
        tempSource.clip = deathClip;
        tempSource.volume = audioSource.volume;
        tempSource.pitch = audioSource.pitch;
        tempSource.spatialBlend = audioSource.spatialBlend;
        tempSource.outputAudioMixerGroup = audioSource.outputAudioMixerGroup;
        tempSource.Play();

        Destroy(tempAudio, deathClip.length);
    }

    private void PlayClip(AudioClip clip)
    {
        if (clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }
}
