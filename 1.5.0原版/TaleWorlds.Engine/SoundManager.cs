using System;
using TaleWorlds.Library;

namespace TaleWorlds.Engine
{
	// Token: 0x0200008F RID: 143
	public static class SoundManager
	{
		// Token: 0x06000CCE RID: 3278 RVA: 0x0000E711 File Offset: 0x0000C911
		public static void SetListenerFrame(MatrixFrame frame)
		{
			EngineApplicationInterface.ISoundManager.SetListenerFrame(ref frame, ref frame.origin);
		}

		// Token: 0x06000CCF RID: 3279 RVA: 0x0000E726 File Offset: 0x0000C926
		public static void SetListenerFrame(MatrixFrame frame, Vec3 attenuationPosition)
		{
			EngineApplicationInterface.ISoundManager.SetListenerFrame(ref frame, ref attenuationPosition);
		}

		// Token: 0x06000CD0 RID: 3280 RVA: 0x0000E738 File Offset: 0x0000C938
		public static MatrixFrame GetListenerFrame()
		{
			MatrixFrame result;
			EngineApplicationInterface.ISoundManager.GetListenerFrame(out result);
			return result;
		}

		// Token: 0x06000CD1 RID: 3281 RVA: 0x0000E754 File Offset: 0x0000C954
		public static Vec3 GetAttenuationPosition()
		{
			Vec3 result;
			EngineApplicationInterface.ISoundManager.GetAttenuationPosition(out result);
			return result;
		}

		// Token: 0x06000CD2 RID: 3282 RVA: 0x0000E76E File Offset: 0x0000C96E
		public static void Reset()
		{
			EngineApplicationInterface.ISoundManager.Reset();
		}

		// Token: 0x06000CD3 RID: 3283 RVA: 0x0000E77A File Offset: 0x0000C97A
		public static bool StartOneShotEvent(string eventFullName, in Vec3 position, string paramName, float paramValue)
		{
			return EngineApplicationInterface.ISoundManager.StartOneShotEventWithParam(eventFullName, position, paramName, paramValue);
		}

		// Token: 0x06000CD4 RID: 3284 RVA: 0x0000E78F File Offset: 0x0000C98F
		public static bool StartOneShotEvent(string eventFullName, in Vec3 position)
		{
			return EngineApplicationInterface.ISoundManager.StartOneShotEvent(eventFullName, position);
		}

		// Token: 0x06000CD5 RID: 3285 RVA: 0x0000E7A2 File Offset: 0x0000C9A2
		public static bool StartOneShotEventWithIndex(int index, in Vec3 position)
		{
			return EngineApplicationInterface.ISoundManager.StartOneShotEventWithIndex(index, position);
		}

		// Token: 0x06000CD6 RID: 3286 RVA: 0x0000E7B5 File Offset: 0x0000C9B5
		public static void SetState(string stateGroup, string state)
		{
			EngineApplicationInterface.ISoundManager.SetState(stateGroup, state);
		}

		// Token: 0x06000CD7 RID: 3287 RVA: 0x0000E7C3 File Offset: 0x0000C9C3
		public static SoundEvent CreateEvent(string eventFullName, Scene scene)
		{
			return SoundEvent.CreateEventFromString(eventFullName, scene);
		}

		// Token: 0x06000CD8 RID: 3288 RVA: 0x0000E7CC File Offset: 0x0000C9CC
		public static void LoadEventFileAux(string soundBank, bool decompressSamples)
		{
			if (!SoundManager._loaded)
			{
				EngineApplicationInterface.ISoundManager.LoadEventFileAux(soundBank, decompressSamples);
				SoundManager._loaded = true;
			}
		}

		// Token: 0x06000CD9 RID: 3289 RVA: 0x0000E7E7 File Offset: 0x0000C9E7
		public static void AddSoundClientWithId(ulong clientId)
		{
			EngineApplicationInterface.ISoundManager.AddSoundClientWithId(clientId);
		}

		// Token: 0x06000CDA RID: 3290 RVA: 0x0000E7F4 File Offset: 0x0000C9F4
		public static void DeleteSoundClientWithId(ulong clientId)
		{
			EngineApplicationInterface.ISoundManager.DeleteSoundClientWithId(clientId);
		}

