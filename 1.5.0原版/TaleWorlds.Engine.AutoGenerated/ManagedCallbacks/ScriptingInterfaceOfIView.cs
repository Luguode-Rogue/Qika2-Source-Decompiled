using System;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;
using TaleWorlds.DotNet;
using TaleWorlds.Engine;

namespace ManagedCallbacks
{
	// Token: 0x02000032 RID: 50
	internal class ScriptingInterfaceOfIView : IView
	{
		// Token: 0x060006DF RID: 1759 RVA: 0x0001BEA7 File Offset: 0x0001A0A7
		public void SetAutoDepthTargetCreation(UIntPtr ptr, bool value)
		{
			ScriptingInterfaceOfIView.call_SetAutoDepthTargetCreationDelegate(ptr, value);
		}

		// Token: 0x060006E0 RID: 1760 RVA: 0x0001BEB5 File Offset: 0x0001A0B5
		public void SetClearColor(UIntPtr ptr, uint rgba)
		{
			ScriptingInterfaceOfIView.call_SetClearColorDelegate(ptr, rgba);
		}

		// Token: 0x060006E1 RID: 1761 RVA: 0x0001BEC3 File Offset: 0x0001A0C3
		public void SetDebugRenderFunctionality(UIntPtr ptr, bool value)
		{
			ScriptingInterfaceOfIView.call_SetDebugRenderFunctionalityDelegate(ptr, value);
		}

		// Token: 0x060006E2 RID: 1762 RVA: 0x0001BED1 File Offset: 0x0001A0D1
		public void SetDepthTarget(UIntPtr ptr, UIntPtr texture_ptr)
		{
			ScriptingInterfaceOfIView.call_SetDepthTargetDelegate(ptr, texture_ptr);
		}

		// Token: 0x060006E3 RID: 1763 RVA: 0x0001BEDF File Offset: 0x0001A0DF
		public void SetEnable(UIntPtr ptr, bool value)
		{
			ScriptingInterfaceOfIView.call_SetEnableDelegate(ptr, value);
		}

		// Token: 0x060006E4 RID: 1764 RVA: 0x0001BEF0 File Offset: 0x0001A0F0
		public void SetFileNameToSaveResult(UIntPtr ptr, string name)
		{
			byte[] array = null;
			if (name != null)
			{
				int byteCount = ScriptingInterfaceOfIView._utf8.GetByteCount(name);
				array = ((byteCount < 1024) ? CallbackStringBufferManager.StringBuffer0 : new byte[byteCount + 1]);
				ScriptingInterfaceOfIView._utf8.GetBytes(name, 0, name.Length, array, 0);
				array[byteCount] = 0;
			}
			ScriptingInterfaceOfIView.call_SetFileNameToSaveResultDelegate(ptr, array);
		}

		// Token: 0x060006E5 RID: 1765 RVA: 0x0001BF4C File Offset: 0x0001A14C
		public void SetFilePathToSaveResult(UIntPtr ptr, string name)
		{
			byte[] array = null;
			if (name != null)
			{
				int byteCount = ScriptingInterfaceOfIView._utf8.GetByteCount(name);
				array = ((byteCount < 1024) ? CallbackStringBufferManager.StringBuffer0 : new byte[byteCount + 1]);
				ScriptingInterfaceOfIView._utf8.GetBytes(name, 0, name.Length, array, 0);
				array[byteCount] = 0;
			}
			ScriptingInterfaceOfIView.call_SetFilePathToSaveResultDelegate(ptr, array);
		}

		// Token: 0x060006E6 RID: 1766 RVA: 0x0001BFA7 File Offset: 0x0001A1A7
		public void SetFileTypeToSave(UIntPtr ptr, int type)
		{
			ScriptingInterfaceOfIView.call_SetFileTypeToSaveDelegate(ptr, type);
		}

		// Token: 0x060006E7 RID: 1767 RVA: 0x0001BFB5 File Offset: 0x0001A1B5
		public void SetOffset(UIntPtr ptr, float x, float y)
		{
			ScriptingInterfaceOfIView.call_SetOffsetDelegate(ptr, x, y);
		}

		// Token: 0x060006E8 RID: 1768 RVA: 0x0001BFC4 File Offset: 0x0001A1C4
		public void SetRenderOnDemand(UIntPtr ptr, bool value)
		{
			ScriptingInterfaceOfIView.call_SetRenderOnDemandDelegate(ptr, value);
		}

