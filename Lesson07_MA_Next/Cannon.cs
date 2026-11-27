using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace Lesson07_MA_Next;

public class Cannon : Actor
{
    private Projectile[] _projectiles;

    internal override void Initialize(Vector2 position, float speed, Rectangle gbb)
    {
        base.Initialize(position, speed, gbb);

        _projectiles = new Projectile[4];

        _projectiles[0] = new CannonBall();
        _projectiles[0].Initialize(200, gbb);
        _projectiles[1] = new FireBall();
        _projectiles[1].Initialize(200, gbb);
        
        _projectiles[2] = new CannonBall();
        _projectiles[2].Initialize(200, gbb);
        _projectiles[3] = new CannonBall();
        _projectiles[3].Initialize(200, gbb);
        // for(int c = 0; c < _projectiles.Length; c++)
        // {
        //     _projectiles[c] = new CannonBall();
        //     _projectiles[c].Initialize(200, gbb);
        // }
    }
    
    internal override void LoadContent(ContentManager content)
    {
        _texture = content.Load<Texture2D>("Cannon");
        _dimensions = new Vector2(_texture.Width / 4, _texture.Height);
        _animationAlive = new SimpleAnimation(_texture, (int)_dimensions.X, (int)_dimensions.Y, 4, 2f);
        
        Texture2D dyingTexture = content.Load<Texture2D>("Poof");
        int frameWidth = 16;
        int frameHeight = dyingTexture.Height;
        int frameCount = dyingTexture.Width / frameWidth;
        float framesPerSecond = 8f;
        _animationDying = new SimpleAnimation(dyingTexture, frameWidth, frameHeight, frameCount, framesPerSecond);
        _dyingDuration = 1;

        foreach(CannonBall c in _projectiles)
            c.LoadContent(content);
    }
    
    internal override void Update(GameTime gameTime)
    {
        base.Update(gameTime);
        switch(_state)
        {
            case State.Alive:
                //MathHelper.Clamp keeps a number between a minimum and a maximum:
                _position.X = MathHelper.Clamp(
                    _position.X,
                    _gameBoundingBox.Left,
                    _gameBoundingBox.Right - BoundingBox.Width);
                break;
            case State.Dying:
                break;
            case State.Dead:
                break;
        }
        foreach(CannonBall c in _projectiles)
            c.Update(gameTime);
    }
    
    internal override void Draw(SpriteBatch spriteBatch)
    {
        switch(_state)
        {
            case State.Alive:
                SpriteEffects effects = SpriteEffects.None;
                if(Direction.X < 0)
                    effects = SpriteEffects.FlipHorizontally;
                _animationAlive?.Draw(spriteBatch, _position, effects);
                break;
            case State.Dying:
                _animationDying?.Draw(spriteBatch, _position, SpriteEffects.None);
                break;
            case State.Dead:
                break;
        }

        foreach(CannonBall c in _projectiles)
            c.Draw(spriteBatch);
    }

    internal void Shoot()
    {
        if (_state != State.Alive)
            return;

        int index = 0;
        while(index < _projectiles.Length)
        {
            if(_projectiles[index].Shootable)
            {
                //shoot it
                float cbPositionX = BoundingBox.Center.X - _projectiles[index].BoundingBox.Width / 2;
                float cbPositionY = BoundingBox.Top - _projectiles[index].BoundingBox.Height;
                _projectiles[index].Shoot(new Vector2(cbPositionX, cbPositionY), new Vector2(0, -1));
                index = _projectiles.Length; //we've shot a Cannon Ball, now exit loop
            }
            index++;
        }
    }

    internal bool ProcessCollision(Rectangle boundingBox)
    {
        foreach(CannonBall c in _projectiles)
        {
            if(c.ProcessCollision(boundingBox))
                return true;
        }
        return false;
    }

}