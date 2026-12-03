using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MapaManager : MonoBehaviour
{
    [SerializeField] private List<NodoMapa> todosLosNodos;
    [SerializeField] private List<NodoMapa> nodosIniciales;
    [SerializeField] private RectTransform contenedorLineas;

    void Start()
    {
        foreach (NodoMapa nodo in todosLosNodos)
        {
            nodo.CambiarEstado(EstadoNodo.Bloqueado);
            foreach (NodoMapa sig in nodo.siguientes)
                DibujarLinea(nodo.GetComponent<RectTransform>(), sig.GetComponent<RectTransform>());
        }

        foreach (NodoMapa nodo in nodosIniciales)
            nodo.CambiarEstado(EstadoNodo.Disponible);
    }

    public void ElegirNodo(NodoMapa elegido)
    {
        // Los otros nodos que estaban disponibles se bloquean
        foreach (NodoMapa nodo in todosLosNodos)
            if (nodo.estado == EstadoNodo.Disponible)
                nodo.CambiarEstado(EstadoNodo.Bloqueado);

        elegido.CambiarEstado(EstadoNodo.Visitado);
        Debug.Log("Entraste a: " + elegido.name);

        // Se desbloquean los nodos a los que lleva el elegido
        foreach (NodoMapa sig in elegido.siguientes)
            sig.CambiarEstado(EstadoNodo.Disponible);
    }

    private void DibujarLinea(RectTransform a, RectTransform b)
    {
        GameObject linea = new GameObject("Linea", typeof(RectTransform), typeof(Image));
        RectTransform rt = linea.GetComponent<RectTransform>();
        rt.SetParent(contenedorLineas, false);

        Vector2 inicio = a.anchoredPosition;
        Vector2 fin = b.anchoredPosition;
        Vector2 dir = fin - inicio;

        rt.anchoredPosition = (inicio + fin) / 2f;      // en medio de los dos nodos
        rt.sizeDelta = new Vector2(dir.magnitude, 6f);  // largo = distancia, grosor 6
        rt.localRotation = Quaternion.Euler(0, 0, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg);

        Image img = linea.GetComponent<Image>();
        img.color = new Color(1f, 1f, 1f, 0.4f);
        img.raycastTarget = false; // que la línea no bloquee clics
    }

    public void VolverAlMenu()
    {
        SceneManager.LoadScene("MenuPrincipal");
    }
}
