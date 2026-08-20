using System;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;
using TaleWorlds.DotNet;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace ManagedCallbacks
{
	// Token: 0x0200002F RID: 47
	internal class ScriptingInterfaceOfITwoDimensionView : ITwoDimensionView
	{
		// Token: 0x06000632 RID: 1586 RVA: 0x0001A07F File Offset: 0x0001827F
		public bool AddCachedTextMesh(UIntPtr pointer, UIntPtr material, ref TwoDimensionTextMeshDrawData meshDrawData)
		{
			return ScriptingInterfaceOfITwoDimensionView.call_AddCachedTextMeshDelegate(pointer, material, ref meshDrawData);
		}

		// Token: 0x06000633 RID: 1587 RVA: 0x0001A08E File Offset: 0x0001828E
		public void AddNewMesh(UIntPtr pointer, UIntPtr material, ref TwoDimensionMeshDrawData meshDrawData)
		{
			ScriptingInterfaceOfITwoDimensionView.call_AddNewMeshDelegate(pointer, material, ref meshDrawData);
		}

		// Token: 0x06000634 RID: 1588 RVA: 0x0001A09D File Offset: 0x0001829D
		public void AddNewQuadMesh(UIntPtr pointer, UIntPtr material, ref TwoDimensionMeshDrawData meshDrawData)
		{
			ScriptingInterfaceOfITwoDimensionView.call_AddNewQuadMeshDelegate(pointer, material, ref meshDrawData);
		}

		// Token: 0x06000635 RID: 1589 RVA: 0x0001A0AC File Offset: 0x000182AC
		public void AddNewTextMesh(UIntPtr pointer, float[] vertices, float[] uvs, uint[] indices, int vertexCount, int indexCount, UIntPtr material, ref TwoDimensionTextMeshDrawData meshDrawData)
		{
			PinnedArrayData<float> pinnedArrayData = new PinnedArrayData<float>(vertices, false);
			IntPtr pointer2 = pinnedArrayData.Pointer;
			PinnedArrayData<float> pinnedArrayData2 = new PinnedArrayData<float>(uvs, false);
			IntPtr pointer3 = pinnedArrayData2.Pointer;
			PinnedArrayData<uint> pinnedArrayData3 = new PinnedArrayData<uint>(indices, false);
			IntPtr pointer4 = pinnedArrayData3.Pointer;
			ScriptingInterfaceOfITwoDimensionView.call_AddNewTextMeshDelegate(pointer, pointer2, pointer3, pointer4, vertexCount, indexCount, material, ref meshDrawData);
			pinnedArrayData.Dispose();
			pinnedArrayData2.Dispose();
			pinnedArrayData3.Dispose();
		}

		// Token: 0x06000636 RID: 1590 RVA: 0x0001A11A File Offset: 0x0001831A
		public void BeginFrame(UIntPtr pointer)
		{
			ScriptingInterfaceOfITwoDimensionView.call_BeginFrameDelegate(pointer);
		}

		// Token: 0x06000637 RID: 1591 RVA: 0x0001A127 File Offset: 0x00018327
		public void Clear(UIntPtr pointer)
		{
			ScriptingInterfaceOfITwoDimensionView.call_ClearDelegate(pointer);
		}

		// Token: 0x06000638 RID: 1592 RVA: 0x0001A134 File Offset: 0x00018334
		public TwoDimensionView CreateTwoDimensionView(string viewName)
		{
			byte[] array = null;
			if (viewName != null)
			{
				int byteCount = ScriptingInterfaceOfITwoDimensionView._utf8.GetByteCount(viewName);
				array = ((byteCount < 1024) ? CallbackStringBufferManager.StringBuffer0 : new byte[byteCount + 1]);
				ScriptingInterfaceOfITwoDimensionView._utf8.GetBytes(viewName, 0, viewName.Length, array, 0);
				array[byteCount] = 0;
			}
			NativeObjectPointer nativeObjectPointer = ScriptingInterfaceOfITwoDimensionView.call_CreateTwoDimensionViewDelegate(array);
			TwoDimensionView result = null;
			if (nativeObjectPointer.Pointer != UIntPtr.Zero)
			{
				result = new TwoDimensionView(nativeObjectPointer.Pointer);
				LibraryApplicationInterface.IManaged.DecreaseReferenceCount(nativeObjectPointer.Pointer);
			}
			return result;
		}

		// Token: 0x06000639 RID: 1593 RVA: 0x0001A1C0 File Offset: 0x000183C0
		public void EndFrame(UIntPtr pointer)
		{
			ScriptingInterfaceOfITwoDimensionView.call_EndFrameDelegate(pointer);
		}

		// Token: 0x0600063A RID: 1594 RVA: 0x0001A1CD File Offset: 0x000183CD
		public UIntPtr GetOrCreateMaterial(UIntPtr pointer, UIntPtr mainTexture, UIntPtr overlayTexture)
		{
			return ScriptingInterfaceOfITwoDimensionView.call_GetOrCreateMaterialDelegate(pointer, mainTexture, overlayTexture);
		}

		// Token: 0x04000580 RID: 1408
		private static readonly Encoding _utf8 = Encoding.UTF8;

		// Token: 0x04000581 RID: 1409
		public static ScriptingInterfaceOfITwoDimensionView.AddCachedTextMeshDelegate call_AddCachedTextMeshDelegate;

		// Token: 0x04000582 RID: 1410
		public static ScriptingInterfaceOfITwoDimensionView.AddNewMeshDelegate call_AddNewMeshDelegate;

		// Token: 0x04000583 RID: 1411
		public static ScriptingInterfaceOfITwoDimensionView.AddNewQuadMeshDelegate call_AddNewQuadMeshDelegate;

		// Token: 0x04000584 RID: 1412
		public static ScriptingInterfaceOfITwoDimensionView.AddNewTextMeshDelegate call_AddNewTextMeshDelegate;

		// Token: 0x04000585 RID: 1413
		public static ScriptingInterfaceOfITwoDimensionView.BeginFrameDelegate call_BeginFrameDelegate;

		// Token: 0x04000586 RID: 1414
		public static ScriptingInterfaceOfITwoDimensionView.ClearDelegate call_ClearDelegate;

		// Token: 0x04000587 RID: 1415
		public static ScriptingInterfaceOfITwoDimensionView.CreateTwoDimensionViewDelegate call_CreateTwoDimensionViewDelegate;

		// Token: 0x04000588 RID: 1416
		public static ScriptingInterfaceOfITwoDimensionView.EndFrameDelegate call_EndFrameDelegate;

		// Token: 0x04000589 RID: 1417
		public static ScriptingInterfaceOfITwoDimensionView.GetOrCreateMaterialDelegate call_GetOrCreateMaterialDelegate;

		// Token: 0x020005E0 RID: 1504
		// (Invoke) Token: 0x06001DA1 RID: 7585
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		[SuppressUnmanagedCodeSecurity]
		[MonoNativeFunctionWrapper]
		[return: MarshalAs(UnmanagedType.U1)]
		public delegate bool AddCachedTextMeshDelegate(UIntPtr pointer, UIntPtr material, ref TwoDimensionTextMeshDrawData meshDrawData);

		// Token: 0x020005E1 RID: 1505
		// (Invoke) Token: 0x06001DA5 RID: 7589
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		[SuppressUnmanagedCodeSecurity]
		[MonoNativeFunctionWrapper]
		public delegate void AddNewMeshDelegate(UIntPtr pointer, UIntPtr material, ref TwoDimensionMeshDrawData meshDrawData);

		// Token: 0x020005E2 RID: 1506
		// (Invoke) Token: 0x06001DA9 RID: 7593
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		[SuppressUnmanagedCodeSecurity]
		[MonoNativeFunctionWrapper]
		public delegate void AddNewQuadMeshDelegate(UIntPtr pointer, UIntPtr material, ref TwoDimensionMeshDrawData meshDrawData);

		// Token: 0x020005E3 RID: 1507
		// (Invoke) Token: 0x06001DAD RID: 7597
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		[SuppressUnmanagedCodeSecurity]
		[MonoNativeFunctionWrapper]
		public delegate void AddNewTextMeshDelegate(UIntPtr pointer, IntPtr vertices, IntPtr uvs, IntPtr indices, int vertexCount, int indexCount, UIntPtr material, ref TwoDimensionTextMeshDrawData meshDrawData);

		// Token: 0x020005E4 RID: 1508
		// (Invoke) Token: 0x06001DB1 RID: 7601
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		[SuppressUnmanagedCodeSecurity]
		[MonoNativeFunctionWrapper]
		public delegate void BeginFrameDelegate(UIntPtr pointer);

		// Token: 0x020005E5 RID: 1509
		// (Invoke) Token: 0x06001DB5 RID: 7605
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		[SuppressUnmanagedCodeSecurity]
		[MonoNativeFunctionWrapper]
		public delegate void ClearDelegate(UIntPtr pointer);

		// Token: 0x020005E6 RID: 1510
		// (Invoke) Token: 0x06001DB9 RID: 7609
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		[SuppressUnmanagedCodeSecurity]
		[MonoNativeFunctionWrapper]
		public delegate NativeObjectPointer CreateTwoDimensionViewDelegate(byte[] viewName);

		// Token: 0x020005E7 RID: 1511
		// (Invoke) Token: 0x06001DBD RID: 7613
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		[SuppressUnmanagedCodeSecurity]
		[MonoNativeFunctionWrapper]
		public delegate void EndFrameDelegate(UIntPtr pointer);

		// Token: 0x020005E8 RID: 1512
		// (Invoke) Token: 0x06001DC1 RID: 7617
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		[SuppressUnmanagedCodeSecurity]
		[MonoNativeFunctionWrapper]
		public delegate UIntPtr GetOrCreateMaterialDelegate(UIntPtr pointer, UIntPtr mainTexture, UIntPtr overlayTexture);
	}
}
