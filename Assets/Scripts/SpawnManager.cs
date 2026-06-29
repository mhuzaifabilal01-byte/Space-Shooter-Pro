using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    [SerializeField]
    private GameObject _enemyPrefab;
    [SerializeField]
    private GameObject _enemyContainer;
    private bool _stopSpawning=false;
    [SerializeField]
    private GameObject[] _powerupPrefab;
    [SerializeField]
    private GameObject _powerupContainer;
    // Start is called before the first frame update
    void Start()
    {
        
    }
    public void StartSpawning()
    {
        StartCoroutine(SpawnEnemyRoutine());
        StartCoroutine(SpawnPowerUPRoutine());
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    IEnumerator SpawnEnemyRoutine()
    {
        yield return new WaitForSeconds(3.0f);
        while (_stopSpawning==false)
        {
            Vector3 initialPosEnemy = new Vector3(Random.Range(-8f, 8f), 7, 0);
            GameObject newEnemy = Instantiate(_enemyPrefab,initialPosEnemy, Quaternion.identity);
            newEnemy.transform.parent=_enemyContainer.transform;
            yield return new WaitForSeconds(5.0f);
        }
    }
    IEnumerator SpawnPowerUPRoutine()
    {
        yield return new WaitForSeconds(3.0f);
        while (_stopSpawning == false)
        {
            Vector3 initialPosPowerUP = new Vector3(Random.Range(-8f, 8f), 7, 0);
            int randomPowerUp = Random.Range(0, 3);
            GameObject newPowerUP = Instantiate(_powerupPrefab[randomPowerUp], initialPosPowerUP, Quaternion.identity);
            newPowerUP.transform.parent = _powerupContainer.transform;
            yield return new WaitForSeconds(Random.Range(3,8));
        }
    }
    public void OnPlayerDeath()
    { _stopSpawning = true; }
}
