using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace GeometryWars3
{
    public static class GamepadConfig
    {
        // deadzone
        public static float MovementDeadZone { get; set; } = 0.2f;
        public static float AimDeadZone { get; set; } = 0.15f;
        
        // trigger sens
        public static float ShootTriggerThreshold { get; set; } = 0.1f;
        
        // vibration
        public static bool VibrationEnabled { get; set; } = true;
        public static float VibrationStrength { get; set; } = 1.0f;
        
        // auto-aim
        public static bool AutoAimEnabled { get; set; } = true;
        public static float AutoAimRange { get; set; } = 100f;
        public static float AutoAimStrength { get; set; } = 0.3f;
        
        // button mapping
        public static Buttons ShootButton1 { get; set; } = Buttons.A;
        public static Buttons ShootButton2 { get; set; } = Buttons.RightShoulder;
        public static Buttons ExitButton1 { get; set; } = Buttons.Back;
        public static Buttons ExitButton2 { get; set; } = Buttons.Start;
        
        // apply auto-aim assistance to the aim direction
        public static Vector2 ApplyAutoAim(Vector2 aimDirection, Vector2 playerPosition, System.Collections.Generic.List<Enemy> enemies)
        {
            if (!AutoAimEnabled || aimDirection == Vector2.Zero || enemies.Count == 0)
                return aimDirection;
            
            // find the closest enemy within auto-aim range
            Enemy closestEnemy = null;
            float closestDistance = float.MaxValue;
            
            foreach (var enemy in enemies)
            {
                float distance = Vector2.Distance(playerPosition, enemy.Position);
                if (distance < AutoAimRange && distance < closestDistance)
                {
                    closestDistance = distance;
                    closestEnemy = enemy;
                }
            }
            
            if (closestEnemy != null)
            {
                // calculate direction to enemy
                Vector2 toEnemy = Vector2.Normalize(closestEnemy.Position - playerPosition);
                
                // blend the player's aim with the auto-aim suggestion
                Vector2 assistedAim = Vector2.Lerp(aimDirection, toEnemy, AutoAimStrength);
                return Vector2.Normalize(assistedAim);
            }
            
            return aimDirection;
        }
        
        // get the effective vibration strength based on settings
        public static float GetVibrationStrength(float baseStrength)
        {
            return VibrationEnabled ? baseStrength * VibrationStrength : 0f;
        }
    }
}