using UnityEngine;

[CreateAssetMenu(fileName = "NuevaReliquia", menuName = "Mothboard/Reliquia")]
public class RelikesScript : ScriptableObject//NO ES TUYO, HAZLO TUYO.
{
    [Header("Identidad")]
    public string id;                 // Ej: "reliquia_01" (útil para guardar partida luego)
    public string nombre;
    public Sprite icono;              // Para el mostrador, inventario o Grimorio

    [Header("Economía y Bazar")]
    public int precioBase;
    public bool esMaldita;

    [Header("Textos")]
    [TextArea(2, 4)]
    public string descripcionPublica; // Lo que ve el jugador o le dice al cliente

    [TextArea(2, 5)]
    public string reglaReal;          // La verdad / condición en el Grimorio
}