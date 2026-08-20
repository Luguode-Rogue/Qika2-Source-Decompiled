using System;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Localization;

namespace TaleWorlds.MountAndBlade.Objects.Usables
{
	// Token: 0x020003AA RID: 938
	public class ArrowBarrel : AmmoBarrelBase
	{
		// Token: 0x06003591 RID: 13713 RVA: 0x000DCB23 File Offset: 0x000DAD23
		protected override int GetSoundEvent()
		{
			return SoundEvent.GetEventIdFromString(this._pickupSoundEventString);
		}

		// Token: 0x06003592 RID: 13714 RVA: 0x000DCB30 File Offset: 0x000DAD30
		protected override WeaponClass[] GetRequiredWeaponClasses()
		{
			return new WeaponClass[]
			{
				WeaponClass.Arrow,
				WeaponClass.Bolt
			};
		}

		// Token: 0x06003593 RID: 13715 RVA: 0x000DCB42 File Offset: 0x000DAD42
		public override TextObject GetDescriptionText(WeakGameEntity gameEntity)
		{
			return new TextObject("{=bWi4aMO9}Arrow Barrel", null);
		}

		// Token: 0x040016BA RID: 5818
		private readonly string _pickupSoundEventString = "event:/mission/combat/pickup_arrows";
	}
}
