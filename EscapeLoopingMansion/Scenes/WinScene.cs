using System;
using System.Diagnostics;
using LibraryName;
using LibraryName.Scenes;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace EscapeLoopingMansion.Scenes;

public class WinScene(long milliseconds) : Scene
{
    
    private SpriteFont _font;
    private Texture2D _background;
    private long _milliseconds_taken = milliseconds;
    
    public override void Initialize()
    {
        // LoadContent is called during base.Initialize().
        base.Initialize();
    }

    public override void LoadContent()
    {
        base.LoadContent();
        
        //Load the fonts for the menu
        _font = Core.Content.Load<SpriteFont>("fonts/default");
        _background = Core.Content.Load<Texture2D>("images/win");
    }
    
    public override void Update(GameTime gameTime)
    {
        // If the user presses enter, switch to the game scene.
        if (Core.Input.Keyboard.WasKeyJustPressed(Keys.Enter))
        {
            Core.ChangeScene(new GameScene());
        }
    }
    
    public override void Draw(GameTime gameTime)
    {
        //Unlikely to be seen, but no harm if it is
        Core.GraphicsDevice.Clear(Color.Gray);
        
        Core.SpriteBatch.Begin();
        
        Core.SpriteBatch.Draw(
            _background,
            Vector2.Zero, 
            null,
            Color.White,
            0,
            Vector2.Zero, 
            Core.GraphicsDevice.Viewport.Width/(float)_background.Width,
            SpriteEffects.None,
            0.0f
        );
        
        Core.SpriteBatch.DrawString(_font, $"You Won in {_milliseconds_taken/1000} seconds!", new Vector2(60, 200), Color.Yellow, 0.0f, Vector2.Zero, 1.0f, SpriteEffects.None, 1.0f);
        Core.SpriteBatch.End();
    }
    
    
}
