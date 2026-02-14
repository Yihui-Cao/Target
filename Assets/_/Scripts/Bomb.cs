using System;
using System.Collections.Generic;
using UnityEngine;
public class Bomb : MonoBehaviour
{
    [Range(0.01f, 9999)]
    public float mass = 1; // kg
    Vector3 acceleration; // m/s2
    Vector3 velocity; // delta_displacement / delta_time
    Vector3 gravity;
    Vector3 wind;
    [SerializeField]
    Transform Graphic;

    // force = ma, kg*m/s2
    // m -> displacament
    // s -> second
    public void Init(BombResult bombResult)
    {
        gravity = bombResult.gravity;
        wind = bombResult.wind;
        velocity = bombResult.velocity_init;
        acceleration = bombResult.acceleration;

        transform.position = bombResult.spawnPoint;
        transform.rotation = Quaternion.identity;
        StartingPosition = TargetPosition = transform.position;
        StartingRotation = TargetRotation = transform.rotation;

        gameObject.SetActive(true);
    }
    public void Deactive()
    {
        gameObject.SetActive(false);
    }

    Vector3 StartingPosition, TargetPosition;
    Quaternion StartingRotation, TargetRotation;

    // Update is called once per frame
    void Update()
    {
        MyUtility.Interpolate_Graphic(Graphic, StartingPosition, TargetPosition, StartingRotation, TargetRotation);
    }

    void FixedUpdate()
    {
        for (int i = 0, m = _DataManager.Instance.WorldSpeed; i < m; i++)
        {// change positions
            float dt = Time.fixedDeltaTime;

            // 1️⃣ 先更新速度（a → v）
            velocity += acceleration * dt;

            // 2️⃣ 再用速度更新位置（v → x）
            transform.position += velocity * dt;
        }
        
        transform.eulerAngles += new Vector3(0, 0, _SceneManager.Instance.BombDefBook[0].RotationSpeed);
        StartingPosition = TargetPosition;
        StartingRotation = TargetRotation;
        TargetPosition = transform.position;
        TargetRotation = transform.rotation;
    }
    void OnTriggerEnter(Collider other)
    {
        if (!gameObject.activeSelf) return;

        switch (other.tag)
        {
            case "Enemy":
            case "Obstacle":
                Deactive();
                Burst(other.ClosestPoint(transform.position));
                break;
        }
    }
    public void Burst(Vector3 BurstPoint)
    {
        Collider[] temp = Physics.OverlapSphere(BurstPoint, _SceneManager.Instance.GetBombRange());
        List<Collider> colliders = new List<Collider>(temp);
        
        foreach(var collider in colliders)
        {
            if (collider.gameObject.CompareTag("Enemy"))
            {
                _EventManager.Instance.HitEnemy(collider.GetComponent<Enemy>());
            }
        }
    }
}
