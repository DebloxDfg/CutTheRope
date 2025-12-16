using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RopeGen : MonoBehaviour
{
    public HingeJoint2D pin;
    public Rigidbody2D candy;

    public GameObject ropeJoint;
    public float offset = .5f;

    public bool onAwake;

    private List<GameObject> rope = new();
    

    // Start is called before the first frame update
    void Start()
    {
        if (onAwake) GenerateRope();  
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void GenerateRope()
    {
        var count = (int)Vector3.Distance(pin.transform.position, candy.position) / offset;

        var pos = pin.transform.position;
        for (int i = 0; i < count; i++)
        {
            var joint = Instantiate(ropeJoint, pos, Quaternion.identity);
            joint.name += 1;
            pos = Vector3.Lerp(pin.transform.position, candy.position, (i / (float)count));

            if (i == 0) pin.connectedBody = joint.GetComponent<Rigidbody2D>();
            else rope[i-1].GetComponent<HingeJoint2D>().connectedBody = joint.GetComponent<Rigidbody2D>();

            rope.Add(joint);
        }

        rope[^1].GetComponent<HingeJoint2D>().connectedBody = candy;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(!onAwake && collision.CompareTag("Candy"))
        {
            GenerateRope();
            Destroy(this);
        }
    }
}
