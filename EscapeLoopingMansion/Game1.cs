using EscapeLoopingMansion.Scenes;
using LibraryName;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace EscapeLoopingMansion;

public class Game1 : Core
{
    public Game1() : base("Escape the Looping Mansion")
    {
    }

    protected override void Initialize()
    {
        base.Initialize();
        
        // Start the game with the title scene.
        ChangeScene(new TitleScene());
    }

    protected override void LoadContent()
    {
    }
}
