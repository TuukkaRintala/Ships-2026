using Godot;

namespace GA.Ships
{
    public partial class Explosion : GpuParticles3D
    {
        [Export] private GpuParticles3D _smoke = null;
        [Export] private AudioStreamPlayer3D _sfx = null;

        public void StartExplosion()
        {
            Emitting = true;

            if (_smoke != null)
            {
                _smoke.Emitting = true;
            }

            if (_sfx != null)
            {
                _sfx.Play();
            }
        }

        private void OnFinished()
        {
            Level.Current.ExplosionPool.Return(this);
        }
    }
}