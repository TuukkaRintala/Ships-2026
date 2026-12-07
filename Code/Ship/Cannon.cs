using Godot;
using GA.Common;

namespace GA.Ships
{
    public partial class Cannon : Node3D
    {
        private const float SHOOTFORCE = 18;
        private const float RANDOMDIRECTIONMAGNITUDE = 0.2f;
        private const float UPWARDTILT = 0.2f;
        private const float BASECOOLDOWN = 3;
        private const float RANDOMCOOLDOWNBOUND = 0.8f;
        private Marker3D _spawnMarker = null;
        private Timer _cannonCooldown = null;
        private AudioStreamPlayer3D _cannonsfx = null;


        public override void _Ready()
        {
            _spawnMarker = this.GetNode<Marker3D>(recursive: false);

            if (_spawnMarker == null)
            {
                GD.PushError($"Cannon at {GetPath()} didn't find a spawn marker for cannonballs.");
            }

            _cannonCooldown = this.GetNode<Timer>(recursive: false);

            if (_cannonCooldown == null)
            {
                GD.PushError($"Cannon at {GetPath()} didn't find a cooldown timer for shooting.");
            }

            _cannonsfx = this.GetNode<AudioStreamPlayer3D>(recursive: false);

            if (_cannonsfx == null)
            {
                GD.PushError($"Cannon at {GetPath()} didn't find a sound effect for shooting.");
            }
        }

        public void Shoot()
        {
            if (_cannonCooldown.IsStopped())
            {
                Cannonball cannonball = Level.Current.CannonballPool.Get();

                Vector3 forward = GlobalBasis.Z.Normalized();

                cannonball.GlobalPosition = _spawnMarker.GlobalPosition;
                Vector3 randomRotation = new Vector3
                (
                    RandomizeFloat(0, 1),
                    0,
                    RandomizeFloat(0, 1)
                );

                randomRotation = randomRotation.Normalized() * RANDOMDIRECTIONMAGNITUDE;

                randomRotation += Vector3.Up * UPWARDTILT;


                cannonball.ApplyImpulse((forward + randomRotation) * SHOOTFORCE);

                // GD.Print($"Shooting cannonball.\nSpawn marker rotation = {_spawnMarker.GlobalRotationDegrees}\nCannonball rotation = {cannonball.GlobalRotationDegrees}\nCannon rotation = {GlobalRotationDegrees}");

                _cannonCooldown.Start(RandomizeFloat(BASECOOLDOWN, RANDOMCOOLDOWNBOUND));

                _cannonsfx.Play();
            }
        }

        private float RandomizeFloat(float number, float bound)
        {
            float randomNonMultiplied = (GD.Randf() * 2) - 1;
            // GD.Print($"randomnonmultiplied: {randomNonMultiplied} number: {number} number - multipliedrandom {number - (randomNonMultiplied * bound)}");
            return number - (randomNonMultiplied * bound);
        }
    }
}