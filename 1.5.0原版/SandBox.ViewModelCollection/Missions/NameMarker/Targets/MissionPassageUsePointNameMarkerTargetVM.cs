using System;
using SandBox.Objects;
using TaleWorlds.CampaignSystem.ViewModelCollection.Quests;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace SandBox.ViewModelCollection.Missions.NameMarker.Targets
{
	// Token: 0x0200003B RID: 59
	public class MissionPassageUsePointNameMarkerTargetVM : MissionNameMarkerTargetVM<PassageUsePoint>
	{
		// Token: 0x06000425 RID: 1061 RVA: 0x00011590 File Offset: 0x0000F790
		public MissionPassageUsePointNameMarkerTargetVM(PassageUsePoint target) : base(target)
		{
			base.NameType = "Passage";
			base.IconType = ((base.Target.ToLocation == null && base.Target.IsMissionExit) ? "center" : base.Target.ToLocation.StringId);
			base.Quests = new MBBindingList<QuestMarkerVM>();
			this.RefreshValues();
		}

		// Token: 0x06000426 RID: 1062 RVA: 0x000115F8 File Offset: 0x0000F7F8
		public override void UpdatePosition(Camera missionCamera)
		{
			base.UpdatePositionWith(missionCamera, base.Target.GameEntity.GlobalPosition + MissionNameMarkerHelper.DefaultHeightOffset);
		}

		// Token: 0x06000427 RID: 1063 RVA: 0x00011629 File Offset: 0x0000F829
		protected override TextObject GetName()
		{
			if (base.Target.ToLocation == null && base.Target.IsMissionExit)
			{
				return GameTexts.FindText("str_mission_exit", null);
			}
			return base.Target.ToLocation.Name;
		}
	}
}
