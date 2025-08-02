using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;

namespace EscapeLoopingMansion.Explorer;

/// <summary>
/// An object, somewhere in the world
/// </summary>
public class Object
{

    /// <summary>
    /// The object is in the back of the room, which may or may not be the backrooms
    /// </summary>
    public bool Front { get; private set; } = false;
    
    /// <summary>
    /// What even is that thing
    /// </summary>
    public string Name { get; private set; }
    
    /// <summary>
    /// The key in the game class, whose value decides which of our images we see, if empty or not found we always default to 0
    /// </summary>
    public string ImageKey { get; private set; }
    
    /// <summary>
    /// Different images for this thing, depending on the associated key, stored in one image next to each other
    /// </summary>
    public Texture2D Images { get; private set; }

    public List<Rectangle> ImageRectangles { get; private set; }
    
    public float X { get; private set; }
    public float Y { get; private set; }
    
    
    /// <summary>
    /// The key in the game class, whose value decides which of our usages we use
    /// </summary>
    public string UsageKey { get; private set; }

    
    /// <summary>
    /// Different usages, depending on the value of the usage keys
    /// </summary>
    public Dictionary<int,ObjectUsage> Usages { get; private set; }
    
    
    
    public Object(string name,float x, float y, bool front, string imageKey, int maxKeys, Texture2D images, string usageKey,Dictionary<int,ObjectUsage> usages)
    {
        X = x;
        Y = y;
        Front = front;
        Name = name;
        ImageKey = imageKey;
        Images = images;
        ImageRectangles = new List<Rectangle>();
        for (int key = 0; key < maxKeys; key++)
        {
            ImageRectangles.Add(new Rectangle(key*images.Width/maxKeys, 0, images.Width/maxKeys, images.Height));
        }
        UsageKey = usageKey;
        Usages = usages;
    }


    public void Draw(SpriteBatch spriteBatch, float scale, Dictionary<string, int> keyList, bool front)
    {
        if (front != Front)
            return;

        int imageId = 0;
        if (keyList.ContainsKey(ImageKey))
            imageId = keyList[ImageKey];
        
        //First draw the background for this particular keyset
        spriteBatch.Draw(
            Images,
            new Vector2(X,Y)*scale,
            ImageRectangles[Math.Clamp(imageId,0,ImageRectangles.Count-1) ],
            Color.White,
            0,
            Vector2.Zero,
            scale,
            SpriteEffects.None,
            0.0f
        );
    }
    
    public ObjectUsage? GetUsage(Dictionary<string,int> keyList)
    {
        if (keyList.ContainsKey(UsageKey))
        {
            if (Usages.ContainsKey(keyList[UsageKey]))
                return Usages[keyList[UsageKey]];
            
        }
        return null;
    }
}