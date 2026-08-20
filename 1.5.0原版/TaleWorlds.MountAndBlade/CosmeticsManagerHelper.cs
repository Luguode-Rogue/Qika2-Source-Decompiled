using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.Diamond.Cosmetics;
using TaleWorlds.MountAndBlade.Diamond.Cosmetics.CosmeticTypes;
using TaleWorlds.ObjectSystem;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200020A RID: 522
	public static class CosmeticsManagerHelper
	{
		// Token: 0x06001E66 RID: 7782 RVA: 0x00068858 File Offset: 0x00066A58
		public static Dictionary<int, List<int>> GetUsedIndicesFromIds(Dictionary<string, List<string>> usedCosmetics)
		{
			Dictionary<int, List<int>> dictionary = new Dictionary<int, List<int>>();
			MBReadOnlyList<MultiplayerClassDivisions.MPHeroClass> objectTypeList = MBObjectManager.Instance.GetObjectTypeList<MultiplayerClassDivisions.MPHeroClass>();
			foreach (KeyValuePair<string, List<string>> keyValuePair in usedCosmetics)
			{
				int num = -1;
				for (int i = 0; i < objectTypeList.Count; i++)
				{
					if (objectTypeList[i].StringId == keyValuePair.Key)
					{
						num = i;
						break;
					}
				}
				if (num != -1)
				{
					List<int> list = new List<int>();
					foreach (string b in keyValuePair.Value)
					{
						int num2 = -1;
						for (int j = 0; j < CosmeticsManager.CosmeticElementsList.Count; j++)
						{
							if (CosmeticsManager.CosmeticElementsList[j].Id == b)
							{
								num2 = j;
								break;
							}
						}
						if (num2 >= 0)
						{
							list.Add(num2);
						}
					}
					if (list.Count > 0)
					{
						dictionary.Add(num, list);
					}
				}
			}
			return dictionary;
		}

		// Token: 0x06001E67 RID: 7783 RVA: 0x0006899C File Offset: 0x00066B9C
		public static ActionIndexCache GetSuitableTauntAction(Agent agent, int tauntIndex)
		{
			if (agent.Equipment == null)
			{
				return ActionIndexCache.act_none;
			}
			WeaponComponentData currentUsageItem = agent.WieldedWeapon.CurrentUsageItem;
			WeaponComponentData currentUsageItem2 = agent.WieldedOffhandWeapon.CurrentUsageItem;
			return ActionIndexCache.Create(TauntUsageManager.Instance.GetAction(tauntIndex, agent.GetIsLeftStance(), !agent.HasMount, currentUsageItem, currentUsageItem2));
		}

		// Token: 0x06001E68 RID: 7784 RVA: 0x000689F8 File Offset: 0x00066BF8
		public static TauntUsageManager.TauntUsage.TauntUsageFlag GetActionNotUsableReason(Agent agent, int tauntIndex)
		{
			WeaponComponentData currentUsageItem = agent.WieldedWeapon.CurrentUsageItem;
			WeaponComponentData currentUsageItem2 = agent.WieldedOffhandWeapon.CurrentUsageItem;
			return TauntUsageManager.Instance.GetIsActionNotSuitableReason(tauntIndex, agent.GetIsLeftStance(), !agent.HasMount, currentUsageItem, currentUsageItem2);
		}

		// Token: 0x06001E69 RID: 7785 RVA: 0x00068A40 File Offset: 0x00066C40
		public static string GetSuitableTauntActionForEquipment(Equipment equipment, TauntCosmeticElement taunt)
		{
			if (equipment == null)
			{
				return null;
			}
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
			WeaponComponentData weaponComponentData2;
			if (equipmentIndex2 == EquipmentIndex.None)
			{
				weaponComponentData2 = null;
			}
			else
			{
				ItemObject item2 = equipment[equipmentIndex2].Item;
				weaponComponentData2 = ((item2 != null) ? item2.PrimaryWeapon : null);
			}
			WeaponComponentData offhandWeapon = weaponComponentData2;
			return TauntUsageManager.Instance.GetAction(TauntUsageManager.Instance.GetIndexOfAction(taunt.Id), false, true, mainHandWeapon, offhandWeapon);
		}

		// Token: 0x06001E6A RID: 7786 RVA: 0x00068AC7 File Offset: 0x00066CC7
		public static bool IsWeaponClassOneHanded(WeaponClass weaponClass)
		{
			return weaponClass == WeaponClass.OneHandedAxe || weaponClass == WeaponClass.OneHandedPolearm || weaponClass == WeaponClass.OneHandedSword;
		}

		// Token: 0x06001E6B RID: 7787 RVA: 0x00068AD8 File Offset: 0x00066CD8
		public static bool IsWeaponClassTwoHanded(WeaponClass weaponClass)
		{
			return weaponClass == WeaponClass.TwoHandedAxe || weaponClass == WeaponClass.TwoHandedMace || weaponClass == WeaponClass.TwoHandedPolearm || weaponClass == WeaponClass.TwoHandedSword;
		}

		// Token: 0x06001E6C RID: 7788 RVA: 0x00068AED File Offset: 0x00066CED
		public static bool IsWeaponClassShield(WeaponClass weaponClass)
		{
			return weaponClass == WeaponClass.LargeShield || weaponClass == WeaponClass.SmallShield;
		}

		// Token: 0x06001E6D RID: 7789 RVA: 0x00068AFB File Offset: 0x00066CFB
		public static bool IsWeaponClassBow(WeaponClass weaponClass)
		{
			return weaponClass == WeaponClass.Bow;
		}

		// Token: 0x06001E6E RID: 7790 RVA: 0x00068B02 File Offset: 0x00066D02
		public static bool IsWeaponClassCrossbow(WeaponClass weaponClass)
		{
			return weaponClass == WeaponClass.Crossbow;
		}

		// Token: 0x06001E6F RID: 7791 RVA: 0x00068B0C File Offset: 0x00066D0C
		public static WeaponClass[] GetComplimentaryWeaponClasses(WeaponClass weaponClass)
		{
			switch (weaponClass)
			{
			case WeaponClass.OneHandedSword:
			case WeaponClass.OneHandedAxe:
			case WeaponClass.Mace:
			case WeaponClass.Pick:
			case WeaponClass.OneHandedPolearm:
			case WeaponClass.LowGripPolearm:
			case WeaponClass.Stone:
			case WeaponClass.ThrowingAxe:
			case WeaponClass.ThrowingKnife:
			case WeaponClass.Javelin:
			case WeaponClass.BallistaStone:
				return new WeaponClass[]
				{
					WeaponClass.SmallShield,
					WeaponClass.LargeShield
				};
			case WeaponClass.Arrow:
				return new WeaponClass[]
				{
					WeaponClass.Bow
				};
			case WeaponClass.Bolt:
				return new WeaponClass[]
				{
					WeaponClass.Crossbow
				};
			case WeaponClass.SlingStone:
				return new WeaponClass[]
				{
					WeaponClass.Sling
				};
			case WeaponClass.Bow:
				return new WeaponClass[]
				{
					WeaponClass.Arrow
				};
			case WeaponClass.Crossbow:
				return new WeaponClass[]
				{
					WeaponClass.Bolt
				};
			case WeaponClass.Sling:
				return new WeaponClass[]
				{
					WeaponClass.SlingStone
				};
			case WeaponClass.SmallShield:
			case WeaponClass.LargeShield:
			{
				WeaponClass[] array = new WeaponClass[4];
				RuntimeHelpers.InitializeArray(array, fieldof(<PrivateImplementationDetails>.895DDC90B779053B1FA2B08E339BED64E96C6AC9).FieldHandle);
				return array;
			}
			}
			return new WeaponClass[0];
		}
	}
}
