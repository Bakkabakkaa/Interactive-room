using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RaycastBehavior : MonoBehaviour
{
    private InteractableItem _currentlyHighlighted;
    [SerializeField] private PlayerItemHolder _playerItemHolder;

    private void Update()
    {
        var ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out var hitInfo, 100))
        {
            
            var interactable = HandleInteractable(hitInfo);
            if (Input.GetKeyDown(KeyCode.E))
            {
                DoorInteractor(hitInfo);
                if (interactable != null)
                {
                    _playerItemHolder.PickUpItem(interactable);
                }
            }
        }
        else
        {
            ClearHighlight();
        }
    }

    private void DoorInteractor(RaycastHit hitInfo)
    {
        var door = hitInfo.collider.GetComponent<Door>();
        
        if (door != null)
        {
            door.SwitchDoorState();
        }
    }

    private InteractableItem HandleInteractable(RaycastHit hitInfo)
    {
        
        InteractableItem interactable = hitInfo.collider.GetComponent<InteractableItem>();

        if (interactable != null)
        {
            // Подсветка
            if (_currentlyHighlighted != interactable)
            {
                ClearHighlight();
                _currentlyHighlighted = interactable;
                interactable.SetFocus();
            }
            return interactable;
        }
        else
        {
            ClearHighlight();
            return null;
        }
    }
    
    private void ClearHighlight()
    {
        if (_currentlyHighlighted != null)
        {
            _currentlyHighlighted.RemoveFocus();
            _currentlyHighlighted = null;
        }
    }
}
