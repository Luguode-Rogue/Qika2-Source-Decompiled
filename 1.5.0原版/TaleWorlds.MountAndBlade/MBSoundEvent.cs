using System;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020001DE RID: 478
	public static class MBSoundEvent
	{
		// Token: 0x06001C62 RID: 7266 RVA: 0x00061C5B File Offset: 0x0005FE5B
		public static bool PlaySound(int soundCodeId, in Vec3 position)
		{
			return MBAPI.IMBSoundEvent.PlaySound(soundCodeId, position);
		}

		// Token: 0x06001C63 RID: 7267 RVA: 0x00061C6C File Offset: 0x0005FE6C
		public static bool PlaySound(int soundCodeId, Vec3 position)
		{
			Vec3 vec = position;
			return MBAPI.IMBSoundEvent.PlaySound(soundCodeId, vec);
		}

		// Token: 0x06001C64 RID: 7268 RVA: 0x00061C88 File Offset: 0x0005FE88
		public static bool PlaySound(int soundCodeId, ref SoundEventParameter parameter, Vec3 position)
		{
			Vec3 vec = position;
			return MBSoundEvent.PlaySound(soundCodeId, ref parameter, vec);
		}

		// Token: 0x06001C65 RID: 7269 RVA: 0x00061CA0 File Offset: 0x0005FEA0
		public static bool PlaySound(string soundPath, ref SoundEventParameter parameter, Vec3 position)
		{
			int eventIdFromString = SoundEvent.GetEventIdFromString(soundPath);
			Vec3 vec = position;
			return MBSoundEvent.PlaySound(eventIdFromString, ref parameter, vec);
		}

		// Token: 0x06001C66 RID: 7270 RVA: 0x00061CBD File Offset: 0x0005FEBD
		public static bool PlaySound(int soundCodeId, ref SoundEventParameter parameter, in Vec3 position)
		{
			return MBAPI.IMBSoundEvent.PlaySoundWithParam(soundCodeId, parameter, position);
		}

		// Token: 0x06001C67 RID: 7271 RVA: 0x00061CD1 File Offset: 0x0005FED1
		public static void PlayEventFromSoundBuffer(string eventId, byte[] soundData, Scene scene, bool is3d, bool isBlocking)
		{
			MBAPI.IMBSoundEvent.CreateEventFromSoundBuffer(eventId, soundData, (scene != null) ? scene.Pointer : UIntPtr.Zero, is3d, isBlocking);
		}

		// Token: 0x06001C68 RID: 7272 RVA: 0x00061CF9 File Offset: 0x0005FEF9
		public static void CreateEventFromExternalFile(string programmerEventName, string soundFilePath, Scene scene, bool is3d, bool isBlocking)
		{
			MBAPI.IMBSoundEvent.CreateEventFromExternalFile(programmerEventName, soundFilePath, (scene != null) ? scene.Pointer : UIntPtr.Zero, is3d, isBlocking);
		}
	}
}
