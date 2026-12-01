using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Platformer;

public class Player : GameObjects
{
    CollisionManager collisionManager;
    
    private bool isMoving;
    private bool attacking;
    private float speed;
    private float g;
    private float dt;
    private float jumpPower;

    public bool rightWall = false;
    public bool leftWall = false;
    public bool isGrounded = false;
    public bool jump = false;

    Animation idleAnimation;
    Animation walkingRight;
    Animation walkingLeft;
    Animation swingingRight;
    Animation swingingLeft;

    enum animationState
    {
        idle,
        walkingRight,
        walkingLeft,
        swingingRight,
        swingingLeft
    }

    public Player(Vector2 pos, Texture2D tex, Rectangle rec, LevelEditor levelEditor) : base(pos, tex, rec)
    {
        jumpPower = 2000;
        speed = 200f;
        collisionManager = new CollisionManager(this, levelEditor);

        Rectangle[] idleArray = new Rectangle[11];
        for(int i = 0; i < idleArray.Length; i++)
        {
            idleArray[i] = new Rectangle(32 * i, 0, 32, 32);
        }
        idleAnimation = new Animation(Texturemanager.spriteSheetPlayerIdle, idleArray);

        rec.X = (int)pos.X;
        rec.Y = (int)pos.Y;
    }

    public void Update(GameTime gameTime)
    {
        dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
        KeyboardState keyboardState = Keyboard.GetState();
        
        isGrounded = false;
        
        

        rec.X = (int)pos.X;
        rec.Y = (int)pos.Y;

        if (!isGrounded)
        {
            g = 100;
            pos.Y += g * dt;
        }
        else
        {
            g = 0;
        }

        collisionManager.GroundCollision(); // inte fel på denna funktionen

        if (keyboardState.IsKeyDown(Keys.Space) && !jump && isGrounded)
        {
            jump = true;
            isGrounded = false;
            
            pos.Y -= jumpPower * dt; //lägg en variabel jumpforce sen (dookie game)
        }

        if (keyboardState.IsKeyDown(Keys.Space) && rightWall)
        {
            isGrounded = false;
            rightWall = false;
            
            jump = false;

            pos.Y -= jumpPower * dt; //lägg en variabel jumpforce sen (dookie game)
        }

        if (keyboardState.IsKeyDown(Keys.Space) && leftWall) //borde lägga till så den rör sig i x led med velocity men kan inte ändra i luften
        {
            isGrounded = false;
            jump = true;
            leftWall = false;

            pos.Y -= jumpPower * dt; //lägg en variabel jumpforce sen (dookie game)
        }

        if (leftWall)
        {
            g = 10;
        }

        if (rightWall)
        {
            g = 10;
        }

        if (keyboardState.IsKeyDown(Keys.A))
        {
            pos.X -= speed * dt;
        }

        if (keyboardState.IsKeyDown(Keys.D))
        {
            pos.X += speed * dt;
        }

        idleAnimation.Play();
        idleAnimation.Update(gameTime);

    }

    public override void Draw(SpriteBatch spriteBatch)
    {
        idleAnimation.Draw(spriteBatch, pos, 0f, Vector2.Zero, SpriteEffects.None);
    }

}