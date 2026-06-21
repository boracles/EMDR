using UnityEngine;

public class BLSBallController : MonoBehaviour
{
    [Header("BLS 설정")]
    public float frequency = 1.0f; 
    public float amplitude = 0.3f;

    private float timer = 0f;
    public bool isPlaying = true;

    void Update()
    {        
        if (!isPlaying) return;
        
        timer += Time.deltaTime;
        float x = Mathf.Sin(timer * frequency * 2f * Mathf.PI) * amplitude;
        transform.localPosition = new Vector3(x, 0f, 1f); 
        
    }
}
