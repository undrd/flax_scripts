/*
Move object from position to another position with easing.
*/

using System;
using System.Collections.Generic;
using FlaxEngine;

namespace Game;

public enum EasingType
{
    Linear,
    EaseIn,
    EaseOut,
    EaseInOut,
    SineIn,
    SineOut,
    SineInOut,
    QuadIn,
    QuadOut,
    QuadInOut,
    CubicIn,
    CubicOut,
    CubicInOut,
    ElasticOut,
    BounceOut
}

public class MoveFromAtoB : Script
{
    [EditorOrder(0), EditorDisplay("Positions"), Tooltip("Start Position A")]
    public Vector3 PositionA = Vector3.Zero;

    [EditorOrder(1), EditorDisplay("Positions"), Tooltip("End Position B")]
    public Vector3 PositionB = new Vector3(100, 0, 0);

    [EditorOrder(2), EditorDisplay("Positions"), Tooltip("Use local coordinates")]
    public bool UseLocalPosition = false;

    [EditorOrder(10), EditorDisplay("Movement"), Tooltip("Time in seconds to move from A to B")]
    public float Duration = 2.0f;

    [EditorOrder(11), EditorDisplay("Movement"), Tooltip("Delay before starting movement in seconds")]
    public float StartDelay = 0.0f;

    [EditorOrder(12), EditorDisplay("Movement"), Tooltip("Pause at endpoints")]
    public float PauseAtEndpoints = 0.0f;

    [EditorOrder(20), EditorDisplay("Easing"), Tooltip("Easing type")]
    public EasingType Easing = EasingType.Linear;

    [EditorOrder(30), EditorDisplay("Control"), Tooltip("Automatically start movement")]
    public bool AutoStart = true;


    [EditorOrder(31), EditorDisplay("Control"), Tooltip("Loop movement")]
    public bool Loop = true;

    private float _progress = 0.0f;
    private bool _movingForward = true;
    private bool _isPlaying = false;
    private float _delayTimer = 0.0f;
    private float _pauseTimer = 0.0f;

    /// <inheritdoc/>
    public override void OnStart()
    {
        if (AutoStart)
        {
            _delayTimer = StartDelay;
            _isPlaying = true;
        }
        
        SetPosition(PositionA);
    }

    /// <inheritdoc/>
    public override void OnUpdate()
    {
        if (!_isPlaying)
            return;

        float deltaTime = Time.DeltaTime;

        if (_delayTimer > 0)
        {
            _delayTimer -= deltaTime;
            return;
        }

        if (_pauseTimer > 0)
        {
            _pauseTimer -= deltaTime;
            if (_pauseTimer <= 0)
            {
                _movingForward = !_movingForward;
                if (!Loop && _movingForward)
                {
                    _isPlaying = false;
                }
            }
            return;
        }

        float progressDelta = deltaTime / Duration;
        
        if (_movingForward)
        {
            _progress += progressDelta;
            if (_progress >= 1.0f)
            {
                _progress = 1.0f;
                OnReachedEndpoint();
            }
        }
        else
        {
            _progress -= progressDelta;
            if (_progress <= 0.0f)
            {
                _progress = 0.0f;
                OnReachedEndpoint();
            }
        }

        float easedProgress = ApplyEasing(_progress);
        Vector3 newPosition = Vector3.Lerp(PositionA, PositionB, easedProgress);
        SetPosition(newPosition);
    }

    private void OnReachedEndpoint()
    {
        if (PauseAtEndpoints > 0)
        {
            _pauseTimer = PauseAtEndpoints;
        }
        else
        {
            _movingForward = !_movingForward;
            if (!Loop && _movingForward)
            {
                _isPlaying = false;
            }
        }
    }

    private void SetPosition(Vector3 position)
    {
        if (UseLocalPosition)
            Actor.LocalPosition = position;
        else
            Actor.Position = position;
    }

    private float ApplyEasing(float t)
    {
        return Easing switch
        {
            EasingType.Linear => t,
            EasingType.EaseIn => t * t,
            EasingType.EaseOut => 1 - (1 - t) * (1 - t),
            EasingType.EaseInOut => t < 0.5f ? 2 * t * t : 1 - Mathf.Pow(-2 * t + 2, 2) / 2,
            EasingType.SineIn => 1 - Mathf.Cos(t * Mathf.Pi / 2),
            EasingType.SineOut => Mathf.Sin(t * Mathf.Pi / 2),
            EasingType.SineInOut => -(Mathf.Cos(Mathf.Pi * t) - 1) / 2,
            EasingType.QuadIn => t * t,
            EasingType.QuadOut => 1 - (1 - t) * (1 - t),
            EasingType.QuadInOut => t < 0.5f ? 2 * t * t : 1 - Mathf.Pow(-2 * t + 2, 2) / 2,
            EasingType.CubicIn => t * t * t,
            EasingType.CubicOut => 1 - Mathf.Pow(1 - t, 3),
            EasingType.CubicInOut => t < 0.5f ? 4 * t * t * t : 1 - Mathf.Pow(-2 * t + 2, 3) / 2,
            EasingType.ElasticOut => ElasticOut(t),
            EasingType.BounceOut => BounceOut(t),
            _ => t
        };
    }

    private float ElasticOut(float t)
    {
        const float c4 = (2 * Mathf.Pi) / 3;
        return t == 0 ? 0 : t == 1 ? 1 : Mathf.Pow(2, -10 * t) * Mathf.Sin((t * 10 - 0.75f) * c4) + 1;
    }

    private float BounceOut(float t)
    {
        const float n1 = 7.5625f;
        const float d1 = 2.75f;

        if (t < 1 / d1)
            return n1 * t * t;
        else if (t < 2 / d1)
            return n1 * (t -= 1.5f / d1) * t + 0.75f;
        else if (t < 2.5f / d1)
            return n1 * (t -= 2.25f / d1) * t + 0.9375f;
        else
            return n1 * (t -= 2.625f / d1) * t + 0.984375f;
    }

    public void Play()
    {
        _isPlaying = true;
    }

    public void Stop()
    {
        _isPlaying = false;
    }

    public void Reset()
    {
        _progress = 0.0f;
        _movingForward = true;
        _pauseTimer = 0.0f;
        SetPosition(PositionA);
    }

    public void SetPositionAFromCurrent()
    {
        PositionA = UseLocalPosition ? Actor.LocalPosition : Actor.Position;
    }

    public void SetPositionBFromCurrent()
    {
        PositionB = UseLocalPosition ? Actor.LocalPosition : Actor.Position;
    }
}
