using System;
using TaleWorlds.CampaignSystem.Settlements.Workshops;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace SandBox.ViewModelCollection.Missions.NameMarker.Targets
{
	// Token: 0x0200003C RID: 60
	public class MissionWorkshopNameMarkerTargetVM : MissionNameMarkerTargetVM<Workshop>
	{
		// Token: 0x06000428 RID: 1064 RVA: 0x00011661 File Offset: 0x0000F861
		public MissionWorkshopNameMarkerTargetVM(Workshop target, Vec3 signPosition) : base(target)
		{
			base.NameType = "Passage";
			base.IconType = target.WorkshopType.StringId;
			this._signPosition = signPosition;
			this.RefreshValues();
		}

		// Token: 0x06000429 RID: 1065 RVA: 0x00011693 File Offset: 0x0000F893
		public override void UpdatePosition(Camera missionCamera)
		{
			base.UpdatePositionWith(missionCamera, this._signPosition + MissionNameMarkerHelper.DefaultHeightOffset);
		}

		// Token: 0x0600042A RID: 1066 RVA: 0x000116AC File Offset: 0x0000F8AC
		protected override TextObject GetName()
		{
			return base.Target.WorkshopType.Name;
		}

		// Token: 0x04000225 RID: 549
		private readonly Vec3 _signPosition;
	}
}
