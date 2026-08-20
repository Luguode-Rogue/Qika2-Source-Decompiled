using System;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;
using TaleWorlds.Engine;

namespace ManagedCallbacks
{
	// Token: 0x0200002E RID: 46
	internal class ScriptingInterfaceOfITime : ITime
	{
		// Token: 0x0600062F RID: 1583 RVA: 0x0001A05F File Offset: 0x0001825F
		public float GetApplicationTime()
		{
			return ScriptingInterfaceOfITime.call_GetApplicationTimeDelegate();
		}

		// Token: 0x0400057E RID: 1406
		private static readonly Encoding _utf8 = Encoding.UTF8;

		// Token: 0x0400057F RID: 1407
		public static ScriptingInterfaceOfITime.GetApplicationTimeDelegate call_GetApplicationTimeDelegate;

		// Token: 0x020005DF RID: 1503
		// (Invoke) Token: 0x06001D9D RID: 7581
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		[SuppressUnmanagedCodeSecurity]
		[MonoNativeFunctionWrapper]
		public delegate float GetApplicationTimeDelegate();
	}
}
