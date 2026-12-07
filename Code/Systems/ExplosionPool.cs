using Godot;

namespace GA.Ships
{
    public partial class ExplosionPool : Pool<Explosion>
    {
        public ExplosionPool(PackedScene sourceScene, int capacity,
        bool canGrow = false) : base(sourceScene, capacity, canGrow) { }

        protected override void OnGet(Explosion explosion)
        {
            Level.Current.AddChild(explosion);
        }

        protected override void OnReturn(Explosion explosion)
        {
            Level.Current.CallDeferred("remove_child", explosion);
        }
    }
}