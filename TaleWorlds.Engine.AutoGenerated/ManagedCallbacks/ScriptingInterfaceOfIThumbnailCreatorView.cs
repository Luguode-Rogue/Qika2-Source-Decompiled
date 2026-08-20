using System;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;
using TaleWorlds.DotNet;
using TaleWorlds.Engine;

namespace ManagedCallbacks
{
	// Token: 0x0200002D RID: 45
	internal class ScriptingInterfaceOfIThumbnailCreatorView : IThumbnailCreatorView
	{
		// Token: 0x06000624 RID: 1572 RVA: 0x00019EA4 File Offset: 0x000180A4
		public void CancelRequest(UIntPtr pointer, string render_id)
		{
			byte[] array = null;
			if (render_id != null)
			{
				int byteCount = ScriptingInterfaceOfIThumbnailCreatorView._utf8.GetByteCount(render_id);
				array = ((byteCount < 1024) ? CallbackStringBufferManager.StringBuffer0 : new byte[byteCount + 1]);
				ScriptingInterfaceOfIThumbnailCreatorView._utf8.GetBytes(render_id, 0, render_id.Length, array, 0);
				array[byteCount] = 0;
			}
			ScriptingInterfaceOfIThumbnailCreatorView.call_CancelRequestDelegate(pointer, array);
		}

		// Token: 0x06000625 RID: 1573 RVA: 0x00019EFF File Offset: 0x000180FF
		public void ClearRequests(UIntPtr pointer)
		{
			ScriptingInterfaceOfIThumbnailCreatorView.call_ClearRequestsDelegate(pointer);
		}

		// Token: 0x06000626 RID: 1574 RVA: 0x00019F0C File Offset: 0x0001810C
		public ThumbnailCreatorView CreateThumbnailCreatorView()
		{
			NativeObjectPointer nativeObjectPointer = ScriptingInterfaceOfIThumbnailCreatorView.call_CreateThumbnailCreatorViewDelegate();
			ThumbnailCreatorView result = null;
			if (nativeObjectPointer.Pointer != UIntPtr.Zero)
			{
				result = new ThumbnailCreatorView(nativeObjectPointer.Pointer);
				LibraryApplicationInterface.IManaged.DecreaseReferenceCount(nativeObjectPointer.Pointer);
			}
			return result;
		}

		// Token: 0x06000627 RID: 1575 RVA: 0x00019F55 File Offset: 0x00018155
		public int GetNumberOfPendingRequests(UIntPtr pointer)
		{
			return ScriptingInterfaceOfIThumbnailCreatorView.call_GetNumberOfPendingRequestsDelegate(pointer);
		}

		// Token: 0x06000628 RID: 1576 RVA: 0x00019F62 File Offset: 0x00018162
		public bool IsMemoryCleared(UIntPtr pointer)
		{
			return ScriptingInterfaceOfIThumbnailCreatorView.call_IsMemoryClearedDelegate(pointer);
		}

		// Token: 0x06000629 RID: 1577 RVA: 0x00019F70 File Offset: 0x00018170
		public void RegisterCachedEntity(UIntPtr pointer, UIntPtr scene, UIntPtr entity_ptr, string cacheId)
		{
			byte[] array = null;
			if (cacheId != null)
			{
				int byteCount = ScriptingInterfaceOfIThumbnailCreatorView._utf8.GetByteCount(cacheId);
				array = ((byteCount < 1024) ? CallbackStringBufferManager.StringBuffer0 : new byte[byteCount + 1]);
				ScriptingInterfaceOfIThumbnailCreatorView._utf8.GetBytes(cacheId, 0, cacheId.Length, array, 0);
				array[byteCount] = 0;
			}
			ScriptingInterfaceOfIThumbnailCreatorView.call_RegisterCachedEntityDelegate(pointer, scene, entity_ptr, array);
		}

		// Token: 0x0600062A RID: 1578 RVA: 0x00019FD1 File Offset: 0x000181D1
		public void RegisterRenderRequest(UIntPtr pointer, ref ThumbnailRenderRequest request)
		{
			ScriptingInterfaceOfIThumbnailCreatorView.call_RegisterRenderRequestDelegate(pointer, ref request);
		}

		// Token: 0x0600062B RID: 1579 RVA: 0x00019FDF File Offset: 0x000181DF
		public void RegisterScene(UIntPtr pointer, UIntPtr scene_ptr, bool use_postfx)
		{
			ScriptingInterfaceOfIThumbnailCreatorView.call_RegisterSceneDelegate(pointer, scene_ptr, use_postfx);
		}

		// Token: 0x0600062C RID: 1580 RVA: 0x00019FF0 File Offset: 0x000181F0
		public void UnregisterCachedEntity(UIntPtr pointer, string cacheId)
		{
			byte[] array = null;
			if (cacheId != null)
			{
				int byteCount = ScriptingInterfaceOfIThumbnailCreatorView._utf8.GetByteCount(cacheId);
				array = ((byteCount < 1024) ? CallbackStringBufferManager.StringBuffer0 : new byte[byteCount + 1]);
				ScriptingInterfaceOfIThumbnailCreatorView._utf8.GetBytes(cacheId, 0, cacheId.Length, array, 0);
				array[byteCount] = 0;
			}
			ScriptingInterfaceOfIThumbnailCreatorView.call_UnregisterCachedEntityDelegate(pointer, array);
		}

