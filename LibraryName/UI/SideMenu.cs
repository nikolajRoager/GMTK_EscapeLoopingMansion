using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Strategos.UI;

public class SideMenu
{
    private Texture2D _backgroundTiles;
    private Texture2D _selectionTiles;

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


    public List<UILine> Lines;
    public List<UILine> BottomLines;

    public SideMenu(Texture2D backgroundTiles, Texture2D selectionTiles, SpriteFont font, SpriteFont titleFont,
        List<UILine> lines, List<UILine> bottomLines)
    {
        _font = font;
        _titleFont = titleFont;
        _selectionTiles = selectionTiles;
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

        Lines = lines;
        BottomLines = bottomLines;
        
    }

    public void Draw(SpriteBatch spriteBatch, int screenWidth, int screenHeight)
    {
        Color backgroundColor = Color.Lavender;
        Color selectionClickColor = Color.White;
        
        Color selectionHoverColor = Color.Thistle;
        Color selectionNonHoverColor = Color.Gray;
        
        Color textColor=Color.Black;
        
        //First draw the menu background
        for (float y = 0; y+_tileSize < screenHeight; y += _tileSize)
        {

            bool first = true;
            for (float x = screenWidth-_tileSize; x > screenWidth*0.5f; x -= _tileSize)
            {
                var position = new Vector2(x, y);
                if (x-_tileSize <= screenWidth*0.5f)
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
                else if (first)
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
        }
        
        //Then finally draw each line's text
        for (int i = 0; i < Lines.Count; i++)
        {
            float y = _tileSize * i;

            string lcontent = Lines[i].LeftContent;
            string rcontent = Lines[i].RightContent;


            if (Lines[i].Clickable)
            {
                bool isHover = Lines[i].IsHover;
                //Print a marker for the selection
                for (float x = screenWidth - _tileSize; x > screenWidth * 0.5f; x -= _tileSize)
                {
                    var position = new Vector2(x, y);
                    if (isHover)
                        spriteBatch.Draw(
                            _selectionTiles,
                            position,
                            null,
                            selectionHoverColor,
                            0,
                            Vector2.Zero,
                            1f,
                            SpriteEffects.None,
                            0.0f
                        );
                    
                }
            }

            if (Lines[i].IsTitle)
            {
                Vector2 size = _titleFont.MeasureString(lcontent);
                spriteBatch.DrawString(_titleFont,lcontent,new Vector2(screenWidth*0.75f-size.X*0.5f,y),textColor);}
            else
            {
                spriteBatch.DrawString(_font,lcontent,new Vector2(screenWidth*0.5f+_tileSize*2,y),textColor);
                Vector2 size = _font.MeasureString(rcontent);
                spriteBatch.DrawString(_font,rcontent,new Vector2(screenWidth-_tileSize-size.X,y),textColor);
            }
        }
        
        //Then finally draw each line's text
        for (int i = 0; i < BottomLines.Count; i++)
        {
            float y = screenHeight-_tileSize * (i+2);

            string lcontent = BottomLines[i].LeftContent;
            string rcontent = BottomLines[i].RightContent;


            if (BottomLines[i].Clickable)
            {
                bool isHover = BottomLines[i].IsHover;
                //Print a marker for the selection
                for (float x = screenWidth - _tileSize; x > screenWidth * 0.5f; x -= _tileSize)
                {
                    var position = new Vector2(x, y);
                    if (isHover)
                        spriteBatch.Draw(
                            _selectionTiles,
                            position,
                            null,
                            selectionHoverColor,
                            0,
                            Vector2.Zero,
                            1f,
                            SpriteEffects.None,
                            0.0f
                        );
                    
                }
            }

            if (BottomLines[i].IsTitle)
            {
                Vector2 size = _titleFont.MeasureString(lcontent);
                spriteBatch.DrawString(_titleFont,lcontent,new Vector2(screenWidth*0.75f-size.X*0.5f,y),textColor);
            }
            else
            {
                spriteBatch.DrawString(_font,lcontent,new Vector2(screenWidth*0.5f+_tileSize*2,y),textColor);
                Vector2 size = _font.MeasureString(rcontent);
                spriteBatch.DrawString(_font,rcontent,new Vector2(screenWidth-_tileSize-size.X,y),textColor);
            }
        }
    }

    public void Update(GameTime gameTime, int screenWidth, int screenHeight,float mouseX, float mouseY, bool isClicked)
    {

        for (int i = 0; i < Lines.Count; i++)
        {
            Lines[i].IsHover = false;
            Lines[i].IsClick = false;
            float y = _tileSize * i;
            if (Lines[i].Clickable)
            {
                bool isHover = (mouseY > y && mouseY < y + _tileSize && mouseX > screenWidth * 0.5f &&
                                mouseX < screenWidth);
                Lines[i].IsHover = isHover;
                Lines[i].IsClick = (isHover && isClicked);
            }
        }

        for (int i = 0; i < BottomLines.Count; i++)
        {
            float y = screenHeight - _tileSize * (i + 2);
            BottomLines[i].IsHover = false;
            BottomLines[i].IsClick = false;
            if (BottomLines[i].Clickable)
            {
                bool isHover = (mouseY > y && mouseY < y + _tileSize && mouseX > screenWidth * 0.5f &&
                                mouseX < screenWidth);
                BottomLines[i].IsHover = isHover;
                BottomLines[i].IsClick = (isHover && isClicked);
            }
        }
    }
}