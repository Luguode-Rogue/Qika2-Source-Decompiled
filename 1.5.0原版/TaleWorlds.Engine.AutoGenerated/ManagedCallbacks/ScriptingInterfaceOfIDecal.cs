using System;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;
using TaleWorlds.DotNet;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace ManagedCallbacks
{
	// Token: 0x0200000F RID: 15
	internal class ScriptingInterfaceOfIDecal : IDecal
	{
		// Token: 0x06000110 RID: 272 RVA: 0x0000FE6A File Offset: 0x0000E06A
		public void CheckAndRegisterToDecalSet(UIntPtr pointer)
		{
			ScriptingInterfaceOfIDecal.call_CheckAndRegisterToDecalSetDelegate(pointer);
		}

		// Token: 0x06000111 RID: 273 RVA: 0x0000FE78 File Offset: 0x0000E078
		public Decal CreateCopy(UIntPtr pointer)
		{
			NativeObjectPointer nativeObjectPointer = ScriptingInterfaceOfIDecal.call_CreateCopyDelegate(pointer);
			Decal result = null;
			if (nativeObjectPointer.Pointer != UIntPtr.Zero)
			{
				result = new Decal(nativeObjectPointer.Pointer);
				LibraryApplicationInterface.IManaged.DecreaseReferenceCount(nativeObjectPointer.Pointer);
			}
			return result;
		}

		// Token: 0x06000112 RID: 274 RVA: 0x0000FEC4 File Offset: 0x0000E0C4
		public Decal CreateDecal(string name)
		{
			byte[] array = null;
			if (name != null)
			{
				int byteCount = ScriptingInterfaceOfIDecal._utf8.GetByteCount(name);
				array = ((byteCount < 1024) ? CallbackStringBufferManager.StringBuffer0 : new byte[byteCount + 1]);
				ScriptingInterfaceOfIDecal._utf8.GetBytes(name, 0, name.Length, array, 0);
				array[byteCount] = 0;
			}
			NativeObjectPointer nativeObjectPointer = ScriptingInterfaceOfIDecal.call_CreateDecalDelegate(array);
			Decal result = null;
			if (nativeObjectPointer.Pointer != UIntPtr.Zero)
			{
				result = new Decal(nativeObjectPointer.Pointer);
				LibraryApplicationInterface.IManaged.DecreaseReferenceCount(nativeObjectPointer.Pointer);
			}
			return result;
		}

		// Token: 0x06000113 RID: 275 RVA: 0x0000FF50 File Offset: 0x0000E150
		public uint GetFactor1(UIntPtr decalPointer)
		{
			return ScriptingInterfaceOfIDecal.call_GetFactor1Delegate(decalPointer);
		}

		// Token: 0x06000114 RID: 276 RVA: 0x0000FF5D File Offset: 0x0000E15D
		public void GetFrame(UIntPtr decalPointer, ref MatrixFrame outFrame)
		{
			ScriptingInterfaceOfIDecal.call_GetFrameDelegate(decalPointer, ref outFrame);
		}

		// Token: 0x06000115 RID: 277 RVA: 0x0000FF6C File Offset: 0x0000E16C
		public Material GetMaterial(UIntPtr decalPointer)
		{
			NativeObjectPointer nativeObjectPointer = ScriptingInterfaceOfIDecal.call_GetMaterialDelegate(decalPointer);
			Material result = null;
			if (nativeObjectPointer.Pointer != UIntPtr.Zero)
			{
				result = new Material(nativeObjectPointer.Pointer);
				LibraryApplicationInterface.IManaged.DecreaseReferenceCount(nativeObjectPointer.Pointer);
			}
			return result;
		}

		// Token: 0x06000116 RID: 278 RVA: 0x0000FFB6 File Offset: 0x0000E1B6
		public void OverrideRoadBoundaryP0(UIntPtr decalPointer, in Vec2 data)
		{
			ScriptingInterfaceOfIDecal.call_OverrideRoadBoundaryP0Delegate(decalPointer, data);
		}

		// Token: 0x06000117 RID: 279 RVA: 0x0000FFC4 File Offset: 0x0000E1C4
		public void OverrideRoadBoundaryP1(UIntPtr decalPointer, in Vec2 data)
		{
			ScriptingInterfaceOfIDecal.call_OverrideRoadBoundaryP1Delegate(decalPointer, data);
		}

		// Token: 0x06000118 RID: 280 RVA: 0x0000FFD2 File Offset: 0x0000E1D2
		public void SetAlpha(UIntPtr decalPointer, float alpha)
		{
			ScriptingInterfaceOfIDecal.call_SetAlphaDelegate(decalPointer, alpha);
		}

		// Token: 0x06000119 RID: 281 RVA: 0x0000FFE0 File Offset: 0x0000E1E0
		public void SetFactor1(UIntPtr decalPointer, uint factorColor1)
		{
			ScriptingInterfaceOfIDecal.call_SetFactor1Delegate(decalPointer, factorColor1);
		}

		// Token: 0x0600011A RID: 282 RVA: 0x0000FFEE File Offset: 0x0000E1EE
		public void SetFactor1Linear(UIntPtr decalPointer, uint linearFactorColor1)
		{
			ScriptingInterfaceOfIDecal.call_SetFactor1LinearDelegate(decalPointer, linearFactorColor1);
		}

		// Token: 0x0600011B RID: 283 RVA: 0x0000FFFC File Offset: 0x0000E1FC
		public void SetFrame(UIntPtr decalPointer, ref MatrixFrame decalFrame)
		{
			ScriptingInterfaceOfIDecal.call_SetFrameDelegate(decalPointer, ref decalFrame);
		}

		// Token: 0x0600011C RID: 284 RVA: 0x0001000A File Offset: 0x0000E20A
		public void SetIsVisible(UIntPtr pointer, bool value)
		{
			ScriptingInterfaceOfIDecal.call_SetIsVisibleDelegate(pointer, value);
		}

		// Token: 0x0600011D RID: 285 RVA: 0x00010018 File Offset: 0x0000E218
		public void SetMaterial(UIntPtr decalPointer, UIntPtr materialPointer)
		{
			ScriptingInterfaceOfIDecal.call_SetMaterialDelegate(decalPointer, materialPointer);
		}

		// Token: 0x0600011E RID: 286 RVA: 0x00010026 File Offset: 0x0000E226
		public void SetVectorArgument(UIntPtr decalPointer, float vectorArgument0, float vectorArgument1, float vectorArgument2, float vectorArgument3)
		{
			ScriptingInterfaceOfIDecal.call_SetVectorArgumentDelegate(decalPointer, vectorArgument0, vectorArgument1, vectorArgument2, vectorArgument3);
		}

		// Token: 0x0600011F RID: 287 RVA: 0x00010039 File Offset: 0x0000E239
		public void SetVectorArgument2(UIntPtr decalPointer, float vectorArgument0, float vectorArgument1, float vectorArgument2, float vectorArgument3)
		{
			ScriptingInterfaceOfIDecal.call_SetVectorArgument2Delegate(decalPointer, vectorArgument0, vectorArgument1, vectorArgument2, vectorArgument3);
		}

		// Token: 0x06000122 RID: 290 RVA: 0x00010060 File Offset: 0x0000E260
		void IDecal.OverrideRoadBoundaryP0(UIntPtr decalPointer, in Vec2 data)
		{
			this.OverrideRoadBoundaryP0(decalPointer, data);
		}

		// Token: 0x06000123 RID: 291 RVA: 0x0001006A File Offset: 0x0000E26A
		void IDecal.OverrideRoadBoundaryP1(UIntPtr decalPointer, in Vec2 data)
		{
			this.OverrideRoadBoundaryP1(decalPointer, data);
		}

		// Token: 0x040000A2 RID: 162
		private static readonly Encoding _utf8 = Encoding.UTF8;

		// Token: 0x040000A3 RID: 163
		public static ScriptingInterfaceOfIDecal.CheckAndRegisterToDecalSetDelegate call_CheckAndRegisterToDecalSetDelegate;

		// Token: 0x040000A4 RID: 164
		public static ScriptingInterfaceOfIDecal.CreateCopyDelegate call_CreateCopyDelegate;

		// Token: 0x040000A5 RID: 165
		public static ScriptingInterfaceOfIDecal.CreateDecalDelegate call_CreateDecalDelegate;

		// Token: 0x040000A6 RID: 166
		public static ScriptingInterfaceOfIDecal.GetFactor1Delegate call_GetFactor1Delegate;

		// Token: 0x040000A7 RID: 167
		public static ScriptingInterfaceOfIDecal.GetFrameDelegate call_GetFrameDelegate;

		// Token: 0x040000A8 RID: 168
		public static ScriptingInterfaceOfIDecal.GetMaterialDelegate call_GetMaterialDelegate;

		// Token: 0x040000A9 RID: 169
		public static ScriptingInterfaceOfIDecal.OverrideRoadBoundaryP0Delegate call_OverrideRoadBoundaryP0Delegate;

		// Token: 0x040000AA RID: 170
		public static ScriptingInterfaceOfIDecal.OverrideRoadBoundaryP1Delegate call_OverrideRoadBoundaryP1Delegate;

		// Token: 0x040000AB RID: 171
		public static ScriptingInterfaceOfIDecal.SetAlphaDelegate call_SetAlphaDelegate;

		// Token: 0x040000AC RID: 172
		public static ScriptingInterfaceOfIDecal.SetFactor1Delegate call_SetFactor1Delegate;

		// Token: 0x040000AD RID: 173
		public static ScriptingInterfaceOfIDecal.SetFactor1LinearDelegate call_SetFactor1LinearDelegate;

		// Token: 0x040000AE RID: 174
		public static ScriptingInterfaceOfIDecal.SetFrameDelegate call_SetFrameDelegate;

		// Token: 0x040000AF RID: 175
		public static ScriptingInterfaceOfIDecal.SetIsVisibleDelegate call_SetIsVisibleDelegate;

		// Token: 0x040000B0 RID: 176
		public static ScriptingInterfaceOfIDecal.SetMaterialDelegate call_SetMaterialDelegate;

		// Token: 0x040000B1 RID: 177
		public static ScriptingInterfaceOfIDecal.SetVectorArgumentDelegate call_SetVectorArgumentDelegate;

		// Token: 0x040000B2 RID: 178
		public static ScriptingInterfaceOfIDecal.SetVectorArgument2Delegate call_SetVectorArgument2Delegate;

		// Token: 0x02000122 RID: 290
		// (Invoke) Token: 0x06000AA9 RID: 2729
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		[SuppressUnmanagedCodeSecurity]
		[MonoNativeFunctionWrapper]
		public delegate void CheckAndRegisterToDecalSetDelegate(UIntPtr pointer);

		// Token: 0x02000123 RID: 291
		// (Invoke) Token: 0x06000AAD RID: 2733
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		[SuppressUnmanagedCodeSecurity]
		[MonoNativeFunctionWrapper]
		public delegate NativeObjectPointer CreateCopyDelegate(UIntPtr pointer);

		// Token: 0x02000124 RID: 292
		// (Invoke) Token: 0x06000AB1 RID: 2737
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		[SuppressUnmanagedCodeSecurity]
		[MonoNativeFunctionWrapper]
		public delegate NativeObjectPointer CreateDecalDelegate(byte[] name);

		// Token: 0x02000125 RID: 293
		// (Invoke) Token: 0x06000AB5 RID: 2741
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		[SuppressUnmanagedCodeSecurity]
		[MonoNativeFunctionWrapper]
		public delegate uint GetFactor1Delegate(UIntPtr decalPointer);

		// Token: 0x02000126 RID: 294
		// (Invoke) Token: 0x06000AB9 RID: 2745
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		[SuppressUnmanagedCodeSecurity]
		[MonoNativeFunctionWrapper]
		public delegate void GetFrameDelegate(UIntPtr decalPointer, ref MatrixFrame outFrame);

		// Token: 0x02000127 RID: 295
		// (Invoke) Token: 0x06000ABD RID: 2749
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		[SuppressUnmanagedCodeSecurity]
		[MonoNativeFunctionWrapper]
		public delegate NativeObjectPointer GetMaterialDelegate(UIntPtr decalPointer);

		// Token: 0x02000128 RID: 296
		// (Invoke) Token: 0x06000AC1 RID: 2753
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		[SuppressUnmanagedCodeSecurity]
		[MonoNativeFunctionWrapper]
		public delegate void OverrideRoadBoundaryP0Delegate(UIntPtr decalPointer, in Vec2 data);

		// Token: 0x02000129 RID: 297
		// (Invoke) Token: 0x06000AC5 RID: 2757
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		[SuppressUnmanagedCodeSecurity]
		[MonoNativeFunctionWrapper]
		public delegate void OverrideRoadBoundaryP1Delegate(UIntPtr decalPointer, in Vec2 data);

		// Token: 0x0200012A RID: 298
		// (Invoke) Token: 0x06000AC9 RID: 2761
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		[SuppressUnmanagedCodeSecurity]
		[MonoNativeFunctionWrapper]
		public delegate void SetAlphaDelegate(UIntPtr decalPointer, float alpha);

		// Token: 0x0200012B RID: 299
		// (Invoke) Token: 0x06000ACD RID: 2765
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		[SuppressUnmanagedCodeSecurity]
		[MonoNativeFunctionWrapper]
		public delegate void SetFactor1Delegate(UIntPtr decalPointer, uint factorColor1);

		// Token: 0x0200012C RID: 300
		// (Invoke) Token: 0x06000AD1 RID: 2769
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		[SuppressUnmanagedCodeSecurity]
		[MonoNativeFunctionWrapper]
		public delegate void SetFactor1LinearDelegate(UIntPtr decalPointer, uint linearFactorColor1);

		// Token: 0x0200012D RID: 301
		// (Invoke) Token: 0x06000AD5 RID: 2773
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		[SuppressUnmanagedCodeSecurity]
		[MonoNativeFunctionWrapper]
		public delegate void SetFrameDelegate(UIntPtr decalPointer, ref MatrixFrame decalFrame);

		// Token: 0x0200012E RID: 302
		// (Invoke) Token: 0x06000AD9 RID: 2777
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		[SuppressUnmanagedCodeSecurity]
		[MonoNativeFunctionWrapper]
		public delegate void SetIsVisibleDelegate(UIntPtr pointer, [MarshalAs(UnmanagedType.U1)] bool value);

		// Token: 0x0200012F RID: 303
		// (Invoke) Token: 0x06000ADD RID: 2781
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		[SuppressUnmanagedCodeSecurity]
		[MonoNativeFunctionWrapper]
		public delegate void SetMaterialDelegate(UIntPtr decalPointer, UIntPtr materialPointer);

		// Token: 0x02000130 RID: 304
		// (Invoke) Token: 0x06000AE1 RID: 2785
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		[SuppressUnmanagedCodeSecurity]
		[MonoNativeFunctionWrapper]
		public delegate void SetVectorArgumentDelegate(UIntPtr decalPointer, float vectorArgument0, float vectorArgument1, float vectorArgument2, float vectorArgument3);

		// Token: 0x02000131 RID: 305
		// (Invoke) Token: 0x06000AE5 RID: 2789
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		[SuppressUnmanagedCodeSecurity]
		[MonoNativeFunctionWrapper]
		public delegate void SetVectorArgument2Delegate(UIntPtr decalPointer, float vectorArgument0, float vectorArgument1, float vectorArgument2, float vectorArgument3);
	}
}