		// Token: 0x04000574 RID: 1396
		private static readonly Encoding _utf8 = Encoding.UTF8;

		// Token: 0x04000575 RID: 1397
		public static ScriptingInterfaceOfIThumbnailCreatorView.CancelRequestDelegate call_CancelRequestDelegate;

		// Token: 0x04000576 RID: 1398
		public static ScriptingInterfaceOfIThumbnailCreatorView.ClearRequestsDelegate call_ClearRequestsDelegate;

		// Token: 0x04000577 RID: 1399
		public static ScriptingInterfaceOfIThumbnailCreatorView.CreateThumbnailCreatorViewDelegate call_CreateThumbnailCreatorViewDelegate;

		// Token: 0x04000578 RID: 1400
		public static ScriptingInterfaceOfIThumbnailCreatorView.GetNumberOfPendingRequestsDelegate call_GetNumberOfPendingRequestsDelegate;

		// Token: 0x04000579 RID: 1401
		public static ScriptingInterfaceOfIThumbnailCreatorView.IsMemoryClearedDelegate call_IsMemoryClearedDelegate;

		// Token: 0x0400057A RID: 1402
		public static ScriptingInterfaceOfIThumbnailCreatorView.RegisterCachedEntityDelegate call_RegisterCachedEntityDelegate;

		// Token: 0x0400057B RID: 1403
		public static ScriptingInterfaceOfIThumbnailCreatorView.RegisterRenderRequestDelegate call_RegisterRenderRequestDelegate;

		// Token: 0x0400057C RID: 1404
		public static ScriptingInterfaceOfIThumbnailCreatorView.RegisterSceneDelegate call_RegisterSceneDelegate;

		// Token: 0x0400057D RID: 1405
		public static ScriptingInterfaceOfIThumbnailCreatorView.UnregisterCachedEntityDelegate call_UnregisterCachedEntityDelegate;

		// Token: 0x020005D6 RID: 1494
		// (Invoke) Token: 0x06001D79 RID: 7545
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		[SuppressUnmanagedCodeSecurity]
		[MonoNativeFunctionWrapper]
		public delegate void CancelRequestDelegate(UIntPtr pointer, byte[] render_id);

		// Token: 0x020005D7 RID: 1495
		// (Invoke) Token: 0x06001D7D RID: 7549
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		[SuppressUnmanagedCodeSecurity]
		[MonoNativeFunctionWrapper]
		public delegate void ClearRequestsDelegate(UIntPtr pointer);

		// Token: 0x020005D8 RID: 1496
		// (Invoke) Token: 0x06001D81 RID: 7553
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		[SuppressUnmanagedCodeSecurity]
		[MonoNativeFunctionWrapper]
		public delegate NativeObjectPointer CreateThumbnailCreatorViewDelegate();

		// Token: 0x020005D9 RID: 1497
		// (Invoke) Token: 0x06001D85 RID: 7557
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		[SuppressUnmanagedCodeSecurity]
		[MonoNativeFunctionWrapper]
		public delegate int GetNumberOfPendingRequestsDelegate(UIntPtr pointer);

		// Token: 0x020005DA RID: 1498
		// (Invoke) Token: 0x06001D89 RID: 7561
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		[SuppressUnmanagedCodeSecurity]
		[MonoNativeFunctionWrapper]
		[return: MarshalAs(UnmanagedType.U1)]
		public delegate bool IsMemoryClearedDelegate(UIntPtr pointer);

		// Token: 0x020005DB RID: 1499
		// (Invoke) Token: 0x06001D8D RID: 7565
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		[SuppressUnmanagedCodeSecurity]
		[MonoNativeFunctionWrapper]
		public delegate void RegisterCachedEntityDelegate(UIntPtr pointer, UIntPtr scene, UIntPtr entity_ptr, byte[] cacheId);

		// Token: 0x020005DC RID: 1500
		// (Invoke) Token: 0x06001D91 RID: 7569
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		[SuppressUnmanagedCodeSecurity]
		[MonoNativeFunctionWrapper]
		public delegate void RegisterRenderRequestDelegate(UIntPtr pointer, ref ThumbnailRenderRequest request);

		// Token: 0x020005DD RID: 1501
		// (Invoke) Token: 0x06001D95 RID: 7573
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		[SuppressUnmanagedCodeSecurity]
		[MonoNativeFunctionWrapper]
		public delegate void RegisterSceneDelegate(UIntPtr pointer, UIntPtr scene_ptr, [MarshalAs(UnmanagedType.U1)] bool use_postfx);

		// Token: 0x020005DE RID: 1502
		// (Invoke) Token: 0x06001D99 RID: 7577
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		[SuppressUnmanagedCodeSecurity]
		[MonoNativeFunctionWrapper]
		public delegate void UnregisterCachedEntityDelegate(UIntPtr pointer, byte[] cacheId);
	}
}