		// Token: 0x060006E9 RID: 1769 RVA: 0x0001BFD2 File Offset: 0x0001A1D2
		public void SetRenderOption(UIntPtr ptr, int optionEnum, bool value)
		{
			ScriptingInterfaceOfIView.call_SetRenderOptionDelegate(ptr, optionEnum, value);
		}

		// Token: 0x060006EA RID: 1770 RVA: 0x0001BFE1 File Offset: 0x0001A1E1
		public void SetRenderOrder(UIntPtr ptr, int value)
		{
			ScriptingInterfaceOfIView.call_SetRenderOrderDelegate(ptr, value);
		}

		// Token: 0x060006EB RID: 1771 RVA: 0x0001BFEF File Offset: 0x0001A1EF
		public void SetRenderTarget(UIntPtr ptr, UIntPtr texture_ptr)
		{
			ScriptingInterfaceOfIView.call_SetRenderTargetDelegate(ptr, texture_ptr);
		}

		// Token: 0x060006EC RID: 1772 RVA: 0x0001BFFD File Offset: 0x0001A1FD
		public void SetSaveFinalResultToDisk(UIntPtr ptr, bool value)
		{
			ScriptingInterfaceOfIView.call_SetSaveFinalResultToDiskDelegate(ptr, value);
		}

		// Token: 0x060006ED RID: 1773 RVA: 0x0001C00B File Offset: 0x0001A20B
		public void SetScale(UIntPtr ptr, float x, float y)
		{
			ScriptingInterfaceOfIView.call_SetScaleDelegate(ptr, x, y);
		}

		// Token: 0x0400062A RID: 1578
		private static readonly Encoding _utf8 = Encoding.UTF8;

		// Token: 0x0400062B RID: 1579
		public static ScriptingInterfaceOfIView.SetAutoDepthTargetCreationDelegate call_SetAutoDepthTargetCreationDelegate;

		// Token: 0x0400062C RID: 1580
		public static ScriptingInterfaceOfIView.SetClearColorDelegate call_SetClearColorDelegate;

		// Token: 0x0400062D RID: 1581
		public static ScriptingInterfaceOfIView.SetDebugRenderFunctionalityDelegate call_SetDebugRenderFunctionalityDelegate;

		// Token: 0x0400062E RID: 1582
		public static ScriptingInterfaceOfIView.SetDepthTargetDelegate call_SetDepthTargetDelegate;

		// Token: 0x0400062F RID: 1583
		public static ScriptingInterfaceOfIView.SetEnableDelegate call_SetEnableDelegate;

		// Token: 0x04000630 RID: 1584
		public static ScriptingInterfaceOfIView.SetFileNameToSaveResultDelegate call_SetFileNameToSaveResultDelegate;

		// Token: 0x04000631 RID: 1585
		public static ScriptingInterfaceOfIView.SetFilePathToSaveResultDelegate call_SetFilePathToSaveResultDelegate;

		// Token: 0x04000632 RID: 1586
		public static ScriptingInterfaceOfIView.SetFileTypeToSaveDelegate call_SetFileTypeToSaveDelegate;

		// Token: 0x04000633 RID: 1587
		public static ScriptingInterfaceOfIView.SetOffsetDelegate call_SetOffsetDelegate;

		// Token: 0x04000634 RID: 1588
		public static ScriptingInterfaceOfIView.SetRenderOnDemandDelegate call_SetRenderOnDemandDelegate;

		// Token: 0x04000635 RID: 1589
		public static ScriptingInterfaceOfIView.SetRenderOptionDelegate call_SetRenderOptionDelegate;

		// Token: 0x04000636 RID: 1590
		public static ScriptingInterfaceOfIView.SetRenderOrderDelegate call_SetRenderOrderDelegate;

		// Token: 0x04000637 RID: 1591
		public static ScriptingInterfaceOfIView.SetRenderTargetDelegate call_SetRenderTargetDelegate;

		// Token: 0x04000638 RID: 1592
		public static ScriptingInterfaceOfIView.SetSaveFinalResultToDiskDelegate call_SetSaveFinalResultToDiskDelegate;

		// Token: 0x04000639 RID: 1593
		public static ScriptingInterfaceOfIView.SetScaleDelegate call_SetScaleDelegate;

		// Token: 0x02000687 RID: 1671
		// (Invoke) Token: 0x0600203D RID: 8253
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		[SuppressUnmanagedCodeSecurity]
		[MonoNativeFunctionWrapper]
		public delegate void SetAutoDepthTargetCreationDelegate(UIntPtr ptr, [MarshalAs(UnmanagedType.U1)] bool value);

