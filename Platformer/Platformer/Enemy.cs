using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Platformer;

public class Enemy : GameObjects
{
    bool movingLeft, movingRight;
    Animation enemyAnimation;


    public Enemy(Vector2 pos, Texture2D tex, Rectangle rec, LevelEditor levelEditor) : base(pos, tex, rec)
    {
        Rectangle[] recArray = new Rectangle[12];
        for(int i = 0; i < recArray.Length; i++)
        {
            recArray[i] = new Rectangle(32 * i, 0, 32, 32);
        }
        enemyAnimation = new Animation(Texturemanager.spriteSheetEnemy, recArray);

    }

    public void Update(GameTime gameTime)
    {
        enemyAnimation.Play();
        enemyAnimation.Update(gameTime);
    }

    public override void Draw(SpriteBatch spriteBatch)
    {
        enemyAnimation.Draw(spriteBatch, pos, 0f, Vector2.Zero, SpriteEffects.None);
    }

}