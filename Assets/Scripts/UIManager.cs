using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public GameObject canvas_Perdiste;

    // Start is called before the first frame update
    void Start()
    {
        canvas_Perdiste.gameObject.SetActive(false);  
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
