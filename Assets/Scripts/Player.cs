using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class Player : MonoBehaviour
{
    [SerializeField]
    private float _speed;
    private float Inputhorizontal;
    private float Inputhvertical;
    [SerializeField]
    private GameObject _laserPrefab;
    [SerializeField]
    private float _firerate = 0.5f;
    private float _canfire = -1;
    [SerializeField]
    private int _lives = 3;
    private SpawnManager _spawnManager;
    private bool _isTripleShotActive= false;
    private bool _isShieldActive = false;
    [SerializeField]
    private GameObject _tripleShotPrefab;
    [SerializeField]
    private GameObject _visualizeShield;
    [SerializeField]
    private GameObject _rightEngine, _leftEngine;
    [SerializeField]
    private int _score=0;
    private UI_Manager _uimanager;
    private AudioSource _audioSource;
    [SerializeField]
    private AudioClip _audioClip;
    // Start is called before the first frame update
    void Start()
    {
        _spawnManager=GameObject.Find("Spawn Manager").GetComponent<SpawnManager>();
        _uimanager=GameObject.Find("Canvas").GetComponent<UI_Manager>();
        _audioSource = GetComponent<AudioSource>();
        if (_spawnManager == null )
        {
            Debug.LogError("SpawnManager is NULL.");
        }
        if( _uimanager == null )
        {
            Debug.LogError("UI Manager is NULL.");
        }
        if(_audioSource == null ) 
        {
            Debug.LogError("The Audio Source is NULL.");
        }
        else
        {
            _audioSource.clip = _audioClip;
        }
        
     }

    // Update is called once per frame
    void Update()
    {
        CalculateMovement();
        FireLaser();
    }
    void FireLaser()
    {
       
        if (Input.GetKeyDown(KeyCode.Space) && (Time.time > _canfire))
        {
            _canfire = Time.time + _firerate;
            if (_isTripleShotActive == true)
            {
                Instantiate(_tripleShotPrefab, transform.position, Quaternion.identity);
            }
            else
            {
                Instantiate(_laserPrefab, transform.position + new Vector3(0, 1.05f, 0), Quaternion.identity);
            }
            _audioSource.Play();
        }
       
    }
    void CalculateMovement()
    {
        Inputhvertical = Input.GetAxis("Vertical");
        Inputhorizontal = Input.GetAxis("Horizontal");
        Vector3 direction = new Vector3(Inputhorizontal, Inputhvertical, 0);
            transform.Translate(direction * _speed  * Time.deltaTime);
       
        if (transform.position.y >= 6)
        {
            transform.position = new Vector3(transform.position.x, 6, 0);
        }
        else if (transform.position.y <= -4)
        {
            transform.position = new Vector3(transform.position.x, -4, 0);
        }
        if (transform.position.x <= -9.4f)
        {
            transform.position = new Vector3(9.4f, transform.position.y, 0);
        }
        else if (transform.position.x >= 9.4f)
        {
            transform.position = new Vector3(-9.4f, transform.position.y, 0);
        }
    }
    public void Damage()
    {
        if(_isShieldActive==true)
        {
            _isShieldActive = false;
            _visualizeShield.SetActive(false);
            return;
        }
        _lives--;
        if(_lives==2)
        {
            _rightEngine.SetActive(true);
        }
        else if(_lives==1)
        {
            _leftEngine.SetActive(true);
        }
        _uimanager.UpdateLives(_lives);
        if(_lives == 0)
        {
            _uimanager.GameOverText();
            _spawnManager.OnPlayerDeath();
            Destroy(this.gameObject);
            return;
        }
        
    }
    public void TripleShotActive()
    {
        _isTripleShotActive = true;
        StartCoroutine(TripleShotPowerDownRoutine());   
        
    }
    IEnumerator TripleShotPowerDownRoutine()
    {
        yield return new WaitForSeconds(5.0f);
        _isTripleShotActive = false;
    }
    public void SpeedBoostActive()
    {
        _speed *= 2;
        StartCoroutine(SpeedBoostPowerDownRoutine());

    }
    IEnumerator SpeedBoostPowerDownRoutine()
    {
        yield return new WaitForSeconds(5.0f);
        _speed /= 2;
    }
    public void ShieldActive()
    {
        _isShieldActive = true;
        _visualizeShield.SetActive(true);
    }
    public void AddScore(int points)
    {
        _score += points;
        _uimanager.UpdateScore(_score);
    }
}
