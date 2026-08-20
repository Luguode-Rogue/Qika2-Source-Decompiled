using System;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020001D0 RID: 464
	public abstract class MBMissile
	{
		// Token: 0x06001BFF RID: 7167 RVA: 0x000611E6 File Offset: 0x0005F3E6
		protected MBMissile(Mission mission)
		{
			this._mission = mission;
		}

		// Token: 0x170005AB RID: 1451
		// (get) Token: 0x06001C00 RID: 7168 RVA: 0x000611F5 File Offset: 0x0005F3F5
		// (set) Token: 0x06001C01 RID: 7169 RVA: 0x000611FD File Offset: 0x0005F3FD
		public int Index { get; set; }

		// Token: 0x06001C02 RID: 7170 RVA: 0x00061206 File Offset: 0x0005F406
		public Vec3 GetPosition()
		{
			return MBAPI.IMBMission.GetPositionOfMissile(this._mission.Pointer, this.Index);
		}

		// Token: 0x06001C03 RID: 7171 RVA: 0x00061223 File Offset: 0x0005F423
		public Vec3 GetOldPosition()
		{
			return MBAPI.IMBMission.GetOldPositionOfMissile(this._mission.Pointer, this.Index);
		}

		// Token: 0x06001C04 RID: 7172 RVA: 0x00061240 File Offset: 0x0005F440
		public Vec3 GetVelocity()
		{
			return MBAPI.IMBMission.GetVelocityOfMissile(this._mission.Pointer, this.Index);
		}

		// Token: 0x06001C05 RID: 7173 RVA: 0x0006125D File Offset: 0x0005F45D
		public void SetVelocity(in Vec3 velocity)
		{
			MBAPI.IMBMission.SetVelocityOfMissile(this._mission.Pointer, this.Index, velocity);
		}

		// Token: 0x06001C06 RID: 7174 RVA: 0x0006127B File Offset: 0x0005F47B
		public bool GetHasRigidBody()
		{
			return MBAPI.IMBMission.GetMissileHasRigidBody(this._mission.Pointer, this.Index);
		}

		// Token: 0x04000928 RID: 2344
		private readonly Mission _mission;
	}
}
