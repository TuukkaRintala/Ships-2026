using Godot;

namespace GA.Ships
{
    public partial class CannonballPool : Pool<Cannonball>
    {
        public CannonballPool(PackedScene sourceScene, int capacity,
        bool canGrow = false) : base(sourceScene, capacity, canGrow) { }

        protected override void OnGet(Cannonball cannonball)
        {
            Level.Current.AddChild(cannonball);

            cannonball.CallDeferred("StartTimer");
        }

        protected override void OnReturn(Cannonball cannonball)
        {
            cannonball.LinearVelocity = Vector3.Zero;
            cannonball.AngularVelocity = Vector3.Zero;
            
            Level.Current.CallDeferred("remove_child", cannonball);
        }
    }
}