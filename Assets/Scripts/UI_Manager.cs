using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UI_Manager : MonoBehaviour
{
    [SerializeField]
    private Text _scoretext;
    [SerializeField]
    private Image _SpriteImage;
    [SerializeField]
    private Sprite[] _liveSprites;
    [SerializeField]
    private Text _GameOver;
    [SerializeField]
    private Text _RestartText;
    private GameManager _gameManager;
    // Start is called before the first frame update
    void Start()
    {
        _scoretext.text = "Score: " + 0;
        _GameOver.gameObject.SetActive(false);
        _RestartText.gameObject.SetActive(false);
        _gameManager=GameObject.Find("GameManager").GetComponent<GameManager>();
        if( _gameManager == null )
        {
            Debug.LogError("Game Manager is Null.");
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void UpdateScore(int playerScore)
    {
        _scoretext.text="Score: " + playerScore.ToString();
    }
    public void UpdateLives(int currentlives)
    {
        _SpriteImage.sprite = _liveSprites[currentlives];
    }
    public void GameOverText()
    {
        _gameManager.GameOver();
        _GameOver.gameObject.SetActive(true);
        _RestartText.gameObject.SetActive(true);
        StartCoroutine(GameOverFlickerRoutine());
    }
    IEnumerator GameOverFlickerRoutine()
    {
        while (true)
        {
            _GameOver.text = "GameOver";
            yield return new WaitForSeconds(0.5f);
            _GameOver.text = "";
            yield return new WaitForSeconds(0.5f);
        }
    }
}
