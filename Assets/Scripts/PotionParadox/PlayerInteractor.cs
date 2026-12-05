using UnityEngine;

[RequireComponent(typeof(PlayerInventory))]
public class PlayerInteractor : MonoBehaviour
{
    private InteractableObject currentTarget;
    private PlayerInventory inventory;

    private void Awake()
    {
        inventory = GetComponent<PlayerInventory>();
    }

    private void Update()
    {
        if (GameManager.Instance == null || !GameManager.Instance.IsPlaying) return;

        if (Input.GetKeyDown(KeyCode.E) && currentTarget != null)
        {
            currentTarget.Interact(inventory);

            StationFx fx = currentTarget.GetComponent<StationFx>();
            if (fx != null) fx.Pulse();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        InteractableObject target = other.GetComponent<InteractableObject>();
        if (target != null) SetTarget(target);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        InteractableObject target = other.GetComponent<InteractableObject>();
        if (target != null && currentTarget == target) SetTarget(null);
    }

    // Menyorot stasiun yang sedang bisa dipakai (memunculkan petunjuk E).
    private void SetTarget(InteractableObject target)
    {
        if (currentTarget != null)
        {
            StationFx old = currentTarget.GetComponent<StationFx>();
            if (old != null) old.SetHighlight(false);
        }

        currentTarget = target;

        if (currentTarget != null)
        {
            StationFx fx = currentTarget.GetComponent<StationFx>();
            if (fx != null) fx.SetHighlight(true);
        }
    }
}
