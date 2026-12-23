using ThreadsOfVengeance.Enemies;
using ThreadsOfVengeance.Player;
using ThreadsOfVengeance.World;
using UnityEngine;
using UnityEngine.UI;

namespace ThreadsOfVengeance.UI
{
    // The greybox fight's bars and messages.
    public sealed class FightHud : MonoBehaviour
    {
        [SerializeField] private PlayerController player;
        [SerializeField] private StreetEnforcer enforcer;
        [SerializeField] private FightRoom room;
        [SerializeField] private RectTransform health, reserve, enemyHealth;
        [SerializeField] private Text message;
        [SerializeField] private string counterText = "COUNTER";
        [SerializeField] private string wonText = "ENFORCER DOWN\nBackspace to fight again";
        [SerializeField] private string lostText = "TIME REWINDS";

        private void LateUpdate()
        {
            Fill(health, player.Health.Main.Fraction);
            Fill(reserve, player.Health.ReserveFraction);
            Fill(enemyHealth, enforcer.Health.Fraction);
            message.text = room.Current == FightRoom.State.Won ? wonText
                : room.Current == FightRoom.State.Lost ? lostText
                : player.Combat.CounterReady ? counterText : "";
        }

        private static void Fill(RectTransform bar, float share) => bar.anchorMax = new Vector2(share, 1f);
    }
}
