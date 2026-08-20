using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200017D RID: 381
	public class SiegeQuerySystem
	{
		// Token: 0x17000468 RID: 1128
		// (get) Token: 0x0600143B RID: 5179 RVA: 0x0004A551 File Offset: 0x00048751
		public int LeftRegionMemberCount
		{
			get
			{
				return this._leftRegionMemberCount.Value;
			}
		}

		// Token: 0x17000469 RID: 1129
		// (get) Token: 0x0600143C RID: 5180 RVA: 0x0004A55E File Offset: 0x0004875E
		public int LeftCloseAttackerCount
		{
			get
			{
				return this._leftCloseAttackerCount.Value;
			}
		}

		// Token: 0x1700046A RID: 1130
		// (get) Token: 0x0600143D RID: 5181 RVA: 0x0004A56B File Offset: 0x0004876B
		public int MiddleRegionMemberCount
		{
			get
			{
				return this._middleRegionMemberCount.Value;
			}
		}

		// Token: 0x1700046B RID: 1131
		// (get) Token: 0x0600143E RID: 5182 RVA: 0x0004A578 File Offset: 0x00048778
		public int MiddleCloseAttackerCount
		{
			get
			{
				return this._middleCloseAttackerCount.Value;
			}
		}

		// Token: 0x1700046C RID: 1132
		// (get) Token: 0x0600143F RID: 5183 RVA: 0x0004A585 File Offset: 0x00048785
		public int RightRegionMemberCount
		{
			get
			{
				return this._rightRegionMemberCount.Value;
			}
		}

		// Token: 0x1700046D RID: 1133
		// (get) Token: 0x06001440 RID: 5184 RVA: 0x0004A592 File Offset: 0x00048792
		public int RightCloseAttackerCount
		{
			get
			{
				return this._rightCloseAttackerCount.Value;
			}
		}

		// Token: 0x1700046E RID: 1134
		// (get) Token: 0x06001441 RID: 5185 RVA: 0x0004A59F File Offset: 0x0004879F
		public int InsideAttackerCount
		{
			get
			{
				return this._insideAttackerCount.Value;
			}
		}

		// Token: 0x1700046F RID: 1135
		// (get) Token: 0x06001442 RID: 5186 RVA: 0x0004A5AC File Offset: 0x000487AC
		public int LeftDefenderCount
		{
			get
			{
				return this._leftDefenderCount.Value;
			}
		}

		// Token: 0x17000470 RID: 1136
		// (get) Token: 0x06001443 RID: 5187 RVA: 0x0004A5B9 File Offset: 0x000487B9
		public int MiddleDefenderCount
		{
			get
			{
				return this._middleDefenderCount.Value;
			}
		}

		// Token: 0x17000471 RID: 1137
		// (get) Token: 0x06001444 RID: 5188 RVA: 0x0004A5C6 File Offset: 0x000487C6
		public int RightDefenderCount
		{
			get
			{
				return this._rightDefenderCount.Value;
			}
		}

		// Token: 0x06001445 RID: 5189 RVA: 0x0004A5D4 File Offset: 0x000487D4
		public SiegeQuerySystem(Team team, IEnumerable<SiegeLane> lanes)
		{
			Mission mission = Mission.Current;
			this._attackerTeam = mission.AttackerTeam;
			Team defenderTeam = mission.DefenderTeam;
			SiegeLane siegeLane = lanes.FirstOrDefault((SiegeLane l) => l.LaneSide == FormationAI.BehaviorSide.Left);
			SiegeLane siegeLane2 = lanes.FirstOrDefault((SiegeLane l) => l.LaneSide == FormationAI.BehaviorSide.Middle);
			lanes.FirstOrDefault((SiegeLane l) => l.LaneSide == FormationAI.BehaviorSide.Right);
			Mission mission2 = Mission.Current;
			WeakGameEntity weakGameEntity = mission2.Scene.FindWeakEntityWithTag("left_defender_origin");
			if (weakGameEntity.IsValid)
			{
				this.LeftDefenderOrigin = weakGameEntity.GlobalPosition;
			}
			else
			{
				this.LeftDefenderOrigin = (siegeLane.DefenderOrigin.AsVec2.IsNonZero() ? siegeLane.DefenderOrigin.GetGroundVec3() : Vec3.Zero);
			}
			WeakGameEntity weakGameEntity2 = mission2.Scene.FindWeakEntityWithTag("left_attacker_origin");
			if (weakGameEntity2.IsValid)
			{
				this.LeftAttackerOrigin = weakGameEntity2.GlobalPosition;
			}
			else
			{
				this.LeftAttackerOrigin = (siegeLane.AttackerOrigin.AsVec2.IsNonZero() ? siegeLane.AttackerOrigin.GetGroundVec3() : Vec3.Zero);
			}
			WeakGameEntity weakGameEntity3 = mission2.Scene.FindWeakEntityWithTag("middle_defender_origin");
			if (weakGameEntity3.IsValid)
			{
				this.MidDefenderOrigin = weakGameEntity3.GlobalPosition;
			}
			else
			{
				this.MidDefenderOrigin = (siegeLane2.DefenderOrigin.AsVec2.IsNonZero() ? siegeLane2.DefenderOrigin.GetGroundVec3() : Vec3.Zero);
			}
			WeakGameEntity weakGameEntity4 = mission2.Scene.FindWeakEntityWithTag("middle_attacker_origin");
			if (weakGameEntity4.IsValid)
			{
				this.MiddleAttackerOrigin = weakGameEntity4.GlobalPosition;
			}
			else
			{
				this.MiddleAttackerOrigin = (siegeLane2.AttackerOrigin.AsVec2.IsNonZero() ? siegeLane2.AttackerOrigin.GetGroundVec3() : Vec3.Zero);
			}
			WeakGameEntity weakGameEntity5 = mission2.Scene.FindWeakEntityWithTag("right_defender_origin");
			if (weakGameEntity5.IsValid)
			{
				this.RightDefenderOrigin = weakGameEntity5.GlobalPosition;
			}
			else
			{
				this.RightDefenderOrigin = (siegeLane2.DefenderOrigin.AsVec2.IsNonZero() ? siegeLane2.DefenderOrigin.GetGroundVec3() : Vec3.Zero);
			}
			WeakGameEntity weakGameEntity6 = mission2.Scene.FindWeakEntityWithTag("right_attacker_origin");
			if (weakGameEntity6.IsValid)
			{
				this.RightAttackerOrigin = weakGameEntity6.GlobalPosition;
			}
			else
			{
				this.RightAttackerOrigin = (siegeLane2.AttackerOrigin.AsVec2.IsNonZero() ? siegeLane2.AttackerOrigin.GetGroundVec3() : Vec3.Zero);
			}
			this.LeftToMidDir = (this.MiddleAttackerOrigin.AsVec2 - this.LeftDefenderOrigin.AsVec2).Normalized();
			this.MidToLeftDir = (this.LeftAttackerOrigin.AsVec2 - this.MidDefenderOrigin.AsVec2).Normalized();
			this.MidToRightDir = (this.RightAttackerOrigin.AsVec2 - this.MidDefenderOrigin.AsVec2).Normalized();
			this.RightToMidDir = (this.MiddleAttackerOrigin.AsVec2 - this.RightDefenderOrigin.AsVec2).Normalized();
			this._leftRegionMemberCount = new QueryData<int>(() => this.LocateAttackers(SiegeQuerySystem.RegionEnum.Left), 5f);
			this._leftCloseAttackerCount = new QueryData<int>(() => this.LocateAttackers(SiegeQuerySystem.RegionEnum.LeftClose), 5f);
			this._middleRegionMemberCount = new QueryData<int>(() => this.LocateAttackers(SiegeQuerySystem.RegionEnum.Middle), 5f);
			this._middleCloseAttackerCount = new QueryData<int>(() => this.LocateAttackers(SiegeQuerySystem.RegionEnum.MiddleClose), 5f);
			this._rightRegionMemberCount = new QueryData<int>(() => this.LocateAttackers(SiegeQuerySystem.RegionEnum.Right), 5f);
			this._rightCloseAttackerCount = new QueryData<int>(() => this.LocateAttackers(SiegeQuerySystem.RegionEnum.RightClose), 5f);
			this._insideAttackerCount = new QueryData<int>(() => this.LocateAttackers(SiegeQuerySystem.RegionEnum.Inside), 5f);
			this._leftDefenderCount = new QueryData<int>(() => mission.GetNearbyAllyAgentsCount(this.LeftDefenderOrigin.AsVec2, 10f, defenderTeam), 5f);
			this._middleDefenderCount = new QueryData<int>(() => mission.GetNearbyAllyAgentsCount(this.MidDefenderOrigin.AsVec2, 10f, defenderTeam), 5f);
			this._rightDefenderCount = new QueryData<int>(() => mission.GetNearbyAllyAgentsCount(this.RightDefenderOrigin.AsVec2, 10f, defenderTeam), 5f);
			this.DefenderLeftToDefenderMidDir = (this.MidDefenderOrigin.AsVec2 - this.LeftDefenderOrigin.AsVec2).Normalized();
			this.DefenderMidToDefenderRightDir = (this.RightDefenderOrigin.AsVec2 - this.MidDefenderOrigin.AsVec2).Normalized();
			this.InitializeTelemetryScopeNames();
		}

		// Token: 0x06001446 RID: 5190 RVA: 0x0004AB20 File Offset: 0x00048D20
		private int LocateAttackers(SiegeQuerySystem.RegionEnum region)
		{
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			int num5 = 0;
			int num6 = 0;
			int num7 = 0;
			foreach (Agent agent in this._attackerTeam.ActiveAgents)
			{
				Vec2 vec = agent.Position.AsVec2 - this.LeftDefenderOrigin.AsVec2;
				Vec2 vec2 = agent.Position.AsVec2 - this.MidDefenderOrigin.AsVec2;
				Vec2 vec3 = agent.Position.AsVec2 - this.RightDefenderOrigin.AsVec2;
				if (vec.Normalize() < 15f && Math.Abs(agent.Position.z - this.LeftDefenderOrigin.z) <= 3f)
				{
					num2++;
					num++;
				}
				else
				{
					if (vec.DotProduct(this.LeftToMidDir) >= 0f && vec.DotProduct(this.LeftToMidDir.RightVec()) >= 0f)
					{
						num++;
					}
					else if (vec2.DotProduct(this.MidToLeftDir) >= 0f && vec2.DotProduct(this.MidToLeftDir.RightVec()) >= 0f)
					{
						num++;
					}
					if (vec3.Normalize() < 15f && Math.Abs(agent.Position.z - this.RightDefenderOrigin.z) <= 3f)
					{
						num6++;
						num5++;
					}
					else
					{
						if (vec3.DotProduct(this.RightToMidDir) >= 0f && vec3.DotProduct(this.RightToMidDir.LeftVec()) >= 0f)
						{
							num5++;
						}
						else if (vec2.DotProduct(this.MidToRightDir) >= 0f && vec2.DotProduct(this.MidToRightDir.LeftVec()) >= 0f)
						{
							num5++;
						}
						if (vec2.Normalize() < 15f && Math.Abs(agent.Position.z - this.MidDefenderOrigin.z) <= 3f)
						{
							num4++;
							num3++;
						}
						else
						{
							if ((vec2.DotProduct(this.MidToLeftDir) < 0f || vec2.DotProduct(this.MidToLeftDir.RightVec()) < 0f || vec.DotProduct(this.LeftToMidDir) < 0f || vec.DotProduct(this.LeftToMidDir.RightVec()) < 0f) && (vec2.DotProduct(this.MidToRightDir) < 0f || vec2.DotProduct(this.MidToRightDir.LeftVec()) < 0f || vec3.DotProduct(this.RightToMidDir) < 0f || vec3.DotProduct(this.RightToMidDir.LeftVec()) < 0f))
							{
								num3++;
							}
							if (agent.GetCurrentNavigationFaceId() % 10 == 1)
							{
								num7++;
							}
						}
					}
				}
			}
			float currentTime = Mission.Current.CurrentTime;
			this._leftRegionMemberCount.SetValue(num, currentTime);
			this._leftCloseAttackerCount.SetValue(num2, currentTime);
			this._middleRegionMemberCount.SetValue(num3, currentTime);
			this._middleCloseAttackerCount.SetValue(num4, currentTime);
			this._rightRegionMemberCount.SetValue(num5, currentTime);
			this._rightCloseAttackerCount.SetValue(num6, currentTime);
			this._insideAttackerCount.SetValue(num7, currentTime);
			switch (region)
			{
			case SiegeQuerySystem.RegionEnum.Left:
				return num;
			case SiegeQuerySystem.RegionEnum.LeftClose:
				return num2;
			case SiegeQuerySystem.RegionEnum.Middle:
				return num3;
			case SiegeQuerySystem.RegionEnum.MiddleClose:
				return num4;
			case SiegeQuerySystem.RegionEnum.Right:
				return num5;
			case SiegeQuerySystem.RegionEnum.RightClose:
				return num6;
			case SiegeQuerySystem.RegionEnum.Inside:
				return num7;
			default:
				return 0;
			}
		}

		// Token: 0x06001447 RID: 5191 RVA: 0x0004AF28 File Offset: 0x00049128
		public void Expire()
		{
			this._leftRegionMemberCount.Expire();
			this._leftCloseAttackerCount.Expire();
			this._middleRegionMemberCount.Expire();
			this._middleCloseAttackerCount.Expire();
			this._rightRegionMemberCount.Expire();
			this._rightCloseAttackerCount.Expire();
			this._insideAttackerCount.Expire();
			this._leftDefenderCount.Expire();
			this._middleDefenderCount.Expire();
			this._rightDefenderCount.Expire();
		}

		// Token: 0x06001448 RID: 5192 RVA: 0x0004AFA3 File Offset: 0x000491A3
		private void InitializeTelemetryScopeNames()
		{
		}

		// Token: 0x06001449 RID: 5193 RVA: 0x0004AFA8 File Offset: 0x000491A8
		public int DeterminePositionAssociatedSide(Vec3 position)
		{
			float num = position.AsVec2.DistanceSquared(this.LeftDefenderOrigin.AsVec2);
			float num2 = position.AsVec2.DistanceSquared(this.MidDefenderOrigin.AsVec2);
			float num3 = position.AsVec2.DistanceSquared(this.RightDefenderOrigin.AsVec2);
			FormationAI.BehaviorSide behaviorSide;
			if (num < num2 && num < num3)
			{
				behaviorSide = FormationAI.BehaviorSide.Left;
			}
			else if (num3 < num2)
			{
				behaviorSide = FormationAI.BehaviorSide.Right;
			}
			else
			{
				behaviorSide = FormationAI.BehaviorSide.Middle;
			}
			FormationAI.BehaviorSide behaviorSide2 = FormationAI.BehaviorSide.BehaviorSideNotSet;
			switch (behaviorSide)
			{
			case FormationAI.BehaviorSide.Left:
				if ((position.AsVec2 - this.LeftDefenderOrigin.AsVec2).Normalized().DotProduct(this.DefenderLeftToDefenderMidDir) > 0f)
				{
					behaviorSide2 = FormationAI.BehaviorSide.Middle;
				}
				break;
			case FormationAI.BehaviorSide.Middle:
				if ((position.AsVec2 - this.MidDefenderOrigin.AsVec2).Normalized().DotProduct(this.DefenderMidToDefenderRightDir) > 0f)
				{
					behaviorSide2 = FormationAI.BehaviorSide.Right;
				}
				else
				{
					behaviorSide2 = FormationAI.BehaviorSide.Left;
				}
				break;
			case FormationAI.BehaviorSide.Right:
				if ((position.AsVec2 - this.RightDefenderOrigin.AsVec2).Normalized().DotProduct(this.DefenderMidToDefenderRightDir) < 0f)
				{
					behaviorSide2 = FormationAI.BehaviorSide.Middle;
				}
				break;
			}
			int num4 = 1 << (int)behaviorSide;
			if (behaviorSide2 != FormationAI.BehaviorSide.BehaviorSideNotSet)
			{
				num4 |= 1 << (int)behaviorSide2;
			}
			return num4;
		}

		// Token: 0x0600144A RID: 5194 RVA: 0x0004B126 File Offset: 0x00049326
		public static bool AreSidesRelated(FormationAI.BehaviorSide side, int connectedSides)
		{
			return (1 << (int)side & connectedSides) != 0;
		}

		// Token: 0x0600144B RID: 5195 RVA: 0x0004B134 File Offset: 0x00049334
		public static int SideDistance(int connectedSides, int side)
		{
			while (connectedSides != 0 && side != 0)
			{
				connectedSides >>= 1;
				side >>= 1;
			}
			int i = (connectedSides != 0) ? connectedSides : side;
			int num = 0;
			while (i > 0)
			{
				num++;
				if ((i & 1) == 1)
				{
					break;
				}
				i >>= 1;
			}
			return num;
		}

		// Token: 0x17000472 RID: 1138
		// (get) Token: 0x0600144C RID: 5196 RVA: 0x0004B172 File Offset: 0x00049372
		public Vec3 LeftDefenderOrigin { get; }

		// Token: 0x17000473 RID: 1139
		// (get) Token: 0x0600144D RID: 5197 RVA: 0x0004B17A File Offset: 0x0004937A
		public Vec3 MidDefenderOrigin { get; }

		// Token: 0x17000474 RID: 1140
		// (get) Token: 0x0600144E RID: 5198 RVA: 0x0004B182 File Offset: 0x00049382
		public Vec3 RightDefenderOrigin { get; }

		// Token: 0x17000475 RID: 1141
		// (get) Token: 0x0600144F RID: 5199 RVA: 0x0004B18A File Offset: 0x0004938A
		public Vec3 LeftAttackerOrigin { get; }

		// Token: 0x17000476 RID: 1142
		// (get) Token: 0x06001450 RID: 5200 RVA: 0x0004B192 File Offset: 0x00049392
		public Vec3 MiddleAttackerOrigin { get; }

		// Token: 0x17000477 RID: 1143
		// (get) Token: 0x06001451 RID: 5201 RVA: 0x0004B19A File Offset: 0x0004939A
		public Vec3 RightAttackerOrigin { get; }

		// Token: 0x17000478 RID: 1144
		// (get) Token: 0x06001452 RID: 5202 RVA: 0x0004B1A2 File Offset: 0x000493A2
		public Vec2 LeftToMidDir { get; }

		// Token: 0x17000479 RID: 1145
		// (get) Token: 0x06001453 RID: 5203 RVA: 0x0004B1AA File Offset: 0x000493AA
		public Vec2 MidToLeftDir { get; }

		// Token: 0x1700047A RID: 1146
		// (get) Token: 0x06001454 RID: 5204 RVA: 0x0004B1B2 File Offset: 0x000493B2
		public Vec2 MidToRightDir { get; }

		// Token: 0x1700047B RID: 1147
		// (get) Token: 0x06001455 RID: 5205 RVA: 0x0004B1BA File Offset: 0x000493BA
		public Vec2 RightToMidDir { get; }

		// Token: 0x0400053D RID: 1341
		private const float LaneProximityDistance = 15f;

		// Token: 0x0400053E RID: 1342
		private readonly Team _attackerTeam;

		// Token: 0x0400053F RID: 1343
		public Vec2 DefenderLeftToDefenderMidDir;

		// Token: 0x04000540 RID: 1344
		public Vec2 DefenderMidToDefenderRightDir;

		// Token: 0x04000541 RID: 1345
		private readonly QueryData<int> _leftRegionMemberCount;

		// Token: 0x04000542 RID: 1346
		private readonly QueryData<int> _leftCloseAttackerCount;

		// Token: 0x04000543 RID: 1347
		private readonly QueryData<int> _middleRegionMemberCount;

		// Token: 0x04000544 RID: 1348
		private readonly QueryData<int> _middleCloseAttackerCount;

		// Token: 0x04000545 RID: 1349
		private readonly QueryData<int> _rightRegionMemberCount;

		// Token: 0x04000546 RID: 1350
		private readonly QueryData<int> _rightCloseAttackerCount;

		// Token: 0x04000547 RID: 1351
		private readonly QueryData<int> _insideAttackerCount;

		// Token: 0x04000548 RID: 1352
		private readonly QueryData<int> _leftDefenderCount;

		// Token: 0x04000549 RID: 1353
		private readonly QueryData<int> _middleDefenderCount;

		// Token: 0x0400054A RID: 1354
		private readonly QueryData<int> _rightDefenderCount;

		// Token: 0x020004D0 RID: 1232
		private enum RegionEnum
		{
			// Token: 0x04001C27 RID: 7207
			Left,
			// Token: 0x04001C28 RID: 7208
			LeftClose,
			// Token: 0x04001C29 RID: 7209
			Middle,
			// Token: 0x04001C2A RID: 7210
			MiddleClose,
			// Token: 0x04001C2B RID: 7211
			Right,
			// Token: 0x04001C2C RID: 7212
			RightClose,
			// Token: 0x04001C2D RID: 7213
			Inside
		}
	}
}
