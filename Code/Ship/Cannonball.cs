using Godot;

namespace GA.Ships
{
    public partial class Cannonball : RigidBody3D
    {
        [Export] private Timer _flightTime = null;
        [Export] private float _damage = -20;
        private const double TIMEUNTILDESPAWN = 3;

        public override void _Ready()
        {
            ContactMonitor = true;
            MaxContactsReported = 1;
        }

        public void StartTimer()
        {
            _flightTime.Start(TIMEUNTILDESPAWN);
        }

        private void OnFlightTimerTimeout()
        {
            Level.Current.CannonballPool.Return(this);
        }

        private void OnBodyEntered(Node collider)
        {
            _flightTime.Stop();

            if (collider is ShipBase ship)
            {
                ship.Healthbar.ChangeHealth(_damage);

                Explosion explosion = Level.Current.ExplosionPool.Get();

                explosion.GlobalPosition = GlobalPosition;
                explosion.StartExplosion();
            }

            Level.Current.CannonballPool.Return(this);
        }
    }
}