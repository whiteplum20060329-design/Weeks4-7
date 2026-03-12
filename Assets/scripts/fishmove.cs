using UnityEngine;
using static UnityEditor.Rendering.CameraUI;

public class fishmove : MonoBehaviour
{
    public Transform end;
    public float progress;
    public Vector3 output;
   public float duration;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
        {
  
        progress += Time.deltaTime / duration;
        output = Vector3.Lerp(transform.position, end.position, progress);
        transform.position = output;
    }
    
}


