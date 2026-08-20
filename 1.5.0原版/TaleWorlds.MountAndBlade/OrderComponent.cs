using System;
using System.Diagnostics;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000158 RID: 344
	public abstract class OrderComponent
	{
		// Token: 0x06001231 RID: 4657 RVA: 0x000396B4 File Offset: 0x000378B4
		public Vec2 GetDirection(Formation f)
		{
			Vec2 vec = this.Direction(f);
			if (f.IsAIControlled && vec.DotProduct(this._previousDirection) > 0.87f)
			{
				vec = this._previousDirection;
			}
			else
			{
				this._previousDirection = vec;
			}
			return vec;
		}

		// Token: 0x06001232 RID: 4658 RVA: 0x000396FB File Offset: 0x000378FB
		protected void CopyPositionAndDirectionFrom(OrderComponent order)
		{
			this.Position = order.Position;
			this.Direction = order.Direction;
		}

		// Token: 0x06001233 RID: 4659 RVA: 0x00039715 File Offset: 0x00037915
		protected OrderComponent(float tickTimerDuration = 0.5f)
		{
			this._tickTimer = new Timer(Mission.Current.CurrentTime, tickTimerDuration, true);
		}

		// Token: 0x170003E9 RID: 1001
		// (get) Token: 0x06001234 RID: 4660
		public abstract OrderType OrderType { get; }

		// Token: 0x06001235 RID: 4661 RVA: 0x0003973F File Offset: 0x0003793F
		internal bool Tick(Formation formation)
		{
			bool flag = this._tickTimer.Check(Mission.Current.CurrentTime);
			if (flag)
			{
				this.TickOccasionally(formation, this._tickTimer.PreviousDeltaTime);
			}
			return flag;
		}

		// Token: 0x06001236 RID: 4662 RVA: 0x0003976B File Offset: 0x0003796B
		[Conditional("DEBUG")]
		protected virtual void TickDebug(Formation formation)
		{
		}

		// Token: 0x06001237 RID: 4663 RVA: 0x0003976D File Offset: 0x0003796D
		protected internal virtual void TickOccasionally(Formation formation, float dt)
		{
		}

		// Token: 0x06001238 RID: 4664 RVA: 0x0003976F File Offset: 0x0003796F
		protected internal virtual void OnApply(Formation formation)
		{
		}

		// Token: 0x06001239 RID: 4665 RVA: 0x00039771 File Offset: 0x00037971
		protected internal virtual void OnCancel(Formation formation)
		{
		}

		// Token: 0x0600123A RID: 4666 RVA: 0x00039773 File Offset: 0x00037973
		protected internal virtual void OnUnitJoinOrLeave(Agent unit, bool isJoining)
		{
		}

		// Token: 0x0600123B RID: 4667 RVA: 0x00039775 File Offset: 0x00037975
		protected internal virtual bool IsApplicable(Formation formation)
		{
			return true;
		}

		// Token: 0x170003EA RID: 1002
		// (get) Token: 0x0600123C RID: 4668 RVA: 0x00039778 File Offset: 0x00037978
		protected internal virtual bool CanStack
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170003EB RID: 1003
		// (get) Token: 0x0600123D RID: 4669 RVA: 0x0003977B File Offset: 0x0003797B
		protected internal virtual bool CancelsPreviousDirectionOrder
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170003EC RID: 1004
		// (get) Token: 0x0600123E RID: 4670 RVA: 0x0003977E File Offset: 0x0003797E
		protected internal virtual bool CancelsPreviousArrangementOrder
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600123F RID: 4671 RVA: 0x00039781 File Offset: 0x00037981
		protected internal virtual MovementOrder GetSubstituteOrder(Formation formation)
		{
			return MovementOrder.MovementOrderCharge;
		}

		// Token: 0x06001240 RID: 4672 RVA: 0x00039788 File Offset: 0x00037988
		protected internal virtual void OnArrangementChanged(Formation formation)
		{
		}

		// Token: 0x04000472 RID: 1138
		private readonly Timer _tickTimer;

		// Token: 0x04000473 RID: 1139
		protected Func<Formation, Vec3> Position;

		// Token: 0x04000474 RID: 1140
		protected Func<Formation, Vec2> Direction;

		// Token: 0x04000475 RID: 1141
		private Vec2 _previousDirection = Vec2.Invalid;
	}
}
