using UnityEngine;
using UnityEngine.SceneManagement;

public class GameWinManager : MonoBehaviour
{
    [SerializeField] private GameObject _winPanel;
    private FlaskSlot[] _slots;
    private bool _hasWon;

    private void Awake()
    {
        _slots = FindObjectsByType<FlaskSlot>(FindObjectsSortMode.None);

        if (_winPanel != null)
        {
            _winPanel.SetActive(false);
        }
    }

    public void CheckWinCondition()
    {
        if (_hasWon || _slots == null || _slots.Length == 0)
        {
            return;
        }

        for (int i = 0; i < _slots.Length; i++)
        {
            if (_slots[i] == null || !_slots[i].HasMatchingFlask())
            {
                return;
            }
        }

        _hasWon = true;

        if (_winPanel != null)
        {
            _winPanel.SetActive(true);
        }
    }

    public void RestartLevel()
    {
        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.buildIndex);
    }
}