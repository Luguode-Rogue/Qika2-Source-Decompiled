using System;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;
using TaleWorlds.DotNet;
using TaleWorlds.Engine;

namespace ManagedCallbacks
{
	// Token: 0x02000031 RID: 49
	internal class ScriptingInterfaceOfIVideoPlayerView : IVideoPlayerView
	{
		// Token: 0x060006D8 RID: 1752 RVA: 0x0001BD80 File Offset: 0x00019F80
		public VideoPlayerView CreateVideoPlayerView()
		{
			NativeObjectPointer nativeObjectPointer = ScriptingInterfaceOfIVideoPlayerView.call_CreateVideoPlayerViewDelegate();
			VideoPlayerView result = null;
			if (nativeObjectPointer.Pointer != UIntPtr.Zero)
			{
				result = new VideoPlayerView(nativeObjectPointer.Pointer);
				LibraryApplicationInterface.IManaged.DecreaseReferenceCount(nativeObjectPointer.Pointer);
			}
			return result;
		}

		// Token: 0x060006D9 RID: 1753 RVA: 0x0001BDC9 File Offset: 0x00019FC9
		public void Finalize(UIntPtr pointer)
		{
			ScriptingInterfaceOfIVideoPlayerView.call_FinalizeDelegate(pointer);
		}

		// Token: 0x060006DA RID: 1754 RVA: 0x0001BDD6 File Offset: 0x00019FD6
		public bool IsVideoFinished(UIntPtr pointer)
		{
			return ScriptingInterfaceOfIVideoPlayerView.call_IsVideoFinishedDelegate(pointer);
		}

		// Token: 0x060006DB RID: 1755 RVA: 0x0001BDE4 File Offset: 0x00019FE4
		public void PlayVideo(UIntPtr pointer, string videoFileName, string soundFileName, float framerate, bool looping)
		{
			byte[] array = null;
			if (videoFileName != null)
			{
				int byteCount = ScriptingInterfaceOfIVideoPlayerView._utf8.GetByteCount(videoFileName);
				array = ((byteCount < 1024) ? CallbackStringBufferManager.StringBuffer0 : new byte[byteCount + 1]);
				ScriptingInterfaceOfIVideoPlayerView._utf8.GetBytes(videoFileName, 0, videoFileName.Length, array, 0);
				array[byteCount] = 0;
			}
			byte[] array2 = null;
			if (soundFileName != null)
			{
				int byteCount2 = ScriptingInterfaceOfIVideoPlayerView._utf8.GetByteCount(soundFileName);
				array2 = ((byteCount2 < 1024) ? CallbackStringBufferManager.StringBuffer1 : new byte[byteCount2 + 1]);
				ScriptingInterfaceOfIVideoPlayerView._utf8.GetBytes(soundFileName, 0, soundFileName.Length, array2, 0);
				array2[byteCount2] = 0;
			}
			ScriptingInterfaceOfIVideoPlayerView.call_PlayVideoDelegate(pointer, array, array2, framerate, looping);
		}

		// Token: 0x060006DC RID: 1756 RVA: 0x0001BE86 File Offset: 0x0001A086
		public void StopVideo(UIntPtr pointer)
		{
			ScriptingInterfaceOfIVideoPlayerView.call_StopVideoDelegate(pointer);
		}

		// Token: 0x04000624 RID: 1572
		private static readonly Encoding _utf8 = Encoding.UTF8;

		// Token: 0x04000625 RID: 1573
		public static ScriptingInterfaceOfIVideoPlayerView.CreateVideoPlayerViewDelegate call_CreateVideoPlayerViewDelegate;

		// Token: 0x04000626 RID: 1574
		public static ScriptingInterfaceOfIVideoPlayerView.FinalizeDelegate call_FinalizeDelegate;

		// Token: 0x04000627 RID: 1575
		public static ScriptingInterfaceOfIVideoPlayerView.IsVideoFinishedDelegate call_IsVideoFinishedDelegate;

		// Token: 0x04000628 RID: 1576
		public static ScriptingInterfaceOfIVideoPlayerView.PlayVideoDelegate call_PlayVideoDelegate;

		// Token: 0x04000629 RID: 1577
		public static ScriptingInterfaceOfIVideoPlayerView.StopVideoDelegate call_StopVideoDelegate;

		// Token: 0x02000682 RID: 1666
		// (Invoke) Token: 0x06002029 RID: 8233
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		[SuppressUnmanagedCodeSecurity]
		[MonoNativeFunctionWrapper]
		public delegate NativeObjectPointer CreateVideoPlayerViewDelegate();

		// Token: 0x02000683 RID: 1667
		// (Invoke) Token: 0x0600202D RID: 8237
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		[SuppressUnmanagedCodeSecurity]
		[MonoNativeFunctionWrapper]
		public delegate void FinalizeDelegate(UIntPtr pointer);

		// Token: 0x02000684 RID: 1668
		// (Invoke) Token: 0x06002031 RID: 8241
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		[SuppressUnmanagedCodeSecurity]
		[MonoNativeFunctionWrapper]
		[return: MarshalAs(UnmanagedType.U1)]
		public delegate bool IsVideoFinishedDelegate(UIntPtr pointer);

		// Token: 0x02000685 RID: 1669
		// (Invoke) Token: 0x06002035 RID: 8245
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		[SuppressUnmanagedCodeSecurity]
		[MonoNativeFunctionWrapper]
		public delegate void PlayVideoDelegate(UIntPtr pointer, byte[] videoFileName, byte[] soundFileName, float framerate, [MarshalAs(UnmanagedType.U1)] bool looping);

		// Token: 0x02000686 RID: 1670
		// (Invoke) Token: 0x06002039 RID: 8249
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		[SuppressUnmanagedCodeSecurity]
		[MonoNativeFunctionWrapper]
		public delegate void StopVideoDelegate(UIntPtr pointer);
	}
}
