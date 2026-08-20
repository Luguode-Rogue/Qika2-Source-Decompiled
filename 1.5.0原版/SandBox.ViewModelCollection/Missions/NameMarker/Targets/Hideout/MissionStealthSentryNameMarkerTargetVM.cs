using System;
using TaleWorlds.Engine;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace SandBox.ViewModelCollection.Missions.NameMarker.Targets.Hideout
{
	// Token: 0x02000040 RID: 64
	public class MissionStealthSentryNameMarkerTargetVM : MissionNameMarkerTargetVM<Agent>
	{
		// Token: 0x0600043C RID: 1084 RVA: 0x000118C3 File Offset: 0x0000FAC3
		public MissionStealthSentryNameMarkerTargetVM(Agent target) : base(target)
		{
			base.IconType = "sentry";
			base.NameType = "Enemy";
			base.IsEnemy = true;
			this.RefreshValues();
		}

		// Token: 0x0600043D RID: 1085 RVA: 0x000118EF File Offset: 0x0000FAEF
		public override void UpdatePosition(Camera missionCamera)
		{
			base.UpdatePositionWith(missionCamera, base.Target.GetEyeGlobalPosition() + MissionNameMarkerHelper.AgentHeightOffset);
		}

		// Token: 0x0600043E RID: 1086 RVA: 0x0001190D File Offset: 0x0000FB0D
		protected override TextObject GetName()
		{
			return new TextObject("{=KdT0PM8Y}Sentry", null);
		}
	}
}
