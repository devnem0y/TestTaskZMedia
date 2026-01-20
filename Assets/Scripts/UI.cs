using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UI : MonoBehaviour
{
    [SerializeField] private TMP_Text _title;
    [SerializeField] private Button _btnReload;

    public void Show(string title)
    {
        gameObject.SetActive(true);
        
        _title.text = title;
        _btnReload.onClick.AddListener(() =>
        {
            SceneManager.LoadScene(0);
        });
    }
}
