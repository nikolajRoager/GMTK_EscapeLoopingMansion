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
    private Texture2D _background;
    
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
        _background = Core.Content.Load<Texture2D>("images/title");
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
        
        
        Core.SpriteBatch.End();
    }
    
    
}