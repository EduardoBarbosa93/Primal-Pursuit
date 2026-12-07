using UnityEngine;

public class Porta : MonoBehaviour
{
    public Transform porta;
    private float posicaoInicial;
    private float posicaoFinal;
    public bool vitoria = false;

    private GerenciadorDoJogo Vencer;
    void Start()
    {
        Vencer = FindAnyObjectByType<GerenciadorDoJogo>();
        posicaoInicial = porta.rotation.eulerAngles.y;
        posicaoFinal = porta.rotation.eulerAngles.y + 90f;
        porta.transform.position = new Vector3(porta.position.x, porta.position.y, porta.position.z);
    }
    void Update()
    {
       if (!Vencer.PortaAberta)
        {
            return;
        }
        
        
        if (Vencer.PortaAberta)
        {
            Debug.Log("Porta Aberta: " + Vencer.PortaAberta);
            porta.transform.rotation = Quaternion.Euler(porta.rotation.eulerAngles.x, posicaoFinal, porta.rotation.eulerAngles.z);
            porta.transform.position = new Vector3(-249f, 4.7f, -42f);
            

        }
       
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            vitoria = true;
        }
    }
}
