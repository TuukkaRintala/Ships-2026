using Godot;

namespace GA.Ships
{
    [GlobalClass]
    public partial class BroadsideAction : AIActionBase
    {
        [Export(PropertyHint.Range, "0, 1")]
        private float _maxDotProduct = 0.05f;
        public override void Act(EnemyShip ship, float deltaTime)
        {
            if (ship == null || ship.ShipData == null)
            {
                return;
            }

            // Figure out if the target is aligned with the cannons, if yes
            // shoot from the correct side.

            Vector3 fromTarget = ship.GlobalPosition - ship.Target.TargetPosition;
            fromTarget.Y = 0;
            Vector3 forward = ship.GlobalBasis.Z;
            forward.Y = 0;

            if (Mathf.Abs(forward.Dot(fromTarget.Normalized())) <= _maxDotProduct)
            {
                Vector3 rightCannonDirection = ship.RightCannon.GlobalBasis.Z;
                rightCannonDirection.Y = 0;

                if (fromTarget.Dot(rightCannonDirection) < 0)
                {
                    ship.RightCannon.Shoot();
                }
                else
                {
                    ship.LeftCannon.Shoot();
                }
            }

            // GD.Print(fromTarget.Dot(cannonDirection));
            // if (fromTarget.Dot(cannonDirection) >= _maxDotProduct)
            // {
            //     GD.Print("Left shoot!");
            //     ship.LeftCannon.Shoot();
            //     return;
            // }

            // cannonDirection = ship.RightCannon.GlobalBasis.Z;
            // cannonDirection.Y = 0;

            // GD.Print(fromTarget.Dot(cannonDirection));

            // if (fromTarget.Dot(cannonDirection) <= _maxDotProduct)
            // {
            //     GD.Print("Right shoot!");
            //     ship.RightCannon.Shoot();
            //     return;
            // }
        }

        // private bool CompareDirection(Vector3 angleA, Vector3 angleB)
        // {
        //     if ((angleA - angleB).LengthSquared() <= _maxDotProduct 
        // {
        // * _maxDotProduct)

        //     {
        //         return true;
        //     }
        //     return false;
        // }
    }
}