		// Token: 0x02000688 RID: 1672
		// (Invoke) Token: 0x06002041 RID: 8257
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		[SuppressUnmanagedCodeSecurity]
		[MonoNativeFunctionWrapper]
		public delegate void SetClearColorDelegate(UIntPtr ptr, uint rgba);

		// Token: 0x02000689 RID: 1673
		// (Invoke) Token: 0x06002045 RID: 8261
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		[SuppressUnmanagedCodeSecurity]
		[MonoNativeFunctionWrapper]
		public delegate void SetDebugRenderFunctionalityDelegate(UIntPtr ptr, [MarshalAs(UnmanagedType.U1)] bool value);

		// Token: 0x0200068A RID: 1674
		// (Invoke) Token: 0x06002049 RID: 8265
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		[SuppressUnmanagedCodeSecurity]
		[MonoNativeFunctionWrapper]
		public delegate void SetDepthTargetDelegate(UIntPtr ptr, UIntPtr texture_ptr);

		// Token: 0x0200068B RID: 1675
		// (Invoke) Token: 0x0600204D RID: 8269
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		[SuppressUnmanagedCodeSecurity]
		[MonoNativeFunctionWrapper]
		public delegate void SetEnableDelegate(UIntPtr ptr, [MarshalAs(UnmanagedType.U1)] bool value);

		// Token: 0x0200068C RID: 1676
		// (Invoke) Token: 0x06002051 RID: 8273
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		[SuppressUnmanagedCodeSecurity]
		[MonoNativeFunctionWrapper]
		public delegate void SetFileNameToSaveResultDelegate(UIntPtr ptr, byte[] name);

		// Token: 0x0200068D RID: 1677
		// (Invoke) Token: 0x06002055 RID: 8277
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		[SuppressUnmanagedCodeSecurity]
		[MonoNativeFunctionWrapper]
		public delegate void SetFilePathToSaveResultDelegate(UIntPtr ptr, byte[] name);

		// Token: 0x0200068E RID: 1678
		// (Invoke) Token: 0x06002059 RID: 8281
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		[SuppressUnmanagedCodeSecurity]
		[MonoNativeFunctionWrapper]
		public delegate void SetFileTypeToSaveDelegate(UIntPtr ptr, int type);

		// Token: 0x0200068F RID: 1679
		// (Invoke) Token: 0x0600205D RID: 8285
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		[SuppressUnmanagedCodeSecurity]
		[MonoNativeFunctionWrapper]
		public delegate void SetOffsetDelegate(UIntPtr ptr, float x, float y);

		// Token: 0x02000690 RID: 1680
		// (Invoke) Token: 0x06002061 RID: 8289
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		[SuppressUnmanagedCodeSecurity]
		[MonoNativeFunctionWrapper]
		public delegate void SetRenderOnDemandDelegate(UIntPtr ptr, [MarshalAs(UnmanagedType.U1)] bool value);

		// Token: 0x02000691 RID: 1681
		// (Invoke) Token: 0x06002065 RID: 8293
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		[SuppressUnmanagedCodeSecurity]
		[MonoNativeFunctionWrapper]
		public delegate void SetRenderOptionDelegate(UIntPtr ptr, int optionEnum, [MarshalAs(UnmanagedType.U1)] bool value);

		// Token: 0x02000692 RID: 1682
		// (Invoke) Token: 0x06002069 RID: 8297
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		[SuppressUnmanagedCodeSecurity]
		[MonoNativeFunctionWrapper]
		public delegate void SetRenderOrderDelegate(UIntPtr ptr, int value);

		// Token: 0x02000693 RID: 1683
		// (Invoke) Token: 0x0600206D RID: 8301
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		[SuppressUnmanagedCodeSecurity]
		[MonoNativeFunctionWrapper]
		public delegate void SetRenderTargetDelegate(UIntPtr ptr, UIntPtr texture_ptr);

		// Token: 0x02000694 RID: 1684
		// (Invoke) Token: 0x06002071 RID: 8305
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		[SuppressUnmanagedCodeSecurity]
		[MonoNativeFunctionWrapper]
		public delegate void SetSaveFinalResultToDiskDelegate(UIntPtr ptr, [MarshalAs(UnmanagedType.U1)] bool value);

		// Token: 0x02000695 RID: 1685
		// (Invoke) Token: 0x06002075 RID: 8309
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		[SuppressUnmanagedCodeSecurity]
		[MonoNativeFunctionWrapper]
		public delegate void SetScaleDelegate(UIntPtr ptr, float x, float y);
	}
}
