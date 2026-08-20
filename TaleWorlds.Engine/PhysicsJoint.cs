using System;

namespace TaleWorlds.Engine
{
	// Token: 0x02000076 RID: 118
	public sealed class PhysicsJoint
	{
		// Token: 0x17000076 RID: 118
		// (get) Token: 0x06000AA1 RID: 2721 RVA: 0x0000AEB0 File Offset: 0x000090B0
		internal UIntPtr Pointer
		{
			get
			{
				return this._pointer;
			}
		}

		// Token: 0x06000AA2 RID: 2722 RVA: 0x0000AEB8 File Offset: 0x000090B8
		internal PhysicsJoint(UIntPtr ptr)
		{
			this._pointer = ptr;
		}

		// Token: 0x04000164 RID: 356
		private readonly UIntPtr _pointer;
	}
}
