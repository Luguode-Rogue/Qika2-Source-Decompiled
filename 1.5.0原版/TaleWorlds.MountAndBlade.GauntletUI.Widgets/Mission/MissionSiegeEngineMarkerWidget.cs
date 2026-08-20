using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Mission
{
	// Token: 0x020000E2 RID: 226
	public class MissionSiegeEngineMarkerWidget : Widget
	{
		// Token: 0x17000415 RID: 1045
		// (get) Token: 0x06000BAD RID: 2989 RVA: 0x00020A29 File Offset: 0x0001EC29
		// (set) Token: 0x06000BAE RID: 2990 RVA: 0x00020A31 File Offset: 0x0001EC31
		public SliderWidget Slider { get; set; }

		// Token: 0x17000416 RID: 1046
		// (get) Token: 0x06000BAF RID: 2991 RVA: 0x00020A3A File Offset: 0x0001EC3A
		// (set) Token: 0x06000BB0 RID: 2992 RVA: 0x00020A42 File Offset: 0x0001EC42
		public BrushWidget MachineIconParent { get; set; }

		// Token: 0x17000417 RID: 1047
		// (get) Token: 0x06000BB1 RID: 2993 RVA: 0x00020A4B File Offset: 0x0001EC4B
		// (set) Token: 0x06000BB2 RID: 2994 RVA: 0x00020A53 File Offset: 0x0001EC53
		public Brush EnemyBrush { get; set; }

		// Token: 0x17000418 RID: 1048
		// (get) Token: 0x06000BB3 RID: 2995 RVA: 0x00020A5C File Offset: 0x0001EC5C
		// (set) Token: 0x06000BB4 RID: 2996 RVA: 0x00020A64 File Offset: 0x0001EC64
		public Brush AllyBrush { get; set; }

		// Token: 0x17000419 RID: 1049
		// (get) Token: 0x06000BB5 RID: 2997 RVA: 0x00020A6D File Offset: 0x0001EC6D
		// (set) Token: 0x06000BB6 RID: 2998 RVA: 0x00020A75 File Offset: 0x0001EC75
		public Vec2 ScreenPosition { get; set; }

		// Token: 0x06000BB7 RID: 2999 RVA: 0x00020A80 File Offset: 0x0001EC80
		public MissionSiegeEngineMarkerWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000BB8 RID: 3000 RVA: 0x00020AD4 File Offset: 0x0001ECD4
		protected override void OnUpdate(float dt)
		{
			base.OnUpdate(dt);
			base.ScaledPositionXOffset = this.ScreenPosition.x - base.Size.X / 2f;
			base.ScaledPositionYOffset = this.ScreenPosition.y;
			float valueTo = this.IsActive ? 0.65f : 0f;
			float alphaFactor = MathF.Lerp(base.AlphaFactor, valueTo, dt * 10f, 1E-05f);
			this.SetGlobalAlphaRecursively(alphaFactor);
			if (!this._isBrushChanged)
			{
				this.MachineIconParent.Brush = (this.IsEnemy ? this.EnemyBrush : this.AllyBrush);
				this._isBrushChanged = true;
			}
			this.UpdateColorOfSlider();
		}

		// Token: 0x06000BB9 RID: 3001 RVA: 0x00020B88 File Offset: 0x0001ED88
		private void SetMachineTypeIcon(string machineType)
		{
			string name = "SPGeneral\\MapSiege\\" + machineType;
			this.MachineTypeIconWidget.Sprite = base.Context.SpriteData.GetSprite(name);
		}

		// Token: 0x06000BBA RID: 3002 RVA: 0x00020BC0 File Offset: 0x0001EDC0
		private void UpdateColorOfSlider()
		{
			(this.Slider.Filler as BrushWidget).Brush.Color = Color.Lerp(this._emptyColor, this._fullColor, this.Slider.ValueFloat / this.Slider.MaxValueFloat);
		}

		// Token: 0x1700041A RID: 1050
		// (get) Token: 0x06000BBB RID: 3003 RVA: 0x00020C0F File Offset: 0x0001EE0F
		// (set) Token: 0x06000BBC RID: 3004 RVA: 0x00020C17 File Offset: 0x0001EE17
		public bool IsEnemy
		{
			get
			{
				return this._isEnemy;
			}
			set
			{
				if (this._isEnemy != value)
				{
					this._isEnemy = value;
				}
			}
		}

		// Token: 0x1700041B RID: 1051
		// (get) Token: 0x06000BBD RID: 3005 RVA: 0x00020C29 File Offset: 0x0001EE29
		// (set) Token: 0x06000BBE RID: 3006 RVA: 0x00020C31 File Offset: 0x0001EE31
		public bool IsActive
		{
			get
			{
				return this._isActive;
			}
			set
			{
				if (this._isActive != value)
				{
					this._isActive = value;
				}
			}
		}

		// Token: 0x1700041C RID: 1052
		// (get) Token: 0x06000BBF RID: 3007 RVA: 0x00020C43 File Offset: 0x0001EE43
		// (set) Token: 0x06000BC0 RID: 3008 RVA: 0x00020C4B File Offset: 0x0001EE4B
		public string EngineType
		{
			get
			{
				return this._engineType;
			}
			set
			{
				if (this._engineType != value)
				{
					this._engineType = value;
					this.SetMachineTypeIcon(value);
				}
			}
		}

		// Token: 0x1700041D RID: 1053
		// (get) Token: 0x06000BC1 RID: 3009 RVA: 0x00020C69 File Offset: 0x0001EE69
		// (set) Token: 0x06000BC2 RID: 3010 RVA: 0x00020C71 File Offset: 0x0001EE71
		public Widget MachineTypeIconWidget
		{
			get
			{
				return this._machineTypeIconWidget;
			}
			set
			{
				if (this._machineTypeIconWidget != value)
				{
					this._machineTypeIconWidget = value;
				}
			}
		}

		// Token: 0x04000543 RID: 1347
		private Color _fullColor = new Color(0.2784314f, 0.9882353f, 0.44313726f, 1f);

		// Token: 0x04000544 RID: 1348
		private Color _emptyColor = new Color(0.9882353f, 0.2784314f, 0.2784314f, 1f);

		// Token: 0x0400054A RID: 1354
		private bool _isBrushChanged;

		// Token: 0x0400054B RID: 1355
		private bool _isEnemy;

		// Token: 0x0400054C RID: 1356
		private bool _isActive;

		// Token: 0x0400054D RID: 1357
		private Widget _machineTypeIconWidget;

		// Token: 0x0400054E RID: 1358
		private string _engineType;
	}
}
