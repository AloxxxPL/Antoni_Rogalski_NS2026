using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Armata2 : MonoBehaviour
{

    public GameObject bullet;
    public Transform shootPoint;

    public float shootSpeed = 10;
    public float rotateSpeed = 10;

    public float maxForce = 5;
    [SerializeField] private float force;
    public float loadingSpeed = 5;


    public Gradient gradient;
    public SpriteRenderer fill;



    void Update()
    {
        //Obracanie
        transform.Rotate(0, 0, rotateSpeed * Time.deltaTime * Input.GetAxis("Horizontal") * -1);



        //�adowanie pr�dko�ci
        if (Input.GetKey(KeyCode.Space))
        {
            if (force < maxForce)
            {
                force += Time.deltaTime * loadingSpeed;
            }
        }


        //Fill
        fill.color = gradient.Evaluate(force / maxForce);



        //Spawn
        if (Input.GetKeyUp(KeyCode.Space))
        {
            GameObject spawned = Instantiate(bullet, shootPoint.position, shootPoint.rotation, null);
            Rigidbody2D spawnedRB = spawned.GetComponent<Rigidbody2D>();
            spawnedRB.AddForce(transform.up.normalized * shootSpeed * force, ForceMode2D.Impulse);

            force = 0;
        }



    }
}