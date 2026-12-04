using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Platformer;

public class Player : GameObjects
{
    CollisionManager collisionManager;
    
    // private bool isMoving;
    // private bool attacking;
    private float speed;
    private float g;
    private float dt;
    private float jumpPower;
    // private bool doubleJump = true;

    public bool rightWall = false;
    public bool leftWall = false;
    public bool isGrounded = false;
    public bool jump = false;
    public int lives;

    Animation idleAnimation;
    Animation jumpAnimation;
    Animation currentAnimation;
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
        jumpPower = 3000;
        speed = 200f;
        collisionManager = new CollisionManager(this, levelEditor);

        Rectangle[] idleArray = new Rectangle[11];
        for(int i = 0; i < idleArray.Length; i++)
        {
            idleArray[i] = new Rectangle(32 * i, 0, 32, 32);
        }
        idleAnimation = new Animation(Texturemanager.spriteSheetPlayerIdle, idleArray);

        Rectangle[] jumpArray = new Rectangle[6];
        for(int i = 0; i < jumpArray.Length; i++)
        {
            jumpArray[i] = new Rectangle(32 * i, 0, 32, 32);
        }
        jumpAnimation = new Animation(Texturemanager.spriteSheetDoubleJump, jumpArray);

        rec.X = (int)pos.X;
        rec.Y = (int)pos.Y;

        currentAnimation = idleAnimation;

        lives = 3;
    }

    public void LooseLives()
    {
        lives --;
    }

    public void Update(GameTime gameTime)
    {
        dt = (float)gameTime.ElapsedGameTime.TotalSeconds;

        KeyboardState keyboardState = Keyboard.GetState();
        
        isGrounded = false;
        
        currentAnimation = idleAnimation;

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
            jump = false;
        }

        collisionManager.GroundCollision(); // inte fel på denna funktionen

        if (keyboardState.IsKeyDown(Keys.Space) && !jump && isGrounded)
        {
            jump = true;
            isGrounded = false;
            
            pos.Y -= jumpPower * dt; //lägg en variabel jumpforce sen (dookie game)
        }

        if (jump)
        {
            currentAnimation = jumpAnimation;
        }
        else
        {
            currentAnimation = idleAnimation;
        }

        // if(keyboardState.IsKeyDown(Keys.Space) && !doubleJump)
        // {
        //     pos.Y -= jumpPower * dt;
        //     doubleJump = true;
        // }

        // if (keyboardState.IsKeyDown(Keys.Space) && rightWall)
        // {
        //     isGrounded = false;
        //     rightWall = false;

        //     jump = false;

        //     pos.Y -= jumpPower * dt; //lägg en variabel jumpforce sen (dookie game)
        // }

        // if (keyboardState.IsKeyDown(Keys.Space) && leftWall) //borde lägga till så den rör sig i x led med velocity men kan inte ändra i luften
        // {
        //     isGrounded = false;
        //     jump = true;
        //     leftWall = false;

        //     pos.Y -= jumpPower * dt; //lägg en variabel jumpforce sen (dookie game)
        // }

        // if (leftWall)
        // {
        //     g = 10;
        // }

        // if (rightWall)
        // {
        //     g = 10;
        // }

        // if (jump)
        // {
        //     tex = Texturemanager.spriteSheetJump;
        // }

        if (keyboardState.IsKeyDown(Keys.A))
        {
            pos.X -= speed * dt;
        }

        if (keyboardState.IsKeyDown(Keys.D))
        {
            pos.X += speed * dt;
        }

        currentAnimation.Play();
        currentAnimation.Update(gameTime);

    }

    public override void Draw(SpriteBatch spriteBatch)
    {
        // if (jump)
        // {
        //     spriteBatch.Draw(tex, pos, Color.White);
        // }
        
           currentAnimation.Draw(spriteBatch, pos, 0f, Vector2.Zero, SpriteEffects.None); 
        
        
    }

}