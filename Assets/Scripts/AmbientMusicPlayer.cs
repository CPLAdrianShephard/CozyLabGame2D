using UnityEngine;

public class AmbientMusicPlayer : MonoBehaviour
{
    [SerializeField] private AudioSource _musicSource;
    [SerializeField] private AudioClip _backgroundClip;
    [SerializeField][Range(0f, 1f)] private float _targetVolume = 0.25f;

    private void Awake()
    {
        if (_musicSource == null)
        {
            _musicSource = GetComponent<AudioSource>();
        }

        if (_musicSource == null)
        {
            return;
        }

        if (_backgroundClip != null)
        {
            _musicSource.clip = _backgroundClip;
        }

        _musicSource.loop = true;
        _musicSource.playOnAwake = false;
        _musicSource.volume = _targetVolume;

        if (_musicSource.clip != null && !_musicSource.isPlaying)
        {
            _musicSource.Play();
        }
    }
}