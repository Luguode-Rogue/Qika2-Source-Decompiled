using System;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;
using TaleWorlds.DotNet;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace ManagedCallbacks
{
	// Token: 0x0200001F RID: 31
	internal class ScriptingInterfaceOfIMBSoundEvent : IMBSoundEvent
	{
		// Token: 0x0600034E RID: 846 RVA: 0x0000D580 File Offset: 0x0000B780
		public int CreateEventFromExternalFile(string programmerSoundEventName, string filePath, UIntPtr scene, bool is3d, bool isBlocking)
		{
			byte[] array = null;
			if (programmerSoundEventName != null)
			{
				int byteCount = ScriptingInterfaceOfIMBSoundEvent._utf8.GetByteCount(programmerSoundEventName);
				array = ((byteCount < 1024) ? CallbackStringBufferManager.StringBuffer0 : new byte[byteCount + 1]);
				ScriptingInterfaceOfIMBSoundEvent._utf8.GetBytes(programmerSoundEventName, 0, programmerSoundEventName.Length, array, 0);
				array[byteCount] = 0;
			}
			byte[] array2 = null;
			if (filePath != null)
			{
				int byteCount2 = ScriptingInterfaceOfIMBSoundEvent._utf8.GetByteCount(filePath);
				array2 = ((byteCount2 < 1024) ? CallbackStringBufferManager.StringBuffer1 : new byte[byteCount2 + 1]);
				ScriptingInterfaceOfIMBSoundEvent._utf8.GetBytes(filePath, 0, filePath.Length, array2, 0);
				array2[byteCount2] = 0;
			}
			return ScriptingInterfaceOfIMBSoundEvent.call_CreateEventFromExternalFileDelegate(array, array2, scene, is3d, isBlocking);
		}

		// Token: 0x0600034F RID: 847 RVA: 0x0000D624 File Offset: 0x0000B824
		public int CreateEventFromSoundBuffer(string programmerSoundEventName, byte[] soundBuffer, UIntPtr scene, bool is3d, bool isBlocking)
		{
			byte[] array = null;
			if (programmerSoundEventName != null)
			{
				int byteCount = ScriptingInterfaceOfIMBSoundEvent._utf8.GetByteCount(programmerSoundEventName);
				array = ((byteCount < 1024) ? CallbackStringBufferManager.StringBuffer0 : new byte[byteCount + 1]);
				ScriptingInterfaceOfIMBSoundEvent._utf8.GetBytes(programmerSoundEventName, 0, programmerSoundEventName.Length, array, 0);
				array[byteCount] = 0;
			}
			PinnedArrayData<byte> pinnedArrayData = new PinnedArrayData<byte>(soundBuffer, false);
			IntPtr pointer = pinnedArrayData.Pointer;
			ManagedArray soundBuffer2 = new ManagedArray(pointer, (soundBuffer != null) ? soundBuffer.Length : 0);
			int result = ScriptingInterfaceOfIMBSoundEvent.call_CreateEventFromSoundBufferDelegate(array, soundBuffer2, scene, is3d, isBlocking);
			pinnedArrayData.Dispose();
			return result;
		}

		// Token: 0x06000350 RID: 848 RVA: 0x0000D6B1 File Offset: 0x0000B8B1
		public bool PlaySound(int fmodEventIndex, in Vec3 position)
		{
			return ScriptingInterfaceOfIMBSoundEvent.call_PlaySoundDelegate(fmodEventIndex, position);
		}

		// Token: 0x06000351 RID: 849 RVA: 0x0000D6BF File Offset: 0x0000B8BF
		public bool PlaySoundWithIntParam(int fmodEventIndex, int paramIndex, float paramVal, in Vec3 position)
		{
			return ScriptingInterfaceOfIMBSoundEvent.call_PlaySoundWithIntParamDelegate(fmodEventIndex, paramIndex, paramVal, position);
		}

		// Token: 0x06000352 RID: 850 RVA: 0x0000D6D0 File Offset: 0x0000B8D0
		public bool PlaySoundWithParam(int soundCodeId, SoundEventParameter parameter, in Vec3 position)
		{
			return ScriptingInterfaceOfIMBSoundEvent.call_PlaySoundWithParamDelegate(soundCodeId, parameter, position);
		}

		// Token: 0x06000353 RID: 851 RVA: 0x0000D6E0 File Offset: 0x0000B8E0
		public bool PlaySoundWithStrParam(int fmodEventIndex, string paramName, float paramVal, in Vec3 position)
		{
			byte[] array = null;
			if (paramName != null)
			{
				int byteCount = ScriptingInterfaceOfIMBSoundEvent._utf8.GetByteCount(paramName);
				array = ((byteCount < 1024) ? CallbackStringBufferManager.StringBuffer0 : new byte[byteCount + 1]);
				ScriptingInterfaceOfIMBSoundEvent._utf8.GetBytes(paramName, 0, paramName.Length, array, 0);
				array[byteCount] = 0;
			}
			return ScriptingInterfaceOfIMBSoundEvent.call_PlaySoundWithStrParamDelegate(fmodEventIndex, array, paramVal, position);
		}

		// Token: 0x06000356 RID: 854 RVA: 0x0000D752 File Offset: 0x0000B952
		bool IMBSoundEvent.PlaySound(int fmodEventIndex, in Vec3 position)
		{
			return this.PlaySound(fmodEventIndex, position);
		}

		// Token: 0x06000357 RID: 855 RVA: 0x0000D75C File Offset: 0x0000B95C
		bool IMBSoundEvent.PlaySoundWithIntParam(int fmodEventIndex, int paramIndex, float paramVal, in Vec3 position)
		{
			return this.PlaySoundWithIntParam(fmodEventIndex, paramIndex, paramVal, position);
		}

		// Token: 0x06000358 RID: 856 RVA: 0x0000D769 File Offset: 0x0000B969
		bool IMBSoundEvent.PlaySoundWithStrParam(int fmodEventIndex, string paramName, float paramVal, in Vec3 position)
		{
			return this.PlaySoundWithStrParam(fmodEventIndex, paramName, paramVal, position);
		}

		// Token: 0x06000359 RID: 857 RVA: 0x0000D776 File Offset: 0x0000B976
		bool IMBSoundEvent.PlaySoundWithParam(int soundCodeId, SoundEventParameter parameter, in Vec3 position)
		{
			return this.PlaySoundWithParam(soundCodeId, parameter, position);
		}

		// Token: 0x040002C1 RID: 705
		private static readonly Encoding _utf8 = Encoding.UTF8;

		// Token: 0x040002C2 RID: 706
		public static ScriptingInterfaceOfIMBSoundEvent.CreateEventFromExternalFileDelegate call_CreateEventFromExternalFileDelegate;

		// Token: 0x040002C3 RID: 707
		public static ScriptingInterfaceOfIMBSoundEvent.CreateEventFromSoundBufferDelegate call_CreateEventFromSoundBufferDelegate;

		// Token: 0x040002C4 RID: 708
		public static ScriptingInterfaceOfIMBSoundEvent.PlaySoundDelegate call_PlaySoundDelegate;

		// Token: 0x040002C5 RID: 709
		public static ScriptingInterfaceOfIMBSoundEvent.PlaySoundWithIntParamDelegate call_PlaySoundWithIntParamDelegate;

		// Token: 0x040002C6 RID: 710
		public static ScriptingInterfaceOfIMBSoundEvent.PlaySoundWithParamDelegate call_PlaySoundWithParamDelegate;

		// Token: 0x040002C7 RID: 711
		public static ScriptingInterfaceOfIMBSoundEvent.PlaySoundWithStrParamDelegate call_PlaySoundWithStrParamDelegate;

		// Token: 0x0200031C RID: 796
		// (Invoke) Token: 0x06000F5E RID: 3934
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		[SuppressUnmanagedCodeSecurity]
		[MonoNativeFunctionWrapper]
		public delegate int CreateEventFromExternalFileDelegate(byte[] programmerSoundEventName, byte[] filePath, UIntPtr scene, [MarshalAs(UnmanagedType.U1)] bool is3d, [MarshalAs(UnmanagedType.U1)] bool isBlocking);

		// Token: 0x0200031D RID: 797
		// (Invoke) Token: 0x06000F62 RID: 3938
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		[SuppressUnmanagedCodeSecurity]
		[MonoNativeFunctionWrapper]
		public delegate int CreateEventFromSoundBufferDelegate(byte[] programmerSoundEventName, ManagedArray soundBuffer, UIntPtr scene, [MarshalAs(UnmanagedType.U1)] bool is3d, [MarshalAs(UnmanagedType.U1)] bool isBlocking);

		// Token: 0x0200031E RID: 798
		// (Invoke) Token: 0x06000F66 RID: 3942
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		[SuppressUnmanagedCodeSecurity]
		[MonoNativeFunctionWrapper]
		[return: MarshalAs(UnmanagedType.U1)]
		public delegate bool PlaySoundDelegate(int fmodEventIndex, in Vec3 position);

		// Token: 0x0200031F RID: 799
		// (Invoke) Token: 0x06000F6A RID: 3946
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		[SuppressUnmanagedCodeSecurity]
		[MonoNativeFunctionWrapper]
		[return: MarshalAs(UnmanagedType.U1)]
		public delegate bool PlaySoundWithIntParamDelegate(int fmodEventIndex, int paramIndex, float paramVal, in Vec3 position);

		// Token: 0x02000320 RID: 800
		// (Invoke) Token: 0x06000F6E RID: 3950
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		[SuppressUnmanagedCodeSecurity]
		[MonoNativeFunctionWrapper]
		[return: MarshalAs(UnmanagedType.U1)]
		public delegate bool PlaySoundWithParamDelegate(int soundCodeId, SoundEventParameter parameter, in Vec3 position);

		// Token: 0x02000321 RID: 801
		// (Invoke) Token: 0x06000F72 RID: 3954
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		[SuppressUnmanagedCodeSecurity]
		[MonoNativeFunctionWrapper]
		[return: MarshalAs(UnmanagedType.U1)]
		public delegate bool PlaySoundWithStrParamDelegate(int fmodEventIndex, byte[] paramName, float paramVal, in Vec3 position);
	}
}
