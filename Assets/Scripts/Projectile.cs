using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UIElements;

public class Projectile : MonoBehaviour
{
    public GameObject projectile;
    public float bulletSpeed;

    private float fireRate = 0.3f;
    private float timeSinceLastBullet = 1f;

    void Update()
    {
        if (Input.GetMouseButtonDown(0) && Time.time - timeSinceLastBullet > fireRate)
        {
            timeSinceLastBullet = Time.time;
            Vector2 cursor = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            var difference = cursor - (Vector2) transform.position;
            var direction = difference / difference.magnitude;

            Vector3 pos = transform.position;
            pos.z += 1;

            GameObject instance = Instantiate(projectile, pos, Quaternion.identity, transform);
            instance.GetComponent<Rigidbody2D>().velocity = (direction.normalized * bulletSpeed);

            Physics2D.IgnoreCollision(instance.GetComponent<Collider2D>(), transform.GetComponent<Collider2D>());
            foreach (Transform child in transform.parent.GetChild(1))
            {
                Physics2D.IgnoreCollision(instance.GetComponent<Collider2D>(), child.GetComponent<Collider2D>());
            }
        }
    }
}