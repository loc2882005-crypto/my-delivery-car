using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Collisions : MonoBehaviour
{
    // Cờ hiệu: false = chưa có hàng, true = đang chở hàng trên xe
    

    bool hasPackage = false;
    [SerializeField] float destroyDelay = 0.5f;
    [SerializeField] Color32 PackageColor = new Color32(1, 1, 1, 1);
    [SerializeField] Color32 NoPackageColor = new Color32(1, 1, 1, 1);
    SpriteRenderer spriteRenderer;

    private void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
       if(collision.tag == "Package" && !hasPackage)
        {
            Debug.Log("Đã nhận được hàng");
            hasPackage = true;
            spriteRenderer.color = PackageColor;
            Destroy(collision.gameObject, destroyDelay);
        }
       if(collision.tag == "Location" && hasPackage)
        {
            Debug.Log("Giao hàng thành công");
            hasPackage = false;
            spriteRenderer.color = NoPackageColor;
        }
    }
}