using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BarrelCtrl : MonoBehaviour
{
    private readonly string bulletTag = "Bullet";
    private readonly string skeletonTag = "SKELETON";
    private readonly string zombieTag = "ZOMBIE";
    [SerializeField] private GameObject expEffect; // ÀÌÆåÆ®
    [SerializeField] private AudioClip expClip;
    [SerializeField] private Mesh[] meshes;
    private Rigidbody rb; // ÆøÆÄ ±¸Çö
    private AudioSource source;
    private Texture[] textures;
    private MeshRenderer _renderer;
    private MeshFilter meshFilter;
    int hikCount = 0;
    private float radiuse = 10f;
    private bool isExp = false;
    private Shake shake;
    void Start()
    {
        source = GetComponent<AudioSource>();
        rb = GetComponent<Rigidbody>();
        _renderer = GetComponent<MeshRenderer>();
        textures = Resources.LoadAll<Texture>("Textures");
        meshFilter = GetComponent<MeshFilter>();
        _renderer.material.mainTexture = textures[Random.Range(0, textures.Length)];
        shake = Camera.main.GetComponent<Shake>();
    }


    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag(bulletTag))
        {
            if (++hikCount == 3)
            {
                ExpolosionBarrel();
            }
        }
    }
    void ExpolosionBarrel()
    {
        var exp = Instantiate(expEffect, transform.position, Quaternion.identity);
        Destroy(exp, 1.5f);
        source.PlayOneShot(expClip, 1f);
        int idx = Random.Range(0, meshes.Length);
        meshFilter.sharedMesh = meshes[idx];
        isExp = true;

        Collider[] cols = Physics.OverlapSphere(transform.position, radiuse, 1 << 9);

        foreach (Collider col in cols)
        {
            ExpEnemyDie();
            var _rb = col.GetComponent<Rigidbody>();
            _rb.mass = 1;
            _rb.AddExplosionForce(200f, transform.position, radiuse, 100f);
            StartCoroutine(shake.ShakeCamera(duration : 0.5f));
        }
    }

    public void ExpEnemyDie()
    {
        GameObject[] skelectons = GameObject.FindGameObjectsWithTag(skeletonTag);
        GameObject[] zombies = GameObject.FindGameObjectsWithTag(zombieTag);

        for (int i = 0; i < skelectons.Length; i++)
        {
            skelectons[i].SendMessage("SkeletonDie", SendMessageOptions.DontRequireReceiver);
        }

        for (int i = 0; i < zombies.Length; i++)
        {
            zombies[i].SendMessage("ZombieDie", SendMessageOptions.DontRequireReceiver);
        }
    }

}
