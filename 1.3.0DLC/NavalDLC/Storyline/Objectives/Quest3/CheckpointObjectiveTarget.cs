using System;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions.Objectives;

namespace NavalDLC.Storyline.Objectives.Quest3
{
	// Token: 0x0200005B RID: 91
	internal class CheckpointObjectiveTarget : MissionObjectiveTarget
	{
		// Token: 0x17000115 RID: 277
		// (get) Token: 0x060005AE RID: 1454 RVA: 0x00022C1B File Offset: 0x00020E1B
		// (set) Token: 0x060005AF RID: 1455 RVA: 0x00022C23 File Offset: 0x00020E23
		public GameEntity GameEntity { get; private set; }

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x060005B0 RID: 1456 RVA: 0x00022C2C File Offset: 0x00020E2C
		// (set) Token: 0x060005B1 RID: 1457 RVA: 0x00022C34 File Offset: 0x00020E34
		public bool Active { get; private set; }

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x060005B2 RID: 1458 RVA: 0x00022C3D File Offset: 0x00020E3D
		// (set) Token: 0x060005B3 RID: 1459 RVA: 0x00022C45 File Offset: 0x00020E45
		public VolumeBox VolumeBox { get; private set; }

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x060005B4 RID: 1460 RVA: 0x00022C4E File Offset: 0x00020E4E
		// (set) Token: 0x060005B5 RID: 1461 RVA: 0x00022C56 File Offset: 0x00020E56
		public float Radius { get; private set; } = 20f;

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x060005B6 RID: 1462 RVA: 0x00022C5F File Offset: 0x00020E5F
		// (set) Token: 0x060005B7 RID: 1463 RVA: 0x00022C67 File Offset: 0x00020E67
		public TextObject Name { get; private set; }

		// Token: 0x060005B8 RID: 1464 RVA: 0x00022C70 File Offset: 0x00020E70
		public CheckpointObjectiveTarget(GameEntity gameEntity)
		{
			this.GameEntity = gameEntity;
			GameEntity gameEntity2 = this.GameEntity;
			this.VolumeBox = ((gameEntity2 != null) ? gameEntity2.GetFirstScriptOfType<VolumeBox>() : null);
			this.Active = false;
			this.Name = TextObject.GetEmpty();
		}

		// Token: 0x060005B9 RID: 1465 RVA: 0x00022CBF File Offset: 0x00020EBF
		public void SetActive(bool isActive)
		{
			this.Active = isActive;
		}

		// Token: 0x060005BA RID: 1466 RVA: 0x00022CC8 File Offset: 0x00020EC8
		public void SetRadius(float radius)
		{
			this.Radius = radius;
		}

		// Token: 0x060005BB RID: 1467 RVA: 0x00022CD1 File Offset: 0x00020ED1
		public void SetName(TextObject name)
		{
			this.Name = name;
		}

		// Token: 0x060005BC RID: 1468 RVA: 0x00022CDA File Offset: 0x00020EDA
		public override Vec3 GetGlobalPosition()
		{
			return this.GameEntity.GlobalPosition;
		}

		// Token: 0x060005BD RID: 1469 RVA: 0x00022CE8 File Offset: 0x00020EE8
		public bool IsInside(Vec3 position)
		{
			if (this.VolumeBox != null)
			{
				return this.VolumeBox.IsPointIn(position);
			}
			return this.GetGlobalPosition().DistanceSquared(position) <= this.Radius * this.Radius;
		}

		// Token: 0x060005BE RID: 1470 RVA: 0x00022D2B File Offset: 0x00020F2B
		public override TextObject GetName()
		{
			return this.Name;
		}

		// Token: 0x060005BF RID: 1471 RVA: 0x00022D33 File Offset: 0x00020F33
		public override bool IsActive()
		{
			return this.Active;
		}
	}
}
