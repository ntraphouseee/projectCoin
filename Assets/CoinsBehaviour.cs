using UnityEngine;

public class CoinsBehaviour : MonoBehaviour
{
    public Color warnaBaru = Color.yellow;
    void Start()
    {
        GetComponent<Renderer>().material.color = warnaBaru;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.instance.AddScore(1);
            Destroy(gameObject);
        }
    }
}
