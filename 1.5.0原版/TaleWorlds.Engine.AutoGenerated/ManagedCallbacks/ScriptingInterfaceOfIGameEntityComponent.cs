using System;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;
using TaleWorlds.DotNet;
using TaleWorlds.Engine;

namespace ManagedCallbacks
{
	// Token: 0x02000012 RID: 18
	internal class ScriptingInterfaceOfIGameEntityComponent : IGameEntityComponent
	{
		// Token: 0x0600024E RID: 590 RVA: 0x00011E18 File Offset: 0x00010018
		public GameEntity GetEntity(GameEntityComponent entityComponent)
		{
			UIntPtr entityComponent2 = (entityComponent != null) ? entityComponent.Pointer : UIntPtr.Zero;
			NativeObjectPointer nativeObjectPointer = ScriptingInterfaceOfIGameEntityComponent.call_GetEntityDelegate(entityComponent2);
			GameEntity result = null;
			if (nativeObjectPointer.Pointer != UIntPtr.Zero)
			{
				result = new GameEntity(nativeObjectPointer.Pointer);
				LibraryApplicationInterface.IManaged.DecreaseReferenceCount(nativeObjectPointer.Pointer);
			}
			return result;
		}

		// Token: 0x0600024F RID: 591 RVA: 0x00011E79 File Offset: 0x00010079
		public UIntPtr GetEntityPointer(UIntPtr componentPointer)
		{
			return ScriptingInterfaceOfIGameEntityComponent.call_GetEntityPointerDelegate(componentPointer);
		}

		// Token: 0x06000250 RID: 592 RVA: 0x00011E88 File Offset: 0x00010088
		public MetaMesh GetFirstMetaMesh(GameEntityComponent entityComponent)
		{
			UIntPtr entityComponent2 = (entityComponent != null) ? entityComponent.Pointer : UIntPtr.Zero;
			NativeObjectPointer nativeObjectPointer = ScriptingInterfaceOfIGameEntityComponent.call_GetFirstMetaMeshDelegate(entityComponent2);
			MetaMesh result = null;
			if (nativeObjectPointer.Pointer != UIntPtr.Zero)
			{
				result = new MetaMesh(nativeObjectPointer.Pointer);
				LibraryApplicationInterface.IManaged.DecreaseReferenceCount(nativeObjectPointer.Pointer);
			}
			return result;
		}

		// Token: 0x040001CB RID: 459
		private static readonly Encoding _utf8 = Encoding.UTF8;

		// Token: 0x040001CC RID: 460
		public static ScriptingInterfaceOfIGameEntityComponent.GetEntityDelegate call_GetEntityDelegate;

		// Token: 0x040001CD RID: 461
		public static ScriptingInterfaceOfIGameEntityComponent.GetEntityPointerDelegate call_GetEntityPointerDelegate;

		// Token: 0x040001CE RID: 462
		public static ScriptingInterfaceOfIGameEntityComponent.GetFirstMetaMeshDelegate call_GetFirstMetaMeshDelegate;

		// Token: 0x02000248 RID: 584
		// (Invoke) Token: 0x06000F41 RID: 3905
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		[SuppressUnmanagedCodeSecurity]
		[MonoNativeFunctionWrapper]
		public delegate NativeObjectPointer GetEntityDelegate(UIntPtr entityComponent);

		// Token: 0x02000249 RID: 585
		// (Invoke) Token: 0x06000F45 RID: 3909
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		[SuppressUnmanagedCodeSecurity]
		[MonoNativeFunctionWrapper]
		public delegate UIntPtr GetEntityPointerDelegate(UIntPtr componentPointer);

		// Token: 0x0200024A RID: 586
		// (Invoke) Token: 0x06000F49 RID: 3913
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		[SuppressUnmanagedCodeSecurity]
		[MonoNativeFunctionWrapper]
		public delegate NativeObjectPointer GetFirstMetaMeshDelegate(UIntPtr entityComponent);
	}
}
