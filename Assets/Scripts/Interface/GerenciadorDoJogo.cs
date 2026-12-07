using TMPro;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GerenciadorDoJogo : MonoBehaviour
{
    public static GerenciadorDoJogo instancia;
    public Porta vitoriaPorta;
    public TextMeshProUGUI textoPontuacao;
    private int pontuacao = 0;
    public GameObject painelOpcoesMenu;

    public GameObject Vitoria;
    public bool PortaAberta = false;

    private Morte gameover;

    private Button SairMenu;
    private Button simGameOver;
    private Button naoGameOver;

    void Awake()
    {
        instancia = this;

    }
    void Start()
    {
        AtualizarTexto();
        Time.timeScale = 1f;
        vitoriaPorta = FindAnyObjectByType<Porta>();
        Debug.Log(vitoriaPorta);
    }
    public void AdicionarPontos(int quantidade)
    {
        pontuacao += quantidade;
        AtualizarTexto();
    }
    void AtualizarTexto()
    {
        textoPontuacao.text = " Ovos Coletados: " + pontuacao;
    }

    public void VoltarMenuPrincipal()
    {
        SceneManager.LoadScene("MenuPrincipal");
        Time.timeScale = 1f;
    }

    public void AbrirOpcoes()
    {
        painelOpcoesMenu.SetActive(true);
    }

    public void SairOpcoes()
    {
        painelOpcoesMenu.SetActive(false);
    }

    public void Recomeçar()
    {
      
        SceneManager.LoadScene("polo");
        gameover.gameover = false;
        Time.timeScale = 1f;
        
       

    }
    public void SairDoJogo()
    {
       
        SceneManager.LoadScene("MenuPrincipal");
        gameover.gameover = false;
        Debug.Log("game over: " + gameover.gameover);
    }
    private void Update()
    {
        if (pontuacao >= 10)
        {
            PortaAberta = true;
            Debug.Log("Porta Aberta: " + PortaAberta);
        }
        if (vitoriaPorta.vitoria)
        {
            Vitoria.SetActive(true);
            Time.timeScale = 0f;
        }

        if (Vitoria.activeSelf)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                VoltarMenuPrincipal();
            }
        }
    }
    
}