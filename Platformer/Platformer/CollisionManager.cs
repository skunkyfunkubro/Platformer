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
            // Rectangle playerRec = new Rectangle((int)player.pos.X, (int)player.pos.Y, player.rec.Width, player.rec.Height);
            
            //Rectangle tileRec = new Rectangle((int)tile.pos.X, (int)tile.pos.Y, tile.rec.Width, tile.rec.Height);

            if (levelEditor.player.rec.Intersects(tile.rec))
            {
                Vector2 u = new Vector2(0, tile.rec.Top - player.rec.Bottom);

                Vector2 d = new Vector2(0, tile.rec.Bottom - player.rec.Top);

                Vector2 r = new Vector2(tile.rec.Right - player.rec.Left, 0);

                Vector2 l = new Vector2(tile.rec.Left - player.rec.Right, 0);

                
                
                    if (u.Length() < d.Length() && u.Length() < r.Length() && u.Length() < l.Length())
                    {
                        shortestVector = u;
                        player.isGrounded = true;
                        player.jump = false;
                        levelEditor.player.pos.Y += u.Y;
                        player.rightWall = false;
                        player.leftWall = false;
                    }
                    else if (d.Length() < r.Length() && d.Length() < l.Length())
                    {
                        shortestVector = d;
                        levelEditor.player.pos.Y += d.Y;
                        player.rightWall = false;
                        player.leftWall = false;
                    }
                    else if (l.Length() < r.Length())
                    {
                        shortestVector = l;
                        levelEditor.player.pos.X += l.X;
                        player.leftWall = true;
                        player.rightWall = false;
                    }
                    else
                    {
                    shortestVector = r;
                    levelEditor.player.pos.X += u.X;
                    player.rightWall = true;
                    player.leftWall = false;
                    }

                player.rec.X = (int)player.pos.X;
                player.rec.Y = (int)player.pos.Y;
                }

            
        }
    }

    public void EnemyCollision()
    {
        foreach(Enemy enemy in levelEditor.enemyList)
        {
            if (enemy.rec.Intersects(levelEditor.player.rec))
            {
                player.LooseLives();
            }
        }
    }
}