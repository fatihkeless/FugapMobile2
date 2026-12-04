using System.Collections;
using System.Collections.Generic;
using UnityEngine;
enum animEnum { up , down}

public class Spoon : MonoBehaviour
{
    animEnum AnimEnum = new animEnum();
    
    [SerializeField] protected bool active;
    internal bool Active { get => active; set => active = value; }

    [SerializeField] protected bool canShot;
    public bool CanShot { get => canShot; set => canShot = value; }

    [SerializeField] protected bool selected;
    internal bool Selected { get => selected; set => selected = value; }

    protected bool animBool;
    internal bool AnimBool { get => animBool; set => animBool = value; }

    [SerializeField]private GameObject hideObj;
    internal GameObject HideObj { get => hideObj; set => hideObj = value; }


    [SerializeField]Transform fan;

    [SerializeField] Quaternion firsRot;
    [SerializeField] Quaternion lastRot;
    
    public Vector3 firstQuaternion;
    public Vector3 lastsQuaternion;
   
    float interp = 0;
    float speed = 0.5f;

    Wheel wheelSpoon;
    [SerializeField]List<MeshRenderer> meshList = new List<MeshRenderer>();

    Vector3 origin = Vector3.zero;
    [SerializeField] GameObject rotatingObject;

    [SerializeField] GameObject ball;

    internal bool meshClosed;


    private void Awake()
    {
        selected = false;
        meshClosed = false;
        wheelSpoon = GetComponentInParent<Wheel>();

        CollectMeshRenderersRecursively(transform);

        if (wheelSpoon.Season == Season.yaz)
        {
            rotatingObject = transform.GetChild(0).transform.GetChild(0).gameObject;
            fan = transform.GetChild(0).transform.GetChild(0).transform;
        }
        else if(wheelSpoon.Season == Season.sonbahar)
        {
            rotatingObject = transform.gameObject;
            fan = transform.GetChild(0).transform;
        }
        else
        {
            rotatingObject = transform.gameObject;
            fan = transform.GetChild(0).transform;
        }

        AnimEnum = animEnum.up;


    }

    private void Start()
    {
        firstQuaternion = fan.transform.localEulerAngles;


        if(wheelSpoon.Season == Season.yaz)
        {
            lastsQuaternion = new Vector3(firstQuaternion.x, firstQuaternion.y, firstQuaternion.z + 50);
        }
        else if(wheelSpoon.Season == Season.sonbahar)
        {
            lastsQuaternion = new Vector3(firstQuaternion.x + 30, firstQuaternion.y, firstQuaternion.z);
        }
        else if(wheelSpoon.Season == Season.kis)
        {
            lastsQuaternion = new Vector3(firstQuaternion.x + 29, firstQuaternion.y, firstQuaternion.z);
        }
        


       

        if (wheelSpoon.Shield)
        {
            canShot = false;
        }

    }

    private void Update()
    {
        if (active)
        {
            if(hideObj != null)
            {
                meshOpen();
            }
            
        }
        


        if (animBool)
        {
            if(wheelSpoon.Season == Season.yaz)
            {
                if (rotatingObject.transform.localPosition.y > 0.015f)
                {
                    AnimEnum = animEnum.down;
                }
                if (rotatingObject.transform.localPosition.y < 0)
                {
                    AnimEnum = animEnum.up;
                }
                if (AnimEnum == animEnum.up)
                {
                    rotatingObject.transform.localPosition += new Vector3(0, 0.05f, 0) * Time.deltaTime;
                }
                if (AnimEnum == animEnum.down)
                {
                    rotatingObject.transform.localPosition -= new Vector3(0, 0.05f, 0) * Time.deltaTime;
                }
            }
            
            else if(wheelSpoon.Season == Season.sonbahar)
            {
                if (rotatingObject.transform.localPosition.y > 0.00279f)
                {
                    AnimEnum = animEnum.down;
                }
                if (rotatingObject.transform.localPosition.y < 0)
                {
                    AnimEnum = animEnum.up;
                }
                if (AnimEnum == animEnum.up)
                {
                    rotatingObject.transform.localPosition += new Vector3(0, 0.005f, 0) * Time.deltaTime;
                }
                if (AnimEnum == animEnum.down)
                {
                    rotatingObject.transform.localPosition -= new Vector3(0, 0.005f, 0) * Time.deltaTime;
                }
            }
            else if(wheelSpoon.Season == Season.kis) 
            {

                 if (rotatingObject.transform.localPosition.y > 0.0024f)
                {
                    AnimEnum = animEnum.down;
                }
                if (rotatingObject.transform.localPosition.y < 0f)
                {
                    AnimEnum = animEnum.up;
                }
                if (AnimEnum == animEnum.up)
                {
                    rotatingObject.transform.localPosition += new Vector3(0, 1, 0) * 0.005f * Time.deltaTime;
                }
                if (AnimEnum == animEnum.down)
                {
                    rotatingObject.transform.localPosition -= new Vector3(0, 1, 0) * 0.005f * Time.deltaTime;
                }
                
            }
        }
        
    }

   



    public void meshClose()
    {
        for(int i = 0;i < meshList.Count; i++)
        {
            meshList[i].enabled = false;
            
        }
        canShot = false;
        meshClosed = true;
    }
    
    public void meshOpen()
    {
        for (int i = 0; i < meshList.Count; i++)
        {
            meshList[i].enabled = true;

        }
        canShot = true;
        meshClosed = false;

    }

    internal IEnumerator spoonUp(bool boolSpoon)
    {


        firsRot = Quaternion.Euler(firstQuaternion);
        lastRot = Quaternion.Euler(lastsQuaternion);

        fan.localEulerAngles = Vector3.Slerp(firstQuaternion, lastsQuaternion, 0.5f);

        if (interp < 1) interp += Time.deltaTime * speed;

        fan.localRotation = Quaternion.Lerp(firsRot, lastRot, interp);


        yield return new WaitForSeconds(2);

        boolSpoon = false;
    }

    private void CollectMeshRenderersRecursively(Transform currentTransform)
    {
        MeshRenderer meshRenderer = currentTransform.GetComponent<MeshRenderer>();
        if (meshRenderer != null)
        {
            meshList.Add(meshRenderer);
        }

        // Çocukları da kontrol et
        for (int i = 0; i < currentTransform.childCount; i++)
        {
            Transform child = currentTransform.GetChild(i);
            CollectMeshRenderersRecursively(child);
        }
    }
}
