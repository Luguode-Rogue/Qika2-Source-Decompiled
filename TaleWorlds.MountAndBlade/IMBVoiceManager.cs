using System;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020001B5 RID: 437
	[ScriptingInterfaceBase]
	internal interface IMBVoiceManager
	{
		// Token: 0x060018FA RID: 6394
		[EngineMethod("get_voice_type_index", false, null, false)]
		int GetVoiceTypeIndex(string voiceType);

		// Token: 0x060018FB RID: 6395
		[EngineMethod("get_voice_definition_count_with_monster_sound_and_collision_info_class_name", false, null, false)]
		int GetVoiceDefinitionCountWithMonsterSoundAndCollisionInfoClassName(string className);

		// Token: 0x060018FC RID: 6396
		[EngineMethod("get_voice_definitions_with_monster_sound_and_collision_info_class_name", false, null, false)]
		void GetVoiceDefinitionListWithMonsterSoundAndCollisionInfoClassName(string className, int[] definitionIndices);
	}
}
