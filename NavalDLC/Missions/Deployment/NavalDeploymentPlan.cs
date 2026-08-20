using System;
using System.Linq;
using System.Runtime.CompilerServices;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.Deployment
{
	// Token: 0x020000DF RID: 223
	public class NavalDeploymentPlan
	{
		// Token: 0x170002FE RID: 766
		// (get) Token: 0x06001191 RID: 4497 RVA: 0x00082A67 File Offset: 0x00080C67
		public int PlanCount
		{
			get
			{
				return this._planCount;
			}
		}

		// Token: 0x170002FF RID: 767
		// (get) Token: 0x06001192 RID: 4498 RVA: 0x00082A6F File Offset: 0x00080C6F
		// (set) Token: 0x06001193 RID: 4499 RVA: 0x00082A77 File Offset: 0x00080C77
		public bool IsPlanMade { get; private set; }

		// Token: 0x17000300 RID: 768
		// (get) Token: 0x06001194 RID: 4500 RVA: 0x00082A80 File Offset: 0x00080C80
		// (set) Token: 0x06001195 RID: 4501 RVA: 0x00082A88 File Offset: 0x00080C88
		public float SpawnPathOffset { get; private set; }

		// Token: 0x17000301 RID: 769
		// (get) Token: 0x06001196 RID: 4502 RVA: 0x00082A91 File Offset: 0x00080C91
		// (set) Token: 0x06001197 RID: 4503 RVA: 0x00082A99 File Offset: 0x00080C99
		public float TargetOffset { get; private set; }

		// Token: 0x17000302 RID: 770
		// (get) Token: 0x06001198 RID: 4504 RVA: 0x00082AA2 File Offset: 0x00080CA2
		public bool IsRiverPlan
		{
			get
			{
				return this._isRiverPlan;
			}
		}

		// Token: 0x17000303 RID: 771
		// (get) Token: 0x06001199 RID: 4505 RVA: 0x00082AAA File Offset: 0x00080CAA
		public bool IsRaidPlan
		{
			get
			{
				return this._isRaidPlan;
			}
		}

		// Token: 0x17000304 RID: 772
		// (get) Token: 0x0600119A RID: 4506 RVA: 0x00082AB4 File Offset: 0x00080CB4
		public int ShipCount
		{
			get
			{
				int num = 0;
				NavalFormationDeploymentPlan[] formationPlans = this._formationPlans;
				for (int i = 0; i < formationPlans.Length; i++)
				{
					if (formationPlans[i].HasShipObject)
					{
						num++;
					}
				}
				return num;
			}
		}

		// Token: 0x17000305 RID: 773
		// (get) Token: 0x0600119B RID: 4507 RVA: 0x00082AE8 File Offset: 0x00080CE8
		public int TroopCount
		{
			get
			{
				int num = 0;
				foreach (NavalFormationDeploymentPlan navalFormationDeploymentPlan in this._formationPlans)
				{
					num += navalFormationDeploymentPlan.PlannedTroopCount;
				}
				return num;
			}
		}

		// Token: 0x17000306 RID: 774
		// (get) Token: 0x0600119C RID: 4508 RVA: 0x00082B1A File Offset: 0x00080D1A
		public Vec3 MeanPosition
		{
			get
			{
				return this._meanPosition;
			}
		}

		// Token: 0x0600119D RID: 4509 RVA: 0x00082B22 File Offset: 0x00080D22
		public static NavalDeploymentPlan CreatePlan(Mission mission, Team team, bool isRiverPlan, bool isRaidPlan)
		{
			return new NavalDeploymentPlan(mission, team, isRiverPlan, isRaidPlan);
		}

		// Token: 0x0600119E RID: 4510 RVA: 0x00082B30 File Offset: 0x00080D30
		private NavalDeploymentPlan(Mission mission, Team team, bool isRiverPlan, bool isRaidPlan)
		{
			this._mission = mission;
			this._planCount = 0;
			this.Team = team;
			this._formationPlans = new NavalFormationDeploymentPlan[11];
			this._isRiverPlan = isRiverPlan;
			this._isRaidPlan = isRaidPlan;
			this.IsPlanMade = false;
			this.SpawnPathOffset = 0f;
			for (int i = 0; i < this._formationPlans.Length; i++)
			{
				FormationClass fClass = (FormationClass)i;
				this._formationPlans[i] = new NavalFormationDeploymentPlan(fClass, this._mission);
			}
			this.ClearAddedShips();
			this.ClearPlan();
		}

		// Token: 0x0600119F RID: 4511 RVA: 0x00082BBC File Offset: 0x00080DBC
		public void AddShip(FormationClass formationClass, IShipOrigin shipOrigin)
		{
			this._formationPlans[(int)formationClass].SetShipOrigin(shipOrigin);
		}

		// Token: 0x060011A0 RID: 4512 RVA: 0x00082BDC File Offset: 0x00080DDC
		public bool RemoveShip(FormationClass formationIndex)
		{
			NavalFormationDeploymentPlan navalFormationDeploymentPlan = this._formationPlans[(int)formationIndex];
			if (navalFormationDeploymentPlan.ShipObject != null)
			{
				navalFormationDeploymentPlan.SetShipOrigin(null);
				return true;
			}
			return false;
		}

		// Token: 0x060011A1 RID: 4513 RVA: 0x00082C04 File Offset: 0x00080E04
		public void ClearAddedShips()
		{
			NavalFormationDeploymentPlan[] formationPlans = this._formationPlans;
			for (int i = 0; i < formationPlans.Length; i++)
			{
				formationPlans[i].SetShipOrigin(null);
			}
		}

		// Token: 0x060011A2 RID: 4514 RVA: 0x00082C2F File Offset: 0x00080E2F
		public void MakeDeploymentPlan(float spawnPathOffset, float targetOffset, FormationSceneSpawnEntry[,] formationSceneSpawnEntries = null)
		{
			this.SpawnPathOffset = spawnPathOffset;
			this.TargetOffset = targetOffset;
			if (this._mission.HasSpawnPath)
			{
				this.PlanNavalBattleDeploymentFromSpawnPath(spawnPathOffset, targetOffset);
			}
			else
			{
				this.PlanNavalBattleDeploymentFromSceneData(formationSceneSpawnEntries);
			}
			this.ComputeMeanPosition();
		}

		// Token: 0x060011A3 RID: 4515 RVA: 0x00082C64 File Offset: 0x00080E64
		public void ClearPlan()
		{
			NavalFormationDeploymentPlan[] formationPlans = this._formationPlans;
			for (int i = 0; i < formationPlans.Length; i++)
			{
				formationPlans[i].Clear();
			}
			this.IsPlanMade = false;
		}

		// Token: 0x060011A4 RID: 4516 RVA: 0x00082C95 File Offset: 0x00080E95
		public NavalFormationDeploymentPlan GetFormationPlan(FormationClass fClass)
		{
			return this._formationPlans[(int)fClass];
		}

		// Token: 0x060011A5 RID: 4517 RVA: 0x00082CA0 File Offset: 0x00080EA0
		public bool GetFirstValidFormationDeploymentFrame(out MatrixFrame frame)
		{
			foreach (NavalFormationDeploymentPlan navalFormationDeploymentPlan in this._formationPlans)
			{
				if (navalFormationDeploymentPlan.HasFrame())
				{
					frame = navalFormationDeploymentPlan.GetFrame();
					return true;
				}
			}
			frame = MatrixFrame.Identity;
			return false;
		}

		// Token: 0x060011A6 RID: 4518 RVA: 0x00082CE8 File Offset: 0x00080EE8
		public bool GetFormationFrame(FormationClass fClass, out MatrixFrame frame)
		{
			NavalFormationDeploymentPlan formationPlan = this.GetFormationPlan(fClass);
			if (formationPlan.HasFrame())
			{
				frame = formationPlan.GetFrame();
				return true;
			}
			frame = MatrixFrame.Identity;
			return false;
		}

		// Token: 0x060011A7 RID: 4519 RVA: 0x00082D20 File Offset: 0x00080F20
		public MatrixFrame ComputeFormationsCenterFrameAndExtents(bool ignoreDimensionlessFormations, out Vec2 halfExtents)
		{
			MatrixFrame matrixFrame;
			this.GetFirstValidFormationFrame(out matrixFrame, true);
			float num = float.MinValue;
			float num2 = float.MaxValue;
			float num3 = float.MaxValue;
			float num4 = float.MinValue;
			foreach (NavalFormationDeploymentPlan navalFormationDeploymentPlan in this._formationPlans)
			{
				if (navalFormationDeploymentPlan.HasFrame() && (!ignoreDimensionlessFormations || navalFormationDeploymentPlan.HasDimensions))
				{
					MatrixFrame frame = navalFormationDeploymentPlan.GetFrame();
					MatrixFrame matrixFrame2 = matrixFrame.TransformToLocal(frame);
					float num5 = navalFormationDeploymentPlan.PlannedWidth * 0.5f;
					float num6 = navalFormationDeploymentPlan.PlannedDepth * 0.5f;
					float num7 = MathF.Abs(matrixFrame2.rotation.s.x) * num5 + MathF.Abs(matrixFrame2.rotation.f.x) * num6;
					float num8 = MathF.Abs(matrixFrame2.rotation.s.y) * num5 + MathF.Abs(matrixFrame2.rotation.f.y) * num6;
					float b = matrixFrame2.origin.y + num8;
					float b2 = matrixFrame2.origin.y - num8;
					float b3 = matrixFrame2.origin.x - num7;
					float b4 = matrixFrame2.origin.x + num7;
					num = MathF.Max(num, b);
					num2 = MathF.Min(num2, b2);
					num3 = MathF.Min(num3, b3);
					num4 = MathF.Max(num4, b4);
				}
			}
			float x = (num3 + num4) * 0.5f;
			float y = (num2 + num) * 0.5f;
			halfExtents = new Vec2((num4 - num3) / 2f, (num - num2) / 2f);
			Vec3 vec = new Vec3(x, y, 0f, -1f);
			Vec3 vec2 = matrixFrame.TransformToParent(vec);
			vec2.z = Mission.Current.Scene.GetWaterLevelAtPosition(vec2.AsVec2, true, false);
			return new MatrixFrame(ref matrixFrame.rotation, ref vec2);
		}

		// Token: 0x060011A8 RID: 4520 RVA: 0x00082F1C File Offset: 0x0008111C
		public bool GetFirstValidFormationFrame(out MatrixFrame frame, bool checkDimensions)
		{
			foreach (NavalFormationDeploymentPlan navalFormationDeploymentPlan in this._formationPlans)
			{
				if (navalFormationDeploymentPlan.HasFrame() && (!checkDimensions || navalFormationDeploymentPlan.HasDimensions))
				{
					frame = navalFormationDeploymentPlan.GetFrame();
					return true;
				}
			}
			frame = MatrixFrame.Identity;
			return false;
		}

		// Token: 0x060011A9 RID: 4521 RVA: 0x00082F70 File Offset: 0x00081170
		private void DeployShips(in Vec2 deployPosition, in Vec2 deployDirection)
		{
			MBList<ValueTuple<int, NavalFormationDeploymentPlan>> mblist = new MBList<ValueTuple<int, NavalFormationDeploymentPlan>>();
			for (int i = 0; i < this._formationPlans.Count<NavalFormationDeploymentPlan>(); i++)
			{
				NavalFormationDeploymentPlan navalFormationDeploymentPlan = this._formationPlans[i];
				if (navalFormationDeploymentPlan.HasShipObject)
				{
					int totalCrewCapacity = navalFormationDeploymentPlan.ShipOrigin.TotalCrewCapacity;
					mblist.Add(new ValueTuple<int, NavalFormationDeploymentPlan>(totalCrewCapacity, navalFormationDeploymentPlan));
				}
			}
			mblist.Sort(([TupleElementNames(new string[]
			{
				"crewCapacity",
				"plan"
			})] ValueTuple<int, NavalFormationDeploymentPlan> x, [TupleElementNames(new string[]
			{
				"crewCapacity",
				"plan"
			})] ValueTuple<int, NavalFormationDeploymentPlan> y) => y.Item1.CompareTo(x.Item1));
			float desiredTotalWidth = this._isRiverPlan ? 190f : 400f;
			NavalDeploymentPlan.DeployShipRow(deployPosition, deployDirection, mblist, desiredTotalWidth);
			mblist.Clear();
		}

		// Token: 0x060011AA RID: 4522 RVA: 0x00083014 File Offset: 0x00081214
		private void ComputeMeanPosition()
		{
			this._meanPosition = Vec3.Zero;
			Vec2 v = Vec2.Zero;
			int num = 0;
			foreach (NavalFormationDeploymentPlan navalFormationDeploymentPlan in this._formationPlans)
			{
				if (navalFormationDeploymentPlan.HasFrame())
				{
					v += navalFormationDeploymentPlan.GetPosition().AsVec2;
					num++;
				}
			}
			if (num > 0)
			{
				v = new Vec2(v.X / (float)num, v.Y / (float)num);
				this._meanPosition = v.ToVec3(0f);
			}
		}

		// Token: 0x060011AB RID: 4523 RVA: 0x000830A4 File Offset: 0x000812A4
		private void PlanNavalBattleDeploymentFromSceneData(FormationSceneSpawnEntry[,] formationSceneSpawnEntries)
		{
			if (formationSceneSpawnEntries == null || formationSceneSpawnEntries.GetLength(0) != 2 || formationSceneSpawnEntries.GetLength(1) != this._formationPlans.Length)
			{
				return;
			}
			int side = (int)this.Team.Side;
			for (int i = 0; i < this._formationPlans.Length; i++)
			{
				NavalFormationDeploymentPlan navalFormationDeploymentPlan = this._formationPlans[i];
				if (navalFormationDeploymentPlan.HasShipObject)
				{
					MatrixFrame globalFrame = formationSceneSpawnEntries[side, i].SpawnEntity.GetGlobalFrame();
					NavalFormationDeploymentPlan navalFormationDeploymentPlan2 = navalFormationDeploymentPlan;
					Vec2 asVec = globalFrame.origin.AsVec2;
					Vec2 vec = globalFrame.rotation.f.AsVec2;
					vec = vec.Normalized();
					navalFormationDeploymentPlan2.SetFrame(asVec, vec);
				}
			}
			this.IsPlanMade = true;
			this._planCount++;
		}

		// Token: 0x060011AC RID: 4524 RVA: 0x00083160 File Offset: 0x00081360
		private void PlanNavalBattleDeploymentFromSpawnPath(float pathOffset, float targetOffset)
		{
			Vec2 vec;
			Vec2 vec2;
			this._mission.GetInitialSpawnPathData(this.Team.Side).GetSpawnPathFrameFacingTarget(pathOffset, targetOffset, this._isRiverPlan, out vec, out vec2, false, 0.2f);
			this.DeployShips(vec, vec2);
			this.IsPlanMade = true;
			this._planCount++;
		}

		// Token: 0x060011AD RID: 4525 RVA: 0x000831BC File Offset: 0x000813BC
		private static void DeployShipRow(in Vec2 deployPosition, in Vec2 deployDirection, [TupleElementNames(new string[]
		{
			"crewCapacity",
			"plan"
		})] MBList<ValueTuple<int, NavalFormationDeploymentPlan>> sortedPlans, float desiredTotalWidth = 0f)
		{
			float num = 20f;
			if (desiredTotalWidth > 0f && sortedPlans.Count > 1)
			{
				float num2 = 0f;
				for (int i = 0; i < sortedPlans.Count; i++)
				{
					num2 += sortedPlans[i].Item2.ShipObject.DeploymentArea.x;
				}
				int num3 = sortedPlans.Count - 1;
				num = (desiredTotalWidth - num2) / (float)num3;
				num = MathF.Max(num, 0f);
				num = MathF.Min(num, 20f);
			}
			float num4 = 0f;
			float num5 = 0f;
			Vec2 vec = deployDirection;
			Vec2 v = vec.LeftVec().Normalized();
			Vec2 v2 = -v;
			int j = 0;
			if (sortedPlans.Count % 2 != 0)
			{
				NavalFormationDeploymentPlan item = sortedPlans[j].Item2;
				item.SetFrame(deployPosition, deployDirection);
				float num6 = item.ShipObject.DeploymentArea.x * 0.5f;
				num4 += num6 + num;
				num5 += num6 + num;
				j++;
			}
			else
			{
				num4 += num * 0.5f;
				num5 += num * 0.5f;
			}
			while (j < sortedPlans.Count)
			{
				NavalFormationDeploymentPlan item2 = sortedPlans[j].Item2;
				float num7 = item2.ShipObject.DeploymentArea.x * 0.5f;
				if (j % 2 == 0)
				{
					num5 += num7;
					Vec2 vec2 = deployPosition + v2 * num5;
					item2.SetFrame(vec2, deployDirection);
					num5 += num7 + num;
				}
				else
				{
					num4 += num7;
					Vec2 vec3 = deployPosition + v * num4;
					item2.SetFrame(vec3, deployDirection);
					num4 += num7 + num;
				}
				j++;
			}
		}

		// Token: 0x04000A49 RID: 2633
		public const float MaxHorizontalShipGap = 20f;

		// Token: 0x04000A4A RID: 2634
		public const float ShipRowGap = 20f;

		// Token: 0x04000A4B RID: 2635
		public const bool ForceSingleRowDeployment = true;

		// Token: 0x04000A4C RID: 2636
		public readonly Team Team;

		// Token: 0x04000A50 RID: 2640
		private readonly Mission _mission;

		// Token: 0x04000A51 RID: 2641
		private readonly NavalFormationDeploymentPlan[] _formationPlans;

		// Token: 0x04000A52 RID: 2642
		private int _planCount;

		// Token: 0x04000A53 RID: 2643
		private bool _isRiverPlan;

		// Token: 0x04000A54 RID: 2644
		private bool _isRaidPlan;

		// Token: 0x04000A55 RID: 2645
		private Vec3 _meanPosition;
	}
}
