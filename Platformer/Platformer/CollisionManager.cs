using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Content;
using System;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using System.IO;
using Microsoft.Xna.Framework;

namespace Platformer;

public class CollisionManager
{
    Player player;
    LevelEditor levelEditor;
    
    public Vector2 u, d, r, l;

    public Vector2 shortestVector;
    
    public CollisionManager(Player player, LevelEditor levelEditor)
    {
        this.player = player;
        this.levelEditor = levelEditor;
    }

    public void GroundCollision()
    {
        foreach(Tile tile in levelEditor.tileList)
        {
            Vector2 u = new Vector2(0, tile.rec.Top - player.rec.Bottom);

            Vector2 d = new Vector2(0, tile.rec.Bottom - player.rec.Top);

            Vector2 r = new Vector2(tile.rec.Right - player.rec.Left, 0);

            Vector2 l = new Vector2(tile.rec.Left - player.rec.Right, 0);

            if (u.Length() < d.Length() && u.Length() < r.Length() && u.Length() < l.Length())
            {
                shortestVector = u;
                player.isGrounded = true;
                player.pos.Y += u.Y;
            }
            else if (d.Length() < r.Length() && d.Length() < l.Length())
            {
                shortestVector = d;
                player.pos.Y += d.Y;
            }
            else if (l.Length() < r.Length())
            {
                shortestVector = l;
                player.pos.X += l.X;
            }
            else
            {
               shortestVector = r;
               player.pos.X += u.X;
            }
        }
    }
}