using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using TaleWorlds.DotNet;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020002E4 RID: 740
	[EngineStruct("Navigation_data", false, null)]
	[Serializable]
	public struct NavigationData
	{
		// Token: 0x06002B10 RID: 11024 RVA: 0x000A6388 File Offset: 0x000A4588
		public NavigationData(Vec3 startPoint, Vec3 endPoint, float agentRadius)
		{
			this.Points = new Vec2[1024];
			this.StartPoint = startPoint;
			this.EndPoint = endPoint;
			this.Points[0] = startPoint.AsVec2;
			this.Points[1] = endPoint.AsVec2;
			this.PointSize = 2;
			this.AgentRadius = agentRadius;
		}

		// Token: 0x06002B11 RID: 11025 RVA: 0x000A63E8 File Offset: 0x000A45E8
		[Conditional("DEBUG")]
		public void TickDebug()
		{
			for (int i = 0; i < this.PointSize - 1; i++)
			{
			}
		}

		// Token: 0x04001062 RID: 4194
		private const int MaxPathSize = 1024;

		// Token: 0x04001063 RID: 4195
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 1024)]
		public Vec2[] Points;

		// Token: 0x04001064 RID: 4196
		public Vec3 StartPoint;

		// Token: 0x04001065 RID: 4197
		public Vec3 EndPoint;

		// Token: 0x04001066 RID: 4198
		public readonly int PointSize;

		// Token: 0x04001067 RID: 4199
		public readonly float AgentRadius;
	}
}
