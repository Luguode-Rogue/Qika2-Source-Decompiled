using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Map.Siege
{
	// Token: 0x0200011A RID: 282
	public class MapSiegeConstructionControllerWidget : Widget
	{
		// Token: 0x06000EF4 RID: 3828 RVA: 0x0002963C File Offset: 0x0002783C
		public MapSiegeConstructionControllerWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000EF5 RID: 3829 RVA: 0x00029648 File Offset: 0x00027848
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			float num;
			if (this._currentWidget != null)
			{
				base.PositionXOffset = MathF.Clamp(this._currentWidget.PositionXOffset + this._currentWidget.Size.X * base._inverseScaleToUse, 0f, base.EventManager.PageSize.X - base.Size.X);
				base.PositionYOffset = MathF.Clamp(this._currentWidget.PositionYOffset, 175f, base.EventManager.PageSize.Y - base.Size.Y - 70f);
				num = this._currentWidget.ReadOnlyBrush.GlobalAlphaFactor;
			}
			else
			{
				base.PositionXOffset = -1000f;
				base.PositionYOffset = -1000f;
				num = 0f;
			}
			base.IsEnabled = (num >= 0.95f);
			this.SetGlobalAlphaRecursively(num);
		}

		// Token: 0x06000EF6 RID: 3830 RVA: 0x0002973A File Offset: 0x0002793A
		public void SetCurrentPOIWidget(MapSiegePOIBrushWidget widget)
		{
			if (widget == null || widget == this._currentWidget)
			{
				this._currentWidget = null;
				return;
			}
			this._currentWidget = (widget.IsPlayerSidePOI ? widget : null);
		}

		// Token: 0x040006CE RID: 1742
		private MapSiegePOIBrushWidget _currentWidget;
	}
}
