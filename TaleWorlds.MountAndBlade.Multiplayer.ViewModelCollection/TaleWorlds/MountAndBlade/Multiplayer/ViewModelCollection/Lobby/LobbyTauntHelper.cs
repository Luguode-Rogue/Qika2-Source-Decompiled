using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.Diamond.Cosmetics.CosmeticTypes;
using TaleWorlds.ObjectSystem;

namespace TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.Lobby
{
	// Token: 0x02000025 RID: 37
	internal static class LobbyTauntHelper
	{
		// Token: 0x06000295 RID: 661 RVA: 0x0000A420 File Offset: 0x00008620
		public static Equipment PrepareForTaunt(Equipment originalEquipment, TauntCosmeticElement taunt, bool doNotAddComplimentaryWeapons = false)
		{
			TauntUsageManager.TauntUsageSet usageSet = TauntUsageManager.Instance.GetUsageSet(taunt.Id);
			MBReadOnlyList<TauntUsageManager.TauntUsage> mbreadOnlyList = (usageSet != null) ? usageSet.GetUsages() : null;
			if (mbreadOnlyList == null || mbreadOnlyList.Count == 0)
			{
				return originalEquipment;
			}
			Equipment equipment = new Equipment(originalEquipment);
			EquipmentIndex equipmentIndex;
			EquipmentIndex equipmentIndex2;
			bool flag;
			equipment.GetInitialWeaponIndicesToEquip(out equipmentIndex, out equipmentIndex2, out flag, Equipment.InitialWeaponEquipPreference.Any);
			WeaponComponentData weaponComponentData;
			if (equipmentIndex == EquipmentIndex.None)
			{
				weaponComponentData = null;
			}
			else
			{
				ItemObject item = equipment[equipmentIndex].Item;
				weaponComponentData = ((item != null) ? item.PrimaryWeapon : null);
			}
			WeaponComponentData mainHandWeapon = weaponComponentData;
			WeaponComponentData offhandWeapon = null;
			if (!flag && equipmentIndex2 != EquipmentIndex.None)
			{
				ItemObject item2 = equipment[equipmentIndex2].Item;
				offhandWeapon = ((item2 != null) ? item2.PrimaryWeapon : null);
			}
			using (List<TauntUsageManager.TauntUsage>.Enumerator enumerator = mbreadOnlyList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.IsSuitable(false, true, mainHandWeapon, offhandWeapon))
					{
						return equipment;
					}
				}
			}
			TauntUsageManager.TauntUsage tauntUsage = mbreadOnlyList.FirstOrDefault((TauntUsageManager.TauntUsage u) => !u.UsageFlag.HasAnyFlag(TauntUsageManager.TauntUsage.TauntUsageFlag.RequiresBow | TauntUsageManager.TauntUsage.TauntUsageFlag.RequiresShield)) ?? mbreadOnlyList[0];
			for (EquipmentIndex equipmentIndex3 = EquipmentIndex.WeaponItemBeginSlot; equipmentIndex3 < EquipmentIndex.NumAllWeaponSlots; equipmentIndex3++)
			{
				equipment[equipmentIndex3] = default(EquipmentElement);
			}
			List<ItemObject> list = MBObjectManager.Instance.GetObjectTypeList<ItemObject>().ToList<ItemObject>();
			list.Sort((ItemObject first, ItemObject second) => first.Value.CompareTo(second.Value));
			EquipmentIndex equipmentIndex4 = EquipmentIndex.WeaponItemBeginSlot;
			if (tauntUsage.UsageFlag.HasAnyFlag(TauntUsageManager.TauntUsage.TauntUsageFlag.RequiresBow))
			{
				ItemObject randomElementWithPredicate = list.GetRandomElementWithPredicate(delegate(ItemObject i)
				{
					WeaponComponentData primaryWeapon = i.PrimaryWeapon;
					return CosmeticsManagerHelper.IsWeaponClassBow((primaryWeapon != null) ? primaryWeapon.WeaponClass : WeaponClass.Undefined);
				});
				if (!equipment.TryAddElement(ref equipmentIndex4, new EquipmentElement(randomElementWithPredicate, null, null, false)))
				{
					return equipment;
				}
				ItemObject randomElementWithPredicate2 = list.GetRandomElementWithPredicate(delegate(ItemObject i)
				{
					WeaponComponentData primaryWeapon = i.PrimaryWeapon;
					return primaryWeapon != null && primaryWeapon.WeaponClass == WeaponClass.Arrow;
				});
				equipment.TryAddElement(ref equipmentIndex4, new EquipmentElement(randomElementWithPredicate2, null, null, false));
				return equipment;
			}
			else
			{
				if (tauntUsage.UsageFlag.HasAnyFlag(TauntUsageManager.TauntUsage.TauntUsageFlag.RequiresShield))
				{
					ItemObject randomElementWithPredicate3 = list.GetRandomElementWithPredicate(delegate(ItemObject i)
					{
						WeaponComponentData primaryWeapon = i.PrimaryWeapon;
						return CosmeticsManagerHelper.IsWeaponClassShield((primaryWeapon != null) ? primaryWeapon.WeaponClass : WeaponClass.Undefined);
					});
					if (!equipment.TryAddElement(ref equipmentIndex4, new EquipmentElement(randomElementWithPredicate3, null, null, false)))
					{
						return equipment;
					}
					if (!tauntUsage.UsageFlag.HasAnyFlag(TauntUsageManager.TauntUsage.TauntUsageFlag.UnsuitableForOneHanded))
					{
						ItemObject randomElementWithPredicate4 = list.GetRandomElementWithPredicate(delegate(ItemObject i)
						{
							WeaponComponentData primaryWeapon = i.PrimaryWeapon;
							return CosmeticsManagerHelper.IsWeaponClassOneHanded((primaryWeapon != null) ? primaryWeapon.WeaponClass : WeaponClass.Undefined);
						});
						equipment.TryAddElement(ref equipmentIndex4, new EquipmentElement(randomElementWithPredicate4, null, null, false));
						return equipment;
					}
				}
				if (!tauntUsage.UsageFlag.HasAnyFlag(TauntUsageManager.TauntUsage.TauntUsageFlag.UnsuitableForTwoHanded))
				{
					ItemObject randomElementWithPredicate5 = list.GetRandomElementWithPredicate(delegate(ItemObject i)
					{
						WeaponComponentData primaryWeapon = i.PrimaryWeapon;
						return CosmeticsManagerHelper.IsWeaponClassTwoHanded((primaryWeapon != null) ? primaryWeapon.WeaponClass : WeaponClass.Undefined);
					});
					if (!equipment.TryAddElement(ref equipmentIndex4, new EquipmentElement(randomElementWithPredicate5, null, null, false)))
					{
						return equipment;
					}
					if (tauntUsage.IsSuitable(false, true, randomElementWithPredicate5.PrimaryWeapon, null))
					{
						return equipment;
					}
				}
				if (!tauntUsage.UsageFlag.HasAnyFlag(TauntUsageManager.TauntUsage.TauntUsageFlag.UnsuitableForOneHanded))
				{
					ItemObject randomElementWithPredicate6 = list.GetRandomElementWithPredicate(delegate(ItemObject i)
					{
						WeaponComponentData primaryWeapon = i.PrimaryWeapon;
						return CosmeticsManagerHelper.IsWeaponClassOneHanded((primaryWeapon != null) ? primaryWeapon.WeaponClass : WeaponClass.Undefined);
					});
					if (!equipment.TryAddElement(ref equipmentIndex4, new EquipmentElement(randomElementWithPredicate6, null, null, false)))
					{
						return equipment;
					}
					if (tauntUsage.IsSuitable(false, true, randomElementWithPredicate6.PrimaryWeapon, null))
					{
						return equipment;
					}
				}
				if (!tauntUsage.UsageFlag.HasAnyFlag(TauntUsageManager.TauntUsage.TauntUsageFlag.UnsuitableForShield))
				{
					ItemObject randomElementWithPredicate7 = list.GetRandomElementWithPredicate(delegate(ItemObject i)
					{
						WeaponComponentData primaryWeapon = i.PrimaryWeapon;
						return CosmeticsManagerHelper.IsWeaponClassShield((primaryWeapon != null) ? primaryWeapon.WeaponClass : WeaponClass.Undefined);
					});
					if (!equipment.TryAddElement(ref equipmentIndex4, new EquipmentElement(randomElementWithPredicate7, null, null, false)))
					{
						return equipment;
					}
				}
				if (!tauntUsage.UsageFlag.HasAnyFlag(TauntUsageManager.TauntUsage.TauntUsageFlag.UnsuitableForBow))
				{
					ItemObject randomElementWithPredicate8 = list.GetRandomElementWithPredicate(delegate(ItemObject i)
					{
						WeaponComponentData primaryWeapon = i.PrimaryWeapon;
						return CosmeticsManagerHelper.IsWeaponClassBow((primaryWeapon != null) ? primaryWeapon.WeaponClass : WeaponClass.Undefined);
					});
					if (!equipment.TryAddElement(ref equipmentIndex4, new EquipmentElement(randomElementWithPredicate8, null, null, false)))
					{
						return equipment;
					}
					ItemObject randomElementWithPredicate9 = list.GetRandomElementWithPredicate(delegate(ItemObject i)
					{
						WeaponComponentData primaryWeapon = i.PrimaryWeapon;
						return primaryWeapon != null && primaryWeapon.WeaponClass == WeaponClass.Arrow;
					});
					equipment.TryAddElement(ref equipmentIndex4, new EquipmentElement(randomElementWithPredicate9, null, null, false));
					return equipment;
				}
				else
				{
					if (tauntUsage.UsageFlag.HasAnyFlag(TauntUsageManager.TauntUsage.TauntUsageFlag.UnsuitableForCrossbow))
					{
						return equipment;
					}
					ItemObject randomElementWithPredicate10 = list.GetRandomElementWithPredicate(delegate(ItemObject i)
					{
						WeaponComponentData primaryWeapon = i.PrimaryWeapon;
						return CosmeticsManagerHelper.IsWeaponClassCrossbow((primaryWeapon != null) ? primaryWeapon.WeaponClass : WeaponClass.Undefined);
					});
					if (!equipment.TryAddElement(ref equipmentIndex4, new EquipmentElement(randomElementWithPredicate10, null, null, false)))
					{
						return equipment;
					}
					ItemObject randomElementWithPredicate11 = list.GetRandomElementWithPredicate(delegate(ItemObject i)
					{
						WeaponComponentData primaryWeapon = i.PrimaryWeapon;
						return primaryWeapon != null && primaryWeapon.WeaponClass == WeaponClass.Bolt;
					});
					equipment.TryAddElement(ref equipmentIndex4, new EquipmentElement(randomElementWithPredicate11, null, null, false));
					return equipment;
				}
			}
			Equipment result;
			return result;
		}

		// Token: 0x06000296 RID: 662 RVA: 0x0000A8F4 File Offset: 0x00008AF4
		private static Tuple<EquipmentIndex, EquipmentElement, WeaponComponentData> GetWeaponInfoOfType(this Equipment equipment, WeaponClass type)
		{
			Func<WeaponComponentData, bool> <>9__0;
			for (EquipmentIndex equipmentIndex = EquipmentIndex.WeaponItemBeginSlot; equipmentIndex < EquipmentIndex.NumAllWeaponSlots; equipmentIndex++)
			{
				ItemObject item = equipment[equipmentIndex].Item;
				WeaponComponentData weaponComponentData;
				if (item == null)
				{
					weaponComponentData = null;
				}
				else
				{
					MBReadOnlyList<WeaponComponentData> weapons = item.Weapons;
					if (weapons == null)
					{
						weaponComponentData = null;
					}
					else
					{
						Func<WeaponComponentData, bool> predicate;
						if ((predicate = <>9__0) == null)
						{
							predicate = (<>9__0 = ((WeaponComponentData w) => w.WeaponClass == type));
						}
						weaponComponentData = weapons.FirstOrDefault(predicate);
					}
				}
				WeaponComponentData weaponComponentData2 = weaponComponentData;
				if (weaponComponentData2 != null)
				{
					return new Tuple<EquipmentIndex, EquipmentElement, WeaponComponentData>(equipmentIndex, equipment[equipmentIndex], weaponComponentData2);
				}
			}
			return null;
		}

		// Token: 0x06000297 RID: 663 RVA: 0x0000A978 File Offset: 0x00008B78
		private static Tuple<EquipmentIndex, EquipmentElement, WeaponComponentData> GetWeaponInfoOfPredicate(this Equipment equipment, Predicate<WeaponComponentData> predicate)
		{
			if (predicate == null)
			{
				return null;
			}
			Func<WeaponComponentData, bool> <>9__0;
			for (EquipmentIndex equipmentIndex = EquipmentIndex.WeaponItemBeginSlot; equipmentIndex < EquipmentIndex.NumAllWeaponSlots; equipmentIndex++)
			{
				ItemObject item = equipment[equipmentIndex].Item;
				WeaponComponentData weaponComponentData;
				if (item == null)
				{
					weaponComponentData = null;
				}
				else
				{
					MBReadOnlyList<WeaponComponentData> weapons = item.Weapons;
					if (weapons == null)
					{
						weaponComponentData = null;
					}
					else
					{
						Func<WeaponComponentData, bool> predicate2;
						if ((predicate2 = <>9__0) == null)
						{
							predicate2 = (<>9__0 = ((WeaponComponentData w) => predicate(w)));
						}
						weaponComponentData = weapons.FirstOrDefault(predicate2);
					}
				}
				WeaponComponentData weaponComponentData2 = weaponComponentData;
				if (weaponComponentData2 != null)
				{
					return new Tuple<EquipmentIndex, EquipmentElement, WeaponComponentData>(equipmentIndex, equipment[equipmentIndex], weaponComponentData2);
				}
			}
			return null;
		}

		// Token: 0x06000298 RID: 664 RVA: 0x0000AA04 File Offset: 0x00008C04
		private static Tuple<EquipmentIndex, EquipmentElement, WeaponComponentData> GetTwoHandedWeaponInfo(this Equipment equipment)
		{
			Tuple<EquipmentIndex, EquipmentElement, WeaponComponentData> result;
			if ((result = equipment.GetWeaponInfoOfType(WeaponClass.TwoHandedAxe)) == null && (result = equipment.GetWeaponInfoOfType(WeaponClass.TwoHandedSword)) == null)
			{
				result = (equipment.GetWeaponInfoOfType(WeaponClass.TwoHandedMace) ?? equipment.GetWeaponInfoOfType(WeaponClass.TwoHandedPolearm));
			}
			return result;
		}

		// Token: 0x06000299 RID: 665 RVA: 0x0000AA2F File Offset: 0x00008C2F
		private static bool TryAddElement(this Equipment equipment, ref EquipmentIndex eqIndex, EquipmentElement element)
		{
			if (eqIndex < EquipmentIndex.WeaponItemBeginSlot || eqIndex > EquipmentIndex.Weapon1)
			{
				return false;
			}
			if (Equipment.IsItemFitsToSlot(eqIndex, element.Item))
			{
				equipment[eqIndex] = element;
				eqIndex++;
			}
			return true;
		}

		// Token: 0x0600029A RID: 666 RVA: 0x0000AA60 File Offset: 0x00008C60
		private static void SwapItems(this Equipment equipment, EquipmentIndex first, EquipmentIndex second)
		{
			EquipmentElement value = equipment[first];
			equipment[first] = equipment[second];
			equipment[second] = value;
		}
	}
}
