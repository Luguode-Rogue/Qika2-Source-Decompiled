using System;
using System.Collections.Generic;
using TaleWorlds.Localization;

namespace TaleWorlds.MountAndBlade.Missions.Objectives
{
	// Token: 0x020003E7 RID: 999
	internal class GenericMissionObjective : MissionObjective
	{
		// Token: 0x17000A10 RID: 2576
		// (get) Token: 0x06003746 RID: 14150 RVA: 0x000E592E File Offset: 0x000E3B2E
		public override string UniqueId
		{
			get
			{
				return this.IUniqueId;
			}
		}

		// Token: 0x17000A11 RID: 2577
		// (get) Token: 0x06003747 RID: 14151 RVA: 0x000E5936 File Offset: 0x000E3B36
		public override TextObject Name
		{
			get
			{
				return this.IName;
			}
		}

		// Token: 0x17000A12 RID: 2578
		// (get) Token: 0x06003748 RID: 14152 RVA: 0x000E593E File Offset: 0x000E3B3E
		public override TextObject Description
		{
			get
			{
				return this.IDescription;
			}
		}

		// Token: 0x06003749 RID: 14153 RVA: 0x000E5946 File Offset: 0x000E3B46
		public GenericMissionObjective(Mission mission, string id, TextObject name, TextObject description) : base(mission)
		{
			this._targets = new List<MissionObjectiveTarget>();
			this.IUniqueId = id;
			this.IName = name;
			this.IDescription = description;
		}

		// Token: 0x0600374A RID: 14154 RVA: 0x000E5970 File Offset: 0x000E3B70
		public override MissionObjectiveProgressInfo GetCurrentProgress()
		{
			Func<MissionObjective, MissionObjectiveProgressInfo> getProgressCallback = this.GetProgressCallback;
			if (getProgressCallback == null)
			{
				return default(MissionObjectiveProgressInfo);
			}
			return getProgressCallback(this);
		}

		// Token: 0x0600374B RID: 14155 RVA: 0x000E5997 File Offset: 0x000E3B97
		protected override bool IsActivationRequirementsMet()
		{
			return this.IsActivationRequirementsMetCallback == null || this.IsActivationRequirementsMetCallback(this);
		}

		// Token: 0x0600374C RID: 14156 RVA: 0x000E59AF File Offset: 0x000E3BAF
		protected override bool IsCompletionRequirementsMet()
		{
			return this.IsCompletionRequirementsMetCallback == null || this.IsCompletionRequirementsMetCallback(this);
		}

		// Token: 0x0600374D RID: 14157 RVA: 0x000E59C7 File Offset: 0x000E3BC7
		protected override void OnStart()
		{
			base.OnStart();
			Action<MissionObjective> onStartCallback = this.OnStartCallback;
			if (onStartCallback == null)
			{
				return;
			}
			onStartCallback(this);
		}

		// Token: 0x0600374E RID: 14158 RVA: 0x000E59E0 File Offset: 0x000E3BE0
		protected override void OnComplete()
		{
			base.OnComplete();
			Action<MissionObjective> onCompleteCallback = this.OnCompleteCallback;
			if (onCompleteCallback == null)
			{
				return;
			}
			onCompleteCallback(this);
		}

		// Token: 0x0600374F RID: 14159 RVA: 0x000E59F9 File Offset: 0x000E3BF9
		protected override void OnTick(float dt)
		{
			base.OnTick(dt);
			Action<MissionObjective, float> onTickCallback = this.OnTickCallback;
			if (onTickCallback == null)
			{
				return;
			}
			onTickCallback(this, dt);
		}

		// Token: 0x040017CB RID: 6091
		internal string IUniqueId;

		// Token: 0x040017CC RID: 6092
		internal TextObject IName;

		// Token: 0x040017CD RID: 6093
		internal TextObject IDescription;

		// Token: 0x040017CE RID: 6094
		internal Func<MissionObjective, bool> IsActivationRequirementsMetCallback;

		// Token: 0x040017CF RID: 6095
		internal Func<MissionObjective, bool> IsCompletionRequirementsMetCallback;

		// Token: 0x040017D0 RID: 6096
		internal Action<MissionObjective> OnStartCallback;

		// Token: 0x040017D1 RID: 6097
		internal Action<MissionObjective> OnCompleteCallback;

		// Token: 0x040017D2 RID: 6098
		internal Action<MissionObjective, float> OnTickCallback;

		// Token: 0x040017D3 RID: 6099
		internal Func<MissionObjective, MissionObjectiveProgressInfo> GetProgressCallback;

		// Token: 0x040017D4 RID: 6100
		private List<MissionObjectiveTarget> _targets;
	}
}
