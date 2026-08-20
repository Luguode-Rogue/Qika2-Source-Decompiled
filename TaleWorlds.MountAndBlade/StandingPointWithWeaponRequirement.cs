using System;
using System.Linq;
using TaleWorlds.Core;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000360 RID: 864
	public class StandingPointWithWeaponRequirement : StandingPoint
	{
		// Token: 0x060031B6 RID: 12726 RVA: 0x000CA566 File Offset: 0x000C8766
		public StandingPointWithWeaponRequirement()
		{
			this.AutoSheathWeapons = false;
			this._requiredWeaponClasses = new WeaponClass[0];
			this._hasAlternative = base.HasAlternative();
		}

		// Token: 0x060031B7 RID: 12727 RVA: 0x000CA58D File Offset: 0x000C878D
		protected internal override void OnInit()
		{
			base.OnInit();
		}

		// Token: 0x060031B8 RID: 12728 RVA: 0x000CA595 File Offset: 0x000C8795
		public void InitRequiredWeaponClasses(WeaponClass[] requiredWeaponClasses)
		{
			this._requiredWeaponClasses = requiredWeaponClasses;
		}

		// Token: 0x060031B9 RID: 12729 RVA: 0x000CA59E File Offset: 0x000C879E
		public void InitRequiredWeapon(ItemObject weapon)
		{
			this._requiredWeapon = weapon;
		}

		// Token: 0x060031BA RID: 12730 RVA: 0x000CA5A7 File Offset: 0x000C87A7
		public void InitGivenWeapon(ItemObject weapon)
		{
			this._givenWeapon = weapon;
		}

		// Token: 0x060031BB RID: 12731 RVA: 0x000CA5B0 File Offset: 0x000C87B0
		public override bool IsDisabledForAgent(Agent agent)
		{
			EquipmentIndex primaryWieldedItemIndex = agent.GetPrimaryWieldedItemIndex();
			if (this._requiredWeapon != null)
			{
				if (primaryWieldedItemIndex != EquipmentIndex.None && agent.Equipment[primaryWieldedItemIndex].Item == this._requiredWeapon)
				{
					return base.IsDisabledForAgent(agent);
				}
			}
			else if (this._givenWeapon != null)
			{
				if (primaryWieldedItemIndex == EquipmentIndex.None || agent.Equipment[primaryWieldedItemIndex].Item != this._givenWeapon)
				{
					return base.IsDisabledForAgent(agent);
				}
			}
			else if (!this._requiredWeaponClasses.IsEmpty<WeaponClass>())
			{
				for (EquipmentIndex equipmentIndex = EquipmentIndex.WeaponItemBeginSlot; equipmentIndex < EquipmentIndex.NumAllWeaponSlots; equipmentIndex++)
				{
					if (!agent.Equipment[equipmentIndex].IsEmpty && this._requiredWeaponClasses.Contains(agent.Equipment[equipmentIndex].CurrentUsageItem.WeaponClass) && (!agent.Equipment[equipmentIndex].CurrentUsageItem.IsConsumable || agent.Equipment[equipmentIndex].Amount < agent.Equipment[equipmentIndex].ModifiedMaxAmount || equipmentIndex == EquipmentIndex.ExtraWeaponSlot))
					{
						return base.IsDisabledForAgent(agent);
					}
				}
			}
			return true;
		}

		// Token: 0x060031BC RID: 12732 RVA: 0x000CA6DD File Offset: 0x000C88DD
		public void SetHasAlternative(bool hasAlternative)
		{
			this._hasAlternative = hasAlternative;
		}

		// Token: 0x060031BD RID: 12733 RVA: 0x000CA6E6 File Offset: 0x000C88E6
		public override bool HasAlternative()
		{
			return this._hasAlternative;
		}

		// Token: 0x060031BE RID: 12734 RVA: 0x000CA6EE File Offset: 0x000C88EE
		public void SetUsingBattleSide(BattleSideEnum side)
		{
			this.StandingPointSide = side;
		}

		// Token: 0x040014DB RID: 5339
		private ItemObject _requiredWeapon;

		// Token: 0x040014DC RID: 5340
		private ItemObject _givenWeapon;

		// Token: 0x040014DD RID: 5341
		private WeaponClass[] _requiredWeaponClasses;

		// Token: 0x040014DE RID: 5342
		private bool _hasAlternative;
	}
}
