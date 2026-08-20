using System;
using NavalDLC.View.Map;
using NavalDLC.ViewModelCollection.Map;
using SandBox.View.Map;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View;
using TaleWorlds.ScreenSystem;

namespace NavalDLC.GauntletUI.Map
{
	// Token: 0x02000020 RID: 32
	[OverrideView(typeof(NavalMapAnchorTrackerView))]
	public class GauntletNavalMapAnchorTrackerView : MapView
	{
		// Token: 0x060000F9 RID: 249 RVA: 0x0000A12C File Offset: 0x0000832C
		protected override void OnMapConversationStart()
		{
			base.OnMapConversationStart();
			if (this._gauntletLayer != null)
			{
				ScreenManager.SetSuspendLayer(this._gauntletLayer, true);
			}
		}

		// Token: 0x060000FA RID: 250 RVA: 0x0000A148 File Offset: 0x00008348
		protected override void OnMapConversationOver()
		{
			base.OnMapConversationOver();
			if (this._gauntletLayer != null)
			{
				ScreenManager.SetSuspendLayer(this._gauntletLayer, false);
			}
		}

		// Token: 0x060000FB RID: 251 RVA: 0x0000A164 File Offset: 0x00008364
		protected override void CreateLayout()
		{
			base.CreateLayout();
			this._dataSource = new MapAnchorTrackerVM(new Action(this.OnMoveCameraToAnchor));
			this._gauntletLayer = new GauntletLayer("NavalAnchorTracker", 15, false);
			base.Layer = this._gauntletLayer;
			this._gauntletLayer.InputRestrictions.SetInputRestrictions(false, InputUsageMask.Mouse);
			this._gauntletLayer.LoadMovie("AnchorTracker", this._dataSource);
			base.MapScreen.AddLayer(base.Layer);
		}

		// Token: 0x060000FC RID: 252 RVA: 0x0000A1E8 File Offset: 0x000083E8
		private void OnMoveCameraToAnchor()
		{
			MobileParty mainParty = MobileParty.MainParty;
			bool flag;
			if (mainParty == null)
			{
				flag = false;
			}
			else
			{
				AnchorPoint anchor = mainParty.Anchor;
				bool? flag2 = (anchor != null) ? new bool?(anchor.IsValid) : null;
				bool flag3 = true;
				flag = (flag2.GetValueOrDefault() == flag3 & flag2 != null);
			}
			if (flag)
			{
				base.MapScreen.FastMoveCameraToPosition(MobileParty.MainParty.Anchor.Position);
			}
		}

		// Token: 0x060000FD RID: 253 RVA: 0x0000A250 File Offset: 0x00008450
		protected override void OnFinalize()
		{
			base.OnFinalize();
			this._dataSource.OnFinalize();
			base.MapScreen.RemoveLayer(base.Layer);
		}

		// Token: 0x060000FE RID: 254 RVA: 0x0000A274 File Offset: 0x00008474
		protected override void OnMapScreenUpdate(float dt)
		{
			base.OnMapScreenUpdate(dt);
			AnchorPoint anchor = MobileParty.MainParty.Anchor;
			float seeingRange = MobileParty.MainParty.SeeingRange;
			float num = anchor.Position.Distance(MobileParty.MainParty.Position);
			float num2 = base.MapScreen.MapCameraView.Camera.Position.Distance(MobileParty.MainParty.GetPositionAsVec3());
			float positionX = -5000f;
			float positionY = -5000f;
			float num3 = -5000f;
			if (anchor != null && anchor.IsValid && !anchor.IsDisabled && (num > seeingRange || num2 >= 110f))
			{
				this.GetAnchorScreenPosition(anchor, out positionX, out positionY, out num3);
			}
			this._dataSource.IsVisible = (num3 >= 0f);
			this._dataSource.PositionX = positionX;
			this._dataSource.PositionY = positionY;
			this._dataSource.PositionW = num3;
		}

		// Token: 0x060000FF RID: 255 RVA: 0x0000A360 File Offset: 0x00008560
		private void GetAnchorScreenPosition(AnchorPoint anchor, out float screenX, out float screenY, out float screenW)
		{
			Vec3 position = anchor.GetPosition();
			screenX = -5000f;
			screenY = -5000f;
			screenW = -1f;
			MBWindowManager.WorldToScreenInsideUsableArea(base.MapScreen.MapCameraView.Camera, position, ref screenX, ref screenY, ref screenW);
		}

		// Token: 0x04000091 RID: 145
		private GauntletLayer _gauntletLayer;

		// Token: 0x04000092 RID: 146
		private MapAnchorTrackerVM _dataSource;
	}
}
