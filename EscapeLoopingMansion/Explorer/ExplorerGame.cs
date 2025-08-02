using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using EscapeLoopingMansion.Scenes;
using LibraryName;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace EscapeLoopingMansion.Explorer;

public class ExplorerGame
{
    public string CurrentRoom { get; set; }
    public bool LookingFront { get; set; } = true;


    public bool IsWon { get; set; } = false;

    
    /// <summary>
    /// List of keys set in the game, a key can have a certain value, and affects the world in some way
    /// </summary>
    public Dictionary<string, int> KeyList { get; set; }
    
    
    /// <summary>
    /// List of sounds we may need to play
    /// </summary>
    public Dictionary<string,SoundEffect> Sounds { get; private set; }
    
    /// <summary>
    /// List of rooms, indexed by their name 
    /// </summary>
    public Dictionary<string,Room> Rooms = new Dictionary<string,Room>();
    
    public ExplorerGame(Stream xmlStream, ContentManager content)
    {
        
        Sounds = new Dictionary<string, SoundEffect>();
        Rooms = new Dictionary<string, Room>();
        KeyList = new Dictionary<string, int>();
        
        CurrentRoom="null";
        
        XmlDocument doc = new XmlDocument();
        doc.Load(xmlStream);
        
        //I will ignore possible null dereference, if the xml is messed up we will get an exception, which is a pretty good way of telling that the xml needs fixing
        var root = doc.DocumentElement;
        foreach (XmlNode roomNode in root.SelectNodes("Room"))
        {
            string roomName = roomNode.Attributes["name"].Value;
            if (CurrentRoom== "null")
                CurrentRoom= roomName;
            
            //Get the key the images of this depends, and the max different images we should load
            string imageKey = roomNode?.Attributes?["key"]?.Value ?? "Always";
            int maxImages = int.Parse(roomNode?.Attributes?["maxKey"]?.Value ?? "1");
            
            string roomFileName = roomName.Replace(' ', '_');

            List<Texture2D> frontTextures = new();
            List<Texture2D> backTextures = new();
            for (int i = 0; i < maxImages; i++)
            {
                string textureFront =$"images/{roomFileName}{i}_front";
                string textureBack =$"images/{roomFileName}{i}_back";
                frontTextures.Add(content.Load<Texture2D>(textureFront));
                backTextures.Add(content.Load<Texture2D>(textureBack));
            }
            //Default to value 0 for each new key
            KeyList[imageKey] = 0;
            
            //Then read the objects available in this room
            List<Object> objects = new List<Object>();
            var objectsNode = roomNode.SelectSingleNode("Objects");
            foreach (XmlNode objectNode in objectsNode.SelectNodes("Object"))
            {
                string objectName = objectNode.Attributes["name"].Value;
                bool objectFront = objectNode.Attributes["front"]?.Value == "True";
                //Get the key the images of this depends, and the max different images we should load
                string objectImageKey = objectNode?.Attributes?["key"]?.Value ?? "Always";
                int objectMaxImages = int.Parse(objectNode?.Attributes?["maxKey"]?.Value ?? "1");
                
                //Make sure the key exists, and starts at 0
                KeyList[objectImageKey] = 0;
                
                
                
                float x = float.Parse(objectNode?.Attributes?["x"]?.Value ?? "0");
                float y = float.Parse(objectNode?.Attributes?["y"]?.Value ?? "0");
                
                string textureString =$"images/{objectName.Replace(' ','_')}";
                Texture2D objectTextures = content.Load<Texture2D>(textureString);
                
                
                
                //Then, read the usages of the object
                var objectUsageNode= objectNode.SelectSingleNode("Usages");
               
                //Get the key the usage of this depends on this
                string objectUsagesKey = objectUsageNode.Attributes["key"].Value;
                
                Dictionary<int,ObjectUsage> objectUsages = new Dictionary<int,ObjectUsage>();
               
                foreach (XmlNode usageNode in objectUsageNode.SelectNodes("Usage"))
                {
                    int value = int.Parse(usageNode.Attributes["value"].Value);
                    string usageDescription = usageNode.Attributes["description"].Value;
                    string usageName = usageNode.Attributes["name"].Value; 
                    string usageRoom = usageNode.Attributes["room"]?.Value ?? roomName;
                    bool backRoom = usageNode.Attributes["front"]?.Value =="True";
                    bool win = usageNode.Attributes["win"]?.Value!=null;
                    string sound = usageNode.Attributes["sound"]?.Value;


                    //If a new sound was requested, load it into memory
                    if (sound != null)
                    {
                        if (!Sounds.ContainsKey(sound))
                        {
                            Sounds[sound]=content.Load<SoundEffect>($"sounds/{sound}");
                        }
                    }
                    //Make sure the key exists, and starts at 0
                    KeyList[objectUsagesKey] = 0;
                    
                    Dictionary<string,int> NewKeys = new Dictionary<string, int>();
                    //   objectDescriptions.Add(value,description);
                    foreach (XmlNode newKeyNode in usageNode.SelectNodes("NewKey"))
                    {
                        int nValue = int.Parse(newKeyNode.Attributes["value"].Value);
                        string key = newKeyNode.Attributes["key"].Value;
                        
                        NewKeys[key] = nValue;
                        KeyList[key] = 0;
                        
                    }
                    objectUsages.Add(value,new ObjectUsage(usageName, usageDescription ,NewKeys,usageRoom , win, backRoom ,sound));
                }
                
                
                objects.Add(new Object(objectName,x,y, objectFront, objectImageKey, objectMaxImages, objectTextures,objectUsagesKey,objectUsages));
            }


            Rooms.Add(
                roomName, new Room(roomName, imageKey, frontTextures, backTextures,objects));
        }
    }

    /// <summary>
    /// Draw the current scene, and all objects in it
    /// The game UI should be drawn on top of it
    /// </summary>
    /// <param name="spriteBatch">Spritebatch required for drawing sprites, begin must have been called already</param>
    /// <param name="scale">How much we shall scale everything in the image</param>
    public void Draw(SpriteBatch spriteBatch,float scale)
    {
        Rooms[CurrentRoom].Draw(spriteBatch, scale,KeyList,LookingFront);
        
    }

    public void TurnAround()
    {
        LookingFront= !LookingFront;
    }

    /// <summary>
    /// Which object is this location (the mouse) hovering over
    /// </summary>
    /// <returns></returns>
    public string HoverObject(Vector2 position, float scale)
    {
        return Rooms[CurrentRoom].HoverObject(position, scale,LookingFront,KeyList);
    }


    /// <summary>
    /// Do the action associated with this object, update current keys and room, and return the description
    /// </summary>
    /// <param name="Object"></param>
    /// <returns></returns>
    public string UseObject(string Object)
    {
        var usage = Rooms[CurrentRoom].Objects[Object].GetUsage(KeyList);
        if (usage == null)
            return "that doesn't work";//Will hopefully never be triggered, not working objects should not be clickable
        
        //Set the keys
        foreach (var (key, value) in usage.NewKeys)
        {
            KeyList[key] = value;
        }
        
        if (usage.NewRoom != CurrentRoom)
        {
            LookingFront=usage.Front;
            CurrentRoom= usage.NewRoom;
        }

        if (usage.Sound != null)
        {
            Core.Audio.PlaySoundEffect(Sounds[usage.Sound],1,0,0,false);
        }

        if (usage.Win)
        {
            IsWon = true;
        }
        
        return usage.Description;
    }
}