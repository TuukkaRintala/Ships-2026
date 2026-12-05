using Godot;

namespace GA.Ships
{
    [GlobalClass]
    public partial class BroadsideAction : AIActionBase
    {
        public override void Act(EnemyShip ship, float deltaTime)
        {
            if (ship == null || ship.ShipData == null)
            {
                return;
            }
        }
    }
}