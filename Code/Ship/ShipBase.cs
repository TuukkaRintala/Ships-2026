using Godot;

namespace GA.Ships
{
	public abstract partial class ShipBase : CharacterBody3D
	{
		[Export] private ShipData _shipData = null;
		public ShipData ShipData => _shipData;
		[Export] private Healthbar _healthbar = null;
		public Healthbar Healthbar => _healthbar;
		protected bool _dead = false;
		public bool Dead => _dead;
	}
}