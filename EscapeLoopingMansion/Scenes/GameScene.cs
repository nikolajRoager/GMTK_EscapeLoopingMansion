using System;
using System.IO;
using LibraryName;
using LibraryName.Input;
using LibraryName.Scenes;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using EscapeLoopingMansion.Explorer;

namespace EscapeLoopingMansion.Scenes;

public class GameScene : Scene
{
    /// <summary>
    /// Any one of the rooms can be used as reference texture, to make sure we get the scaling right
    /// </summary>
    private Texture2D _referenceTexture;
    
    private Texture2D _lookBehindTexture;
    
    private float _scale;
    
    private ExplorerGame _explorerGame;

    private bool _hoverOverLookBehind;
    private bool _mouseIsClicked;
    
    private Vector2 _mousePosition;
    
    private SpriteFont _font;

    private string _hoveredObject;

    private string _infoText;
    
    
    private long milliseconds_taken ;
    
    public override void Initialize()
    {
        milliseconds_taken = 0;
        // LoadContent is called during base.Initialize().
        base.Initialize();
    }
    public override void LoadContent()
    {
        base.LoadContent();
        _referenceTexture = Content.Load<Texture2D>("images/Platos_cellar0_front");
        _lookBehindTexture = Content.Load<Texture2D>("images/LookBack");
            
        string mapFilePath= Path.Combine(Core.Content.RootDirectory, "Map.xml");

        using (Stream stream = TitleContainer.OpenStream(mapFilePath))
        {
            _explorerGame = new ExplorerGame(stream,Content);
        }
        
        _font = Core.Content.Load<SpriteFont>("fonts/Default");
        _infoText = null;
    }

    public override void Update(GameTime gameTime)
    {
        milliseconds_taken += gameTime.ElapsedGameTime.Milliseconds;
        _scale = MathF.Min(Core.GraphicsDevice.Viewport.Width / (float)_referenceTexture.Width,
            Core.GraphicsDevice.Viewport.Height / (float)_referenceTexture.Height);


        _mousePosition = Core.Input.Mouse.Position.ToVector2();

        _hoverOverLookBehind =
            (_mousePosition.Y>0 && _mousePosition.X>0 && _mousePosition.Y < _lookBehindTexture.Height && _mousePosition.X < _lookBehindTexture.Width);
        _mouseIsClicked = Core.Input.Mouse.IsButtonDown(MouseButton.Left);
        
        
        _hoveredObject = _explorerGame.HoverObject(_mousePosition,_scale);
        
        //Turn around if the user pressed the turn around button
        if (_hoverOverLookBehind && Core.Input.Mouse.WasButtonJustPressed(MouseButton.Left))
        {
            _explorerGame.TurnAround();
            _infoText = null;
        }
        else if (_hoveredObject != null && Core.Input.Mouse.WasButtonJustReleased(MouseButton.Left))
        {
            string result = _explorerGame.UseObject(_hoveredObject);
            _infoText = result;

            if (_explorerGame.IsWon)
            {
                Core.ChangeScene(new WinScene(milliseconds_taken));
            }
        }
        else
        if (Core.Input.Mouse.WasButtonJustPressed(MouseButton.Left))
        {
            _infoText = null;
        }


    }

    public override void Draw(GameTime gameTime)
    {
        //Unlikely to be seen, but no harm if it is
        Core.GraphicsDevice.Clear(Color.Gray);
        
        Core.SpriteBatch.Begin(samplerState: SamplerState.PointClamp);
        
        _explorerGame.Draw(Core.SpriteBatch,_scale);
        
        Core.SpriteBatch.Draw(
            _lookBehindTexture,
            Vector2.Zero,
            null,
            _hoverOverLookBehind ? (_mouseIsClicked ? Color.Gray: Color.AntiqueWhite):Color.White,
            0,
            Vector2.Zero,
            1f,
            SpriteEffects.None,
            0.0f
        );
        
        if (_hoverOverLookBehind)
            Core.SpriteBatch.DrawString(_font, "  Turn Around", _mousePosition, Color.Black, 0.0f, Vector2.Zero, 1.0f, SpriteEffects.None, 1.0f);
        
       
        if (_hoveredObject!=null)
            Core.SpriteBatch.DrawString(_font, "  "+_hoveredObject, _mousePosition, Color.Black, 0.0f, Vector2.Zero, 1.0f, SpriteEffects.None, 1.0f);

        if (_infoText != null)
        {
            var size = _font.MeasureString(_infoText);
            var pos = new Vector2(Core.GraphicsDevice.Viewport.Width - size.X,Core.GraphicsDevice.Viewport.Height - size.Y)*0.5f;
            Core.SpriteBatch.DrawString(_font, _infoText, pos, Color.Red, 0.0f, Vector2.Zero, 1.0f, SpriteEffects.None, 1.0f);
        }
        
        
        Core.SpriteBatch.End();
    }
}
