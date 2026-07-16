using UnityEngine;
using Cobra.Core.Actions;
using Cobra.Core.Engine;
using Cobra.Core.State;
using Cobra.UI;

public class GameBootstrap : MonoBehaviour
{
    GameEngine _engine;
    ScreenRouter _screenRouter;

    void Awake()
    {
        var initial = new TableState("local");
        _engine = new GameEngine(initial);
        _engine.OnEvent += e => Debug.Log($"[EVENT] {e}");

        // Initialize UI
        _screenRouter = FindFirstObjectByType<ScreenRouter>();
    }

    void Start()
    {
        // Initialize the first screen (Splash)
        if (_screenRouter != null)
        {
            _screenRouter.Go(Route.Splash);
        }

        // local test: create table -> add players -> start round
        _engine.Dispatch(new CreateTable("local", 200));
        _engine.Dispatch(new AddPlayer("p1", "Saksham", false));
        _engine.Dispatch(new AddPlayer("p2", "Bot-1", true));
        _engine.Dispatch(new StartRound());
    }
}
