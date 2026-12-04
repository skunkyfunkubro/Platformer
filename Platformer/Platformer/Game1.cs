using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.IO;

namespace Platformer;

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private KeyboardState previousKeyboardState;

    public static int windowWidth = 40;
    public static int windowHeight = 30;
    public static int tileSize = 16;

    LevelEditor levelEditor;
    Player player;

    private static readonly string LevelPath = Path.Combine(AppContext.BaseDirectory, "EditedLevel.json");

    // private static readonly string Levels = Path.Combine(
    // Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
    // "Level1",
    // "Level2",
    // "EditedLevel"
    // );

    enum gameState
    {
        mainMenu,
        editorState,
        playingState
    }

    gameState currentGamestate;

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
        _graphics.PreferredBackBufferHeight = tileSize * windowHeight;
        _graphics.PreferredBackBufferWidth = tileSize * windowWidth;
    }

    protected override void Initialize()
    {
        // TODO: Add your initialization logic here

        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        Texturemanager.LoadTextures(Content);

        levelEditor = new LevelEditor(Vector2.Zero, Texturemanager.texGrass, new Rectangle(0, 0, Game1.tileSize, Game1.tileSize));
        
        if (File.Exists(LevelPath))
        {
            levelEditor.LoadFile(LevelPath);
        }

        currentGamestate = gameState.mainMenu;

        // TODO: use this.Content to load your game content here
    }

    protected override void Update(GameTime gameTime)
    {
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();

        // levelEditor.PlaceTile(Mouse.GetState(), Keyboard.GetState());

        KeyboardState keyboard = Keyboard.GetState();

        if (keyboard.IsKeyDown(Keys.Enter) && !previousKeyboardState.IsKeyDown(Keys.Enter))
        {
            currentGamestate = gameState.playingState;
            levelEditor.LoadFile(LevelPath);
        }

        if(currentGamestate == gameState.playingState)
        {
            if (keyboard.IsKeyDown(Keys.E))
            {
                currentGamestate = gameState.editorState;
            }

            if (levelEditor.player != null)
            {
                levelEditor.player.Update(gameTime);
            }

            foreach(Enemy enemy in levelEditor.enemyList)
            {
                enemy.Update(gameTime);
            }
        }

        if(currentGamestate == gameState.editorState)
        {
            
            levelEditor.PlaceTile(Mouse.GetState(), keyboard);

            bool controlDown = keyboard.IsKeyDown(Keys.LeftControl) || keyboard.IsKeyDown(Keys.RightControl);

            if (controlDown && keyboard.IsKeyDown(Keys.S) && !previousKeyboardState.IsKeyDown(Keys.S))
            {
                levelEditor.SaveFile(LevelPath);
            }

            if (controlDown && keyboard.IsKeyDown(Keys.O) && !previousKeyboardState.IsKeyDown(Keys.O))
            {
                if (File.Exists(LevelPath))
                {
                    levelEditor.LoadFile(LevelPath);  
                } 
            }
        }
        previousKeyboardState = keyboard;

        // TODO: Add your update logic here

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);
         _spriteBatch.Begin();

        // TODO: Add your drawing code here
        if(currentGamestate == gameState.playingState)
        {
            levelEditor.Draw(_spriteBatch);
        }

        if(currentGamestate == gameState.editorState)
        {
            levelEditor.Draw(_spriteBatch);
        }
       

        _spriteBatch.End();
        base.Draw(gameTime);
    }
}
