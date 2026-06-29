using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Powerup : MonoBehaviour
{
    [SerializeField]
    private float _speed = 3f;
    [SerializeField]
    private int _powerUPMode = 0;
    [SerializeField]
    private AudioClip _clip;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate (Vector3.down * _speed *Time.deltaTime);
        if(transform.position.y < -6)
        {
            Destroy(this.gameObject);
        }

    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.tag=="Player")
        {
            Player player=other.transform.GetComponent<Player>();
            AudioSource.PlayClipAtPoint(_clip,transform.position);
            if (player!=null)
            {
                if (_powerUPMode == 0)
                {
                    player.TripleShotActive();
                }
                else if(_powerUPMode == 1)
                {
                    player.SpeedBoostActive();
                }
               else if (_powerUPMode == 2)
                {
                    player.ShieldActive();
                }
            }
            Destroy(this.gameObject);
        }
    }
}
