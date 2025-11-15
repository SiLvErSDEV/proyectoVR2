using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ColorButtonHelper : MonoBehaviour
{
    [Header("Configuración del Botón")]
    public Color buttonColor;

    [Header("Referencia al Rodillo")]
    // Arrastra tu rodillo aquí en el Inspector
    public PaintRoller paintRoller;
    public PaintRoller paintRoller2;
    public PaintRoller paintRoller3;

    [Header("Material Base del Rodillo")]
    // Este material base servirá como plantilla
    public Material baseMaterial;
    public Material baseMaterial2;

    // Esta es la función PÚBLICA que llamará el botón del SDK
    // cuando sea presionado.
    public void SetPaintRollerColor()
    {
        if (paintRoller != null && paintRoller2 != null)
        {
            // Asigna el color al rodillo (para pintar)
            paintRoller.paintColor = this.buttonColor;
            paintRoller2.paintColor = this.buttonColor;

            // Si el rodillo tiene un objeto visual (shape)
            if (paintRoller.shape != null)
            {


                // Asigna el material al renderer del shape
                Renderer renderer = paintRoller.shape.GetComponent<Renderer>();
                Renderer renderer2 = paintRoller2.shape.GetComponent<Renderer>();
                if (renderer != null)
                {
                    // Obtenemos todos los materiales del Renderer
                    Material[] mats = renderer.materials;
                    Material[] mats2 = renderer2.materials;

                    // Asegúrate de que el índice sea el correcto (por ejemplo, 2 para Roller_Fluff)
                    int rollerFluffIndex = 2;
                    int rollerFluffIndex2 = 3;

                    if (rollerFluffIndex < mats.Length)
                    {
                        // Creamos una copia del material base y le asignamos el color
                        Material newMat = new Material(baseMaterial);
                        newMat.color = this.buttonColor;
                        
                        //Material newMat2 = new Material(baseMaterial);
                        //newMat2.color = this.buttonColor;

                        // Reemplazamos SOLO ese material en el array
                        mats[rollerFluffIndex] = newMat;
                        mats2[rollerFluffIndex2] = newMat;

                        // Reasignamos el array al renderer
                        renderer.materials = mats;
                        renderer2.materials = mats2;
                    }
                    else
                    {
                        Debug.LogWarning("Índice de material fuera de rango en " + paintRoller.shape.name);
                    }
                }
                else
                {
                    Debug.LogWarning("El rodillo no tiene Renderer en su shape.");
                }
            }
            else
            {
                Debug.LogWarning("PaintRoller.shape no está asignado.");
            }
        }
        else
        {
            Debug.LogError("PaintRoller no está asignado en " + this.gameObject.name);
        }
    }
}
