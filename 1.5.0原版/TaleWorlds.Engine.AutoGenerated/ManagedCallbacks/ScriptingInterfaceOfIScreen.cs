using System;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace ManagedCallbacks
{
	// Token: 0x02000024 RID: 36
	internal class ScriptingInterfaceOfIScreen : IScreen
	{
		// Token: 0x06000563 RID: 1379 RVA: 0x000180E1 File Offset: 0x000162E1
		public float GetAspectRatio()
		{
			return ScriptingInterfaceOfIScreen.call_GetAspectRatioDelegate();
		}

		// Token: 0x06000564 RID: 1380 RVA: 0x000180ED File Offset: 0x000162ED
		public float GetDesktopHeight()
		{
			return ScriptingInterfaceOfIScreen.call_GetDesktopHeightDelegate();
		}

		// Token: 0x06000565 RID: 1381 RVA: 0x000180F9 File Offset: 0x000162F9
		public float GetDesktopWidth()
		{
			return ScriptingInterfaceOfIScreen.call_GetDesktopWidthDelegate();
		}

		// Token: 0x06000566 RID: 1382 RVA: 0x00018105 File Offset: 0x00016305
		public bool GetMouseVisible()
		{
			return ScriptingInterfaceOfIScreen.call_GetMouseVisibleDelegate();
		}

		// Token: 0x06000567 RID: 1383 RVA: 0x00018111 File Offset: 0x00016311
		public float GetRealScreenResolutionHeight()
		{
			return ScriptingInterfaceOfIScreen.call_GetRealScreenResolutionHeightDelegate();
		}

		// Token: 0x06000568 RID: 1384 RVA: 0x0001811D File Offset: 0x0001631D
		public float GetRealScreenResolutionWidth()
		{
			return ScriptingInterfaceOfIScreen.call_GetRealScreenResolutionWidthDelegate();
		}

		// Token: 0x06000569 RID: 1385 RVA: 0x00018129 File Offset: 0x00016329
		public Vec2 GetUsableAreaPercentages()
		{
			return ScriptingInterfaceOfIScreen.call_GetUsableAreaPercentagesDelegate();
		}

		// Token: 0x0600056A RID: 1386 RVA: 0x00018135 File Offset: 0x00016335
		public bool IsEnterButtonCross()
		{
			return ScriptingInterfaceOfIScreen.call_IsEnterButtonCrossDelegate();
		}

		// Token: 0x0600056B RID: 1387 RVA: 0x00018141 File Offset: 0x00016341
		public void SetMouseVisible(bool value)
		{
			ScriptingInterfaceOfIScreen.call_SetMouseVisibleDelegate(value);
		}

		// Token: 0x040004BC RID: 1212
		private static readonly Encoding _utf8 = Encoding.UTF8;

		// Token: 0x040004BD RID: 1213
		public static ScriptingInterfaceOfIScreen.GetAspectRatioDelegate call_GetAspectRatioDelegate;

		// Token: 0x040004BE RID: 1214
		public static ScriptingInterfaceOfIScreen.GetDesktopHeightDelegate call_GetDesktopHeightDelegate;

		// Token: 0x040004BF RID: 1215
		public static ScriptingInterfaceOfIScreen.GetDesktopWidthDelegate call_GetDesktopWidthDelegate;

		// Token: 0x040004C0 RID: 1216
		public static ScriptingInterfaceOfIScreen.GetMouseVisibleDelegate call_GetMouseVisibleDelegate;

		// Token: 0x040004C1 RID: 1217
		public static ScriptingInterfaceOfIScreen.GetRealScreenResolutionHeightDelegate call_GetRealScreenResolutionHeightDelegate;

		// Token: 0x040004C2 RID: 1218
		public static ScriptingInterfaceOfIScreen.GetRealScreenResolutionWidthDelegate call_GetRealScreenResolutionWidthDelegate;

		// Token: 0x040004C3 RID: 1219
		public static ScriptingInterfaceOfIScreen.GetUsableAreaPercentagesDelegate call_GetUsableAreaPercentagesDelegate;

		// Token: 0x040004C4 RID: 1220
		public static ScriptingInterfaceOfIScreen.IsEnterButtonCrossDelegate call_IsEnterButtonCrossDelegate;

		// Token: 0x040004C5 RID: 1221
		public static ScriptingInterfaceOfIScreen.SetMouseVisibleDelegate call_SetMouseVisibleDelegate;

		// Token: 0x02000527 RID: 1319
		// (Invoke) Token: 0x06001ABD RID: 6845
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		[SuppressUnmanagedCodeSecurity]
		[MonoNativeFunctionWrapper]
		public delegate float GetAspectRatioDelegate();

		// Token: 0x02000528 RID: 1320
		// (Invoke) Token: 0x06001AC1 RID: 6849
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		[SuppressUnmanagedCodeSecurity]
		[MonoNativeFunctionWrapper]
		public delegate float GetDesktopHeightDelegate();

		// Token: 0x02000529 RID: 1321
		// (Invoke) Token: 0x06001AC5 RID: 6853
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		[SuppressUnmanagedCodeSecurity]
		[MonoNativeFunctionWrapper]
		public delegate float GetDesktopWidthDelegate();

		// Token: 0x0200052A RID: 1322
		// (Invoke) Token: 0x06001AC9 RID: 6857
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		[SuppressUnmanagedCodeSecurity]
		[MonoNativeFunctionWrapper]
		[return: MarshalAs(UnmanagedType.U1)]
		public delegate bool GetMouseVisibleDelegate();

		// Token: 0x0200052B RID: 1323
		// (Invoke) Token: 0x06001ACD RID: 6861
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		[SuppressUnmanagedCodeSecurity]
		[MonoNativeFunctionWrapper]
		public delegate float GetRealScreenResolutionHeightDelegate();

		// Token: 0x0200052C RID: 1324
		// (Invoke) Token: 0x06001AD1 RID: 6865
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		[SuppressUnmanagedCodeSecurity]
		[MonoNativeFunctionWrapper]
		public delegate float GetRealScreenResolutionWidthDelegate();

		// Token: 0x0200052D RID: 1325
		// (Invoke) Token: 0x06001AD5 RID: 6869
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		[SuppressUnmanagedCodeSecurity]
		[MonoNativeFunctionWrapper]
		public delegate Vec2 GetUsableAreaPercentagesDelegate();

		// Token: 0x0200052E RID: 1326
		// (Invoke) Token: 0x06001AD9 RID: 6873
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		[SuppressUnmanagedCodeSecurity]
		[MonoNativeFunctionWrapper]
		[return: MarshalAs(UnmanagedType.U1)]
		public delegate bool IsEnterButtonCrossDelegate();

		// Token: 0x0200052F RID: 1327
		// (Invoke) Token: 0x06001ADD RID: 6877
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		[SuppressUnmanagedCodeSecurity]
		[MonoNativeFunctionWrapper]
		public delegate void SetMouseVisibleDelegate([MarshalAs(UnmanagedType.U1)] bool value);
	}
}
