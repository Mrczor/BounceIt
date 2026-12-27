using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Teleport : MonoBehaviour
{
    public Transform teleportTarget; // Teleport etmek istediðiniz hedef konumu buraya atayýn.

    private Rigidbody2D rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>(); // Topun Rigidbody bileþenini alýn.
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {

    }
}