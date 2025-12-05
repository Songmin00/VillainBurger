using System.Collections;
using UnityEngine;

public class CameraChanger : MonoBehaviour
{
    [SerializeField] private Camera _cam;
    private Vector3 _kitchenCamPoint = new Vector3(0, -7.24f, -1); 
    private Vector3 _storeCamPoint = new Vector3(0, 0f,-1);

    public void Awake()
    {
        if( _cam == null )
        {
            _cam = Camera.main;
        }
    }

    public void MoveToKitchen()
    {
       StartCoroutine(SlideCam(_kitchenCamPoint));
    }

    public void MoveToStore()
    {
        StartCoroutine(SlideCam(_storeCamPoint));
    }

    private IEnumerator SlideCam(Vector3 target)
    {
        Vector3 startPos = _cam.transform.position;
        Vector3 endPos = target;
        float current = 0;

        while (current < 1)
        {
            current += Time.deltaTime * 5f;
            _cam.transform.position = Vector3.Lerp(startPos, endPos, current);
            yield return null;
        }        
    }
}
