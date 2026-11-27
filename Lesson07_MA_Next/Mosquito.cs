using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace Lesson07_MA_Next;

public class Mosquito : Actor
{
    private const float _DyingDuration = 1f, _FireBallSpeed = 180f, _ShotsPerSecond = 0.4f;

    private FireBall _fireBall;

    // we don't need to add "override", because this Initialize has a different method signature than
    // the one that Mosquito inherited from Actor
    internal void Initialize(Vector2 position, float speed, Vector2 direction, Rectangle gameBoundingBox)
    {
        base.Initialize(position, speed, gameBoundingBox);

        Direction = direction;

        _fireBall = new FireBall();
        _fireBall.Initialize(_FireBallSpeed, gameBoundingBox);
    }
    internal override void LoadContent(ContentManager content)
    {
        _fireBall.LoadContent(content);
        _texture = content.Load<Texture2D>("Mosquito");
        _animationAlive = new SimpleAnimation(_texture, _texture.Width / 11, _texture.Height, 11, 8f);
        _dimensions = new Vector2(_texture.Width / 11, _texture.Height);

        Texture2D dyingTexture = content.Load<Texture2D>("Poof");
        int frameWidth = 16;
        int frameHeight = dyingTexture.Height;
        int frameCount = dyingTexture.Width / frameWidth;
        float framesPerSecond = 8f;
        _animationDying = new SimpleAnimation(dyingTexture, frameWidth, frameHeight, frameCount, framesPerSecond);
    
    }
    
    internal override void Update(GameTime gameTime)
    {
        base.Update(gameTime);

        switch(_state)
        {
            case State.Alive:
                if(BoundingBox.Left < _gameBoundingBox.Left || BoundingBox.Right > _gameBoundingBox.Right)
                    Direction = new Vector2(Direction.X * -1, Direction.Y);
                
                if (_fireBall.Shootable && Random.Shared.Next(150) == 0)
                {
                    Vector2 firePosition = new Vector2(
                        BoundingBox.Center.X - _fireBall.BoundingBox.Width / 2f,
                        BoundingBox.Bottom);

                    _fireBall.Shoot(firePosition, new Vector2(0, 1));
                }
                break;
            case State.Dying:
                break;
            case State.Dead:
                break;
        }
        _fireBall.Update(gameTime);
    }
    internal override void Draw(SpriteBatch spriteBatch)
    {
        switch(_state)
        {
            case State.Alive:
                _animationAlive?.Draw(spriteBatch, _position, SpriteEffects.None);
                break;
            case State.Dying:
                _animationDying?.Draw(spriteBatch, _position, SpriteEffects.None);
                break;
            case State.Dead:
                break;
        }
        _fireBall.Draw(spriteBatch);
    }

    internal bool ProcessCollision(Rectangle boundingBox)
    {
        return _fireBall.ProcessCollision(boundingBox);
    }
}