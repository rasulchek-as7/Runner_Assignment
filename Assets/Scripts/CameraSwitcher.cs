using UnityEngine;

public class CameraSwitcher : MonoBehaviour
{
    public GameObject cam1; 
    public GameObject cam2; 

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.C)) 
        {
            bool isCam1Active = cam1.activeSelf;
            cam1.SetActive(!isCam1Active);
            cam2.SetActive(isCam1Active);
        }
    }
}