using System;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace TaleWorlds.Library
{
	// Token: 0x02000073 RID: 115
	public class NavigationPath : ISerializable
	{
		// Token: 0x17000064 RID: 100
		// (get) Token: 0x0600041B RID: 1051 RVA: 0x0000E852 File Offset: 0x0000CA52
		// (set) Token: 0x0600041C RID: 1052 RVA: 0x0000E85A File Offset: 0x0000CA5A
		public Vec2[] PathPoints { get; private set; }

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x0600041D RID: 1053 RVA: 0x0000E863 File Offset: 0x0000CA63
		// (set) Token: 0x0600041E RID: 1054 RVA: 0x0000E86B File Offset: 0x0000CA6B
		[CachedData]
		public int Size { get; set; }

		// Token: 0x0600041F RID: 1055 RVA: 0x0000E874 File Offset: 0x0000CA74
		public NavigationPath()
		{
			this.PathPoints = new Vec2[128];
		}

		// Token: 0x06000420 RID: 1056 RVA: 0x0000E88C File Offset: 0x0000CA8C
		protected NavigationPath(SerializationInfo info, StreamingContext context)
		{
			this.PathPoints = new Vec2[128];
			this.Size = info.GetInt32("s");
			for (int i = 0; i < this.Size; i++)
			{
				float single = info.GetSingle("x" + i);
				float single2 = info.GetSingle("y" + i);
				this.PathPoints[i] = new Vec2(single, single2);
			}
		}

		// Token: 0x06000421 RID: 1057 RVA: 0x0000E914 File Offset: 0x0000CB14
		[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
		public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.AddValue("s", this.Size);
			for (int i = 0; i < this.Size; i++)
			{
				info.AddValue("x" + i, this.PathPoints[i].x);
				info.AddValue("y" + i, this.PathPoints[i].y);
			}
		}

		// Token: 0x17000066 RID: 102
		public Vec2 this[int i]
		{
			get
			{
				return this.PathPoints[i];
			}
		}

		// Token: 0x06000423 RID: 1059 RVA: 0x0000E99F File Offset: 0x0000CB9F
		public void OverridePathPointAtIndex(int index, in Vec2 newValue)
		{
			this.PathPoints[index] = newValue;
		}

		// Token: 0x04000148 RID: 328
		private const int PathSize = 128;
	}
}
