using System.Collections;
using UnityEngine;
using UnityEngine.Pool;

public class Bullet : MonoBehaviour
{
    private float bulletLifeTime;
    private bool isCollided;
    public ObjectPool<Bullet> pool;

    public Rigidbody rb { get; private set; }

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        StartCoroutine(DeactivateBullet(bulletLifeTime));
    }

    public void SetPool(ObjectPool<Bullet> pool, float bulletLifeTime)
    {
        this.pool = pool;
        this.bulletLifeTime = bulletLifeTime;
    }

    void OnCollisionEnter(Collision collision)
    {
        isCollided = true;
    }

    void ReturnToPool()
    {
        isCollided = false;
        rb.velocity = Vector3.zero;
        pool.Release(this);
    }

    IEnumerator DeactivateBullet(float destroyTime)
    {
        float timer = 0f;
        while (timer < destroyTime && !isCollided)
        {
            timer += Time.deltaTime;
            yield return null;
        }
        ReturnToPool();
    }
}
