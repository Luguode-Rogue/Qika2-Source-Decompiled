using System;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020001B4 RID: 436
	[ScriptingInterfaceBase]
	internal interface IMBSoundEvent
	{
		// Token: 0x060018F4 RID: 6388
		[EngineMethod("create_event_from_external_file", false, null, false)]
		int CreateEventFromExternalFile(string programmerSoundEventName, string filePath, UIntPtr scene, bool is3d, bool isBlocking);

		// Token: 0x060018F5 RID: 6389
		[EngineMethod("create_event_from_sound_buffer", false, null, false)]
		int CreateEventFromSoundBuffer(string programmerSoundEventName, byte[] soundBuffer, UIntPtr scene, bool is3d, bool isBlocking);

		// Token: 0x060018F6 RID: 6390
		[EngineMethod("play_sound", false, null, false)]
		bool PlaySound(int fmodEventIndex, in Vec3 position);

		// Token: 0x060018F7 RID: 6391
		[EngineMethod("play_sound_with_int_param", false, null, false)]
		bool PlaySoundWithIntParam(int fmodEventIndex, int paramIndex, float paramVal, in Vec3 position);

		// Token: 0x060018F8 RID: 6392
		[EngineMethod("play_sound_with_str_param", false, null, false)]
		bool PlaySoundWithStrParam(int fmodEventIndex, string paramName, float paramVal, in Vec3 position);

		// Token: 0x060018F9 RID: 6393
		[EngineMethod("play_sound_with_param", false, null, false)]
		bool PlaySoundWithParam(int soundCodeId, SoundEventParameter parameter, in Vec3 position);
	}
}
