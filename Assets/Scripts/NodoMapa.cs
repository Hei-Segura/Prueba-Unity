using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public enum EstadoNodo { Bloqueado, Disponible, Visitado }

public class NodoMapa : MonoBehaviour
{
    public List<NodoMapa> siguientes = new List<NodoMapa>(); // A qué nodos lleva este
    public EstadoNodo estado = EstadoNodo.Bloqueado;

    private Button boton;
    private Image imagen;

    void Awake()
    {
        boton = GetComponent<Button>();
        imagen = GetComponent<Image>();
        MapaManager mapa = FindFirstObjectByType<MapaManager>();
        boton.onClick.AddListener(() => mapa.ElegirNodo(this));
    }

    public void CambiarEstado(EstadoNodo nuevo)
    {
        estado = nuevo;
        boton.interactable = (estado == EstadoNodo.Disponible);

        if (estado == EstadoNodo.Disponible)
            imagen.color = Color.white;
        else if (estado == EstadoNodo.Visitado)
            imagen.color = new Color(0.4f, 0.8f, 0.4f); // verde
        else
            imagen.color = new Color(0.35f, 0.35f, 0.35f); // gris
    }
}
