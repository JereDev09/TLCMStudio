using MoreMountains.Feedbacks;
using UnityEngine;

public class Feedback : BaseFeedback
{
    public MMF_Player player;

    public override void PlayEffect(Vector3 position)
    {
        player.PlayFeedbacks(position);
    }
}
