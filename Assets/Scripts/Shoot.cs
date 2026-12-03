using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Shoot : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] Camera camera;
    float reloadTime = 0;
    RaycastHit hit;
    Ray ray;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButton(0))
        {
            ray = camera.ScreenPointToRay(Input.mousePosition);
            Debug.DrawRay(ray.origin, ray.direction * 1000f);
            if(Physics.Raycast(ray, out hit))
            {
                Debug.Log("Hit");
                if (hit.transform.CompareTag("Enemy")) {
                    Destroy(hit.transform.gameObject);
                }
            }
        }
    }
}
