using System;
using System.Collections.Generic;
using NavalDLC.Missions.Objects.UsableMachines;
using NavalDLC.Storyline;
using NavalDLC.View.MissionViews.Storyline;
using NavalDLC.ViewModelCollection.Missions.NameMarkers;
using SandBox.ViewModelCollection.Missions.NameMarker;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.View.Missions
{
	// Token: 0x02000030 RID: 48
	public class NavalStorylineCaptivityMissionNameMarkerProvider : MissionNameMarkerProvider
	{
		// Token: 0x06000138 RID: 312 RVA: 0x0000929C File Offset: 0x0000749C
		protected override void OnInitialize(Mission mission)
		{
			base.OnInitialize(mission);
			this._captivityMissionController = mission.GetMissionBehavior<NavalStorylineCaptivityMissionController>();
			this._captivityMissionView = mission.GetMissionBehavior<NavalCaptivityBattleMissionView>();
		}

		// Token: 0x06000139 RID: 313 RVA: 0x000092C0 File Offset: 0x000074C0
		protected override void OnTick(float dt)
		{
			base.OnTick(dt);
			if (!this._hasSetTargets && this._captivityMissionController.IsInitialized())
			{
				this._hasSetTargets = true;
				base.SetMarkersDirty();
			}
			if (this._captivityMissionView.AreMarkersDirty)
			{
				base.SetMarkersDirty();
				this._captivityMissionView.OnDirtyMarkersHandled();
			}
		}

		// Token: 0x0600013A RID: 314 RVA: 0x00009314 File Offset: 0x00007514
		public override void CreateMarkers(List<MissionNameMarkerTargetBaseVM> markers)
		{
			if (this._hasSetTargets)
			{
				ShipControllerMachine markedShipControllerMachine = this._captivityMissionController.GetMarkedShipControllerMachine();
				if (markedShipControllerMachine != null)
				{
					markers.Add(new NavalMissionShipControlPointMarkerTargetVM(markedShipControllerMachine)
					{
						IsPersistent = true
					});
				}
			}
		}

		// Token: 0x04000083 RID: 131
		private NavalStorylineCaptivityMissionController _captivityMissionController;

		// Token: 0x04000084 RID: 132
		private NavalCaptivityBattleMissionView _captivityMissionView;

		// Token: 0x04000085 RID: 133
		private bool _hasSetTargets;
	}
}
