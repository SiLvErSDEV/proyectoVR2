using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PaintableWall : MonoBehaviour
{
    // La textura principal que modificaremos
    public Texture2D canvasTexture;

    // Usado para aplicar los cambios a la textura
    private bool textureNeedsUpdate = false;

    void Start()
    {
        // --- Configuración Inicial de la Textura ---

        // 1. Obtenemos el MeshRenderer del Quad
        MeshRenderer meshRenderer = GetComponent<MeshRenderer>();

        // 2. Creamos una nueva textura en blanco (ej. 1024x1024)
        // ¡Una resolución más alta se ve mejor pero consume más rendimiento!
        canvasTexture = new Texture2D(1024, 1024);

        // 3. Rellenamos la textura con un color base (blanco)
        Color[] colors = new Color[canvasTexture.width * canvasTexture.height];
        for (int i = 0; i < colors.Length; i++)
        {
            colors[i] = Color.white;
        }
        canvasTexture.SetPixels(colors);
        canvasTexture.Apply(); // ¡Importante! Aplica los SetPixels

        // 4. Asignamos nuestra nueva textura "pintable" al material de la pared
        meshRenderer.material.mainTexture = canvasTexture;

        // 5. Nos aseguramos de que tenga un MeshCollider
        if (GetComponent<MeshCollider>() == null)
        {
            Debug.LogError("Este objeto necesita un MeshCollider para ser pintable.");
            gameObject.AddComponent<MeshCollider>();
        }
    }

    public void ResetCanvas()
    {
        // Crear un array del tamaño de todos los píxeles
        Color[] clearColors = new Color[canvasTexture.width * canvasTexture.height];

        // Rellenarlo con blanco
        for (int i = 0; i < clearColors.Length; i++)
            clearColors[i] = Color.white;

        // Aplicarlo a la textura
        canvasTexture.SetPixels(clearColors);
        canvasTexture.Apply();

        // Marcar actualización (solo si usas este flag)
        textureNeedsUpdate = false;

        Debug.Log("Lienzo reiniciado.");
    }

    // Función pública que el rodillo llamará para pintar
    // (x, y) son las coordenadas de píxeles en la textura
    public void PaintAtPixel(int x, int y, Color paintColor, int brushSize)
    {
        // 'brushSize' define el radio del "pincel" (rodillo)
        int radius = brushSize / 2;

        // Iteramos en un cuadrado alrededor del punto (x, y)
        for (int i = -radius; i < radius; i++)
        {
            for (int j = -radius; j < radius; j++)
            {
                // Comprobamos si el píxel actual está dentro del círculo del pincel
                if (i * i + j * j < radius * radius)
                {
                    int pixelX = x + i;
                    int pixelY = y + j;

                    // Nos aseguramos de no pintar fuera de los límites de la textura
                    if (pixelX >= 0 && pixelX < canvasTexture.width && pixelY >= 0 && pixelY < canvasTexture.height)
                    {
                        canvasTexture.SetPixel(pixelX, pixelY, paintColor);
                    }
                }
            }
        }

        // Marcamos que la textura necesita ser actualizada
        textureNeedsUpdate = true;
    }

    // Para optimizar, aplicamos la textura solo una vez por frame en LateUpdate
    void LateUpdate()
    {
        if (textureNeedsUpdate)
        {
            canvasTexture.Apply(); // Aplica todos los cambios de SetPixel
            textureNeedsUpdate = false;
        }
    }
}

