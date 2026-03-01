using UnityEngine;
using UnityEngine.Rendering.Universal;

public class TorchFlicker : MonoBehaviour
{
    private Light2D light2D;
    public float minIntensity = 0.5f;
    public float maxIntensity = 1f;
    public float flickerSpeed = 0.1f;

    void Start()
    {
        light2D = GetComponent<Light2D>();
    }

    void Update()
    {

        light2D.intensity = Mathf.Lerp(light2D.intensity, Random.Range(minIntensity, maxIntensity), flickerSpeed);
    }
}