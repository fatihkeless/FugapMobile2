using UnityEngine;
using UnityEngine.UI;

public class ImageFillController : MonoBehaviour
{
    public Image image; // Ýmaj nesnesi
    public float fillSpeed = 0.5f; // Ýmajýn ne kadar hýzlý yaklaþacaðýný kontrol etmek için hýz

    public float targetFillAmount = 0.0f; // Hedef doluluk miktarý

    RectTransform rect;

    public Slider fillSlider;

    private void Start()
    {
        fillSlider = GetComponent<Slider>();
    }

    private void Update()
    {

        image.rectTransform.RotateAround(Vector3.forward, 2f * Time.deltaTime);

        fillSlider.value -= 1 * Time.deltaTime;

    }

   
}
