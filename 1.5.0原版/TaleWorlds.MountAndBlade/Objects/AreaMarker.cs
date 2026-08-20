using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.MountAndBlade.Objects
{
	// Token: 0x020003A2 RID: 930
	public class AreaMarker : MissionObject, ITrackableBase
	{
		// Token: 0x170009E3 RID: 2531
		// (get) Token: 0x06003545 RID: 13637 RVA: 0x000DBC5D File Offset: 0x000D9E5D
		public virtual string Tag
		{
			get
			{
				return "area_marker_" + this.AreaIndex;
			}
		}

		// Token: 0x06003546 RID: 13638 RVA: 0x000DBC74 File Offset: 0x000D9E74
		protected internal override void OnEditorTick(float dt)
		{
			if (this.CheckToggle)
			{
				MBEditor.HelpersEnabled();
			}
		}

		// Token: 0x06003547 RID: 13639 RVA: 0x000DBC84 File Offset: 0x000D9E84
		protected internal override void OnEditorInit()
		{
			this.CheckToggle = false;
		}

		// Token: 0x06003548 RID: 13640 RVA: 0x000DBC90 File Offset: 0x000D9E90
		public bool IsPositionInRange(Vec3 position)
		{
			return position.DistanceSquared(base.GameEntity.GlobalPosition) <= this.AreaRadius * this.AreaRadius;
		}

		// Token: 0x06003549 RID: 13641 RVA: 0x000DBCC4 File Offset: 0x000D9EC4
		public virtual List<UsableMachine> GetUsableMachinesInRange(string excludeTag = null)
		{
			float distanceSquared = this.AreaRadius * this.AreaRadius;
			return (from x in Mission.Current.ActiveMissionObjects.FindAllWithType<UsableMachine>()
			where !x.IsDeactivated && x.GameEntity.GlobalPosition.DistanceSquared(this.GameEntity.GlobalPosition) <= distanceSquared && !x.GameEntity.HasTag(excludeTag)
			select x).ToList<UsableMachine>();
		}

		// Token: 0x0600354A RID: 13642 RVA: 0x000DBD20 File Offset: 0x000D9F20
		public virtual List<UsableMachine> GetUsableMachinesWithTagInRange(string tag)
		{
			float distanceSquared = this.AreaRadius * this.AreaRadius;
			return (from x in Mission.Current.ActiveMissionObjects.FindAllWithType<UsableMachine>()
			where x.GameEntity.GlobalPosition.DistanceSquared(this.GameEntity.GlobalPosition) <= distanceSquared && x.GameEntity.HasTag(tag)
			select x).ToList<UsableMachine>();
		}

		// Token: 0x0600354B RID: 13643 RVA: 0x000DBD7C File Offset: 0x000D9F7C
		public virtual List<GameEntity> GetGameEntitiesWithTagInRange(string tag)
		{
			float distanceSquared = this.AreaRadius * this.AreaRadius;
			return (from x in Mission.Current.Scene.FindEntitiesWithTag(tag)
			where x.GlobalPosition.DistanceSquared(this.GameEntity.GlobalPosition) <= distanceSquared && x.HasTag(tag)
			select x).ToList<GameEntity>();
		}

		// Token: 0x0600354C RID: 13644 RVA: 0x000DBDDC File Offset: 0x000D9FDC
		public virtual TextObject GetName()
		{
			return new TextObject(base.GameEntity.Name, null);
		}

		// Token: 0x0600354D RID: 13645 RVA: 0x000DBE00 File Offset: 0x000DA000
		public virtual Vec3 GetPosition()
		{
			return base.GameEntity.GlobalPosition;
		}

		// Token: 0x0600354E RID: 13646 RVA: 0x000DBE1B File Offset: 0x000DA01B
		TextObject ITrackableBase.GetName()
		{
			return this.GetName();
		}

		// Token: 0x0600354F RID: 13647 RVA: 0x000DBE23 File Offset: 0x000DA023
		Vec3 ITrackableBase.GetPosition()
		{
			return this.GetPosition();
		}

		// Token: 0x0400169A RID: 5786
		public float AreaRadius = 3f;

		// Token: 0x0400169B RID: 5787
		public int AreaIndex;

		// Token: 0x0400169C RID: 5788
		public bool CheckToggle;
	}
}
