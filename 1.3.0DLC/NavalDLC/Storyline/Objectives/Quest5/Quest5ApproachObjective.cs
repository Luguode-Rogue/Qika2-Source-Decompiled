using System;
using NavalDLC.Missions.Objects;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions.Objectives;

namespace NavalDLC.Storyline.Objectives.Quest5
{
	// Token: 0x02000047 RID: 71
	public class Quest5ApproachObjective : MissionObjective
	{
		// Token: 0x170000DF RID: 223
		// (get) Token: 0x06000534 RID: 1332 RVA: 0x00021FE1 File Offset: 0x000201E1
		public override string UniqueId
		{
			get
			{
				return "quest_5_approach_objective";
			}
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x06000535 RID: 1333 RVA: 0x00021FE8 File Offset: 0x000201E8
		public override TextObject Name
		{
			get
			{
				return new TextObject("{=s8t5kclT}Approach the meeting zone", null);
			}
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x06000536 RID: 1334 RVA: 0x00021FF5 File Offset: 0x000201F5
		public override TextObject Description
		{
			get
			{
				return new TextObject("{=EmIS3tfC}Sail to within hailing distance of the Sea Hound ship.", null);
			}
		}

		// Token: 0x06000537 RID: 1335 RVA: 0x00022002 File Offset: 0x00020202
		public Quest5ApproachObjective(Mission mission, MissionShip playerShip, MatrixFrame approachTargetFrame, float completionDistance) : base(mission)
		{
			this._playerShip = playerShip;
			this._completionDistance = completionDistance;
			this._target = new Quest5ApproachObjective.ApproachObjectiveTarget(approachTargetFrame);
			base.AddTarget(this._target);
		}

		// Token: 0x06000538 RID: 1336 RVA: 0x00022032 File Offset: 0x00020232
		protected override bool IsActivationRequirementsMet()
		{
			return this._target != null;
		}

		// Token: 0x06000539 RID: 1337 RVA: 0x00022040 File Offset: 0x00020240
		protected override bool IsCompletionRequirementsMet()
		{
			if (this._target != null)
			{
				Vec3 origin = this._target.ApproachTargetFrame.origin;
				return origin.Distance(this._playerShip.GameEntity.GetGlobalFrame().origin) <= this._completionDistance;
			}
			return false;
		}

		// Token: 0x040002A0 RID: 672
		private readonly MissionShip _playerShip;

		// Token: 0x040002A1 RID: 673
		private readonly float _completionDistance;

		// Token: 0x040002A2 RID: 674
		private Quest5ApproachObjective.ApproachObjectiveTarget _target;

		// Token: 0x020001D3 RID: 467
		private class ApproachObjectiveTarget : MissionObjectiveTarget
		{
			// Token: 0x06001AAA RID: 6826 RVA: 0x000B688A File Offset: 0x000B4A8A
			public ApproachObjectiveTarget(MatrixFrame approachTargetFrame)
			{
				this.ApproachTargetFrame = approachTargetFrame;
			}

			// Token: 0x06001AAB RID: 6827 RVA: 0x000B6899 File Offset: 0x000B4A99
			public override TextObject GetName()
			{
				return new TextObject("{=9pyEoT2i}Hailing point", null);
			}

			// Token: 0x06001AAC RID: 6828 RVA: 0x000B68A6 File Offset: 0x000B4AA6
			public override Vec3 GetGlobalPosition()
			{
				return this.ApproachTargetFrame.origin;
			}

			// Token: 0x06001AAD RID: 6829 RVA: 0x000B68B3 File Offset: 0x000B4AB3
			public override bool IsActive()
			{
				return true;
			}

			// Token: 0x04000DC0 RID: 3520
			public readonly MatrixFrame ApproachTargetFrame;
		}
	}
}
