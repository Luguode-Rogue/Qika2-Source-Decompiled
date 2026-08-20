using System;
using TaleWorlds.CampaignSystem.ViewModelCollection.Quests;

namespace SandBox.ViewModelCollection.Missions.NameMarker
{
	// Token: 0x02000032 RID: 50
	public abstract class MissionNameMarkerTargetVM<T> : MissionNameMarkerTargetBaseVM
	{
		// Token: 0x1700012F RID: 303
		// (get) Token: 0x060003DC RID: 988 RVA: 0x000106EB File Offset: 0x0000E8EB
		// (set) Token: 0x060003DD RID: 989 RVA: 0x000106F3 File Offset: 0x0000E8F3
		public T Target { get; private set; }

		// Token: 0x060003DE RID: 990 RVA: 0x000106FC File Offset: 0x0000E8FC
		protected MissionNameMarkerTargetVM(T target)
		{
			this.Target = target;
		}

		// Token: 0x060003DF RID: 991 RVA: 0x0001070C File Offset: 0x0000E90C
		public override bool Equals(MissionNameMarkerTargetBaseVM other)
		{
			MissionNameMarkerTargetVM<T> missionNameMarkerTargetVM;
			if ((missionNameMarkerTargetVM = (other as MissionNameMarkerTargetVM<T>)) != null)
			{
				T target = missionNameMarkerTargetVM.Target;
				if (target.Equals(this.Target) && this.AreQuestsEqual(missionNameMarkerTargetVM))
				{
					return base.IsPersistent == missionNameMarkerTargetVM.IsPersistent;
				}
			}
			return false;
		}

		// Token: 0x060003E0 RID: 992 RVA: 0x00010760 File Offset: 0x0000E960
		private bool AreQuestsEqual(MissionNameMarkerTargetVM<T> tOther)
		{
			if (tOther.Quests == null || base.Quests == null)
			{
				return tOther.Quests == null && base.Quests == null;
			}
			if (tOther.Quests.Count != base.Quests.Count)
			{
				return false;
			}
			for (int i = 0; i < base.Quests.Count; i++)
			{
				QuestMarkerVM questMarkerVM = base.Quests[i];
				QuestMarkerVM questMarkerVM2 = tOther.Quests[i];
				if (questMarkerVM.IssueQuestFlag != questMarkerVM2.IssueQuestFlag || questMarkerVM.QuestMarkerType != questMarkerVM2.QuestMarkerType)
				{
					return false;
				}
			}
			return true;
		}
	}
}
