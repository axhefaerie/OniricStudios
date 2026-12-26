using UnityEngine;

public class DragCard : Draggable
{
    [HideInInspector]
    public MissionManager missionManager;

    protected override void OnDrop()
    {
        Vector3 position = GetMouseWorldPosAtZ(-0.1f);
        Collider2D[] hits = Physics2D.OverlapPointAll(position, Physics2D.AllLayers);

        foreach (Collider2D hit in hits)
        {
            ClientComponent client = hit.GetComponentInParent<ClientComponent>();

            if (client != null && missionManager != null &&
                missionManager.TryDeliverCard(client))
            {
                return;
            }
        }

        ReturnToOrigin();
    }
}