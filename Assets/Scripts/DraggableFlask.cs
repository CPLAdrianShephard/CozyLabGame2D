using UnityEngine;

public class DraggableFlask : MonoBehaviour
{
    [SerializeField] private float _followSpeed = 18f;
    [SerializeField] private float _snapDistance = 1.2f;
    [SerializeField] private float _snapSpeed = 14f;
    [SerializeField] private float _stopThreshold = 0.01f;
    [SerializeField] private float _screenPadding = 0.6f;
    [SerializeField] private string _flaskColorId = "Amber";
    [SerializeField] private Color _flaskColor = new Color(0.95f, 0.77f, 0.47f, 1f);

    private Camera _mainCamera;
    private bool _isDragging;
    private Vector3 _dragOffset;
    private Vector3 _targetPosition;
    private bool _hasTargetPosition;
    private FlaskFeedback _feedback;
    private FlaskSlot _highlightedSlot;
    private FlaskSlot _currentSlot;

    public string FlaskColorId
    {
        get { return _flaskColorId; }
    }

    private void Awake()
    {
        _mainCamera = Camera.main;
        _targetPosition = transform.position;
        _feedback = GetComponent<FlaskFeedback>();
    }

    private void OnMouseDown()
    {
        if (_mainCamera == null)
        {
            return;
        }

        _isDragging = true;
        _hasTargetPosition = false;

        if (_currentSlot != null)
        {
            _currentSlot.ClearOccupyingFlask(this);
            _currentSlot = null;
        }

        Vector3 mouseWorld = GetMouseWorldPosition();
        _dragOffset = transform.position - mouseWorld;

        if (_feedback != null)
        {
            _feedback.PlayPickUp();
        }
    }

    private void OnMouseUp()
    {
        if (!_isDragging)
        {
            return;
        }

        _isDragging = false;
        ClearHighlight();
        TrySnapToNearestSlot();
    }

    private void Update()
    {
        if (_isDragging && _mainCamera != null)
        {
            Vector3 desiredPosition = GetMouseWorldPosition() + _dragOffset;
            desiredPosition = ClampToCameraBounds(desiredPosition);

            float step = Mathf.Clamp01(_followSpeed * Time.deltaTime);
            transform.position = Vector3.Lerp(transform.position, desiredPosition, step);

            UpdateSlotHighlight();
        }
        else if (_hasTargetPosition)
        {
            float step = Mathf.Clamp01(_snapSpeed * Time.deltaTime);
            Vector3 nextPosition = Vector3.Lerp(transform.position, _targetPosition, step);

            if (Vector3.Distance(nextPosition, _targetPosition) <= _stopThreshold)
            {
                transform.position = _targetPosition;
                _hasTargetPosition = false;
            }
            else
            {
                transform.position = nextPosition;
            }
        }
    }

    private Vector3 GetMouseWorldPosition()
    {
        Vector3 screenPoint = Input.mousePosition;
        screenPoint.z = Mathf.Abs(_mainCamera.transform.position.z - transform.position.z);
        return _mainCamera.ScreenToWorldPoint(screenPoint);
    }

    private Vector3 ClampToCameraBounds(Vector3 position)
    {
        if (_mainCamera == null)
        {
            return position;
        }

        float zDistance = Mathf.Abs(_mainCamera.transform.position.z - position.z);
        Vector3 minBounds = _mainCamera.ViewportToWorldPoint(new Vector3(0f, 0f, zDistance));
        Vector3 maxBounds = _mainCamera.ViewportToWorldPoint(new Vector3(1f, 1f, zDistance));

        float minX = minBounds.x + _screenPadding;
        float maxX = maxBounds.x - _screenPadding;
        float minY = minBounds.y + _screenPadding;
        float maxY = maxBounds.y - _screenPadding;

        if (minX > maxX)
        {
            minX = maxX = (minBounds.x + maxBounds.x) * 0.5f;
        }

        if (minY > maxY)
        {
            minY = maxY = (minBounds.y + maxBounds.y) * 0.5f;
        }

        position.x = Mathf.Clamp(position.x, minX, maxX);
        position.y = Mathf.Clamp(position.y, minY, maxY);
        return position;
    }

    private void UpdateSlotHighlight()
    {
        FlaskSlot nearestMatchingSlot = FindNearestSlot(true);

        if (nearestMatchingSlot == _highlightedSlot)
        {
            return;
        }

        if (_highlightedSlot != null)
        {
            _highlightedSlot.SetHighlighted(false);
        }

        _highlightedSlot = nearestMatchingSlot;

        if (_highlightedSlot != null)
        {
            _highlightedSlot.SetHighlighted(true);
        }
    }

    private void ClearHighlight()
    {
        if (_highlightedSlot != null)
        {
            _highlightedSlot.SetHighlighted(false);
            _highlightedSlot = null;
        }
    }

    private void TrySnapToNearestSlot()
    {
        FlaskSlot bestSlot = FindNearestSlot(false);

        if (bestSlot != null)
        {
            _currentSlot = bestSlot;
            _currentSlot.SetOccupyingFlask(this);
            GameWinManager winManager = FindAnyObjectByType<GameWinManager>();
            if (winManager != null)
            {
                winManager.CheckWinCondition();
            }

            _targetPosition = bestSlot.transform.position;
            _hasTargetPosition = true;

            if (_feedback != null)
            {
                _feedback.PlayPlace(bestSlot.AcceptsColor(_flaskColorId));
            }
        }
        if (_feedback != null && bestSlot != null)
        {
            _feedback.PlayPlace(bestSlot.AcceptsColor(_flaskColorId), _flaskColor);
        }
    }

    private FlaskSlot FindNearestSlot(bool onlyMatchingColor)
    {
        FlaskSlot[] slots = FindObjectsByType<FlaskSlot>(FindObjectsSortMode.None);
        FlaskSlot bestSlot = null;
        float bestDistance = _snapDistance;

        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i].IsOccupiedByOther(this))
            {
                continue;
            }

            if (onlyMatchingColor && !slots[i].AcceptsColor(_flaskColorId))
            {
                continue;
            }

            float distance = Vector2.Distance(transform.position, slots[i].transform.position);
            if (distance <= bestDistance)
            {
                bestDistance = distance;
                bestSlot = slots[i];
            }
        }

        return bestSlot;
    }
}