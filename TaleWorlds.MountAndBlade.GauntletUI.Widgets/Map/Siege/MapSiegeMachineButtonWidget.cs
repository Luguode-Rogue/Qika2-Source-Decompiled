using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Map.Siege
{
	// Token: 0x0200011B RID: 283
	public class MapSiegeMachineButtonWidget : ButtonWidget
	{
		// Token: 0x06000EF7 RID: 3831 RVA: 0x00029762 File Offset: 0x00027962
		public MapSiegeMachineButtonWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000EF8 RID: 3832 RVA: 0x00029780 File Offset: 0x00027980
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (this.ColoredImageWidget != null && !this._machineSpritesUpdated)
			{
				this.SetStylesSprite(this.ColoredImageWidget, "SPGeneral\\Siege\\" + this.MachineID);
				this._machineSpritesUpdated = true;
			}
		}

		// Token: 0x06000EF9 RID: 3833 RVA: 0x000297BC File Offset: 0x000279BC
		private void SetStylesSprite(Widget widget, string spriteName)
		{
			widget.Sprite = base.Context.SpriteData.GetSprite(spriteName);
		}

		// Token: 0x17000557 RID: 1367
		// (get) Token: 0x06000EFA RID: 3834 RVA: 0x000297D5 File Offset: 0x000279D5
		// (set) Token: 0x06000EFB RID: 3835 RVA: 0x000297DD File Offset: 0x000279DD
		[Editor(false)]
		public Widget ColoredImageWidget
		{
			get
			{
				return this._coloredImageWidget;
			}
			set
			{
				if (value != this._coloredImageWidget)
				{
					this._coloredImageWidget = value;
					base.OnPropertyChanged<Widget>(value, "ColoredImageWidget");
				}
			}
		}

		// Token: 0x17000558 RID: 1368
		// (get) Token: 0x06000EFC RID: 3836 RVA: 0x000297FB File Offset: 0x000279FB
		// (set) Token: 0x06000EFD RID: 3837 RVA: 0x00029803 File Offset: 0x00027A03
		[Editor(false)]
		public bool IsDeploymentTarget
		{
			get
			{
				return this._isDeploymentTarget;
			}
			set
			{
				if (value != this._isDeploymentTarget)
				{
					this._isDeploymentTarget = value;
					base.OnPropertyChanged(value, "IsDeploymentTarget");
				}
			}
		}

		// Token: 0x17000559 RID: 1369
		// (get) Token: 0x06000EFE RID: 3838 RVA: 0x00029821 File Offset: 0x00027A21
		// (set) Token: 0x06000EFF RID: 3839 RVA: 0x00029829 File Offset: 0x00027A29
		[Editor(false)]
		public string MachineID
		{
			get
			{
				return this._machineID;
			}
			set
			{
				if (value != this._machineID)
				{
					this._machineID = value;
					base.OnPropertyChanged<string>(value, "MachineID");
					this._machineSpritesUpdated = false;
				}
			}
		}

		// Token: 0x040006CF RID: 1743
		private Vec2 _orgClipSize = new Vec2(-1f, -1f);

		// Token: 0x040006D0 RID: 1744
		private bool _machineSpritesUpdated;

		// Token: 0x040006D1 RID: 1745
		private Widget _coloredImageWidget;

		// Token: 0x040006D2 RID: 1746
		private bool _isDeploymentTarget;

		// Token: 0x040006D3 RID: 1747
		private string _machineID;
	}
}
