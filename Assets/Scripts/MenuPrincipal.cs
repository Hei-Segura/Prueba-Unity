using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuPrincipal : MonoBehaviour
{
    [SerializeField] private GameObject panelOpciones;

    public void Jugar()
    {
        SceneManager.LoadScene("Mapa");
    }

    public void AbrirOpciones()
    {
        panelOpciones.SetActive(true);
    }

    public void CerrarOpciones()
    {
        panelOpciones.SetActive(false);
    }

    public void Salir()
    {
        Debug.Log("Salir del juego"); // En el editor no se cierra, solo en el juego compilado
        Application.Quit();
    }
}
