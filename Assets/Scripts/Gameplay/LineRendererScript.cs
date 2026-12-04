using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LineRendererScript : MonoBehaviour
{
    public LineRenderer lineRenderer;
    public float initialSpeed = 10f; // Topun baþlangýç hýzý
    public int resolution = 10; // Çiz
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        CalculateTrajectory();
    }

    void CalculateTrajectory()
    {
        Vector3[] points = new Vector3[resolution];
        Vector3 velocity = transform.forward * initialSpeed;
        Vector3 currentPosition = transform.position;

        for (int i = 0; i < resolution; i++)
        {
            float time = i * Time.fixedDeltaTime * 5f; // 5f, bir artýþta geçen zamaný ayarlamak için bir katsayýdýr.

            // Hareketli noktayý bulun
            Vector3 displacement = velocity * time + 0.5f * Physics.gravity * time * time;
            Vector3 newPosition = currentPosition + displacement;

            // Noktayý çizgiye ekleyin
            points[i] = newPosition;

            // Top çarpýþýrsa hesabý durdurun
            if (Physics.Raycast(currentPosition, velocity, out RaycastHit hit, displacement.magnitude))
            {
                points[i] = hit.point;
                break;
            }
        }

        // Line Renderer'a hesaplanan noktalarý atayýn
        lineRenderer.positionCount = resolution;
        lineRenderer.SetPositions(points);
    }
}
