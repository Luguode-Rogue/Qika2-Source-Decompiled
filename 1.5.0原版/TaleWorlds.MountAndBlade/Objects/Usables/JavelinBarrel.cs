using System;
using System.Runtime.CompilerServices;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Localization;

namespace TaleWorlds.MountAndBlade.Objects.Usables
{
	// Token: 0x020003AD RID: 941
	public class JavelinBarrel : AmmoBarrelBase
	{
		// Token: 0x060035A6 RID: 13734 RVA: 0x000DD217 File Offset: 0x000DB417
		protected override int GetSoundEvent()
		{
			return SoundEvent.GetEventIdFromString(this._pickupSoundEventString);
		}

		// Token: 0x060035A7 RID: 13735 RVA: 0x000DD224 File Offset: 0x000DB424
		protected override WeaponClass[] GetRequiredWeaponClasses()
		{
			WeaponClass[] array = new WeaponClass[7];
			RuntimeHelpers.InitializeArray(array, fieldof(<PrivateImplementationDetails>.A991BC6ED4468340678C829E719617E5E5C587AF).FieldHandle);
			return array;
		}

		// Token: 0x060035A8 RID: 13736 RVA: 0x000DD237 File Offset: 0x000DB437
		public override TextObject GetDescriptionText(WeakGameEntity gameEntity)
		{
			return new TextObject("{=ybGIoUvT}Ammunition Barrels", null);
		}

		// Token: 0x040016CA RID: 5834
		private readonly string _pickupSoundEventString = "event:/mission/combat/pickup_arrows";
	}
}
