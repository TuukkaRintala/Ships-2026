using Godot;

namespace GA.Ships
{
    [GlobalClass]
    public partial class TurnClosestSideAction : AIActionBase
    {
        private const float DistanceMarginSqr = 0.1f;

        [Export] private float _turnSpeedMultiplyer = 1;

        public override void Act(EnemyShip ship, float deltaTime)
        {
            if (ship == null || ship.ShipData == null)
            {
                return;
            }

            Vector3 forward = ship.GlobalBasis.Z;

            Vector3 targetPosition = ship.Target.TargetPosition;

            Vector3 toTarget = targetPosition - ship.GlobalPosition;
            toTarget.Y = 0;

            // GD.Print($"{forward}");

            if (toTarget.LengthSquared() < DistanceMarginSqr)
            {
                return;
            }

            // Calculating a normal vector for the forward vector using dot procuct.
            // Dot product is 0 when vectors are perpendicular, solving for that
            // using the arbitrary lengths of 1 and -1 for X or Y.

            Vector3 normal = Vector3.Zero;

            if (forward.X != 0)
            {
                float normalX = -(forward.Z / forward.X);
                float normalZ = 1;

                normal = new Vector3(normalX, 0, normalZ);
            }
            else
            {
                float normalZ = 0;
                float normalX = 1;

                normal = new Vector3(normalX, 0, normalZ);
            }

            // Find the square length of vectors from normals to target position
            // - normal vector + target position lengthsqr
            // - (-normal vector) + target position lengthsqr
            // abs of both, smaller is where we turn.

            Vector3 normalToTarget = toTarget - normal;
            Vector3 oppositeNormalToTarget = toTarget - (-normal);

            if (normalToTarget.LengthSquared() > oppositeNormalToTarget.LengthSquared())
            {
                normal = -normal;
            }

            // toTarget = normal - forward;

            // GD.Print(toTarget);

            float targetYaw = Mathf.Atan2(toTarget.X, toTarget.Z);
            float currentYaw = Mathf.Atan2(normal.X, normal.Z);

            // GD.Print($"target yaw : {targetYaw} current yaw : {currentYaw}");
            float delta = Mathf.Wrap(targetYaw - currentYaw, -Mathf.Pi, Mathf.Pi);

            float maxTurn = Mathf.DegToRad(ship.ShipData.RotationSpeed * _turnSpeedMultiplyer * deltaTime);
            float turnAmount = Mathf.Clamp(delta, -maxTurn, maxTurn);

            ship.RotateY(turnAmount);
        }
    }
}