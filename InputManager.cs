using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace GeometryWars3
{
    public static class InputManager
    {
        private static KeyboardState _currentKeyboardState;
        private static KeyboardState _previousKeyboardState;
        private static MouseState _currentMouseState;
        private static MouseState _previousMouseState;
        private static GamePadState _currentGamePadState;
        private static GamePadState _previousGamePadState;
        
        public static PlayerIndex PlayerIndex { get; set; } = PlayerIndex.One;
        
        public static void Update()
        {
            _previousKeyboardState = _currentKeyboardState;
            _previousMouseState = _currentMouseState;
            _previousGamePadState = _currentGamePadState;
            
            _currentKeyboardState = Keyboard.GetState();
            _currentMouseState = Mouse.GetState();
            _currentGamePadState = GamePad.GetState(PlayerIndex);
        }

        public static Vector2 GetMovementInput()
        {
            Vector2 movement = Vector2.Zero;
            
            // keyboard input
            if (_currentKeyboardState.IsKeyDown(Keys.W) || _currentKeyboardState.IsKeyDown(Keys.Up))
                movement.Y -= 1;
            if (_currentKeyboardState.IsKeyDown(Keys.S) || _currentKeyboardState.IsKeyDown(Keys.Down))
                movement.Y += 1;
            if (_currentKeyboardState.IsKeyDown(Keys.A) || _currentKeyboardState.IsKeyDown(Keys.Left))
                movement.X -= 1;
            if (_currentKeyboardState.IsKeyDown(Keys.D) || _currentKeyboardState.IsKeyDown(Keys.Right))
                movement.X += 1;

            // gamepad input (left stick)
            if (_currentGamePadState.IsConnected)
            {
                Vector2 leftStick = _currentGamePadState.ThumbSticks.Left;
                leftStick.Y = -leftStick.Y; // invert y axis
                
                if (leftStick.Length() > GamepadConfig.MovementDeadZone)
                {
                    movement = leftStick;
                }
            }

            // normalize keyboard input
            if (movement.LengthSquared() > 1f)
                movement.Normalize();

            return movement;
        }

        public static Vector2 GetAimInput(Vector2 playerPosition, List<Enemy> enemies = null)
        {
            Vector2 aimDirection = Vector2.Zero;
            
            // gamepad input (right stick) takes priority
            if (_currentGamePadState.IsConnected)
            {
                Vector2 rightStick = _currentGamePadState.ThumbSticks.Right;
                rightStick.Y = -rightStick.Y; // invert y axis
                
                if (rightStick.Length() > GamepadConfig.AimDeadZone)
                {
                    aimDirection = rightStick;
                }
                else
                {
                    // if right stick isn't being used, aim in movement direction
                    Vector2 leftStick = _currentGamePadState.ThumbSticks.Left;
                    leftStick.Y = -leftStick.Y;
                    if (leftStick.Length() > GamepadConfig.MovementDeadZone)
                    {
                        aimDirection = leftStick;
                    }
                }
                
                // apply auto-aim if enabled
                if (enemies != null && aimDirection != Vector2.Zero)
                {
                    aimDirection = GamepadConfig.ApplyAutoAim(aimDirection, playerPosition, enemies);
                }
            }
            
            // mouse input (fallback or if no gamepad)
            if (aimDirection == Vector2.Zero || !_currentGamePadState.IsConnected)
            {
                Vector2 mousePosition = new(_currentMouseState.X, _currentMouseState.Y);
                Vector2 direction = mousePosition - playerPosition;
                if (direction.LengthSquared() > 0.01f)
                {
                    aimDirection = Vector2.Normalize(direction);
                }
            }

            return aimDirection;
        }

        public static bool IsShooting()
        {
            // keyboard/mouse input
            bool keyboardShooting = _currentKeyboardState.IsKeyDown(Keys.Space) || 
                                   _currentMouseState.LeftButton == ButtonState.Pressed;

            // gamepad input
            bool gamepadShooting = false;
            if (_currentGamePadState.IsConnected)
            {
                gamepadShooting = _currentGamePadState.Triggers.Right > GamepadConfig.ShootTriggerThreshold ||
                                 _currentGamePadState.IsButtonDown(GamepadConfig.ShootButton1) ||
                                 _currentGamePadState.IsButtonDown(GamepadConfig.ShootButton2);
                
                // auto-shoot when using right stick to aim
                Vector2 rightStick = _currentGamePadState.ThumbSticks.Right;
                rightStick.Y = -rightStick.Y;
                if (rightStick.Length() > GamepadConfig.AimDeadZone)
                {
                    gamepadShooting = true;
                }
            }

            return keyboardShooting || gamepadShooting;
        }

        public static bool IsExitPressed() =>
            _currentKeyboardState.IsKeyDown(Keys.Escape) ||
            (_currentGamePadState.IsConnected && (
                _currentGamePadState.IsButtonDown(GamepadConfig.ExitButton1) || 
                _currentGamePadState.IsButtonDown(GamepadConfig.ExitButton2)));

        public static bool WasRestartJustPressed()
        {
            bool keyboardPressed = (_currentKeyboardState.IsKeyDown(Keys.Space) && !_previousKeyboardState.IsKeyDown(Keys.Space)) ||
                                  (_currentKeyboardState.IsKeyDown(Keys.Enter) && !_previousKeyboardState.IsKeyDown(Keys.Enter));
            bool gamepadPressed = (_currentGamePadState.IsButtonDown(Buttons.A) && !_previousGamePadState.IsButtonDown(Buttons.A)) ||
                                 (_currentGamePadState.IsButtonDown(Buttons.Start) && !_previousGamePadState.IsButtonDown(Buttons.Start));

            return keyboardPressed || gamepadPressed;
        }

        public static bool IsGamePadConnected() => _currentGamePadState.IsConnected;

        public static void SetVibration(float leftMotor, float rightMotor, float duration = 0.1f)
        {
            if (_currentGamePadState.IsConnected && GamepadConfig.VibrationEnabled)
            {
                leftMotor = GamepadConfig.GetVibrationStrength(leftMotor);
                rightMotor = GamepadConfig.GetVibrationStrength(rightMotor);
                GamePad.SetVibration(PlayerIndex, leftMotor, rightMotor);
            }
        }

        public static void StopVibration() => GamePad.SetVibration(PlayerIndex, 0f, 0f);
    }
}