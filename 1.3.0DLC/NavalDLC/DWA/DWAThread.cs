using System;
using TaleWorlds.Library;

namespace NavalDLC.DWA
{
	// Token: 0x02000155 RID: 341
	public class DWAThread
	{
		// Token: 0x170003CA RID: 970
		// (get) Token: 0x0600167B RID: 5755 RVA: 0x0009C1EA File Offset: 0x0009A3EA
		// (set) Token: 0x0600167C RID: 5756 RVA: 0x0009C1F2 File Offset: 0x0009A3F2
		public int Index { get; private set; }

		// Token: 0x170003CB RID: 971
		// (get) Token: 0x0600167D RID: 5757 RVA: 0x0009C1FB File Offset: 0x0009A3FB
		// (set) Token: 0x0600167E RID: 5758 RVA: 0x0009C203 File Offset: 0x0009A403
		public float DV { get; private set; }

		// Token: 0x170003CC RID: 972
		// (get) Token: 0x0600167F RID: 5759 RVA: 0x0009C20C File Offset: 0x0009A40C
		// (set) Token: 0x06001680 RID: 5760 RVA: 0x0009C214 File Offset: 0x0009A414
		public float DOmega { get; private set; }

		// Token: 0x170003CD RID: 973
		// (get) Token: 0x06001681 RID: 5761 RVA: 0x0009C21D File Offset: 0x0009A41D
		// (set) Token: 0x06001682 RID: 5762 RVA: 0x0009C225 File Offset: 0x0009A425
		public DWAAgent Owner { get; private set; }

		// Token: 0x170003CE RID: 974
		// (get) Token: 0x06001683 RID: 5763 RVA: 0x0009C22E File Offset: 0x0009A42E
		// (set) Token: 0x06001684 RID: 5764 RVA: 0x0009C236 File Offset: 0x0009A436
		public float DT { get; private set; }

		// Token: 0x170003CF RID: 975
		// (get) Token: 0x06001685 RID: 5765 RVA: 0x0009C23F File Offset: 0x0009A43F
		// (set) Token: 0x06001686 RID: 5766 RVA: 0x0009C247 File Offset: 0x0009A447
		public int TimeSamples { get; private set; }

		// Token: 0x170003D0 RID: 976
		// (get) Token: 0x06001687 RID: 5767 RVA: 0x0009C250 File Offset: 0x0009A450
		// (set) Token: 0x06001688 RID: 5768 RVA: 0x0009C258 File Offset: 0x0009A458
		public float Cost { get; private set; }

		// Token: 0x170003D1 RID: 977
		// (get) Token: 0x06001689 RID: 5769 RVA: 0x0009C261 File Offset: 0x0009A461
		// (set) Token: 0x0600168A RID: 5770 RVA: 0x0009C269 File Offset: 0x0009A469
		public bool HasCollision { get; private set; }

		// Token: 0x170003D2 RID: 978
		// (get) Token: 0x0600168B RID: 5771 RVA: 0x0009C272 File Offset: 0x0009A472
		// (set) Token: 0x0600168C RID: 5772 RVA: 0x0009C27A File Offset: 0x0009A47A
		public int CollisionSampleIndex { get; private set; }

		// Token: 0x170003D3 RID: 979
		// (get) Token: 0x0600168D RID: 5773 RVA: 0x0009C283 File Offset: 0x0009A483
		// (set) Token: 0x0600168E RID: 5774 RVA: 0x0009C28B File Offset: 0x0009A48B
		public DWAAgent CollidedAgent { get; private set; }

		// Token: 0x170003D4 RID: 980
		// (get) Token: 0x0600168F RID: 5775 RVA: 0x0009C294 File Offset: 0x0009A494
		// (set) Token: 0x06001690 RID: 5776 RVA: 0x0009C29C File Offset: 0x0009A49C
		public DWAObstacleVertex CollidedObstacle { get; private set; }

		// Token: 0x170003D5 RID: 981
		// (get) Token: 0x06001691 RID: 5777 RVA: 0x0009C2A5 File Offset: 0x0009A4A5
		// (set) Token: 0x06001692 RID: 5778 RVA: 0x0009C2AD File Offset: 0x0009A4AD
		public bool IsFinished { get; private set; }

