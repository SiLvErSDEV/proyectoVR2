using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PaintRoller : MonoBehaviour
{
    [Header("Configuración del Pincel")]
    // ¡CAMBIO! Esto ahora es un array para guardar todos nuestros "Tips"
    public Transform[] paintTips;

    public Color paintColor = Color.white; // Color verde por defecto

    // NOTA: Hacemos el tamaño del pincel más pequeño
    // para que la línea se vea más continua
    public int brushSize = 15;

    [Header("Configuración del Raycast")]
    public float paintDistance = 0.1f; // Qué tan cerca debe estar el rodillo

    // --- Opcional: Para verificar si está agarrado ---
    // private HandGrabInteractable grabInteractable;
    // private bool isGrabbed = false;
    [Header("Referencia visual (malla del rodillo)")]
    public GameObject shape;  // arrastra aquí "DIPC Roller.Shape"

    void Start()
    {
        // --- Opcional: Obtener el componente para saber si está agarrado ---
        // grabInteractable = GetComponentInParent<HandGrabInteractable>();
        // if (grabInteractable != null)
        // {
        //     grabInteractable.WhenSelect.AddListener(_ => isGrabbed = true);
        //     grabInteractable.WhenUnselect.AddListener(_ => isGrabbed = false);
        // }

        if (paintTips.Length == 0)
        {
            Debug.LogError("¡No se asignó ningún 'paintTip' en el Inspector!");
        }
    }

    void Update()
    {
        // --- Opcional: Descomenta esto si solo quieres pintar mientras lo agarras ---
        // if (!isGrabbed)
        // {
        //     return;
        // }

        if (paintTips.Length == 0) return;

        // ¡CAMBIO! Ahora hacemos un loop por CADA "Tip"
        foreach (Transform tip in paintTips)
        {
            // 1. Lanzamos un rayo desde CADA punta
            Ray ray = new Ray(tip.position, tip.forward);
            RaycastHit hit;

            // 2. Comprobamos si el rayo choca con algo
            if (Physics.Raycast(ray, out hit, paintDistance))
            {
                // 3. Comprobamos si con lo que chocamos es la pared "pintable"
                PaintableWall wall = hit.collider.GetComponent<PaintableWall>();
                if (wall != null)
                {
                    // 4. ¡Chocamos con la pared! Obtenemos las coordenadas UV
                    Vector2 uv = hit.textureCoord;

                    // 5. Convertimos las coordenadas UV a píxel
                    int x = (int)(uv.x * wall.canvasTexture.width);
                    int y = (int)(uv.y * wall.canvasTexture.height);

                    // 6. ¡Le decimos a la pared que pinte en esa coordenada!
                    wall.PaintAtPixel(x, y, paintColor, brushSize);
                }
            }
        }
        // Fin del loop
    }
}
