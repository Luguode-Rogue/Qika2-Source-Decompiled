using System;
using System.Diagnostics;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200014E RID: 334
	public class MovementPath
	{
		// Token: 0x170003D4 RID: 980
		// (get) Token: 0x0600115E RID: 4446 RVA: 0x00032419 File Offset: 0x00030619
		private int LineCount
		{
			get
			{
				return this._navigationData.PointSize - 1;
			}
		}

		// Token: 0x170003D5 RID: 981
		// (get) Token: 0x0600115F RID: 4447 RVA: 0x00032428 File Offset: 0x00030628
		public Vec2 InitialDirection { get; }

		// Token: 0x170003D6 RID: 982
		// (get) Token: 0x06001160 RID: 4448 RVA: 0x00032430 File Offset: 0x00030630
		public Vec2 FinalDirection { get; }

		// Token: 0x170003D7 RID: 983
		// (get) Token: 0x06001161 RID: 4449 RVA: 0x00032438 File Offset: 0x00030638
		public Vec3 Destination
		{
			get
			{
				return this._navigationData.EndPoint;
			}
		}

		// Token: 0x06001162 RID: 4450 RVA: 0x00032445 File Offset: 0x00030645
		public MovementPath(NavigationData navigationData, Vec2 initialDirection, Vec2 finalDirection)
		{
			this._navigationData = navigationData;
			this.InitialDirection = initialDirection;
			this.FinalDirection = finalDirection;
		}

		// Token: 0x06001163 RID: 4451 RVA: 0x00032462 File Offset: 0x00030662
		public MovementPath(Vec3 currentPosition, Vec3 orderPosition, float agentRadius, Vec2 previousDirection, Vec2 finalDirection) : this(new NavigationData(currentPosition, orderPosition, agentRadius), previousDirection, finalDirection)
		{
		}

		// Token: 0x06001164 RID: 4452 RVA: 0x00032478 File Offset: 0x00030678
		private void UpdateLineLengths()
		{
			if (this._lineLengthAccumulations == null)
			{
				this._lineLengthAccumulations = new float[this.LineCount];
				for (int i = 0; i < this.LineCount; i++)
				{
					this._lineLengthAccumulations[i] = (this._navigationData.Points[i + 1] - this._navigationData.Points[i]).Length;
					if (i > 0)
					{
						this._lineLengthAccumulations[i] += this._lineLengthAccumulations[i - 1];
					}
				}
			}
		}

		// Token: 0x06001165 RID: 4453 RVA: 0x00032508 File Offset: 0x00030708
		private float GetPathProggress(Vec2 point, int lineIndex)
		{
			this.UpdateLineLengths();
			float num = this._lineLengthAccumulations[this.LineCount - 1];
			if (num == 0f)
			{
				return 1f;
			}
			return (((lineIndex > 0) ? this._lineLengthAccumulations[lineIndex - 1] : 0f) + (point - this._navigationData.Points[lineIndex]).Length) / num;
		}

		// Token: 0x06001166 RID: 4454 RVA: 0x00032570 File Offset: 0x00030770
		private void GetClosestPointTo(Vec2 point, out Vec2 closest, out int lineIndex)
		{
			closest = Vec2.Invalid;
			lineIndex = -1;
			float num = float.MaxValue;
			for (int i = 0; i < this.LineCount; i++)
			{
				Vec2 closestPointOnLineSegmentToPoint = MBMath.GetClosestPointOnLineSegmentToPoint(this._navigationData.Points[i], this._navigationData.Points[i + 1], point);
				float num2 = closestPointOnLineSegmentToPoint.DistanceSquared(point);
				if (num2 < num)
				{
					num = num2;
					closest = closestPointOnLineSegmentToPoint;
					lineIndex = i;
				}
			}
		}

		// Token: 0x06001167 RID: 4455 RVA: 0x000325E8 File Offset: 0x000307E8
		[Conditional("DEBUG")]
		public void TickDebug(Vec2 position)
		{
			Vec2 point;
			int lineIndex;
			this.GetClosestPointTo(position, out point, out lineIndex);
			float pathProggress = this.GetPathProggress(point, lineIndex);
			Vec2.Slerp(this.InitialDirection, this.FinalDirection, pathProggress).Normalize();
		}

		// Token: 0x04000405 RID: 1029
		private float[] _lineLengthAccumulations;

		// Token: 0x04000406 RID: 1030
		private NavigationData _navigationData;
	}
}
