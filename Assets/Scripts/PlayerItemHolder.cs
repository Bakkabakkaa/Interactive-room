using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerItemHolder : MonoBehaviour
{
    private Transform _holdPoint;
    private InteractableItem _currentItem;

    private void Awake()
    {
        _holdPoint = transform.Find("InventoryHolder");
    }

    public void PickUpItem(InteractableItem item)
    {
        if (_currentItem != null)
        {
            DropItem();
        }

        _currentItem = item;

        Rigidbody rb = item.GetComponent<Rigidbody>();
        rb.isKinematic = true;
        
        item.transform.SetParent(_holdPoint);
        item.transform.localPosition = new Vector3(0, 0, 0);
        item.transform.localRotation = Quaternion.identity;
        
        
    }

    private void DropItem()
    {
        Rigidbody rb = _currentItem.GetComponent<Rigidbody>();
        rb.isKinematic = false;
        
        _currentItem.transform.SetParent(null);
        _currentItem = null;
    }

    public void ThrowCurrentItem(float force = 15f)
    {
        if (_currentItem == null)
        {
            return;
        }

        Rigidbody rb = _currentItem.GetComponent<Rigidbody>();
        _currentItem.transform.SetParent(null);
        rb.isKinematic = false;
        rb.velocity = Vector3.zero;
        rb.AddForce(_holdPoint.forward * force, ForceMode.Impulse);

        _currentItem = null;
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0) && _currentItem != null)
        {
            ThrowCurrentItem();
        }
    }
}
