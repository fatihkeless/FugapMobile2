using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Route : MonoBehaviour
{
    [SerializeField] private Transform ControlPoints;

    private Vector3 gizmosPos;


    private void OnDrawGizmos()
    {
        for(float t = 0; t < 1; t += 0.05f)
        {
            gizmosPos = Mathf.Pow(1 - t, 3) * ControlPoints.GetChild(0).transform.position +
                3 * Mathf.Pow(1 - t, 2) * t * ControlPoints.GetChild(1).transform.position +
                3 * (1 - t) * Mathf.Pow(t, 2) * ControlPoints.GetChild(2).transform.position +
                Mathf.Pow(t, 3) * ControlPoints.GetChild(3).transform.position;

            Gizmos.DrawSphere(gizmosPos, 0.05f);


        }

        Gizmos.DrawLine(ControlPoints.GetChild(0).transform.position, ControlPoints.GetChild(1).transform.position);
        Gizmos.DrawLine(ControlPoints.GetChild(2).transform.position, ControlPoints.GetChild(3).transform.position);

    }


}
