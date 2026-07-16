using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Cobra.UI
{
    public class HomeScreen : ScreenBase
    {
        [SerializeField] private TopBar topBar;
        [SerializeField] private BtnGold quickTableBtn;
        [SerializeField] private ModeCard hostTableCard;
        [SerializeField] private ModeCard tournamentCard;
        [SerializeField] private ModeCard friendsCard;
        [SerializeField] private ModeCard profileCard;
        [SerializeField] private ScreenRouter router;

        public override void OnEnter()
        {
            base.OnEnter();

            if (topBar != null)
            {
                topBar.SetTitle("COBRA");
                topBar.SetCoinBalance(4820);
            }

            if (router == null)
            {
                Debug.LogWarning("HomeScreen: ScreenRouter not assigned!");
                return;
            }

            if (quickTableBtn != null)
                quickTableBtn.onClick.AddListener(() => router.Push(Route.Matchmaking));

            if (hostTableCard != null)
                hostTableCard.GetComponent<Button>().onClick.AddListener(() => router.Push(Route.CreateTable));

            if (tournamentCard != null)
                tournamentCard.GetComponent<Button>().onClick.AddListener(() => router.Push(Route.Tournament));

            if (friendsCard != null)
                friendsCard.GetComponent<Button>().onClick.AddListener(() => router.Push(Route.Friends));

            if (profileCard != null)
                profileCard.GetComponent<Button>().onClick.AddListener(() => router.Push(Route.Profile));
        }
    }
}
