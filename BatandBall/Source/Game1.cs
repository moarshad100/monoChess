using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace BatandBall;

public class Game1 : Microsoft.Xna.Framework.Game
{
    private const float BatSpeed = 400f;

    private const float BallSpeed = 300f;
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private Texture2D _batTexture;
    private Texture2D _ballTexture;
    
    private Vector2 _leftBat;
    private Vector2 _rightBat;

    private Vector2 _ballPosition;
    private Vector2 _ballVelocity;

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void Initialize()
    {
        // TODO: Add your initialization logic here

        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        // TODO: use this.Content to load your game content here
        _batTexture = Content.Load<Texture2D>("bat");
        _ballTexture = Content.Load<Texture2D>("ball");

        Rectangle screen = GraphicsDevice.Viewport.Bounds;
        float batY = (screen.Height - _batTexture.Height) / 2f;
        _leftBat = new Vector2(20,batY);
        _rightBat = new Vector2(screen.Width - 20 - _batTexture.Width,batY);

        ResetBall(1);



    }

    protected override void Update(GameTime gameTime)
    {
#if !__IOS__
        // Exit the game if the Back button (GamePad) or Escape key (Keyboard) is pressed.
        // (iOS does not allow programmatically closing an app.)
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();
#endif

        // TODO: Add your update logic here

        KeyboardState keyboard = Keyboard.GetState();
        float elapsed = (float)gameTime.ElapsedGameTime.TotalSeconds;
        Rectangle screen = GraphicsDevice.Viewport.Bounds;

        //move the bats. player 1 uses w and s player 2 uses up and down
        _leftBat.Y += GetDirection(keyboard,Keys.W, Keys.S) * BatSpeed * elapsed;
        _rightBat.Y += GetDirection(keyboard,Keys.Up, Keys.Down) * BatSpeed * elapsed;
        _leftBat.Y = MathHelper.Clamp(_leftBat.Y, 0 ,screen.Height - _batTexture.Height);
        _rightBat.Y = MathHelper.Clamp(_rightBat.Y, 0 ,screen.Height - _batTexture.Height);

        _ballPosition += _ballVelocity * elapsed ;

        //bounce the ball if it touches the top and bottom walls

        if((_ballPosition.Y <0 && _ballVelocity.Y <0) || (_ballPosition.Y >screen.Height - _ballTexture.Height && _ballVelocity.Y >0))
        {
            _ballVelocity.Y = -_ballVelocity.Y;
        }

        if(_ballPosition.X < _ballTexture.Width)
        {
            ResetBall(-1);
        }
        else
        if(_ballPosition.X > screen.Width)
        {
            ResetBall(1);
        }



        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.Black);

        // TODO: Add your drawing code here
        _spriteBatch.Begin();
        //Draw a dotted line in the middle to show two sides
        int middle = GraphicsDevice.Viewport.Width/2;
        for(int y = 0  ; y < GraphicsDevice.Viewport.Height; y += 3)
        {
            _spriteBatch.Draw(_ballTexture,new Rectangle(middle-4,y,2,2), Color.White * 0.2f);
        }

        _spriteBatch.Draw(_batTexture,_leftBat, Color.White);
        _spriteBatch.Draw(_batTexture,_rightBat, Color.White);

        _spriteBatch.Draw(_ballTexture,_ballPosition,Color.White);
       
        _spriteBatch.End();

        base.Draw(gameTime);
    }

    private static float GetDirection(KeyboardState keyboard,Keys up,Keys down)
    {
        if(keyboard.IsKeyDown(up))
        {
            return -1;
        }
        if(keyboard.IsKeyDown(down))
        {
            return 1;
        }

        return 0;
    }

    private void ResetBall(int direction)
    {
        Rectangle screen = GraphicsDevice.Viewport.Bounds;
        _ballPosition = new Vector2(screen.Width - _ballTexture.Width,screen.Height - _ballTexture.Height)/2f;

        // Start with a random vertical speed so that eacch serve is different

        float verticalSpeed = (Random.Shared.NextSingle() - 0.5f) * BallSpeed;
        _ballVelocity = new Vector2(direction * BallSpeed, verticalSpeed);

    }

    private static Rectangle GetBounds(Vector2 position,Texture2D texture)
    {
        return new Rectangle((int)position.X,(int)position.Y, texture.Width ,texture.Height);
    }

    private void HitBall(Vector2 bat)
    {
        
        
    }
}
