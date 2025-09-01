using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movimiento (sin rotación)")]
    public float speed = 12f;
    // Top-down (X,Y) o plano XZ según tu cámara:
    public bool useXZ = false; // false = X/Y (top-down). true = X/Z (3D suelo)

    [Header("Límites en pantalla")]
    [Range(0f, 0.49f)] public float marginX = 0.03f; // margen interno del borde
    [Range(0f, 0.49f)] public float marginY = 0.03f;

    Camera cam;
    Rigidbody rb;

    void Awake()
    {
        cam = Camera.main;
        rb = GetComponent<Rigidbody>();
        if (rb)
        {
            rb.useGravity = false;
            rb.freezeRotation = true;
        }
    }

    void Update()
    {
        // ------- Input (sin rotación) -------
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        Vector3 delta;
        if (useXZ) delta = new Vector3(h, 0f, v);
        else delta = new Vector3(h, v, 0f);

        Vector3 next = transform.position + delta.normalized * speed * Time.deltaTime;

        // ------- Clamp a la vista de la cámara -------
        // Distancia del punto a la cámara a lo largo del forward (necesario para World<->Viewport)
        float dist = Vector3.Dot(next - cam.transform.position, cam.transform.forward);

        // Pasamos la posición propuesta a coordenadas de viewport [0..1]
        Vector3 vp = cam.WorldToViewportPoint(next);

        // Clampeamos con margen
        float minX = marginX;
        float maxX = 1f - marginX;
        float minY = marginY;
        float maxY = 1f - marginY;

        vp.x = Mathf.Clamp(vp.x, minX, maxX);
        vp.y = Mathf.Clamp(vp.y, minY, maxY);

        // Volvemos a mundo respetando la misma distancia a la cámara
        Vector3 clampedWorld = cam.ViewportToWorldPoint(new Vector3(vp.x, vp.y, dist));

        // Escribimos posición (con Rigidbody si está)
        if (rb && !rb.isKinematic) rb.MovePosition(clampedWorld);
        else transform.position = clampedWorld;

        // Nunca rotar
        transform.rotation = Quaternion.identity;
    }

}
