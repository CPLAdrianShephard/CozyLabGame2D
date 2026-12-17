using UnityEngine;

public class FlaskFeedback : MonoBehaviour
{
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private AudioClip[] _pickClips;
    [SerializeField] private AudioClip[] _placeClips;
    [SerializeField] private AudioClip[] _incorrectPlaceClips;
    [SerializeField] private float _minPitch = 0.92f;
    [SerializeField] private float _maxPitch = 1.08f;
    [SerializeField] private ParticleSystem _softParticles;
    [SerializeField] private Color _defaultBubbleColor = new Color(0.95f, 0.77f, 0.47f, 1f);
    [SerializeField] private Vector3 _baseScale = Vector3.one;
    [SerializeField] private Vector3 _placedScale = new Vector3(1.12f, 0.88f, 1f);
    [SerializeField] private float _scaleReturnSpeed = 10f;

    private Vector3 _currentScaleTarget;

    private void Awake()
    {
        _baseScale = transform.localScale;
        _currentScaleTarget = _baseScale;
    }

    private void Update()
    {
        float step = Mathf.Clamp01(_scaleReturnSpeed * Time.deltaTime);
        transform.localScale = Vector3.Lerp(transform.localScale, _currentScaleTarget, step);

        if (Vector3.Distance(transform.localScale, _currentScaleTarget) <= 0.005f)
        {
            transform.localScale = _currentScaleTarget;
            if (_currentScaleTarget != _baseScale)
            {
                _currentScaleTarget = _baseScale;
            }
        }
    }

    public void PlayPickUp()
    {
        _currentScaleTarget = _baseScale * 1.06f;
        PlayRandomClip(_pickClips);
    }

    public void PlayPlace(bool isMatchingSlot)
    {
        PlayPlace(isMatchingSlot, _defaultBubbleColor);
    }

    public void PlayPlace(bool isMatchingSlot, Color bubbleColor)
    {
        if (isMatchingSlot)
        {
            _currentScaleTarget = _placedScale;
            PlayRandomClip(_placeClips);

            if (_softParticles != null)
            {
                ParticleSystem.MainModule mainModule = _softParticles.main;
                mainModule.startColor = bubbleColor;
                _softParticles.Play();
            }
        }
        else
        {
            if (_incorrectPlaceClips != null && _incorrectPlaceClips.Length > 0)
            {
                PlayRandomClip(_incorrectPlaceClips);
            }
            else
            {
                PlayRandomClip(_placeClips);
            }
        }
    }

    private void PlayRandomClip(AudioClip[] clips)
    {
        if (_audioSource == null || clips == null || clips.Length == 0)
        {
            return;
        }

        int index = Random.Range(0, clips.Length);
        _audioSource.pitch = Random.Range(_minPitch, _maxPitch);
        _audioSource.PlayOneShot(clips[index]);
    }
}