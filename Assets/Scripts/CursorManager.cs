using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CursorManager : MonoBehaviour
{
    public Transform cursor;

    private bool isActive = false;
    private Rigidbody2D rb;


    // Start is called before the first frame update
    void Start()
    {
        cursor.gameObject.SetActive(false);
        rb = cursor.GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
       if(Input.GetMouseButtonDown(0))
        {
            cursor.position = MouseToWorld();

            cursor.gameObject.SetActive(true);
            isActive = true;
        }
       if(Input.GetMouseButtonUp(0))
        {
            cursor.gameObject.SetActive(false);
            isActive = false;
        }
    }


    Vector3 MouseToWorld()
    {
        var position = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        position.z = 0;
        return position;
    }

    private void FixedUpdate()
    {
        if(isActive)
        {
            rb.MovePosition(MouseToWorld());
        }
    }
}
