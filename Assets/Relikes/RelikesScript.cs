using UnityEngine;

[CreateAssetMenu(fileName = "NuevaReliquia", menuName = "Reliquia")]//Crea un menu de assets donde se veran todas las cosas de aqui abajo en Unity
public class RelikesScript : ScriptableObject//Sirve para convertirlo en un asset mas, no va ligado a un objeto pero puede interactuar con estos
{
    [Header("Identidad")]//Solo un header, ya sabes que hace, es solo una etiqueta
    public string id;//El string en este caso se usa para almacenar un dato de cualquier tipo, no solo numerico o bool como seria en otro caso                 // Ej: "reliquia_01" (útil para guardar partida luego)
    public string Name; //Las variables aparecen en unity simplemente por tener public en ellas, asi tanto en los scripts ajenos como en unity se pueden cambiar
    public Sprite image;            // Para el mostrador, inventario o Grimorio

    [Header("Economía y Bazar")]
    public float basePrice;//Aqui solo es un precio asi que es un valor de tipo float
    public bool cursed;//Booleano para saber si esta maldita o no, solo dos valores, van a haber objetos malditos y que no

    [Header("Textos")]
    [TextArea(2, 4)] //Sirve para hacer un cuadro de texto mas grande, el 2 significa minimo de lineas y el 4 el maximo de lineas, lo puedes cambiar
    public string description; //String otra vez porque vuelven a ser palabras, es el tipo de dato que mas caracteres tiene al parecer

    [TextArea(2, 5)]
    public string trate; //Ya sabes, lo dice claro...
}