		// Token: 0x06000CDB RID: 3291 RVA: 0x0000E801 File Offset: 0x0000CA01
		public static void SetGlobalParameter(string parameterName, float value)
		{
			EngineApplicationInterface.ISoundManager.SetGlobalParameter(parameterName, value);
		}

		// Token: 0x06000CDC RID: 3292 RVA: 0x0000E80F File Offset: 0x0000CA0F
		public static int GetEventGlobalIndex(string eventFullName)
		{
			if (string.IsNullOrEmpty(eventFullName))
			{
				return -1;
			}
			return EngineApplicationInterface.ISoundManager.GetGlobalIndexOfEvent(eventFullName);
		}

		// Token: 0x06000CDD RID: 3293 RVA: 0x0000E826 File Offset: 0x0000CA26
		public static void PauseBus(string busName)
		{
			EngineApplicationInterface.ISoundManager.PauseBus(busName);
		}

		// Token: 0x06000CDE RID: 3294 RVA: 0x0000E833 File Offset: 0x0000CA33
		public static void UnpauseBus(string busName)
		{
			EngineApplicationInterface.ISoundManager.UnpauseBus(busName);
		}

		// Token: 0x06000CDF RID: 3295 RVA: 0x0000E840 File Offset: 0x0000CA40
		public static void InitializeVoicePlayEvent()
		{
			EngineApplicationInterface.ISoundManager.InitializeVoicePlayEvent();
		}

		// Token: 0x06000CE0 RID: 3296 RVA: 0x0000E84C File Offset: 0x0000CA4C
		public static void CreateVoiceEvent()
		{
			EngineApplicationInterface.ISoundManager.CreateVoiceEvent();
		}

		// Token: 0x06000CE1 RID: 3297 RVA: 0x0000E858 File Offset: 0x0000CA58
		public static void DestroyVoiceEvent(int id)
		{
			EngineApplicationInterface.ISoundManager.DestroyVoiceEvent(id);
		}

		// Token: 0x06000CE2 RID: 3298 RVA: 0x0000E865 File Offset: 0x0000CA65
		public static void FinalizeVoicePlayEvent()
		{
			EngineApplicationInterface.ISoundManager.FinalizeVoicePlayEvent();
		}

		// Token: 0x06000CE3 RID: 3299 RVA: 0x0000E871 File Offset: 0x0000CA71
		public static void StartVoiceRecording()
		{
			EngineApplicationInterface.ISoundManager.StartVoiceRecord();
		}

		// Token: 0x06000CE4 RID: 3300 RVA: 0x0000E87D File Offset: 0x0000CA7D
		public static void StopVoiceRecording()
		{
			EngineApplicationInterface.ISoundManager.StopVoiceRecord();
		}

		// Token: 0x06000CE5 RID: 3301 RVA: 0x0000E889 File Offset: 0x0000CA89
		public static void GetVoiceData(byte[] voiceBuffer, int chunkSize, out int readBytesLength)
		{
			readBytesLength = 0;
			EngineApplicationInterface.ISoundManager.GetVoiceData(voiceBuffer, chunkSize, ref readBytesLength);
		}

		// Token: 0x06000CE6 RID: 3302 RVA: 0x0000E89B File Offset: 0x0000CA9B
		public static void UpdateVoiceToPlay(byte[] voiceBuffer, int length, int index)
		{
			EngineApplicationInterface.ISoundManager.UpdateVoiceToPlay(voiceBuffer, length, index);
		}

		// Token: 0x06000CE7 RID: 3303 RVA: 0x0000E8AA File Offset: 0x0000CAAA
		public static void AddXBOXRemoteUser(ulong XUID, ulong deviceID, bool canSendMicSound, bool canSendTextSound, bool canSendText, bool canReceiveSound, bool canReceiveText)
		{
			EngineApplicationInterface.ISoundManager.AddXBOXRemoteUser(XUID, deviceID, canSendMicSound, canSendTextSound, canSendText, canReceiveSound, canReceiveText);
		}

		// Token: 0x06000CE8 RID: 3304 RVA: 0x0000E8C0 File Offset: 0x0000CAC0
		public static void InitializeXBOXSoundManager()
		{
			EngineApplicationInterface.ISoundManager.InitializeXBOXSoundManager();
		}

		// Token: 0x06000CE9 RID: 3305 RVA: 0x0000E8CC File Offset: 0x0000CACC
		public static void ApplyPushToTalk(bool pushed)
		{
			EngineApplicationInterface.ISoundManager.ApplyPushToTalk(pushed);
		}

