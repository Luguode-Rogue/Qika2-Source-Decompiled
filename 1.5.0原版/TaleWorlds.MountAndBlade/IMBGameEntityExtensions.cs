using System;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020001B2 RID: 434
	[ScriptingInterfaceBase]
	internal interface IMBGameEntityExtensions
	{
		// Token: 0x060018ED RID: 6381
		[EngineMethod("create_from_weapon", false, null, false)]
		GameEntity CreateFromWeapon(UIntPtr scenePointer, in WeaponData weaponData, WeaponStatsData[] weaponStatsData, int weaponStatsDataLength, in WeaponData ammoWeaponData, WeaponStatsData[] ammoWeaponStatsData, int ammoWeaponStatsDataLength, bool showHolsterWithWeapon);

		// Token: 0x060018EE RID: 6382
		[EngineMethod("fade_out", false, null, false)]
		void FadeOut(UIntPtr entityPointer, float interval, bool isRemovingFromScene);

		// Token: 0x060018EF RID: 6383
		[EngineMethod("fade_in", false, null, false)]
		void FadeIn(UIntPtr entityPointer, bool resetAlpha);

		// Token: 0x060018F0 RID: 6384
		[EngineMethod("hide_if_not_fading_out", false, null, false)]
		void HideIfNotFadingOut(UIntPtr entityPointer);
	}
}
