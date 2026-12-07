using Godot;
using GA.Common;

namespace GA.Ships
{
	public partial class Healthbar : Sprite3D
	{
		private TextureProgressBar _visual = null;
		[Export] private float _maxHealth = 100;
		private float _currentHealth = 100;
		public float CurrentHealth
		{
			get => _currentHealth;
			private set
			{
				if (value <= 0)
				{
					_currentHealth = 0;

					EmitSignal(SignalName.Death);
				}
				else
				{
					_currentHealth = value;
				}

				if (_visual != null)
				{
					_visual.Value = _currentHealth;
				}
			}
		}
		[Signal] public delegate void DeathEventHandler();

		// Called when the node enters the scene tree for the first time.
		public override void _Ready()
		{
			_visual = this.GetNode<TextureProgressBar>(recursive: true);

			if (_visual != null)
			{
				_visual.MaxValue = _maxHealth;
			}
			else
			{
				GD.PushError($"Progressbar for ship health at {GetPath()} not found!");
			}

			CurrentHealth = _maxHealth;
		}

		public void ChangeHealth(float deltaHealth)
		{
			CurrentHealth += deltaHealth;
		}
	}
}