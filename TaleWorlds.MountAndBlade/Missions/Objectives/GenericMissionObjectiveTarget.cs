using System;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.MountAndBlade.Missions.Objectives
{
	// Token: 0x020003EC RID: 1004
	internal class GenericMissionObjectiveTarget<T> : MissionObjectiveTarget<T>
	{
		// Token: 0x06003780 RID: 14208 RVA: 0x000E5EDB File Offset: 0x000E40DB
		public GenericMissionObjectiveTarget(T target) : base(target)
		{
		}

		// Token: 0x06003781 RID: 14209 RVA: 0x000E5EE4 File Offset: 0x000E40E4
		public override bool IsActive()
		{
			return this.IsActiveCallback == null || this.IsActiveCallback(base.Target);
		}

		// Token: 0x06003782 RID: 14210 RVA: 0x000E5F01 File Offset: 0x000E4101
		public override TextObject GetName()
		{
			if (this.GetNameCallback != null)
			{
				return this.GetNameCallback(base.Target);
			}
			if (this.Name != null)
			{
				return this.Name;
			}
			return TextObject.GetEmpty();
		}

		// Token: 0x06003783 RID: 14211 RVA: 0x000E5F38 File Offset: 0x000E4138
		public override Vec3 GetGlobalPosition()
		{
			if (this.GetGlobalPositionCallback != null)
			{
				return this.GetGlobalPositionCallback(base.Target);
			}
			if (this.StaticPosition.IsValid)
			{
				return this.StaticPosition;
			}
			Debug.FailedAssert("Static target position or position getter callback was not set for generic mission objective target.", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\Missions\\Objectives\\MissionObjectiveTarget.cs", "GetGlobalPosition", 74);
			return Vec3.Zero;
		}

		// Token: 0x040017E0 RID: 6112
		internal Func<T, bool> IsActiveCallback;

		// Token: 0x040017E1 RID: 6113
		internal Func<T, TextObject> GetNameCallback;

		// Token: 0x040017E2 RID: 6114
		internal Func<T, Vec3> GetGlobalPositionCallback;

		// Token: 0x040017E3 RID: 6115
		internal TextObject Name;

		// Token: 0x040017E4 RID: 6116
		internal Vec3 StaticPosition;
	}
}
