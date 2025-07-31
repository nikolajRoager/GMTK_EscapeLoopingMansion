using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace EscapeLoopingMansion.Explorer;

public class Room
{
    public string Name { get; set; }
    
    /// <summary>
    /// The global key, whose value determines which image gets shown
    /// </summary>
    public string ImageKey { get; set; }
    
    /// <summary>
    /// Different Front images for each value of the image key
    /// </summary>
    public List<Texture2D> FrontImages { get; set; }
    
    /// <summary>
    /// Different Back images for each value of the image key
    /// </summary>
    public List<Texture2D> BackImages { get; set; }
    
    public Dictionary<string, Object> Objects { get; set; }

    public Room(string name, string imageKey,  List<Texture2D> frontImages,List<Texture2D> backImages,  List<Object> objects)
    {
        Name = name;
        ImageKey = imageKey;
        FrontImages = frontImages;
        BackImages = backImages;
        Objects = new();
        foreach(Object obj in objects)
            Objects.Add(obj.Name, obj);
    }

    public Texture2D GetTexture(Dictionary<string,int> keyList, bool front)
    {
        if (keyList.ContainsKey(ImageKey))
            return front? FrontImages[keyList[ImageKey]] : BackImages[keyList[ImageKey]];
        return front? FrontImages[0] : BackImages[0];
    }

    public void Draw(SpriteBatch spriteBatch, float scale,Dictionary<string,int> keyList, bool front)
    {
        
        //First draw the background for this particular keyset
        spriteBatch.Draw(
            GetTexture(keyList, front),
            Vector2.Zero,
            null,
            Color.White,
            0,
            Vector2.Zero,
            scale,
            SpriteEffects.None,
            0.0f
        );

        foreach ((string _,Object obj) in Objects)
        {
            obj.Draw(spriteBatch,scale,keyList,front);
        }
    }
    
    public string HoverObject(Vector2 position, float scale, bool front,Dictionary<string,int> keyList)
    {
        foreach ((string _, Object obj) in Objects)
        {
            if (front == obj.Front)
            {
                Vector2 objectPosition = new Vector2(obj.X, obj.Y)*scale;
                Vector2 objectPositionMax = new Vector2(obj.X+obj.ImageRectangles[0].Width, obj.Y+obj.ImageRectangles[0].Height)*scale;
                if (objectPosition.X < position.X && objectPosition.Y < position.Y
                    && objectPositionMax.X > position.X && objectPositionMax.Y > position.Y
                    && obj.GetUsage(keyList)!=null)
                {
                    return obj.Name;
                }
            }
        }
        
        return null;
    }
    
}