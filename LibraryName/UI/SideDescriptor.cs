using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Strategos.UI;

public class SideDescriptor
{
    private Texture2D _backgroundTiles;
    private Texture2D _mainImage;
    
    private Rectangle _backgroundTopLeft;
    private Rectangle _backgroundTopRight;
    private Rectangle _backgroundBottomLeft;
    private Rectangle _backgroundBottomRight;
    private Rectangle _backgroundCentre;
    private Rectangle _backgroundCentreLeft;
    private Rectangle _backgroundCentreRight;
    private Rectangle _backgroundCentreTop;
    private Rectangle _backgroundCentreBottom;

    private int _tileSize;
    
    private SpriteFont _font;
    private SpriteFont _titleFont;

    public string Title { get; set; }

    private List<(string, float)> _descriptionWords;
    
    private float _titleSize;
    public SideDescriptor(Texture2D backgroundTiles,Texture2D mainImage, string description, string title, SpriteFont font, SpriteFont titleFont)
    {
        _font = font;
        _titleFont = titleFont;
        _mainImage = mainImage;
        _backgroundTiles = backgroundTiles;
        _tileSize=_backgroundTiles.Width/2;
        _backgroundTopLeft=new Rectangle(0,0,_tileSize,_tileSize);
        _backgroundTopRight=new Rectangle(_tileSize,0,_tileSize,_tileSize);
        _backgroundBottomLeft=new Rectangle(0,_tileSize,_tileSize,_tileSize);
        _backgroundBottomRight=new Rectangle(_tileSize,_tileSize,_tileSize,_tileSize);
        _backgroundCentre=new Rectangle(_tileSize/2,_tileSize/2,_tileSize,_tileSize);
        _backgroundCentreLeft=new Rectangle(0,_tileSize/2,_tileSize,_tileSize);
        _backgroundCentreRight=new Rectangle(_tileSize,_tileSize/2,_tileSize,_tileSize);
        _backgroundCentreTop=new Rectangle(_tileSize/2,0,_tileSize,_tileSize);
        _backgroundCentreBottom=new Rectangle(_tileSize/2,_tileSize,_tileSize,_tileSize);

        Title = title;

        var words =description.Split(' ');
        _descriptionWords=new List<(string, float)>();
        
        foreach (var word in words)
        {
            
            Vector2 size = _font.MeasureString(word+" ");
            _descriptionWords.Add((word+" ",size.X));
        }
        
        _titleSize = _titleFont.MeasureString(Title).X;
    }
    
    public void Draw(SpriteBatch spriteBatch, int screenWidth, int screenHeight)
    {
        Color backgroundColor = Color.Lavender;
        Color textColor=Color.Black;
        //First draw the menu background
        for (float y = 0; y+_tileSize < screenHeight; y += _tileSize)
        {

            bool first = true;
            for (float x = 0; x+_tileSize < screenWidth*0.5f; x += _tileSize)
            {
                var position = new Vector2(x, y);
                if (x+_tileSize*2 >= screenWidth*0.5f)
                {
                    //The outer right edge
                    spriteBatch.Draw(
                        _backgroundTiles,
                        position,
                        //Draw the left edge or corner depending on where we are
                        y + _tileSize * 2 >= screenHeight
                            ? _backgroundBottomRight
                            : (y == 0 ? _backgroundTopRight: _backgroundCentreRight),
                        backgroundColor ,
                        0,
                        Vector2.Zero,
                        1f,
                        SpriteEffects.None,
                        0.0f
                    );
                }
                else if (first)
                {
                    //The outer left edge
                    spriteBatch.Draw(
                        _backgroundTiles,
                        position,
                        //Draw the left edge or corner depending on where we are
                        y + _tileSize * 2 >= screenHeight
                            ? _backgroundBottomLeft
                            : (y == 0 ? _backgroundTopLeft : _backgroundCentreLeft),
                        backgroundColor ,
                        0,
                        Vector2.Zero,
                        1f,
                        SpriteEffects.None,
                        0.0f
                    );
                }
                else
                {
                    //The centre
                    spriteBatch.Draw(
                        _backgroundTiles,
                        position,
                        //Draw the left edge or corner depending on where we are
                        y + _tileSize * 2 >= screenHeight
                            ? _backgroundCentreBottom
                            : (y == 0 ? _backgroundCentreTop: _backgroundCentre),
                        backgroundColor ,
                        0,
                        Vector2.Zero,
                        1f,
                        SpriteEffects.None,
                        0.0f
                    );
                        
                }

                first = false;
            }
            
            spriteBatch.DrawString(_titleFont,Title,new Vector2(screenWidth*0.25f-_titleSize *0.5f,_tileSize),textColor);
            
            //Draw the main image centered
            spriteBatch.Draw(
                _mainImage,
                new Vector2(screenWidth*0.25f-_mainImage.Width*0.5f, 3*_tileSize),
                null,
                Color.White,
                0,
                Vector2.Zero,
                1f,
                SpriteEffects.None,
                0.0f
            );
            
            
            //Draw the words descriping stuff below
            float wordX = _tileSize;
            float wordY = _tileSize*4+_mainImage.Height;

            foreach (var word in _descriptionWords)
            {
                if (wordX+word.Item2+_tileSize >= screenWidth*0.5f)
                {
                    wordX = _tileSize;
                    wordY+=_tileSize;
                }
                spriteBatch.DrawString(_font,word.Item1,new Vector2(wordX,wordY),textColor);
                wordX += word.Item2;
            }
        }
    }
}