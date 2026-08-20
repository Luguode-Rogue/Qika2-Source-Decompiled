using System;
using NavalDLC.Missions.Objects;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions.Objectives;

namespace NavalDLC.Storyline.Objectives.WoundedBeast
{
	// Token: 0x02000046 RID: 70
	internal class SinkShipObjective : MissionObjective
	{
		// Token: 0x170000DC RID: 220
		// (get) Token: 0x0600052E RID: 1326 RVA: 0x00021F52 File Offset: 0x00020152
		public override string UniqueId
		{
			get
			{
				return "naval_storyline_quest_2_sink_ship_objective";
			}
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x0600052F RID: 1327 RVA: 0x00021F59 File Offset: 0x00020159
		public override TextObject Name
		{
			get
			{
				return new TextObject("{=VMVbnNau}Sink Fahda's Flagship", null);
			}
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x06000530 RID: 1328 RVA: 0x00021F66 File Offset: 0x00020166
		public override TextObject Description
		{
			get
			{
				return new TextObject("{=rlEJ3pC8}Fahda's flagship was crippled by the storm. Ram it until it sinks!", null);
			}
		}

		// Token: 0x06000531 RID: 1329 RVA: 0x00021F73 File Offset: 0x00020173
		public SinkShipObjective(Mission mission, MissionShip targetShip) : base(mission)
		{
			this._targetShip = targetShip;
			this._sinkShipObjectiveTarget = new SinkShipObjective.SinkShipObjectiveTarget(this._targetShip, new TextObject("{=gCWSOyLJ}Fahda's Ship", null));
			base.AddTarget(this._sinkShipObjectiveTarget);
		}

		// Token: 0x06000532 RID: 1330 RVA: 0x00021FAB File Offset: 0x000201AB
		protected override bool IsActivationRequirementsMet()
		{
			return this._targetShip != null;
		}

		// Token: 0x06000533 RID: 1331 RVA: 0x00021FB6 File Offset: 0x000201B6
		protected override bool IsCompletionRequirementsMet()
		{
			return this._targetShip != null && (this._targetShip.HitPoints <= 0f || this._targetShip.IsSinking);
		}

		// Token: 0x0400029E RID: 670
		private readonly MissionShip _targetShip;

		// Token: 0x0400029F RID: 671
		private SinkShipObjective.SinkShipObjectiveTarget _sinkShipObjectiveTarget;

		// Token: 0x020001D2 RID: 466
		private class SinkShipObjectiveTarget : MissionObjectiveTarget
		{
			// Token: 0x06001AA6 RID: 6822 RVA: 0x000B6831 File Offset: 0x000B4A31
			public SinkShipObjectiveTarget(MissionShip targetShip, TextObject name)
			{
				this.TargetShip = targetShip;
				this._name = name;
			}

			// Token: 0x06001AA7 RID: 6823 RVA: 0x000B6848 File Offset: 0x000B4A48
			public override Vec3 GetGlobalPosition()
			{
				return this.TargetShip.GameEntity.GlobalPosition;
			}

			// Token: 0x06001AA8 RID: 6824 RVA: 0x000B6868 File Offset: 0x000B4A68
			public override TextObject GetName()
			{
				return this._name;
			}

			// Token: 0x06001AA9 RID: 6825 RVA: 0x000B6870 File Offset: 0x000B4A70
			public override bool IsActive()
			{
				return this.TargetShip != null && !this.TargetShip.IsSinking;
			}

			// Token: 0x04000DBE RID: 3518
			public readonly MissionShip TargetShip;

			// Token: 0x04000DBF RID: 3519
			private readonly TextObject _name;
		}
	}
}
