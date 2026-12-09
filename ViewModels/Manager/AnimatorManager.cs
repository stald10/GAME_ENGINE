using GAMENGINE.ViewModels.Graphics;
using GAMENGINE.ViewModels.Object;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GAMENGINE.ViewModels.Manager
{
    public class AnimatorManager
    {
        public enum State
        {
            Idle,
            Attack,
            MoveLeft,
            MoveRight
        }


        public Dictionary<State,Texture2D[]> sequence { get; set; }

        public GameObject entity { get; set; }



        private State _currentState = State.Idle;
        private int _currentFrame = 0;
        private int _timer = 0;
        private readonly int _frameDelay = 6;

        public void SetState(State nextState) 
        {
            if (_currentState == nextState) return;

            _currentFrame = 0;
            _timer = 0;
            _currentState = nextState;

            if (sequence != null && sequence.TryGetValue(_currentState, out var frames) && frames.Length > 0)
            {
                entity.Sprite = frames[0];
            }
        }


        public void Update() 
        {
            var frames = sequence[_currentState];

            _timer++;
            if (_timer >= _frameDelay) 
            {
                _timer = 0;

                _currentFrame = (_currentFrame + 1) % frames.Length;

                entity.Sprite = frames[_currentFrame];
            }
        }
    }
}
