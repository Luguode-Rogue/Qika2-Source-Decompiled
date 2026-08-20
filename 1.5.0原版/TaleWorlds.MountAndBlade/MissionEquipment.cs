using System;
using System.Threading;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000259 RID: 601
	public class MissionEquipment
	{
		// Token: 0x06002230 RID: 8752 RVA: 0x00078864 File Offset: 0x00076A64
		public MissionEquipment()
		{
			this._weaponSlots = new MissionWeapon[5];
			this._cache = default(MissionEquipment.MissionEquipmentCache);
			this._cache.Initialize();
		}

		// Token: 0x06002231 RID: 8753 RVA: 0x0007889C File Offset: 0x00076A9C
		public MissionEquipment(Equipment spawnEquipment, Banner banner) : this()
		{
			for (EquipmentIndex equipmentIndex = EquipmentIndex.WeaponItemBeginSlot; equipmentIndex < EquipmentIndex.NumAllWeaponSlots; equipmentIndex++)
			{
				this._weaponSlots[(int)equipmentIndex] = new MissionWeapon(spawnEquipment[equipmentIndex].Item, spawnEquipment[equipmentIndex].ItemModifier, banner);
			}
		}

		// Token: 0x170006DE RID: 1758
		public MissionWeapon this[int index]
		{
			get
			{
				return this._weaponSlots[index];
			}
			set
			{
				this._weaponSlots[index] = value;
				this._cache.InvalidateOnWeaponSlotUpdated();
				Action onWeaponSlotUpdated = this.OnWeaponSlotUpdated;
				if (onWeaponSlotUpdated == null)
				{
					return;
				}
				onWeaponSlotUpdated();
			}
		}

		// Token: 0x170006DF RID: 1759
		public MissionWeapon this[EquipmentIndex index]
		{
			get
			{
				return this._weaponSlots[(int)index];
			}
			set
			{
				this[(int)index] = value;
			}
		}

		// Token: 0x06002236 RID: 8758 RVA: 0x0007893C File Offset: 0x00076B3C
		public void FillFrom(MissionEquipment sourceEquipment)
		{
			for (EquipmentIndex equipmentIndex = EquipmentIndex.WeaponItemBeginSlot; equipmentIndex < EquipmentIndex.NumAllWeaponSlots; equipmentIndex++)
			{
				this[equipmentIndex] = new MissionWeapon(sourceEquipment[equipmentIndex].Item, sourceEquipment[equipmentIndex].ItemModifier, null);
			}
		}

		// Token: 0x06002237 RID: 8759 RVA: 0x00078980 File Offset: 0x00076B80
		public void FillFrom(Equipment sourceEquipment, Banner banner)
		{
			for (EquipmentIndex equipmentIndex = EquipmentIndex.WeaponItemBeginSlot; equipmentIndex < EquipmentIndex.NumAllWeaponSlots; equipmentIndex++)
			{
				this[equipmentIndex] = new MissionWeapon(sourceEquipment[equipmentIndex].Item, sourceEquipment[equipmentIndex].ItemModifier, banner);
			}
		}

		// Token: 0x06002238 RID: 8760 RVA: 0x000789C4 File Offset: 0x00076BC4
		private float CalculateGetTotalWeightOfWeapons()
		{
			float num = 0f;
			for (EquipmentIndex equipmentIndex = EquipmentIndex.WeaponItemBeginSlot; equipmentIndex < EquipmentIndex.NumAllWeaponSlots; equipmentIndex++)
			{
				MissionWeapon missionWeapon = this[equipmentIndex];
				if (!missionWeapon.IsEmpty)
				{
					if (missionWeapon.CurrentUsageItem.IsShield)
					{
						if (missionWeapon.HitPoints > 0)
						{
							num += missionWeapon.GetWeight();
						}
					}
					else
					{
						num += missionWeapon.GetWeight();
					}
				}
			}
			return num;
		}

		// Token: 0x06002239 RID: 8761 RVA: 0x00078A24 File Offset: 0x00076C24
		public float GetTotalWeightOfWeapons()
		{
			this._cacheLock.EnterReadLock();
			try
			{
				if (this._cache.IsValid(MissionEquipment.MissionEquipmentCache.CachedFloat.TotalWeightOfWeapons))
				{
					return this._cache.GetValue(MissionEquipment.MissionEquipmentCache.CachedFloat.TotalWeightOfWeapons);
				}
			}
			finally
			{
				this._cacheLock.ExitReadLock();
			}
			this._cacheLock.EnterWriteLock();
			float value;
			try
			{
				if (!this._cache.IsValid(MissionEquipment.MissionEquipmentCache.CachedFloat.TotalWeightOfWeapons))
				{
					this._cache.UpdateAndMarkValid(MissionEquipment.MissionEquipmentCache.CachedFloat.TotalWeightOfWeapons, this.CalculateGetTotalWeightOfWeapons());
				}
				value = this._cache.GetValue(MissionEquipment.MissionEquipmentCache.CachedFloat.TotalWeightOfWeapons);
			}
			finally
			{
				this._cacheLock.ExitWriteLock();
			}
			return value;
		}

		// Token: 0x0600223A RID: 8762 RVA: 0x00078ACC File Offset: 0x00076CCC
		public static EquipmentIndex SelectWeaponPickUpSlot(Agent agentPickingUp, MissionWeapon weaponBeingPickedUp, bool isStuckMissile)
		{
			EquipmentIndex equipmentIndex = EquipmentIndex.None;
			if (weaponBeingPickedUp.Item.ItemFlags.HasAnyFlag(ItemFlags.DropOnWeaponChange | ItemFlags.DropOnAnyAction))
			{
				equipmentIndex = EquipmentIndex.ExtraWeaponSlot;
			}
			else
			{
				bool flag = weaponBeingPickedUp.Item.ItemFlags.HasAnyFlag(ItemFlags.HeldInOffHand);
				EquipmentIndex equipmentIndex2 = flag ? agentPickingUp.GetOffhandWieldedItemIndex() : agentPickingUp.GetPrimaryWieldedItemIndex();
				MissionWeapon missionWeapon = (equipmentIndex2 != EquipmentIndex.None) ? agentPickingUp.Equipment[equipmentIndex2] : MissionWeapon.Invalid;
				if (isStuckMissile)
				{
					bool flag2 = false;
					bool flag3 = false;
					bool isConsumable = weaponBeingPickedUp.Item.PrimaryWeapon.IsConsumable;
					if (isConsumable)
					{
						flag2 = (!missionWeapon.IsEmpty && missionWeapon.IsEqualTo(weaponBeingPickedUp) && missionWeapon.HasEnoughSpaceForAmount((int)weaponBeingPickedUp.Amount));
						flag3 = (!missionWeapon.IsEmpty && missionWeapon.IsSameType(weaponBeingPickedUp) && missionWeapon.HasEnoughSpaceForAmount((int)weaponBeingPickedUp.Amount));
					}
					EquipmentIndex equipmentIndex3 = EquipmentIndex.None;
					EquipmentIndex equipmentIndex4 = EquipmentIndex.None;
					EquipmentIndex equipmentIndex5 = EquipmentIndex.None;
					EquipmentIndex equipmentIndex6 = EquipmentIndex.WeaponItemBeginSlot;
					while (equipmentIndex6 < EquipmentIndex.ExtraWeaponSlot)
					{
						if (!isConsumable)
						{
							goto IL_19F;
						}
						if (equipmentIndex4 != EquipmentIndex.None && !agentPickingUp.Equipment[equipmentIndex6].IsEmpty && agentPickingUp.Equipment[equipmentIndex6].IsEqualTo(weaponBeingPickedUp) && agentPickingUp.Equipment[equipmentIndex6].HasEnoughSpaceForAmount((int)weaponBeingPickedUp.Amount))
						{
							equipmentIndex4 = equipmentIndex6;
						}
						else
						{
							if (equipmentIndex5 != EquipmentIndex.None || agentPickingUp.Equipment[equipmentIndex6].IsEmpty || !agentPickingUp.Equipment[equipmentIndex6].IsSameType(weaponBeingPickedUp) || !agentPickingUp.Equipment[equipmentIndex6].HasEnoughSpaceForAmount((int)weaponBeingPickedUp.Amount))
							{
								goto IL_19F;
							}
							equipmentIndex5 = equipmentIndex6;
						}
						IL_1C0:
						equipmentIndex6++;
						continue;
						IL_19F:
						if (equipmentIndex3 == EquipmentIndex.None && agentPickingUp.Equipment[equipmentIndex6].IsEmpty)
						{
							equipmentIndex3 = equipmentIndex6;
							goto IL_1C0;
						}
						goto IL_1C0;
					}
					if (flag2)
					{
						equipmentIndex = equipmentIndex2;
					}
					else if (equipmentIndex4 != EquipmentIndex.None)
					{
						equipmentIndex = equipmentIndex5;
					}
					else if (flag3)
					{
						equipmentIndex = equipmentIndex2;
					}
					else if (equipmentIndex5 != EquipmentIndex.None)
					{
						equipmentIndex = equipmentIndex5;
					}
					else if (equipmentIndex3 != EquipmentIndex.None)
					{
						equipmentIndex = equipmentIndex3;
					}
				}
				else
				{
					bool isConsumable2 = weaponBeingPickedUp.Item.PrimaryWeapon.IsConsumable;
					if (isConsumable2 && weaponBeingPickedUp.Amount == 0)
					{
						equipmentIndex = EquipmentIndex.None;
					}
					else
					{
						if (flag && equipmentIndex2 != EquipmentIndex.None)
						{
							for (int i = 0; i < 4; i++)
							{
								if (i != (int)equipmentIndex2 && !agentPickingUp.Equipment[i].IsEmpty && agentPickingUp.Equipment[i].Item.ItemFlags.HasAnyFlag(ItemFlags.HeldInOffHand))
								{
									equipmentIndex = equipmentIndex2;
									break;
								}
							}
						}
						if (equipmentIndex == EquipmentIndex.None && isConsumable2)
						{
							for (EquipmentIndex equipmentIndex7 = EquipmentIndex.WeaponItemBeginSlot; equipmentIndex7 < EquipmentIndex.ExtraWeaponSlot; equipmentIndex7++)
							{
								if (!agentPickingUp.Equipment[equipmentIndex7].IsEmpty && agentPickingUp.Equipment[equipmentIndex7].IsSameType(weaponBeingPickedUp) && agentPickingUp.Equipment[equipmentIndex7].Amount < agentPickingUp.Equipment[equipmentIndex7].ModifiedMaxAmount)
								{
									equipmentIndex = equipmentIndex7;
									break;
								}
							}
						}
						if (equipmentIndex == EquipmentIndex.None)
						{
							for (EquipmentIndex equipmentIndex8 = EquipmentIndex.WeaponItemBeginSlot; equipmentIndex8 < EquipmentIndex.ExtraWeaponSlot; equipmentIndex8++)
							{
								if (agentPickingUp.Equipment[equipmentIndex8].IsEmpty)
								{
									equipmentIndex = equipmentIndex8;
									break;
								}
							}
						}
						if (equipmentIndex == EquipmentIndex.None)
						{
							for (EquipmentIndex equipmentIndex9 = EquipmentIndex.WeaponItemBeginSlot; equipmentIndex9 < EquipmentIndex.ExtraWeaponSlot; equipmentIndex9++)
							{
								if (!agentPickingUp.Equipment[equipmentIndex9].IsEmpty && agentPickingUp.Equipment[equipmentIndex9].IsAnyConsumable() && agentPickingUp.Equipment[equipmentIndex9].Amount == 0)
								{
									equipmentIndex = equipmentIndex9;
									break;
								}
							}
						}
						if (equipmentIndex == EquipmentIndex.None && !missionWeapon.IsEmpty)
						{
							equipmentIndex = equipmentIndex2;
						}
						if (equipmentIndex == EquipmentIndex.None)
						{
							equipmentIndex = EquipmentIndex.WeaponItemBeginSlot;
						}
					}
				}
			}
			return equipmentIndex;
		}

		// Token: 0x0600223B RID: 8763 RVA: 0x00078E94 File Offset: 0x00077094
		public bool HasAmmo(EquipmentIndex equipmentIndex, out int rangedUsageIndex, out bool hasLoadedAmmo, out bool noAmmoInThisSlot)
		{
			hasLoadedAmmo = false;
			noAmmoInThisSlot = false;
			MissionWeapon missionWeapon = this._weaponSlots[(int)equipmentIndex];
			rangedUsageIndex = missionWeapon.GetRangedUsageIndex();
			if (rangedUsageIndex >= 0)
			{
				if (missionWeapon.Ammo > 0)
				{
					hasLoadedAmmo = true;
					return true;
				}
				noAmmoInThisSlot = (missionWeapon.IsAnyConsumable() && missionWeapon.Amount == 0);
				for (EquipmentIndex equipmentIndex2 = EquipmentIndex.WeaponItemBeginSlot; equipmentIndex2 < EquipmentIndex.NumAllWeaponSlots; equipmentIndex2++)
				{
					MissionWeapon missionWeapon2 = this[(int)equipmentIndex2];
					if (!missionWeapon2.IsEmpty && missionWeapon2.HasAnyUsageWithWeaponClass(missionWeapon.GetWeaponComponentDataForUsage(rangedUsageIndex).AmmoClass) && this[(int)equipmentIndex2].ModifiedMaxAmount > 1 && missionWeapon2.Amount > 0)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x0600223C RID: 8764 RVA: 0x00078F40 File Offset: 0x00077140
		public int GetAmmoAmount(EquipmentIndex weaponIndex)
		{
			if (this[weaponIndex].IsAnyConsumable() && this[weaponIndex].ModifiedMaxAmount <= 1)
			{
				return (int)this[weaponIndex].ModifiedMaxAmount;
			}
			int num = 0;
			for (EquipmentIndex equipmentIndex = EquipmentIndex.WeaponItemBeginSlot; equipmentIndex < EquipmentIndex.NumAllWeaponSlots; equipmentIndex++)
			{
				if (!this[(int)equipmentIndex].IsEmpty && this[(int)equipmentIndex].CurrentUsageItem.WeaponClass == this[weaponIndex].CurrentUsageItem.AmmoClass && this[(int)equipmentIndex].ModifiedMaxAmount > 1)
				{
					num += (int)this[(int)equipmentIndex].Amount;
				}
			}
			return num;
		}

		// Token: 0x0600223D RID: 8765 RVA: 0x00078FF0 File Offset: 0x000771F0
		public int GetMaxAmmo(EquipmentIndex weaponIndex)
		{
			if (this[weaponIndex].IsAnyConsumable() && this[weaponIndex].ModifiedMaxAmount <= 1)
			{
				return (int)this[weaponIndex].ModifiedMaxAmount;
			}
			int num = 0;
			for (EquipmentIndex equipmentIndex = EquipmentIndex.WeaponItemBeginSlot; equipmentIndex < EquipmentIndex.NumAllWeaponSlots; equipmentIndex++)
			{
				if (!this[(int)equipmentIndex].IsEmpty && this[(int)equipmentIndex].CurrentUsageItem.WeaponClass == this[weaponIndex].CurrentUsageItem.AmmoClass && this[(int)equipmentIndex].ModifiedMaxAmount > 1)
				{
					num += (int)this[(int)equipmentIndex].ModifiedMaxAmount;
				}
			}
			return num;
		}

		// Token: 0x0600223E RID: 8766 RVA: 0x000790A0 File Offset: 0x000772A0
		public void GetAmmoCountAndIndexOfType(ItemObject.ItemTypeEnum itemType, out int ammoCount, out EquipmentIndex eIndex, EquipmentIndex equippedIndex = EquipmentIndex.None)
		{
			ItemObject.ItemTypeEnum ammoTypeForItemType = ItemObject.GetAmmoTypeForItemType(itemType);
			ItemObject itemObject;
			if (equippedIndex != EquipmentIndex.None)
			{
				itemObject = this[equippedIndex].Item;
				ammoCount = 0;
			}
			else
			{
				itemObject = null;
				ammoCount = -1;
			}
			eIndex = equippedIndex;
			if (ammoTypeForItemType != ItemObject.ItemTypeEnum.Invalid)
			{
				for (EquipmentIndex equipmentIndex = EquipmentIndex.Weapon3; equipmentIndex >= EquipmentIndex.WeaponItemBeginSlot; equipmentIndex--)
				{
					if (!this[equipmentIndex].IsEmpty && this[equipmentIndex].Item.Type == ammoTypeForItemType)
					{
						int amount = (int)this[equipmentIndex].Amount;
						if (amount > 0)
						{
							if (itemObject == null)
							{
								eIndex = equipmentIndex;
								itemObject = this[equipmentIndex].Item;
								ammoCount = amount;
							}
							else if (itemObject.Id == this[equipmentIndex].Item.Id)
							{
								ammoCount += amount;
							}
						}
					}
				}
			}
		}

		// Token: 0x0600223F RID: 8767 RVA: 0x00079174 File Offset: 0x00077374
		public static bool DoesWeaponFitToSlot(EquipmentIndex slotIndex, MissionWeapon weapon)
		{
			bool result;
			if (weapon.IsEmpty)
			{
				result = true;
			}
			else if (weapon.Item.ItemFlags.HasAnyFlag(ItemFlags.DropOnWeaponChange | ItemFlags.DropOnAnyAction))
			{
				result = (slotIndex == EquipmentIndex.ExtraWeaponSlot);
			}
			else
			{
				result = (slotIndex >= EquipmentIndex.WeaponItemBeginSlot && slotIndex < EquipmentIndex.ExtraWeaponSlot);
			}
			return result;
		}

		// Token: 0x06002240 RID: 8768 RVA: 0x000791BC File Offset: 0x000773BC
		public void CheckLoadedAmmos()
		{
			for (EquipmentIndex equipmentIndex = EquipmentIndex.WeaponItemBeginSlot; equipmentIndex < EquipmentIndex.NumAllWeaponSlots; equipmentIndex++)
			{
				if (!this[equipmentIndex].IsEmpty && this[equipmentIndex].Item.PrimaryWeapon.WeaponClass == WeaponClass.Crossbow)
				{
					int num;
					EquipmentIndex equipmentIndex2;
					this.GetAmmoCountAndIndexOfType(this[equipmentIndex].Item.Type, out num, out equipmentIndex2, EquipmentIndex.None);
					if (equipmentIndex2 != EquipmentIndex.None)
					{
						MissionWeapon ammoWeapon = this._weaponSlots[(int)equipmentIndex2].Consume(MathF.Min(this[equipmentIndex].MaxAmmo, this._weaponSlots[(int)equipmentIndex2].Amount));
						this._weaponSlots[(int)equipmentIndex].ReloadAmmo(ammoWeapon, this._weaponSlots[(int)equipmentIndex].ReloadPhaseCount);
					}
				}
			}
			this._cache.InvalidateOnWeaponAmmoUpdated();
		}

		// Token: 0x06002241 RID: 8769 RVA: 0x00079296 File Offset: 0x00077496
		public void SetUsageIndexOfSlot(EquipmentIndex slotIndex, int usageIndex)
		{
			this._weaponSlots[(int)slotIndex].CurrentUsageIndex = usageIndex;
			this._cache.InvalidateOnWeaponUsageIndexUpdated();
		}

		// Token: 0x06002242 RID: 8770 RVA: 0x000792B5 File Offset: 0x000774B5
		public void SetReloadPhaseOfSlot(EquipmentIndex slotIndex, short reloadPhase)
		{
			this._weaponSlots[(int)slotIndex].ReloadPhase = reloadPhase;
		}

		// Token: 0x06002243 RID: 8771 RVA: 0x000792CC File Offset: 0x000774CC
		public void SetAmountOfSlot(EquipmentIndex slotIndex, short dataValue, bool addOverflowToMaxAmount = false)
		{
			if (addOverflowToMaxAmount)
			{
				short num = dataValue - this._weaponSlots[(int)slotIndex].Amount;
				if (num > 0)
				{
					this._weaponSlots[(int)slotIndex].AddExtraModifiedMaxValue(num);
				}
			}
			short amount = this._weaponSlots[(int)slotIndex].Amount;
			this._weaponSlots[(int)slotIndex].Amount = dataValue;
			this._cache.InvalidateOnWeaponAmmoUpdated();
			if ((amount != 0 && dataValue == 0) || (amount == 0 && dataValue != 0))
			{
				this._cache.InvalidateOnWeaponAmmoAvailabilityChanged();
			}
		}

		// Token: 0x06002244 RID: 8772 RVA: 0x00079350 File Offset: 0x00077550
		public void SetHitPointsOfSlot(EquipmentIndex slotIndex, short dataValue, bool addOverflowToMaxHitPoints = false)
		{
			if (addOverflowToMaxHitPoints)
			{
				short num = dataValue - this._weaponSlots[(int)slotIndex].HitPoints;
				if (num > 0)
				{
					this._weaponSlots[(int)slotIndex].AddExtraModifiedMaxValue(num);
				}
			}
			this._weaponSlots[(int)slotIndex].HitPoints = dataValue;
			this._cache.InvalidateOnWeaponHitPointsUpdated();
			if (dataValue == 0)
			{
				this._cache.InvalidateOnWeaponDestroyed();
			}
		}

		// Token: 0x06002245 RID: 8773 RVA: 0x000793B8 File Offset: 0x000775B8
		public void SetReloadedAmmoOfSlot(EquipmentIndex slotIndex, EquipmentIndex ammoSlotIndex, short totalAmmo)
		{
			if (ammoSlotIndex == EquipmentIndex.None)
			{
				this._weaponSlots[(int)slotIndex].SetAmmo(MissionWeapon.Invalid);
			}
			else
			{
				MissionWeapon ammo = this._weaponSlots[(int)ammoSlotIndex];
				ammo.Amount = totalAmmo;
				this._weaponSlots[(int)slotIndex].SetAmmo(ammo);
			}
			this._cache.InvalidateOnWeaponAmmoUpdated();
		}

		// Token: 0x06002246 RID: 8774 RVA: 0x00079413 File Offset: 0x00077613
		public void SetConsumedAmmoOfSlot(EquipmentIndex slotIndex, short count)
		{
			this._weaponSlots[(int)slotIndex].ConsumeAmmo(count);
			this._cache.InvalidateOnWeaponAmmoUpdated();
		}

		// Token: 0x06002247 RID: 8775 RVA: 0x00079432 File Offset: 0x00077632
		public void AttachWeaponToWeaponInSlot(EquipmentIndex slotIndex, ref MissionWeapon weapon, ref MatrixFrame attachLocalFrame)
		{
			this._weaponSlots[(int)slotIndex].AttachWeapon(weapon, ref attachLocalFrame);
		}

		// Token: 0x06002248 RID: 8776 RVA: 0x0007944C File Offset: 0x0007764C
		public bool HasShield()
		{
			for (EquipmentIndex equipmentIndex = EquipmentIndex.WeaponItemBeginSlot; equipmentIndex < EquipmentIndex.NumAllWeaponSlots; equipmentIndex++)
			{
				WeaponComponentData currentUsageItem = this._weaponSlots[(int)equipmentIndex].CurrentUsageItem;
				if (currentUsageItem != null && currentUsageItem.IsShield)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06002249 RID: 8777 RVA: 0x00079488 File Offset: 0x00077688
		public bool HasAnyWeapon()
		{
			for (EquipmentIndex equipmentIndex = EquipmentIndex.WeaponItemBeginSlot; equipmentIndex < EquipmentIndex.NumAllWeaponSlots; equipmentIndex++)
			{
				if (this._weaponSlots[(int)equipmentIndex].CurrentUsageItem != null)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600224A RID: 8778 RVA: 0x000794B8 File Offset: 0x000776B8
		public bool HasAnyWeaponWithFlags(WeaponFlags flags)
		{
			for (EquipmentIndex equipmentIndex = EquipmentIndex.WeaponItemBeginSlot; equipmentIndex < EquipmentIndex.NumAllWeaponSlots; equipmentIndex++)
			{
				WeaponComponentData currentUsageItem = this._weaponSlots[(int)equipmentIndex].CurrentUsageItem;
				if (currentUsageItem != null && currentUsageItem.WeaponFlags.HasAllFlags(flags))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600224B RID: 8779 RVA: 0x000794F8 File Offset: 0x000776F8
		public bool HasAnyWeaponWithItemUsageSetFlags(ItemObject.ItemUsageSetFlags flags)
		{
			for (EquipmentIndex equipmentIndex = EquipmentIndex.WeaponItemBeginSlot; equipmentIndex < EquipmentIndex.NumAllWeaponSlots; equipmentIndex++)
			{
				MissionWeapon missionWeapon = this._weaponSlots[(int)equipmentIndex];
				if (missionWeapon.HasAnyUsageWithItemUsageSetFlags(flags))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600224C RID: 8780 RVA: 0x0007952C File Offset: 0x0007772C
		public ItemObject GetBanner()
		{
			ItemObject result = null;
			MissionWeapon missionWeapon = this._weaponSlots[4];
			ItemObject item = missionWeapon.Item;
			if (item != null && item.IsBannerItem && item.BannerComponent != null)
			{
				result = item;
			}
			return result;
		}

		// Token: 0x0600224D RID: 8781 RVA: 0x00079568 File Offset: 0x00077768
		public bool HasRangedWeapon(WeaponClass requiredAmmoClass = WeaponClass.Undefined)
		{
			for (EquipmentIndex equipmentIndex = EquipmentIndex.WeaponItemBeginSlot; equipmentIndex < EquipmentIndex.NumAllWeaponSlots; equipmentIndex++)
			{
				WeaponComponentData currentUsageItem = this._weaponSlots[(int)equipmentIndex].CurrentUsageItem;
				if (currentUsageItem != null && currentUsageItem.IsRangedWeapon && (requiredAmmoClass == WeaponClass.Undefined || currentUsageItem.AmmoClass == requiredAmmoClass))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600224E RID: 8782 RVA: 0x000795B0 File Offset: 0x000777B0
		public bool ContainsNonConsumableRangedWeaponWithAmmo()
		{
			this._cacheLock.EnterReadLock();
			try
			{
				if (this._cache.IsValid(MissionEquipment.MissionEquipmentCache.CachedBool.ContainsNonConsumableRangedWeaponWithAmmo))
				{
					return this._cache.GetValue(MissionEquipment.MissionEquipmentCache.CachedBool.ContainsNonConsumableRangedWeaponWithAmmo);
				}
			}
			finally
			{
				this._cacheLock.ExitReadLock();
			}
			this._cacheLock.EnterWriteLock();
			bool value;
			try
			{
				if (!this._cache.IsValid(MissionEquipment.MissionEquipmentCache.CachedBool.ContainsNonConsumableRangedWeaponWithAmmo))
				{
					this.GatherInformationAndUpdateCache();
				}
				value = this._cache.GetValue(MissionEquipment.MissionEquipmentCache.CachedBool.ContainsNonConsumableRangedWeaponWithAmmo);
			}
			finally
			{
				this._cacheLock.ExitWriteLock();
			}
			return value;
		}

		// Token: 0x0600224F RID: 8783 RVA: 0x0007964C File Offset: 0x0007784C
		public bool ContainsMeleeWeapon()
		{
			this._cacheLock.EnterReadLock();
			try
			{
				if (this._cache.IsValid(MissionEquipment.MissionEquipmentCache.CachedBool.ContainsMeleeWeapon))
				{
					return this._cache.GetValue(MissionEquipment.MissionEquipmentCache.CachedBool.ContainsMeleeWeapon);
				}
			}
			finally
			{
				this._cacheLock.ExitReadLock();
			}
			this._cacheLock.EnterWriteLock();
			bool value;
			try
			{
				if (!this._cache.IsValid(MissionEquipment.MissionEquipmentCache.CachedBool.ContainsMeleeWeapon))
				{
					this.GatherInformationAndUpdateCache();
				}
				value = this._cache.GetValue(MissionEquipment.MissionEquipmentCache.CachedBool.ContainsMeleeWeapon);
			}
			finally
			{
				this._cacheLock.ExitWriteLock();
			}
			return value;
		}

		// Token: 0x06002250 RID: 8784 RVA: 0x000796E8 File Offset: 0x000778E8
		public bool ContainsShield()
		{
			this._cacheLock.EnterReadLock();
			try
			{
				if (this._cache.IsValid(MissionEquipment.MissionEquipmentCache.CachedBool.ContainsShield))
				{
					return this._cache.GetValue(MissionEquipment.MissionEquipmentCache.CachedBool.ContainsShield);
				}
			}
			finally
			{
				this._cacheLock.ExitReadLock();
			}
			this._cacheLock.EnterWriteLock();
			bool value;
			try
			{
				if (!this._cache.IsValid(MissionEquipment.MissionEquipmentCache.CachedBool.ContainsShield))
				{
					this.GatherInformationAndUpdateCache();
				}
				value = this._cache.GetValue(MissionEquipment.MissionEquipmentCache.CachedBool.ContainsShield);
			}
			finally
			{
				this._cacheLock.ExitWriteLock();
			}
			return value;
		}

		// Token: 0x06002251 RID: 8785 RVA: 0x00079784 File Offset: 0x00077984
		public bool ContainsSpear()
		{
			this._cacheLock.EnterReadLock();
			try
			{
				if (this._cache.IsValid(MissionEquipment.MissionEquipmentCache.CachedBool.ContainsSpear))
				{
					return this._cache.GetValue(MissionEquipment.MissionEquipmentCache.CachedBool.ContainsSpear);
				}
			}
			finally
			{
				this._cacheLock.ExitReadLock();
			}
			this._cacheLock.EnterWriteLock();
			bool value;
			try
			{
				if (!this._cache.IsValid(MissionEquipment.MissionEquipmentCache.CachedBool.ContainsSpear))
				{
					this.GatherInformationAndUpdateCache();
				}
				value = this._cache.GetValue(MissionEquipment.MissionEquipmentCache.CachedBool.ContainsSpear);
			}
			finally
			{
				this._cacheLock.ExitWriteLock();
			}
			return value;
		}

		// Token: 0x06002252 RID: 8786 RVA: 0x00079820 File Offset: 0x00077A20
		public bool ContainsThrownWeapon()
		{
			this._cacheLock.EnterReadLock();
			try
			{
				if (this._cache.IsValid(MissionEquipment.MissionEquipmentCache.CachedBool.ContainsThrownWeapon))
				{
					return this._cache.GetValue(MissionEquipment.MissionEquipmentCache.CachedBool.ContainsThrownWeapon);
				}
			}
			finally
			{
				this._cacheLock.ExitReadLock();
			}
			this._cacheLock.EnterWriteLock();
			bool value;
			try
			{
				if (!this._cache.IsValid(MissionEquipment.MissionEquipmentCache.CachedBool.ContainsThrownWeapon))
				{
					this.GatherInformationAndUpdateCache();
				}
				value = this._cache.GetValue(MissionEquipment.MissionEquipmentCache.CachedBool.ContainsThrownWeapon);
			}
			finally
			{
				this._cacheLock.ExitWriteLock();
			}
			return value;
		}

		// Token: 0x06002253 RID: 8787 RVA: 0x000798BC File Offset: 0x00077ABC
		private void GatherInformationAndUpdateCache()
		{
			bool value;
			bool value2;
			bool value3;
			bool value4;
			bool value5;
			this.GatherInformation(out value, out value2, out value3, out value4, out value5);
			this._cache.UpdateAndMarkValid(MissionEquipment.MissionEquipmentCache.CachedBool.ContainsMeleeWeapon, value);
			this._cache.UpdateAndMarkValid(MissionEquipment.MissionEquipmentCache.CachedBool.ContainsShield, value2);
			this._cache.UpdateAndMarkValid(MissionEquipment.MissionEquipmentCache.CachedBool.ContainsSpear, value3);
			this._cache.UpdateAndMarkValid(MissionEquipment.MissionEquipmentCache.CachedBool.ContainsNonConsumableRangedWeaponWithAmmo, value4);
			this._cache.UpdateAndMarkValid(MissionEquipment.MissionEquipmentCache.CachedBool.ContainsThrownWeapon, value5);
		}

		// Token: 0x06002254 RID: 8788 RVA: 0x0007991C File Offset: 0x00077B1C
		private void GatherInformation(out bool containsMeleeWeapon, out bool containsShield, out bool containsSpear, out bool containsNonConsumableRangedWeaponWithAmmo, out bool containsThrownWeapon)
		{
			containsMeleeWeapon = false;
			containsShield = false;
			containsSpear = false;
			containsNonConsumableRangedWeaponWithAmmo = false;
			containsThrownWeapon = false;
			for (EquipmentIndex equipmentIndex = EquipmentIndex.WeaponItemBeginSlot; equipmentIndex < EquipmentIndex.NumAllWeaponSlots; equipmentIndex++)
			{
				bool flag;
				bool flag2;
				bool flag3;
				bool flag4;
				bool flag5;
				WeaponClass weaponClass;
				this._weaponSlots[(int)equipmentIndex].GatherInformationFromWeapon(out flag, out flag2, out flag3, out flag4, out flag5, out weaponClass);
				containsMeleeWeapon = (containsMeleeWeapon || flag);
				containsShield = (containsShield || flag2);
				containsSpear = (containsSpear || flag3);
				containsThrownWeapon = (containsThrownWeapon || flag5);
				if (flag4)
				{
					containsNonConsumableRangedWeaponWithAmmo = (containsNonConsumableRangedWeaponWithAmmo || this.GetAmmoAmount(equipmentIndex) > 0);
				}
			}
		}

		// Token: 0x06002255 RID: 8789 RVA: 0x00079998 File Offset: 0x00077B98
		public void SetGlossMultipliersOfWeaponsRandomly(int seed)
		{
			for (EquipmentIndex equipmentIndex = EquipmentIndex.WeaponItemBeginSlot; equipmentIndex < EquipmentIndex.NumAllWeaponSlots; equipmentIndex++)
			{
				this._weaponSlots[(int)equipmentIndex].SetRandomGlossMultiplier(seed);
			}
		}

		// Token: 0x04000D58 RID: 3416
		private readonly ReaderWriterLockSlim _cacheLock = new ReaderWriterLockSlim();

		// Token: 0x04000D59 RID: 3417
		public Action OnWeaponSlotUpdated;

		// Token: 0x04000D5A RID: 3418
		private readonly MissionWeapon[] _weaponSlots;

		// Token: 0x04000D5B RID: 3419
		private MissionEquipment.MissionEquipmentCache _cache;

		// Token: 0x02000544 RID: 1348
		private struct MissionEquipmentCache
		{
			// Token: 0x06003CF1 RID: 15601 RVA: 0x000F36EB File Offset: 0x000F18EB
			public void Initialize()
			{
				this._cachedBool = default(StackArray.StackArray5Bool);
				this._validity = default(StackArray.StackArray6Bool);
			}

			// Token: 0x06003CF2 RID: 15602 RVA: 0x000F3705 File Offset: 0x000F1905
			public bool IsValid(MissionEquipment.MissionEquipmentCache.CachedBool queriedData)
			{
				return this._validity[(int)queriedData];
			}

			// Token: 0x06003CF3 RID: 15603 RVA: 0x000F3714 File Offset: 0x000F1914
			public void UpdateAndMarkValid(MissionEquipment.MissionEquipmentCache.CachedBool data, bool value)
			{
				this._cachedBool[(int)data] = value;
				this._validity[(int)data] = true;
			}

			// Token: 0x06003CF4 RID: 15604 RVA: 0x000F373D File Offset: 0x000F193D
			public bool GetValue(MissionEquipment.MissionEquipmentCache.CachedBool data)
			{
				return this._cachedBool[(int)data];
			}

			// Token: 0x06003CF5 RID: 15605 RVA: 0x000F374B File Offset: 0x000F194B
			public bool IsValid(MissionEquipment.MissionEquipmentCache.CachedFloat queriedData)
			{
				return this._validity[(int)(5 + queriedData)];
			}

			// Token: 0x06003CF6 RID: 15606 RVA: 0x000F375C File Offset: 0x000F195C
			public void UpdateAndMarkValid(MissionEquipment.MissionEquipmentCache.CachedFloat data, float value)
			{
				this._cachedFloat = value;
				this._validity[(int)(5 + data)] = true;
			}

			// Token: 0x06003CF7 RID: 15607 RVA: 0x000F3781 File Offset: 0x000F1981
			public float GetValue(MissionEquipment.MissionEquipmentCache.CachedFloat data)
			{
				return this._cachedFloat;
			}

			// Token: 0x06003CF8 RID: 15608 RVA: 0x000F378C File Offset: 0x000F198C
			public void InvalidateOnWeaponSlotUpdated()
			{
				this._validity[0] = false;
				this._validity[1] = false;
				this._validity[2] = false;
				this._validity[3] = false;
				this._validity[4] = false;
				this._validity[5] = false;
			}

			// Token: 0x06003CF9 RID: 15609 RVA: 0x000F37E7 File Offset: 0x000F19E7
			public void InvalidateOnWeaponUsageIndexUpdated()
			{
			}

			// Token: 0x06003CFA RID: 15610 RVA: 0x000F37E9 File Offset: 0x000F19E9
			public void InvalidateOnWeaponAmmoUpdated()
			{
				this._validity[5] = false;
			}

			// Token: 0x06003CFB RID: 15611 RVA: 0x000F37F8 File Offset: 0x000F19F8
			public void InvalidateOnWeaponAmmoAvailabilityChanged()
			{
				this._validity[3] = false;
			}

			// Token: 0x06003CFC RID: 15612 RVA: 0x000F3807 File Offset: 0x000F1A07
			public void InvalidateOnWeaponHitPointsUpdated()
			{
				this._validity[5] = false;
			}

			// Token: 0x06003CFD RID: 15613 RVA: 0x000F3816 File Offset: 0x000F1A16
			public void InvalidateOnWeaponDestroyed()
			{
				this._validity[1] = false;
			}

			// Token: 0x04001DBE RID: 7614
			private const int CachedBoolCount = 5;

			// Token: 0x04001DBF RID: 7615
			private const int CachedFloatCount = 1;

			// Token: 0x04001DC0 RID: 7616
			private float _cachedFloat;

			// Token: 0x04001DC1 RID: 7617
			private StackArray.StackArray5Bool _cachedBool;

			// Token: 0x04001DC2 RID: 7618
			private StackArray.StackArray6Bool _validity;

			// Token: 0x020006BB RID: 1723
			public enum CachedBool
			{
				// Token: 0x04002353 RID: 9043
				ContainsMeleeWeapon,
				// Token: 0x04002354 RID: 9044
				ContainsShield,
				// Token: 0x04002355 RID: 9045
				ContainsSpear,
				// Token: 0x04002356 RID: 9046
				ContainsNonConsumableRangedWeaponWithAmmo,
				// Token: 0x04002357 RID: 9047
				ContainsThrownWeapon,
				// Token: 0x04002358 RID: 9048
				Count
			}

			// Token: 0x020006BC RID: 1724
			public enum CachedFloat
			{
				// Token: 0x0400235A RID: 9050
				TotalWeightOfWeapons,
				// Token: 0x0400235B RID: 9051
				Count
			}
		}
	}
}
