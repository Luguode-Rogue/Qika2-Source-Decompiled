using System;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;
using TaleWorlds.DotNet;
using TaleWorlds.Engine;

namespace ManagedCallbacks
{
	// Token: 0x0200002C RID: 44
	internal class ScriptingInterfaceOfITextureView : ITextureView
	{
		// Token: 0x06000620 RID: 1568 RVA: 0x00019E38 File Offset: 0x00018038
		public TextureView CreateTextureView()
		{
			NativeObjectPointer nativeObjectPointer = ScriptingInterfaceOfITextureView.call_CreateTextureViewDelegate();
			TextureView result = null;
			if (nativeObjectPointer.Pointer != UIntPtr.Zero)
			{
				result = new TextureView(nativeObjectPointer.Pointer);
				LibraryApplicationInterface.IManaged.DecreaseReferenceCount(nativeObjectPointer.Pointer);
			}
			return result;
		}

		// Token: 0x06000621 RID: 1569 RVA: 0x00019E81 File Offset: 0x00018081
		public void SetTexture(UIntPtr pointer, UIntPtr texture_ptr)
		{
			ScriptingInterfaceOfITextureView.call_SetTextureDelegate(pointer, texture_ptr);
		}

		// Token: 0x04000571 RID: 1393
		private static readonly Encoding _utf8 = Encoding.UTF8;

		// Token: 0x04000572 RID: 1394
		public static ScriptingInterfaceOfITextureView.CreateTextureViewDelegate call_CreateTextureViewDelegate;

		// Token: 0x04000573 RID: 1395
		public static ScriptingInterfaceOfITextureView.SetTextureDelegate call_SetTextureDelegate;

		// Token: 0x020005D4 RID: 1492
		// (Invoke) Token: 0x06001D71 RID: 7537
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		[SuppressUnmanagedCodeSecurity]
		[MonoNativeFunctionWrapper]
		public delegate NativeObjectPointer CreateTextureViewDelegate();

		// Token: 0x020005D5 RID: 1493
		// (Invoke) Token: 0x06001D75 RID: 7541
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		[SuppressUnmanagedCodeSecurity]
		[MonoNativeFunctionWrapper]
		public delegate void SetTextureDelegate(UIntPtr pointer, UIntPtr texture_ptr);
	}
}
