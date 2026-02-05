using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PickUpWeapon : MonoBehaviour
{    
    public float distance = 1.34f; // длинна луча
    GameObject currentWeapon; //текущее оружие
    bool pickUpoble; //можно поднять
    public GameObject Hand;
    public GameObject player;
    public LayerMask weaponMask;
    
    void Update()
    {        
        if (Input.GetKeyDown(KeyCode.F))
            PickUp();
        if (Input.GetKeyDown(KeyCode.G))
            Drop();
    }
    void LateUpdate()
    {
        Debug.DrawRay(player.transform.position, Vector3.down * distance, Color.red);
    }
    

    void PickUp()
    {        
        RaycastHit hit;
        if (Physics.Raycast(player.transform.position, Vector3.down, out hit, distance, weaponMask))
        {
            if (hit.transform.tag == "Weapon")
            {
                if (pickUpoble == true)                     
                {
                    Drop();
                }   
                currentWeapon = hit.transform.gameObject;
                currentWeapon.GetComponent<Rigidbody>().isKinematic = true;
                currentWeapon.transform.parent = transform;
                currentWeapon.transform.localPosition = Hand.transform.localPosition;
                //currentWeapon.transform.localPosition = Vector3.zero;
                currentWeapon.transform.localEulerAngles =new Vector3(player.transform.localEulerAngles.x, player.transform.localEulerAngles.y + 140, player.transform.localEulerAngles.z);
                //currentWeapon.transform.localEulerAngles = player.transform.localEulerAngles;
                //currentWeapon.transform.localEulerAngles = new Vector3(10f, 0f, 0f);
                pickUpoble = true;
            }
        }
    }

    void Drop()
    {
        currentWeapon.transform.parent = null;
        currentWeapon.GetComponent<Rigidbody>().isKinematic = false;
        pickUpoble = false;
        currentWeapon = null;
    }
}
