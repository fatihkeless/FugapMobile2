using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CurveFollow : MonoBehaviour
{
    [SerializeField] Transform routes;

    [SerializeField] int routeToGo;

    [SerializeField] float tParam;

    [SerializeField] Vector3 ballPos;

    [SerializeField] Wheel wheel;

    [Range(0,20)] [SerializeField] float speed;

    [SerializeField] bool corotineAllowed;

    [SerializeField] bool cam;


    // Start is called before the first frame update
    void Start()
    {
        routeToGo = 0;
        tParam = 0f;
        corotineAllowed = true;
        if (!cam)
        {
            speed = 2f;
        }
        
    }

   
    private void LateUpdate()
    {
        if (corotineAllowed)
        {
            StartCoroutine(move(routeToGo));
        }
    }


    private IEnumerator move(int routeNumber0)
    {
        corotineAllowed = false;

        Vector3 p0 = routes.GetChild(0).transform.position;
        Vector3 p1 = routes.GetChild(1).transform.position;
        Vector3 p2 = routes.GetChild(2).transform.position;
        Vector3 p3 = routes.GetChild(3).transform.position;

        while(tParam < 1)
        {


            tParam += Time.deltaTime * speed;

            transform.position = Mathf.Pow(1 - tParam, 3) * p0 +
                3 * Mathf.Pow(1 - tParam, 2) * tParam * p1 +
                3 * (1 - tParam) * Mathf.Pow(tParam, 2) * p2 +
                Mathf.Pow(tParam, 3) * p3;

            yield return new WaitForEndOfFrame();

        }

        tParam = 0f;

        routeToGo += 1;

        if (!cam)
        {
            if (routeToGo > routes.childCount - 1)
            {
                routeToGo = 0;
            }
            if (wheel.count < wheel.fanCount)
            {
                corotineAllowed = true;
            }
        }

        
        
    }

    


}
