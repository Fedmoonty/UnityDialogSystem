
using System;
using System.Collections.Generic;

[Serializable]
public class GameState
{
    public Dictionary<string, int> IntVars = new();
    public HashSet<string> Flags = new();
    public string BackgroundId;
    public Dictionary<string, string> CharacterSprites = new();

    public GameState Clone()
    {
        return new GameState
        {
            BackgroundId = BackgroundId,
            IntVars = new Dictionary<string, int>(IntVars),
            Flags = new HashSet<string>(Flags),
            CharacterSprites = new Dictionary<string, string>(CharacterSprites)
        };
    }
}