using System;
using System.Diagnostics;
using TaleWorlds.DotNet;

namespace TaleWorlds.Engine
{
	// Token: 0x0200007E RID: 126
	[EngineClass("rglResource")]
	public abstract class Resource : NativeObject
	{
		// Token: 0x1700007D RID: 125
		// (get) Token: 0x06000AC3 RID: 2755 RVA: 0x0000B1F6 File Offset: 0x000093F6
		public bool IsValid
		{
			get
			{
				return base.Pointer != UIntPtr.Zero;
			}
		}

		// Token: 0x06000AC4 RID: 2756 RVA: 0x0000B208 File Offset: 0x00009408
		protected Resource()
		{
		}

		// Token: 0x06000AC5 RID: 2757 RVA: 0x0000B210 File Offset: 0x00009410
		internal Resource(UIntPtr pointer)
		{
			base.Construct(pointer);
		}

		// Token: 0x06000AC6 RID: 2758 RVA: 0x0000B21F File Offset: 0x0000941F
		[Conditional("_RGL_KEEP_ASSERTS")]
		protected void CheckResourceParameter(Resource param, string paramName = "")
		{
			if (param == null)
			{
				throw new NullReferenceException(paramName);
			}
			if (!param.IsValid)
			{
				throw new ArgumentException(paramName);
			}
		}
	}
}
