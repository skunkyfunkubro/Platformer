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
        jumpPower = 4000;
        collisionManager = new CollisionManager(this, levelEditor);

        for(int i = 0; i < 11; i++)
        {
            Rectangle[] recArray = new Rectangle[11];
            recArray[i] = new Rectangle(32, 32 * i, 32, 32);

            idleAnimation = new Animation(Texturemanager.spriteSheetPlayerIdle, recArray);
        }
    }

    public void Update(GameTime gameTime)
    {
        dt = (float)gameTime.ElapsedGameTime.Seconds;
        KeyboardState keyboardState = Keyboard.GetState();
        
        isGrounded = false;

        collisionManager.GroundCollision(); // inte fel på denna funktionen

        if (!isGrounded)
        {
            g = 100;
            pos.Y += g * dt;
        }
        else
        {
            g = 0;
        }

        if (keyboardState.IsKeyDown(Keys.Space) && !jump)
        {
            jump = true;
            isGrounded = false;
            
            pos.Y -= jumpPower * dt; //lägg en variabel jumpforce sen (dookie game)
        }

        idleAnimation.Play();
        idleAnimation.Update(gameTime);

    }

    public override void Draw(SpriteBatch spriteBatch)
    {
        idleAnimation.Draw(spriteBatch, pos, SpriteEffects.None);
    }

}