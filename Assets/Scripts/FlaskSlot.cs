using UnityEngine;

public class FlaskSlot : MonoBehaviour
{
    [SerializeField] private string _expectedColorId = "Amber";
    [SerializeField] private SpriteRenderer _outlineRenderer;
    [SerializeField] private Color _slotColor = new Color(0.95f, 0.77f, 0.47f, 0.75f);
    [SerializeField] private float _highlightMultiplier = 1.25f;
    [SerializeField] private float _colorSmoothSpeed = 10f;

    private Color _targetColor;
    private DraggableFlask _occupyingFlask;

    public string ExpectedColorId
    {
        get { return _expectedColorId; }
    }

    private void Awake()
    {
        _targetColor = _slotColor;
        ApplyColorImmediate();
    }

    private void OnValidate()
    {
        _targetColor = _slotColor;
        ApplyColorImmediate();
    }

    private void Update()
    {
        if (_outlineRenderer == null)
        {
            return;
        }

        float step = Mathf.Clamp01(_colorSmoothSpeed * Time.deltaTime);
        _outlineRenderer.color = Color.Lerp(_outlineRenderer.color, _targetColor, step);
    }

    public bool AcceptsColor(string colorId)
    {
        return _expectedColorId == colorId;
    }

    public bool IsOccupiedByOther(DraggableFlask flask)
    {
        return _occupyingFlask != null && _occupyingFlask != flask;
    }

    public void SetOccupyingFlask(DraggableFlask flask)
    {
        _occupyingFlask = flask;
    }

    public void ClearOccupyingFlask(DraggableFlask flask)
    {
        if (_occupyingFlask == flask)
        {
            _occupyingFlask = null;
        }
    }

    public void SetHighlighted(bool isHighlighted)
    {
        if (!isHighlighted)
        {
            _targetColor = _slotColor;
            return;
        }

        Color boosted = _slotColor * _highlightMultiplier;
        boosted.a = Mathf.Clamp01(_slotColor.a * 1.25f);
        _targetColor = boosted;
    }

    private void ApplyColorImmediate()
    {
        if (_outlineRenderer != null)
        {
            _outlineRenderer.color = _slotColor;
        }
    }
    public bool HasMatchingFlask()
    {
        return _occupyingFlask != null && _occupyingFlask.FlaskColorId == _expectedColorId;
    }
}