using System;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;
using TaleWorlds.DotNet;
using TaleWorlds.Engine;

namespace ManagedCallbacks
{
	// Token: 0x0200002A RID: 42
	internal class ScriptingInterfaceOfITableauView : ITableauView
	{
		// Token: 0x060005FA RID: 1530 RVA: 0x00019668 File Offset: 0x00017868
		public TableauView CreateTableauView(string viewName)
		{
			byte[] array = null;
			if (viewName != null)
			{
				int byteCount = ScriptingInterfaceOfITableauView._utf8.GetByteCount(viewName);
				array = ((byteCount < 1024) ? CallbackStringBufferManager.StringBuffer0 : new byte[byteCount + 1]);
				ScriptingInterfaceOfITableauView._utf8.GetBytes(viewName, 0, viewName.Length, array, 0);
				array[byteCount] = 0;
			}
			NativeObjectPointer nativeObjectPointer = ScriptingInterfaceOfITableauView.call_CreateTableauViewDelegate(array);
			TableauView result = null;
			if (nativeObjectPointer.Pointer != UIntPtr.Zero)
			{
				result = new TableauView(nativeObjectPointer.Pointer);
				LibraryApplicationInterface.IManaged.DecreaseReferenceCount(nativeObjectPointer.Pointer);
			}
			return result;
		}

		// Token: 0x060005FB RID: 1531 RVA: 0x000196F4 File Offset: 0x000178F4
		public void SetContinousRendering(UIntPtr pointer, bool value)
		{
			ScriptingInterfaceOfITableauView.call_SetContinousRenderingDelegate(pointer, value);
		}

		// Token: 0x060005FC RID: 1532 RVA: 0x00019702 File Offset: 0x00017902
		public void SetDeleteAfterRendering(UIntPtr pointer, bool value)
		{
			ScriptingInterfaceOfITableauView.call_SetDeleteAfterRenderingDelegate(pointer, value);
		}

		// Token: 0x060005FD RID: 1533 RVA: 0x00019710 File Offset: 0x00017910
		public void SetDoNotRenderThisFrame(UIntPtr pointer, bool value)
		{
			ScriptingInterfaceOfITableauView.call_SetDoNotRenderThisFrameDelegate(pointer, value);
		}

		// Token: 0x060005FE RID: 1534 RVA: 0x0001971E File Offset: 0x0001791E
		public void SetSortingEnabled(UIntPtr pointer, bool value)
		{
			ScriptingInterfaceOfITableauView.call_SetSortingEnabledDelegate(pointer, value);
		}

		// Token: 0x0400054D RID: 1357
		private static readonly Encoding _utf8 = Encoding.UTF8;

		// Token: 0x0400054E RID: 1358
		public static ScriptingInterfaceOfITableauView.CreateTableauViewDelegate call_CreateTableauViewDelegate;

		// Token: 0x0400054F RID: 1359
		public static ScriptingInterfaceOfITableauView.SetContinousRenderingDelegate call_SetContinousRenderingDelegate;

		// Token: 0x04000550 RID: 1360
		public static ScriptingInterfaceOfITableauView.SetDeleteAfterRenderingDelegate call_SetDeleteAfterRenderingDelegate;

		// Token: 0x04000551 RID: 1361
		public static ScriptingInterfaceOfITableauView.SetDoNotRenderThisFrameDelegate call_SetDoNotRenderThisFrameDelegate;

		// Token: 0x04000552 RID: 1362
		public static ScriptingInterfaceOfITableauView.SetSortingEnabledDelegate call_SetSortingEnabledDelegate;

		// Token: 0x020005B2 RID: 1458
		// (Invoke) Token: 0x06001CE9 RID: 7401
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		[SuppressUnmanagedCodeSecurity]
		[MonoNativeFunctionWrapper]
		public delegate NativeObjectPointer CreateTableauViewDelegate(byte[] viewName);

		// Token: 0x020005B3 RID: 1459
		// (Invoke) Token: 0x06001CED RID: 7405
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		[SuppressUnmanagedCodeSecurity]
		[MonoNativeFunctionWrapper]
		public delegate void SetContinousRenderingDelegate(UIntPtr pointer, [MarshalAs(UnmanagedType.U1)] bool value);

		// Token: 0x020005B4 RID: 1460
		// (Invoke) Token: 0x06001CF1 RID: 7409
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		[SuppressUnmanagedCodeSecurity]
		[MonoNativeFunctionWrapper]
		public delegate void SetDeleteAfterRenderingDelegate(UIntPtr pointer, [MarshalAs(UnmanagedType.U1)] bool value);

		// Token: 0x020005B5 RID: 1461
		// (Invoke) Token: 0x06001CF5 RID: 7413
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		[SuppressUnmanagedCodeSecurity]
		[MonoNativeFunctionWrapper]
		public delegate void SetDoNotRenderThisFrameDelegate(UIntPtr pointer, [MarshalAs(UnmanagedType.U1)] bool value);

		// Token: 0x020005B6 RID: 1462
		// (Invoke) Token: 0x06001CF9 RID: 7417
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		[SuppressUnmanagedCodeSecurity]
		[MonoNativeFunctionWrapper]
		public delegate void SetSortingEnabledDelegate(UIntPtr pointer, [MarshalAs(UnmanagedType.U1)] bool value);
	}
}
