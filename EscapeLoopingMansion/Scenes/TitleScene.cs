using System;
using System.Diagnostics;
using LibraryName;
using LibraryName.Scenes;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace EscapeLoopingMansion.Scenes;

public class TitleScene : Scene
{
    
    private SpriteFont _font;
    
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
        
        /*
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
        
        Core.SpriteBatch.DrawString(_titleFont, "Weltkreuzer", new Vector2(10, 10), Color.Yellow, 0.0f, Vector2.Zero, 1.0f, SpriteEffects.None, 1.0f);
        */
        Core.SpriteBatch.DrawString(_font, "Press Enter to start", new Vector2(60, 200), Color.Yellow, 0.0f, Vector2.Zero, 1.0f, SpriteEffects.None, 1.0f);
        
        Core.SpriteBatch.End();
    }
    
    
}