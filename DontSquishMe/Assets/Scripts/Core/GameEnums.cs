namespace DSM.Core
{
    public enum PlayerRole
    {
        None = 0,
        Human = 1,
        Fly = 2
    }

    public enum GameState
    {
        Lobby,
        RoleSelection,
        Loading,
        Playing,
        RoundEnd,
        MatchEnd
    }

    public enum WinCondition
    {
        None,
        HumanKilledFly,
        FlyTimeSurvival,
        FlyCrumbCollection
    }
}
