using System;
using System.Linq;
using NavalDLC.Missions.Objects.UsableMachines;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions.Objectives;

namespace NavalDLC.Storyline.Objectives.Quest5
{
	// Token: 0x0200004A RID: 74
	public class Quest5CutLooseObjective : MissionObjective
	{
		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x06000547 RID: 1351 RVA: 0x00022217 File Offset: 0x00020417
		public override string UniqueId
		{
			get
			{
				return "naval_storyline_quest_5_cut_loose_objective";
			}
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x06000548 RID: 1352 RVA: 0x0002221E File Offset: 0x0002041E
		public override TextObject Name
		{
			get
			{
				return new TextObject("{=1IpNoNL4}Cut Loose", null);
			}
		}

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x06000549 RID: 1353 RVA: 0x0002222B File Offset: 0x0002042B
		public override TextObject Description
		{
			get
			{
				return new TextObject("{=2cCuu7kv}Cut the prisoner ship loose, so you can sail it to safety.", null);
			}
		}

		// Token: 0x0600054A RID: 1354 RVA: 0x00022238 File Offset: 0x00020438
		public Quest5CutLooseObjective(Mission mission, MBReadOnlyList<ShipAttachmentMachine> attachmentMachines, MBReadOnlyList<ShipAttachmentPointMachine> attachmentPointMachines) : base(mission)
		{
			this._attachmentMachines = attachmentMachines;
			this._attachmentPointMachines = attachmentPointMachines;
			foreach (ShipAttachmentMachine shipAttachmentMachine in this._attachmentMachines)
			{
				if (shipAttachmentMachine.CurrentAttachment != null)
				{
					Quest5CutLooseObjective.CutLooseObjectiveTarget target = new Quest5CutLooseObjective.CutLooseObjectiveTarget(shipAttachmentMachine);
					base.AddTarget(target);
				}
			}
			foreach (ShipAttachmentPointMachine shipAttachmentPointMachine in this._attachmentPointMachines)
			{
				if (shipAttachmentPointMachine.CurrentAttachment != null)
				{
					Quest5CutLooseObjective.CutLooseObjectiveTarget target2 = new Quest5CutLooseObjective.CutLooseObjectiveTarget(shipAttachmentPointMachine);
					base.AddTarget(target2);
				}
			}
		}

		// Token: 0x0600054B RID: 1355 RVA: 0x00022308 File Offset: 0x00020508
		protected override void OnTick(float dt)
		{
			base.OnTick(dt);
			foreach (ShipAttachmentMachine shipAttachmentMachine in this._attachmentMachines)
			{
				if (shipAttachmentMachine.CurrentAttachment == null)
				{
					foreach (StandingPoint standingPoint in shipAttachmentMachine.StandingPoints)
					{
						standingPoint.IsDisabledForPlayers = true;
					}
				}
			}
			foreach (ShipAttachmentPointMachine shipAttachmentPointMachine in this._attachmentPointMachines)
			{
				if (shipAttachmentPointMachine.CurrentAttachment == null)
				{
					foreach (StandingPoint standingPoint2 in shipAttachmentPointMachine.StandingPoints)
					{
						standingPoint2.IsDisabledForPlayers = true;
					}
				}
			}
			MBReadOnlyList<Quest5CutLooseObjective.CutLooseObjectiveTarget> targetsCopy = base.GetTargetsCopy<Quest5CutLooseObjective.CutLooseObjectiveTarget>();
			this._cachedProgress.RequiredProgressAmount = targetsCopy.Count;
			this._cachedProgress.CurrentProgressAmount = targetsCopy.Count((Quest5CutLooseObjective.CutLooseObjectiveTarget t) => t.IsCutLoose());
		}

		// Token: 0x0600054C RID: 1356 RVA: 0x00022474 File Offset: 0x00020674
		public override MissionObjectiveProgressInfo GetCurrentProgress()
		{
			return this._cachedProgress;
		}

		// Token: 0x0600054D RID: 1357 RVA: 0x0002247C File Offset: 0x0002067C
		protected override bool IsActivationRequirementsMet()
		{
			return true;
		}

		// Token: 0x0600054E RID: 1358 RVA: 0x0002247F File Offset: 0x0002067F
		protected override bool IsCompletionRequirementsMet()
		{
			return this._cachedProgress.CurrentProgressAmount == this._cachedProgress.RequiredProgressAmount;
		}

		// Token: 0x040002A7 RID: 679
		private readonly MBReadOnlyList<ShipAttachmentMachine> _attachmentMachines;

		// Token: 0x040002A8 RID: 680
		private readonly MBReadOnlyList<ShipAttachmentPointMachine> _attachmentPointMachines;

		// Token: 0x040002A9 RID: 681
		private MissionObjectiveProgressInfo _cachedProgress;

		// Token: 0x020001D7 RID: 471
		private class CutLooseObjectiveTarget : MissionObjectiveTarget
		{
			// Token: 0x06001AB9 RID: 6841 RVA: 0x000B695B File Offset: 0x000B4B5B
			public CutLooseObjectiveTarget(ShipAttachmentMachine attachmentMachine)
			{
				this._attachmentMachine = attachmentMachine;
			}

			// Token: 0x06001ABA RID: 6842 RVA: 0x000B696A File Offset: 0x000B4B6A
			public CutLooseObjectiveTarget(ShipAttachmentPointMachine attachmentPointMachine)
			{
				this._attachmentPointMachine = attachmentPointMachine;
			}

			// Token: 0x06001ABB RID: 6843 RVA: 0x000B6979 File Offset: 0x000B4B79
			public override bool IsActive()
			{
				return !this.IsCutLoose();
			}

			// Token: 0x06001ABC RID: 6844 RVA: 0x000B6984 File Offset: 0x000B4B84
			public bool IsCutLoose()
			{
				if (this._attachmentMachine != null)
				{
					return this._attachmentMachine.CurrentAttachment == null;
				}
				return this._attachmentPointMachine == null || this._attachmentPointMachine.CurrentAttachment == null;
			}

			// Token: 0x06001ABD RID: 6845 RVA: 0x000B69B8 File Offset: 0x000B4BB8
			public override Vec3 GetGlobalPosition()
			{
				if (this._attachmentMachine != null)
				{
					return this._attachmentMachine.GameEntity.GlobalPosition;
				}
				if (this._attachmentPointMachine != null)
				{
					return this._attachmentPointMachine.GameEntity.GlobalPosition;
				}
				return Vec3.Zero;
			}

			// Token: 0x06001ABE RID: 6846 RVA: 0x000B6A02 File Offset: 0x000B4C02
			public override TextObject GetName()
			{
				return new TextObject("{=Cx5qU2jG}Ties", null);
			}

			// Token: 0x04000DC4 RID: 3524
			private readonly ShipAttachmentMachine _attachmentMachine;

			// Token: 0x04000DC5 RID: 3525
			private readonly ShipAttachmentPointMachine _attachmentPointMachine;
		}
	}
}
