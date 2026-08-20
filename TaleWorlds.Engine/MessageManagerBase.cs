using System;
using TaleWorlds.DotNet;

namespace TaleWorlds.Engine
{
	// Token: 0x0200006A RID: 106
	public abstract class MessageManagerBase : DotNetObject
	{
		// Token: 0x060009F1 RID: 2545
		[EngineCallback(null, false)]
		protected internal abstract void PostWarningLine(string text);

		// Token: 0x060009F2 RID: 2546
		[EngineCallback(null, false)]
		protected internal abstract void PostSuccessLine(string text);

		// Token: 0x060009F3 RID: 2547
		[EngineCallback(null, false)]
		protected internal abstract void PostMessageLineFormatted(string text, uint color);

		// Token: 0x060009F4 RID: 2548
		[EngineCallback(null, false)]
		protected internal abstract void PostMessageLine(string text, uint color);
	}
}