		// Token: 0x06001693 RID: 5779 RVA: 0x0009C2B8 File Offset: 0x0009A4B8
		public DWAThread(int index)
		{
			this.Index = index;
			this.Owner = null;
			this.DV = 0f;
			this.DOmega = 0f;
			this.DT = 0f;
			this.TimeSamples = 0;
			this.ClearAux();
		}

		// Token: 0x06001694 RID: 5780 RVA: 0x0009C314 File Offset: 0x0009A514
		public void Initialize(DWAAgent owner, float dV, float dOmega, float dt, int timeSamples)
		{
			this.Owner = owner;
			this.DV = dV;
			this.DOmega = dOmega;
			this.DT = dt;
			this.TimeSamples = timeSamples;
			this.ClearAux();
		}

		// Token: 0x06001695 RID: 5781 RVA: 0x0009C341 File Offset: 0x0009A541
		internal void Clear()
		{
			this.Owner = null;
			this.DV = 0f;
			this.DOmega = 0f;
			this.DT = 0f;
			this.TimeSamples = 0;
			this.ClearAux();
		}

		// Token: 0x06001696 RID: 5782 RVA: 0x0009C378 File Offset: 0x0009A578
		public unsafe void Run()
		{
			DWAAgentState dwaagentState = *this.Owner.State;
			dwaagentState.LinearAcceleration = this.DV;
			dwaagentState.AngularAcceleration = this.DOmega;
			DWAAgentState dwaagentState2 = default(DWAAgentState);
			bool flag = false;
			DWAAgent dwaagent = null;
			DWAObstacleVertex dwaobstacleVertex = null;
			float num = 0f;
			float num2 = 0f;
			float num3 = 0f;
			float num4 = 0f;
			for (int i = 0; i < this.TimeSamples; i++)
			{
				this.Owner.IntegrateState(dwaagentState, this.DT, ref dwaagentState2);
				bool flag2;
				DWAAgent dwaagent2;
				DWAObstacleVertex dwaobstacleVertex2;
				float num5;
				float num6;
				float b;
				this.Owner.EvaluateState(dwaagentState2, i, out flag2, out dwaagent2, out dwaobstacleVertex2, out num5, out num6, out b, this._tempObstaclePoly);
				if (flag2)
				{
					num4 += this.DT;
					num3 = MathF.Max(num3, b);
					if (!flag)
					{
						flag = true;
						dwaagent = dwaagent2;
						dwaobstacleVertex = dwaobstacleVertex2;
					}
				}
				num2 += num6;
				num += num5;
				dwaagentState = dwaagentState2;
			}
			float num7 = 0.5f;
			float num8 = 1.5f;
			float num9 = (float)this.TimeSamples * this.DT;
			float num10 = num3;
			DWAAgentState dwaagentState3 = *this.Owner.State;
			float num11 = MathF.Clamp(num10 / dwaagentState3.MaxExtent, 0f, 1f);
			float num12 = MathF.Clamp(num4 / num9, 0f, 1f);
			float num13 = num11 * num8;
			float num14 = num12 * num7;
			float num15 = (1f + num14 + num13 * num13) * num2;
			this.Cost = (num + num15) / (float)this.TimeSamples;
			this.HasCollision = flag;
			if (flag && dwaagent != null)
			{
				this.CollidedAgent = dwaagent;
			}
			if (flag && dwaobstacleVertex != null)
			{
				this.CollidedObstacle = dwaobstacleVertex;
			}
			this.IsFinished = true;
		}

		// Token: 0x06001697 RID: 5783 RVA: 0x0009C517 File Offset: 0x0009A717
		private void ClearAux()
		{
			this.IsFinished = false;
			this.Cost = 0f;
			this.HasCollision = false;
			this.CollisionSampleIndex = -1;
			this.CollidedAgent = null;
			this.CollidedObstacle = null;
		}

		// Token: 0x04000BC8 RID: 3016
		private Vec2[] _tempObstaclePoly = new Vec2[32];
	}
}
