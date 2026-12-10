using UnityEngine;

public class DragTray : Draggable
{
    protected override void OnDrop()
    {
        var tray = GetComponent<TrayComponent>();
        if (tray != null && tray.IsBeingDelivered) return;

        Vector2 mousePosition = GetMouseWorldPos();
        Collider2D[] hits = Physics2D.OverlapPointAll(mousePosition);

        foreach (Collider2D hit in hits)
        {
            if (hit.transform == transform || hit.transform.IsChildOf(transform)) continue;

            ClientComponent client = hit.GetComponentInParent<ClientComponent>();
            if (client != null)
            {
                if (tray != null && !tray.Delivery(client)) 
                {
                    ReturnToOrigin();
                    tray.RestoreSortingOrder();
                }
                return;
            }

            SFXComponent trash = hit.GetComponentInParent<SFXComponent>();
            if (trash != null)
            {
                trash.PlaySfxSound();
                if (tray != null) tray.ThrowAway();   // tira plato Y flor
                ReturnToOrigin();
                if (tray != null) tray.RestoreSortingOrder();
                return;
            }

            OvenComponent oven = hit.GetComponentInParent<OvenComponent>();
            if (oven != null)
            {
                if (tray != null && tray.plate != null)
                {
                    ReturnToOrigin();
                    oven.BakePlate(tray.plate);   // al horno va solo el plato
                    tray.RestoreSortingOrder();
                }
                return;
            }
        }

        ReturnToOrigin();
        if (tray != null) tray.RestoreSortingOrder();
    }

    protected override void OnMouseDown()
    {
        // Solo arrancamos el arrastre si somos el objeto arrastrable más cercano a la cámara
        Vector2 world = GetMouseWorldPos();
        RaycastHit2D[] hits = Physics2D.RaycastAll(world, Vector2.zero);

        Draggable closest = null;
        int bestOrder = int.MinValue;

        foreach (var h in hits)
        {
            var d = h.collider.GetComponentInParent<Draggable>();
            if (d == null) continue;

            var sr = d.GetComponent<SpriteRenderer>();
            int order = sr != null ? sr.sortingOrder : 0;
            if (order > bestOrder) { bestOrder = order; closest = d; }
        }

        if (closest != this) return;
        GetComponent<TrayComponent>()?.RaiseSortingOrder();
        StartDrag();
    }
}
