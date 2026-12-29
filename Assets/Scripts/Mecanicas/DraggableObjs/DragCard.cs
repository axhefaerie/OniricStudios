using UnityEngine;

public class DragCard : Draggable
{
    [HideInInspector]
    public MissionManager missionManager;

    [HideInInspector]
    public CardExchangeMissionManager exchangeMissionManager;

    protected override void OnDrop()
    {
        Vector3 position = GetMouseWorldPosAtZ(-0.1f);
        Collider2D[] hits = Physics2D.OverlapPointAll(position, Physics2D.AllLayers);

        foreach (Collider2D hit in hits)
        {
            ClientComponent client = hit.GetComponentInParent<ClientComponent>();

            if (client == null)
                continue;

            if (missionManager != null && missionManager.TryDeliverCard(client))
                return;

            if (exchangeMissionManager != null && exchangeMissionManager.TryDeliverCard(client))
                return;
        }

        ReturnToOrigin();
    }
}