		// Token: 0x06000CEA RID: 3306 RVA: 0x0000E8D9 File Offset: 0x0000CAD9
		public static void ClearXBOXSoundManager()
		{
			EngineApplicationInterface.ISoundManager.ClearXBOXSoundManager();
		}

		// Token: 0x06000CEB RID: 3307 RVA: 0x0000E8E5 File Offset: 0x0000CAE5
		public static void UpdateXBOXLocalUser()
		{
			EngineApplicationInterface.ISoundManager.UpdateXBOXLocalUser();
		}

		// Token: 0x06000CEC RID: 3308 RVA: 0x0000E8F1 File Offset: 0x0000CAF1
		public static void UpdateXBOXChatCommunicationFlags(ulong XUID, bool canSendMicSound, bool canSendTextSound, bool canSendText, bool canReceiveSound, bool canReceiveText)
		{
			EngineApplicationInterface.ISoundManager.UpdateXBOXChatCommunicationFlags(XUID, canSendMicSound, canSendTextSound, canSendText, canReceiveSound, canReceiveText);
		}

		// Token: 0x06000CED RID: 3309 RVA: 0x0000E905 File Offset: 0x0000CB05
		public static void RemoveXBOXRemoteUser(ulong XUID)
		{
			EngineApplicationInterface.ISoundManager.RemoveXBOXRemoteUser(XUID);
		}

		// Token: 0x06000CEE RID: 3310 RVA: 0x0000E912 File Offset: 0x0000CB12
		public static void ProcessDataToBeReceived(ulong senderDeviceID, byte[] data, uint dataSize)
		{
			EngineApplicationInterface.ISoundManager.ProcessDataToBeReceived(senderDeviceID, data, dataSize);
		}

		// Token: 0x06000CEF RID: 3311 RVA: 0x0000E921 File Offset: 0x0000CB21
		public static void ProcessDataToBeSent(ref int numData)
		{
			EngineApplicationInterface.ISoundManager.ProcessDataToBeSent(ref numData);
		}

		// Token: 0x06000CF0 RID: 3312 RVA: 0x0000E92E File Offset: 0x0000CB2E
		public static void HandleStateChanges()
		{
			EngineApplicationInterface.ISoundManager.HandleStateChanges();
		}

		// Token: 0x06000CF1 RID: 3313 RVA: 0x0000E93A File Offset: 0x0000CB3A
		public static void GetSizeOfDataToBeSentAt(int index, ref uint byteCount, ref uint numReceivers)
		{
			EngineApplicationInterface.ISoundManager.GetSizeOfDataToBeSentAt(index, ref byteCount, ref numReceivers);
		}

		// Token: 0x06000CF2 RID: 3314 RVA: 0x0000E949 File Offset: 0x0000CB49
		public static bool GetDataToBeSentAt(int index, byte[] buffer, ulong[] receivers, ref bool transportGuaranteed)
		{
			return EngineApplicationInterface.ISoundManager.GetDataToBeSentAt(index, buffer, receivers, ref transportGuaranteed);
		}

		// Token: 0x06000CF3 RID: 3315 RVA: 0x0000E959 File Offset: 0x0000CB59
		public static void ClearDataToBeSent()
		{
			EngineApplicationInterface.ISoundManager.ClearDataToBeSent();
		}

		// Token: 0x06000CF4 RID: 3316 RVA: 0x0000E965 File Offset: 0x0000CB65
		public static void CompressData(int clientID, byte[] buffer, int length, byte[] compressedBuffer, out int compressedBufferLength)
		{
			compressedBufferLength = 0;
			EngineApplicationInterface.ISoundManager.CompressData((ulong)((long)clientID), buffer, length, compressedBuffer, ref compressedBufferLength);
		}

		// Token: 0x06000CF5 RID: 3317 RVA: 0x0000E97C File Offset: 0x0000CB7C
		public static void DecompressData(int clientID, byte[] compressedBuffer, int compressedBufferLength, byte[] decompressedBuffer, out int decompressedBufferLength)
		{
			decompressedBufferLength = 0;
			EngineApplicationInterface.ISoundManager.DecompressData((ulong)((long)clientID), compressedBuffer, compressedBufferLength, decompressedBuffer, ref decompressedBufferLength);
		}

		// Token: 0x040001CB RID: 459
		private static bool _loaded;
	}
}
