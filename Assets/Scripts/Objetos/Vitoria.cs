using UnityEngine;

public class Vitoria : MonoBehaviour
{
    private Porta porta;
    public bool vitoria = false;

    private void Start()
    {
        porta = FindAnyObjectByType<Porta>();
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player entrou na porta");
            vitoria = true;
        }
    }
}
