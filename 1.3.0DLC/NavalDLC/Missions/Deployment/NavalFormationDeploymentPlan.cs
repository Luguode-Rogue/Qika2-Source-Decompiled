using System;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;

namespace NavalDLC.Missions.Deployment
{
	// Token: 0x020000E0 RID: 224
	public class NavalFormationDeploymentPlan : IFormationDeploymentPlan
	{
		// Token: 0x17000307 RID: 775
		// (get) Token: 0x060011AE RID: 4526 RVA: 0x00083378 File Offset: 0x00081578
		public FormationClass Class
		{
			get
			{
				return this._class;
			}
		}

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x060011AF RID: 4527 RVA: 0x00083380 File Offset: 0x00081580
		public FormationClass SpawnClass
		{
			get
			{
				return this._class;
			}
		}

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x060011B0 RID: 4528 RVA: 0x00083388 File Offset: 0x00081588
		public float PlannedWidth
		{
			get
			{
				if (this.ShipObject == null)
				{
					return 0f;
				}
				return this.ShipObject.DeploymentArea.X;
			}
		}

		// Token: 0x1700030A RID: 778
		// (get) Token: 0x060011B1 RID: 4529 RVA: 0x000833B8 File Offset: 0x000815B8
		public float PlannedDepth
		{
			get
			{
				if (this.ShipObject == null)
				{
					return 0f;
				}
				return this.ShipObject.DeploymentArea.Y;
			}
		}

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x060011B2 RID: 4530 RVA: 0x000833E6 File Offset: 0x000815E6
		public int PlannedTroopCount
		{
			get
			{
				if (this.ShipObject == null)
				{
					return 0;
				}
				return this.ShipOrigin.TotalCrewCapacity;
			}
		}

		// Token: 0x1700030C RID: 780
		// (get) Token: 0x060011B3 RID: 4531 RVA: 0x000833FD File Offset: 0x000815FD
		public bool HasDimensions
		{
			get
			{
				return this.PlannedWidth >= 1E-05f && this.PlannedDepth >= 1E-05f;
			}
		}

		// Token: 0x1700030D RID: 781
		// (get) Token: 0x060011B4 RID: 4532 RVA: 0x0008341E File Offset: 0x0008161E
		public bool HasShipObject
		{
			get
			{
				return this.ShipObject != null;
			}
		}

		// Token: 0x1700030E RID: 782
		// (get) Token: 0x060011B5 RID: 4533 RVA: 0x00083429 File Offset: 0x00081629
		// (set) Token: 0x060011B6 RID: 4534 RVA: 0x00083431 File Offset: 0x00081631
		public IShipOrigin ShipOrigin { get; private set; }

		// Token: 0x1700030F RID: 783
		// (get) Token: 0x060011B7 RID: 4535 RVA: 0x0008343A File Offset: 0x0008163A
		// (set) Token: 0x060011B8 RID: 4536 RVA: 0x00083442 File Offset: 0x00081642
		public MissionShipObject ShipObject { get; private set; }

		// Token: 0x060011B9 RID: 4537 RVA: 0x0008344B File Offset: 0x0008164B
		public NavalFormationDeploymentPlan(FormationClass fClass, Mission mission)
		{
			this._class = fClass;
			this.Clear();
			this._hasFrame = false;
			this.ShipOrigin = null;
			this.ShipObject = null;
			this._mission = mission;
		}

		// Token: 0x060011BA RID: 4538 RVA: 0x0008347C File Offset: 0x0008167C
		public bool HasFrame()
		{
			return this._hasFrame;
		}

		// Token: 0x060011BB RID: 4539 RVA: 0x00083484 File Offset: 0x00081684
		public FormationDeploymentFlank GetDefaultFlank()
		{
			if (!this.HasShipObject)
			{
			}
			switch (this._class)
			{
			case FormationClass.Ranged:
			case FormationClass.NumberOfRegularFormations:
			case FormationClass.Bodyguard:
			case FormationClass.NumberOfAllFormations:
				return FormationDeploymentFlank.Rear;
			case FormationClass.Cavalry:
			case FormationClass.HeavyCavalry:
				return FormationDeploymentFlank.Left;
			case FormationClass.HorseArcher:
			case FormationClass.LightCavalry:
				return FormationDeploymentFlank.Right;
			}
			return FormationDeploymentFlank.Front;
		}

		// Token: 0x060011BC RID: 4540 RVA: 0x000834E5 File Offset: 0x000816E5
		public MatrixFrame GetFrame()
		{
			this.UpdateFrameZ();
			return this._spawnFrame;
		}

		// Token: 0x060011BD RID: 4541 RVA: 0x000834F3 File Offset: 0x000816F3
		public Vec3 GetPosition()
		{
			this.UpdateFrameZ();
			return this._spawnFrame.origin;
		}

		// Token: 0x060011BE RID: 4542 RVA: 0x00083506 File Offset: 0x00081706
		public Vec2 GetDirection()
		{
			return this._spawnFrame.rotation.f.AsVec2;
		}

		// Token: 0x060011BF RID: 4543 RVA: 0x0008351D File Offset: 0x0008171D
		public WorldPosition CreateNewDeploymentWorldPosition(WorldPosition.WorldPositionEnforcedCache worldPositionEnforcedCache)
		{
			return WorldPosition.Invalid;
		}

		// Token: 0x060011C0 RID: 4544 RVA: 0x00083524 File Offset: 0x00081724
		public void Clear()
		{
			this._spawnFrame = MatrixFrame.Identity;
			this._hasFrame = false;
			this.ShipOrigin = null;
			this.ShipObject = null;
		}

		// Token: 0x060011C1 RID: 4545 RVA: 0x00083546 File Offset: 0x00081746
		public void SetShipOrigin(IShipOrigin shipOrigin)
		{
			if (shipOrigin != null)
			{
				this.ShipOrigin = shipOrigin;
			}
			else
			{
				this.ShipOrigin = null;
			}
			if (this.ShipOrigin != null)
			{
				this.ShipObject = MBObjectManager.Instance.GetObject<MissionShipObject>(this.ShipOrigin.OriginShipId);
				return;
			}
			this.ShipObject = null;
		}

		// Token: 0x060011C2 RID: 4546 RVA: 0x00083588 File Offset: 0x00081788
		public void SetFrame(in Vec2 deployPosition, in Vec2 deployDirection)
		{
			Vec2 vec = deployDirection;
			Vec3 vec2 = vec.ToVec3(0f);
			Mat3 mat = Mat3.CreateMat3WithForward(vec2);
			vec = deployPosition;
			vec2 = vec.ToVec3(0f);
			this._spawnFrame = new MatrixFrame(ref mat, ref vec2);
			this.UpdateFrameZ();
			this._hasFrame = true;
		}

		// Token: 0x060011C3 RID: 4547 RVA: 0x000835E1 File Offset: 0x000817E1
		private void UpdateFrameZ()
		{
			this._spawnFrame.origin.z = this._mission.Scene.GetWaterLevelAtPosition(this._spawnFrame.origin.AsVec2, true, false);
		}

		// Token: 0x04000A58 RID: 2648
		private MatrixFrame _spawnFrame;

		// Token: 0x04000A59 RID: 2649
		private readonly FormationClass _class;

		// Token: 0x04000A5A RID: 2650
		private bool _hasFrame;

		// Token: 0x04000A5B RID: 2651
		private Mission _mission;
	}
}
