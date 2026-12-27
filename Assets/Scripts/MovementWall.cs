using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovementWall : MonoBehaviour
{
    public float speed;         // Hareket hýzý
    public float distance;      // Hareket edilecek mesafe
    public bool clockwise;      // Saat yönünde mi hareket edilecek?
    public bool moveAlongYAxis;    // Y ekseni etrafýnda mý hareket edilecek?
    private float distanceTraveled;   // Toplam mesafe
    public GameObject distanceWall;
    public bool ObjectDistance;

    private void Start()
    {
        if (ObjectDistance)
        {
            if (moveAlongYAxis)
            {
                gameObject.transform.position = new Vector2(gameObject.transform.position.x, distanceWall.transform.position.y);
            }
            else
            {
                gameObject.transform.position = new Vector2(distanceWall.transform.position.x, gameObject.transform.position.y);
            }
        }

        
    }
    // Hareket fonksiyonu
    void Move()
    {
        // Hareket etme vektörü
        Vector2 moveVector;
        if (moveAlongYAxis)
        {
            moveVector = clockwise ? new Vector2(0f, -1f) : new Vector2(0f, 1f);

        }
        else
        {
            moveVector = clockwise ? new Vector2(-1f, 0f) : new Vector2(1f, 0f);
        }

        transform.Translate(moveVector * speed * Time.deltaTime);

        // Toplam mesafeyi arttýr
        distanceTraveled += Mathf.Abs(speed * Time.deltaTime);

        // Belirtilen mesafeyi aþtýysak yönü deðiþtir
        if (ObjectDistance)
        {
            if (moveAlongYAxis)
            {
                if (distanceTraveled >= distanceWall.transform.position.y * 2)
                {
                    distanceTraveled = 0f;
                    clockwise = !clockwise;
                }
            }
            else
            {
                if (distanceTraveled >= distanceWall.transform.position.x * -2)
                {
                    distanceTraveled = 0f;
                    clockwise = !clockwise;
                }
            }

        }
        else
        {
            if (distanceTraveled >= distance)
            {
                distanceTraveled = 0f;
                clockwise = !clockwise;
            }
        }

    }

    // Her frame'de çaðrýlan fonksiyon
    void Update()
    {
        Move();
    }
}