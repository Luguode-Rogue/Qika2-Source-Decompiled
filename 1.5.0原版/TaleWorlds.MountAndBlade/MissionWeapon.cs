using System;
using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020002D9 RID: 729
	public struct MissionWeapon
	{
		// Token: 0x170007EA RID: 2026
		// (get) Token: 0x06002A30 RID: 10800 RVA: 0x000A120F File Offset: 0x0009F40F
		// (set) Token: 0x06002A31 RID: 10801 RVA: 0x000A1217 File Offset: 0x0009F417
		public ItemObject Item { get; private set; }

		// Token: 0x170007EB RID: 2027
		// (get) Token: 0x06002A32 RID: 10802 RVA: 0x000A1220 File Offset: 0x0009F420
		// (set) Token: 0x06002A33 RID: 10803 RVA: 0x000A1228 File Offset: 0x0009F428
		public ItemModifier ItemModifier { get; private set; }

		// Token: 0x170007EC RID: 2028
		// (get) Token: 0x06002A34 RID: 10804 RVA: 0x000A1231 File Offset: 0x0009F431
		public int WeaponsCount
		{
			get
			{
				return this._weapons.Count;
			}
		}

		// Token: 0x170007ED RID: 2029
		// (get) Token: 0x06002A35 RID: 10805 RVA: 0x000A123E File Offset: 0x0009F43E
		public WeaponComponentData CurrentUsageItem
		{
			get
			{
				if (this._weapons == null || this._weapons.Count == 0)
				{
					return null;
				}
				return this._weapons[this.CurrentUsageIndex];
			}
		}

		// Token: 0x170007EE RID: 2030
		// (get) Token: 0x06002A36 RID: 10806 RVA: 0x000A1268 File Offset: 0x0009F468
		// (set) Token: 0x06002A37 RID: 10807 RVA: 0x000A1270 File Offset: 0x0009F470
		public short ReloadPhase { get; set; }

		// Token: 0x170007EF RID: 2031
		// (get) Token: 0x06002A38 RID: 10808 RVA: 0x000A127C File Offset: 0x0009F47C
		public short ReloadPhaseCount
		{
			get
			{
				short result = 1;
				if (this.CurrentUsageItem != null)
				{
					result = this.CurrentUsageItem.ReloadPhaseCount;
				}
				return result;
			}
		}

		// Token: 0x170007F0 RID: 2032
		// (get) Token: 0x06002A39 RID: 10809 RVA: 0x000A12A0 File Offset: 0x0009F4A0
		public bool IsReloading
		{
			get
			{
				return this.ReloadPhase < this.ReloadPhaseCount;
			}
		}

		// Token: 0x170007F1 RID: 2033
		// (get) Token: 0x06002A3A RID: 10810 RVA: 0x000A12B0 File Offset: 0x0009F4B0
		// (set) Token: 0x06002A3B RID: 10811 RVA: 0x000A12B8 File Offset: 0x0009F4B8
		public Banner Banner { get; private set; }

		// Token: 0x170007F2 RID: 2034
		// (get) Token: 0x06002A3C RID: 10812 RVA: 0x000A12C1 File Offset: 0x0009F4C1
		// (set) Token: 0x06002A3D RID: 10813 RVA: 0x000A12C9 File Offset: 0x0009F4C9
		public float GlossMultiplier { get; private set; }

		// Token: 0x170007F3 RID: 2035
		// (get) Token: 0x06002A3E RID: 10814 RVA: 0x000A12D2 File Offset: 0x0009F4D2
		public short RawDataForNetwork
		{
			get
			{
				return this._dataValue;
			}
		}

		// Token: 0x170007F4 RID: 2036
		// (get) Token: 0x06002A3F RID: 10815 RVA: 0x000A12DA File Offset: 0x0009F4DA
		// (set) Token: 0x06002A40 RID: 10816 RVA: 0x000A12E2 File Offset: 0x0009F4E2
		public short HitPoints
		{
			get
			{
				return this._dataValue;
			}
			set
			{
				this._dataValue = value;
			}
		}

		// Token: 0x170007F5 RID: 2037
		// (get) Token: 0x06002A41 RID: 10817 RVA: 0x000A12EB File Offset: 0x0009F4EB
		// (set) Token: 0x06002A42 RID: 10818 RVA: 0x000A12F3 File Offset: 0x0009F4F3
		public short Amount
		{
			get
			{
				return this._dataValue;
			}
			set
			{
				this._dataValue = value;
			}
		}

		// Token: 0x170007F6 RID: 2038
		// (get) Token: 0x06002A43 RID: 10819 RVA: 0x000A12FC File Offset: 0x0009F4FC
		public short Ammo
		{
			get
			{
				MissionWeapon.MissionSubWeapon ammoWeapon = this._ammoWeapon;
				if (ammoWeapon == null)
				{
					return 0;
				}
				return ammoWeapon.Value._dataValue;
			}
		}

		// Token: 0x170007F7 RID: 2039
		// (get) Token: 0x06002A44 RID: 10820 RVA: 0x000A1314 File Offset: 0x0009F514
		public MissionWeapon AmmoWeapon
		{
			get
			{
				MissionWeapon.MissionSubWeapon ammoWeapon = this._ammoWeapon;
				if (ammoWeapon == null)
				{
					return MissionWeapon.Invalid;
				}
				return ammoWeapon.Value;
			}
		}

		// Token: 0x170007F8 RID: 2040
		// (get) Token: 0x06002A45 RID: 10821 RVA: 0x000A132B File Offset: 0x0009F52B
		public short MaxAmmo
		{
			get
			{
				return this._modifiedMaxDataValue;
			}
		}

		// Token: 0x170007F9 RID: 2041
		// (get) Token: 0x06002A46 RID: 10822 RVA: 0x000A1333 File Offset: 0x0009F533
		public short ModifiedMaxAmount
		{
			get
			{
				return this._modifiedMaxDataValue;
			}
		}

		// Token: 0x170007FA RID: 2042
		// (get) Token: 0x06002A47 RID: 10823 RVA: 0x000A133B File Offset: 0x0009F53B
		public short ModifiedMaxHitPoints
		{
			get
			{
				return this._modifiedMaxDataValue;
			}
		}

		// Token: 0x170007FB RID: 2043
		// (get) Token: 0x06002A48 RID: 10824 RVA: 0x000A1343 File Offset: 0x0009F543
		public bool IsEmpty
		{
			get
			{
				return this.CurrentUsageItem == null;
			}
		}

		// Token: 0x06002A49 RID: 10825 RVA: 0x000A1350 File Offset: 0x0009F550
		public MissionWeapon(ItemObject item, ItemModifier itemModifier, Banner banner)
		{
			this.Item = item;
			this.ItemModifier = itemModifier;
			this.Banner = banner;
			this.CurrentUsageIndex = 0;
			this._weapons = new List<WeaponComponentData>(1);
			this._modifiedMaxDataValue = 0;
			this._hasAnyConsumableUsage = false;
			if (item != null && item.Weapons != null)
			{
				foreach (WeaponComponentData weaponComponentData in item.Weapons)
				{
					this._weapons.Add(weaponComponentData);
					bool isConsumable = weaponComponentData.IsConsumable;
					if (isConsumable || weaponComponentData.IsRangedWeapon || weaponComponentData.WeaponFlags.HasAnyFlag(WeaponFlags.HasHitPoints))
					{
						this._modifiedMaxDataValue = weaponComponentData.MaxDataValue;
						if (itemModifier != null)
						{
							if (weaponComponentData.WeaponFlags.HasAnyFlag(WeaponFlags.HasHitPoints))
							{
								this._modifiedMaxDataValue = weaponComponentData.GetModifiedMaximumHitPoints(itemModifier);
							}
							else if (isConsumable)
							{
								this._modifiedMaxDataValue = weaponComponentData.GetModifiedStackCount(itemModifier);
							}
						}
					}
					if (isConsumable)
					{
						this._hasAnyConsumableUsage = true;
					}
				}
			}
			this._dataValue = this._modifiedMaxDataValue;
			this.ReloadPhase = 0;
			this._ammoWeapon = null;
			this._attachedWeapons = null;
			this._attachedWeaponFrames = null;
			this.GlossMultiplier = 1f;
		}

		// Token: 0x06002A4A RID: 10826 RVA: 0x000A1498 File Offset: 0x0009F698
		public MissionWeapon(ItemObject primaryItem, ItemModifier itemModifier, Banner banner, short dataValue)
		{
			this = new MissionWeapon(primaryItem, itemModifier, banner);
			this._dataValue = dataValue;
		}

		// Token: 0x06002A4B RID: 10827 RVA: 0x000A14AB File Offset: 0x0009F6AB
		public MissionWeapon(ItemObject primaryItem, ItemModifier itemModifier, Banner banner, short dataValue, short reloadPhase, MissionWeapon? ammoWeapon)
		{
			this = new MissionWeapon(primaryItem, itemModifier, banner, dataValue);
			this.ReloadPhase = reloadPhase;
			this._ammoWeapon = ((ammoWeapon != null) ? new MissionWeapon.MissionSubWeapon(ammoWeapon.Value) : null);
		}

		// Token: 0x06002A4C RID: 10828 RVA: 0x000A14DE File Offset: 0x0009F6DE
		public TextObject GetModifiedItemName()
		{
			if (this.ItemModifier == null)
			{
				return this.Item.Name;
			}
			TextObject name = this.ItemModifier.Name;
			name.SetTextVariable("ITEMNAME", this.Item.Name);
			return name;
		}

		// Token: 0x06002A4D RID: 10829 RVA: 0x000A1516 File Offset: 0x0009F716
		public bool IsEqualTo(MissionWeapon other)
		{
			return this.Item == other.Item;
		}

		// Token: 0x06002A4E RID: 10830 RVA: 0x000A1527 File Offset: 0x0009F727
		public bool IsSameType(MissionWeapon other)
		{
			return this.Item.PrimaryWeapon.WeaponClass == other.Item.PrimaryWeapon.WeaponClass;
		}

		// Token: 0x06002A4F RID: 10831 RVA: 0x000A154C File Offset: 0x0009F74C
		public float GetWeight()
		{
			float num = this.Item.PrimaryWeapon.IsConsumable ? (this.GetBaseWeight() * (float)this._dataValue) : this.GetBaseWeight();
			MissionWeapon.MissionSubWeapon ammoWeapon = this._ammoWeapon;
			return num + ((ammoWeapon != null) ? ammoWeapon.Value.GetWeight() : 0f);
		}

		// Token: 0x06002A50 RID: 10832 RVA: 0x000A15A0 File Offset: 0x0009F7A0
		private float GetBaseWeight()
		{
			return this.Item.Weight;
		}

		// Token: 0x06002A51 RID: 10833 RVA: 0x000A15AD File Offset: 0x0009F7AD
		public WeaponComponentData GetWeaponComponentDataForUsage(int usageIndex)
		{
			return this._weapons[usageIndex];
		}

		// Token: 0x06002A52 RID: 10834 RVA: 0x000A15BB File Offset: 0x0009F7BB
		public int GetGetModifiedArmorForCurrentUsage()
		{
			return this._weapons[this.CurrentUsageIndex].GetModifiedArmor(this.ItemModifier);
		}

		// Token: 0x06002A53 RID: 10835 RVA: 0x000A15D9 File Offset: 0x0009F7D9
		public int GetModifiedThrustDamageForCurrentUsage()
		{
			return this._weapons[this.CurrentUsageIndex].GetModifiedThrustDamage(this.ItemModifier);
		}

		// Token: 0x06002A54 RID: 10836 RVA: 0x000A15F7 File Offset: 0x0009F7F7
		public int GetModifiedSwingDamageForCurrentUsage()
		{
			return this._weapons[this.CurrentUsageIndex].GetModifiedSwingDamage(this.ItemModifier);
		}

		// Token: 0x06002A55 RID: 10837 RVA: 0x000A1615 File Offset: 0x0009F815
		public int GetModifiedMissileDamageForCurrentUsage()
		{
			return this._weapons[this.CurrentUsageIndex].GetModifiedMissileDamage(this.ItemModifier);
		}

		// Token: 0x06002A56 RID: 10838 RVA: 0x000A1633 File Offset: 0x0009F833
		public int GetModifiedThrustSpeedForCurrentUsage()
		{
			return this._weapons[this.CurrentUsageIndex].GetModifiedThrustSpeed(this.ItemModifier);
		}

		// Token: 0x06002A57 RID: 10839 RVA: 0x000A1651 File Offset: 0x0009F851
		public int GetModifiedSwingSpeedForCurrentUsage()
		{
			return this._weapons[this.CurrentUsageIndex].GetModifiedSwingSpeed(this.ItemModifier);
		}

		// Token: 0x06002A58 RID: 10840 RVA: 0x000A166F File Offset: 0x0009F86F
		public int GetModifiedMissileSpeedForCurrentUsage()
		{
			return this._weapons[this.CurrentUsageIndex].GetModifiedMissileSpeed(this.ItemModifier);
		}

		// Token: 0x06002A59 RID: 10841 RVA: 0x000A168D File Offset: 0x0009F88D
		public int GetModifiedMissileSpeedForUsage(int usageIndex)
		{
			return this._weapons[usageIndex].GetModifiedMissileSpeed(this.ItemModifier);
		}

		// Token: 0x06002A5A RID: 10842 RVA: 0x000A16A6 File Offset: 0x0009F8A6
		public int GetModifiedHandlingForCurrentUsage()
		{
			return this._weapons[this.CurrentUsageIndex].GetModifiedHandling(this.ItemModifier);
		}

		// Token: 0x06002A5B RID: 10843 RVA: 0x000A16C4 File Offset: 0x0009F8C4
		public WeaponData GetWeaponData(bool needBatchedVersionForMeshes)
		{
			if (!this.IsEmpty && this.Item.WeaponComponent != null)
			{
				WeaponComponent weaponComponent = this.Item.WeaponComponent;
				WeaponData result = new WeaponData
				{
					WeaponKind = (int)this.Item.Id.InternalValue,
					ItemHolsterIndices = this.Item.GetItemHolsterIndices(),
					ReloadPhase = this.ReloadPhase,
					Difficulty = this.Item.Difficulty,
					BaseWeight = this.GetBaseWeight(),
					HasFlagAnimation = false,
					WeaponFrame = weaponComponent.PrimaryWeapon.Frame,
					ScaleFactor = this.Item.ScaleFactor,
					TotalInertia = weaponComponent.PrimaryWeapon.TotalInertia,
					CenterOfMass = weaponComponent.PrimaryWeapon.CenterOfMass,
					CenterOfMass3D = weaponComponent.PrimaryWeapon.CenterOfMass3D,
					HolsterPositionShift = this.Item.HolsterPositionShift,
					TrailParticleName = weaponComponent.PrimaryWeapon.TrailParticleName,
					SkeletonName = this.Item.SkeletonName,
					StaticAnimationName = this.Item.StaticAnimationName,
					AmmoOffset = weaponComponent.PrimaryWeapon.AmmoOffset
				};
				string physicsMaterial = weaponComponent.PrimaryWeapon.PhysicsMaterial;
				result.PhysicsMaterialIndex = (string.IsNullOrEmpty(physicsMaterial) ? PhysicsMaterial.InvalidPhysicsMaterial.Index : PhysicsMaterial.GetFromName(physicsMaterial).Index);
				result.FlyingSoundCode = SoundManager.GetEventGlobalIndex(weaponComponent.PrimaryWeapon.FlyingSoundCode);
				result.PassbySoundCode = SoundManager.GetEventGlobalIndex(weaponComponent.PrimaryWeapon.PassbySoundCode);
				result.StickingFrame = weaponComponent.PrimaryWeapon.StickingFrame;
				result.CollisionShape = ((!needBatchedVersionForMeshes || string.IsNullOrEmpty(this.Item.CollisionBodyName)) ? null : PhysicsShape.GetFromResource(this.Item.CollisionBodyName, false));
				result.Shape = ((!needBatchedVersionForMeshes || string.IsNullOrEmpty(this.Item.BodyName)) ? null : PhysicsShape.GetFromResource(this.Item.BodyName, false));
				result.DataValue = this._dataValue;
				result.CurrentUsageIndex = this.CurrentUsageIndex;
				int rangedUsageIndex = this.GetRangedUsageIndex();
				WeaponComponentData weaponComponentData;
				if (this.GetConsumableIfAny(out weaponComponentData))
				{
					result.AirFrictionConstant = ItemObject.GetAirFrictionConstant(weaponComponentData.WeaponClass, weaponComponentData.WeaponFlags);
				}
				else if (rangedUsageIndex >= 0)
				{
					result.AirFrictionConstant = ItemObject.GetAirFrictionConstant(this.GetWeaponComponentDataForUsage(rangedUsageIndex).WeaponClass, this.GetWeaponComponentDataForUsage(rangedUsageIndex).WeaponFlags);
				}
				result.GlossMultiplier = this.GlossMultiplier;
				result.HasLowerHolsterPriority = this.Item.HasLowerHolsterPriority;
				MissionWeapon.OnGetWeaponDataDelegate onGetWeaponDataHandler = MissionWeapon.OnGetWeaponDataHandler;
				if (onGetWeaponDataHandler != null)
				{
					onGetWeaponDataHandler(ref result, this, false, this.Banner, needBatchedVersionForMeshes);
				}
				return result;
			}
			return WeaponData.InvalidWeaponData;
		}

		// Token: 0x06002A5C RID: 10844 RVA: 0x000A19A0 File Offset: 0x0009FBA0
		public WeaponStatsData[] GetWeaponStatsData()
		{
			WeaponStatsData[] array = new WeaponStatsData[this._weapons.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = this.GetWeaponStatsDataForUsage(i);
			}
			return array;
		}

		// Token: 0x06002A5D RID: 10845 RVA: 0x000A19DC File Offset: 0x0009FBDC
		public WeaponStatsData GetWeaponStatsDataForUsage(int usageIndex)
		{
			WeaponStatsData result = default(WeaponStatsData);
			WeaponComponentData weaponComponentData = this._weapons[usageIndex];
			result.WeaponClass = (int)weaponComponentData.WeaponClass;
			result.AmmoClass = (int)weaponComponentData.AmmoClass;
			result.Properties = (uint)this.Item.ItemFlags;
			result.WeaponFlags = (ulong)weaponComponentData.WeaponFlags;
			result.ItemUsageIndex = (string.IsNullOrEmpty(weaponComponentData.ItemUsage) ? -1 : weaponComponentData.GetItemUsageIndex());
			result.ThrustSpeed = weaponComponentData.GetModifiedThrustSpeed(this.ItemModifier);
			result.SwingSpeed = weaponComponentData.GetModifiedSwingSpeed(this.ItemModifier);
			result.MissileSpeed = weaponComponentData.GetModifiedMissileSpeed(this.ItemModifier);
			result.ShieldArmor = weaponComponentData.GetModifiedArmor(this.ItemModifier);
			result.Accuracy = weaponComponentData.Accuracy;
			result.WeaponLength = weaponComponentData.WeaponLength;
			result.WeaponBalance = weaponComponentData.WeaponBalance;
			result.ThrustDamage = weaponComponentData.GetModifiedThrustDamage(this.ItemModifier);
			result.ThrustDamageType = (int)weaponComponentData.ThrustDamageType;
			result.SwingDamage = weaponComponentData.GetModifiedSwingDamage(this.ItemModifier);
			result.SwingDamageType = (int)weaponComponentData.SwingDamageType;
			result.DefendSpeed = weaponComponentData.GetModifiedHandling(this.ItemModifier);
			result.SweetSpot = weaponComponentData.SweetSpotReach;
			result.MaxDataValue = this._modifiedMaxDataValue;
			result.WeaponFrame = weaponComponentData.Frame;
			result.RotationSpeed = weaponComponentData.RotationSpeed;
			result.ReloadPhaseCount = weaponComponentData.ReloadPhaseCount;
			return result;
		}

		// Token: 0x06002A5E RID: 10846 RVA: 0x000A1B5C File Offset: 0x0009FD5C
		public WeaponData GetAmmoWeaponData(bool needBatchedVersion)
		{
			return this.AmmoWeapon.GetWeaponData(needBatchedVersion);
		}

		// Token: 0x06002A5F RID: 10847 RVA: 0x000A1B78 File Offset: 0x0009FD78
		public WeaponStatsData[] GetAmmoWeaponStatsData()
		{
			return this.AmmoWeapon.GetWeaponStatsData();
		}

		// Token: 0x06002A60 RID: 10848 RVA: 0x000A1B93 File Offset: 0x0009FD93
		public int GetAttachedWeaponsCount()
		{
			List<MissionWeapon.MissionSubWeapon> attachedWeapons = this._attachedWeapons;
			if (attachedWeapons == null)
			{
				return 0;
			}
			return attachedWeapons.Count;
		}

		// Token: 0x06002A61 RID: 10849 RVA: 0x000A1BA6 File Offset: 0x0009FDA6
		public MissionWeapon GetAttachedWeapon(int attachmentIndex)
		{
			return this._attachedWeapons[attachmentIndex].Value;
		}

		// Token: 0x06002A62 RID: 10850 RVA: 0x000A1BB9 File Offset: 0x0009FDB9
		public MatrixFrame GetAttachedWeaponFrame(int attachmentIndex)
		{
			return this._attachedWeaponFrames[attachmentIndex];
		}

		// Token: 0x06002A63 RID: 10851 RVA: 0x000A1BC7 File Offset: 0x0009FDC7
		public bool IsShield()
		{
			return this._weapons.Count == 1 && this._weapons[0].IsShield;
		}

		// Token: 0x06002A64 RID: 10852 RVA: 0x000A1BEA File Offset: 0x0009FDEA
		public bool IsBanner()
		{
			return this._weapons.Count == 1 && this._weapons[0].WeaponClass == WeaponClass.Banner;
		}

		// Token: 0x06002A65 RID: 10853 RVA: 0x000A1C14 File Offset: 0x0009FE14
		public bool IsAnyAmmo()
		{
			using (List<WeaponComponentData>.Enumerator enumerator = this._weapons.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.IsAmmo)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06002A66 RID: 10854 RVA: 0x000A1C70 File Offset: 0x0009FE70
		public bool HasAnyUsageWithWeaponClass(WeaponClass weaponClass)
		{
			using (List<WeaponComponentData>.Enumerator enumerator = this._weapons.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.WeaponClass == weaponClass)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06002A67 RID: 10855 RVA: 0x000A1CCC File Offset: 0x0009FECC
		public bool HasAnyUsageWithAmmoClass(WeaponClass ammoClass)
		{
			using (List<WeaponComponentData>.Enumerator enumerator = this._weapons.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.AmmoClass == ammoClass)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06002A68 RID: 10856 RVA: 0x000A1D28 File Offset: 0x0009FF28
		public bool HasAllUsagesWithAnyWeaponFlag(WeaponFlags flags)
		{
			using (List<WeaponComponentData>.Enumerator enumerator = this._weapons.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (!enumerator.Current.WeaponFlags.HasAnyFlag(flags))
					{
						return false;
					}
				}
			}
			return true;
		}

		// Token: 0x06002A69 RID: 10857 RVA: 0x000A1D88 File Offset: 0x0009FF88
		public bool HasAnyUsageWithoutWeaponFlag(WeaponFlags flags)
		{
			using (List<WeaponComponentData>.Enumerator enumerator = this._weapons.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (!enumerator.Current.WeaponFlags.HasAnyFlag(flags))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06002A6A RID: 10858 RVA: 0x000A1DE8 File Offset: 0x0009FFE8
		public bool HasAnyUsageWithItemUsageSetFlags(ItemObject.ItemUsageSetFlags flags)
		{
			foreach (WeaponComponentData weaponComponentData in this._weapons)
			{
				if (weaponComponentData.ItemUsage != null && !weaponComponentData.ItemUsage.IsEmpty<char>() && MBItem.GetItemUsageSetFlags(weaponComponentData.ItemUsage).HasAllFlags(flags))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06002A6B RID: 10859 RVA: 0x000A1E64 File Offset: 0x000A0064
		public void GatherInformationFromWeapon(out bool weaponHasMelee, out bool weaponHasShield, out bool weaponHasPolearm, out bool weaponHasNonConsumableRanged, out bool weaponHasThrown, out WeaponClass rangedAmmoClass)
		{
			weaponHasMelee = false;
			weaponHasShield = false;
			weaponHasPolearm = false;
			weaponHasNonConsumableRanged = false;
			weaponHasThrown = false;
			rangedAmmoClass = WeaponClass.Undefined;
			foreach (WeaponComponentData weaponComponentData in this._weapons)
			{
				weaponHasMelee = (weaponHasMelee || weaponComponentData.IsMeleeWeapon);
				weaponHasShield = (weaponHasShield || weaponComponentData.IsShield);
				weaponHasPolearm = weaponComponentData.IsPolearm;
				if (weaponComponentData.IsRangedWeapon)
				{
					weaponHasThrown = weaponComponentData.IsConsumable;
					weaponHasNonConsumableRanged = !weaponHasThrown;
					rangedAmmoClass = weaponComponentData.AmmoClass;
				}
			}
		}

		// Token: 0x06002A6C RID: 10860 RVA: 0x000A1F10 File Offset: 0x000A0110
		public bool GetConsumableIfAny(out WeaponComponentData consumableWeapon)
		{
			consumableWeapon = null;
			if (this._hasAnyConsumableUsage)
			{
				foreach (WeaponComponentData weaponComponentData in this._weapons)
				{
					if (weaponComponentData.IsConsumable)
					{
						consumableWeapon = weaponComponentData;
						break;
					}
				}
				return true;
			}
			return false;
		}

		// Token: 0x06002A6D RID: 10861 RVA: 0x000A1F78 File Offset: 0x000A0178
		public bool IsAnyConsumable()
		{
			return this._hasAnyConsumableUsage;
		}

		// Token: 0x06002A6E RID: 10862 RVA: 0x000A1F80 File Offset: 0x000A0180
		public int GetRangedUsageIndex()
		{
			for (int i = 0; i < this._weapons.Count; i++)
			{
				if (this._weapons[i].IsRangedWeapon)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06002A6F RID: 10863 RVA: 0x000A1FBC File Offset: 0x000A01BC
		public MissionWeapon Consume(short count)
		{
			this.Amount -= count;
			return new MissionWeapon(this.Item, this.ItemModifier, this.Banner, count, 0, null);
		}

		// Token: 0x06002A70 RID: 10864 RVA: 0x000A1FFC File Offset: 0x000A01FC
		public void ConsumeAmmo(short count)
		{
			if (count > 0)
			{
				MissionWeapon value = this._ammoWeapon.Value;
				value.Amount = count;
				this._ammoWeapon = new MissionWeapon.MissionSubWeapon(value);
				return;
			}
			this._ammoWeapon = null;
		}

		// Token: 0x06002A71 RID: 10865 RVA: 0x000A2035 File Offset: 0x000A0235
		public void SetAmmo(MissionWeapon ammoWeapon)
		{
			this._ammoWeapon = new MissionWeapon.MissionSubWeapon(ammoWeapon);
		}

		// Token: 0x06002A72 RID: 10866 RVA: 0x000A2044 File Offset: 0x000A0244
		public void ReloadAmmo(MissionWeapon ammoWeapon, short reloadPhase)
		{
			if (this._ammoWeapon != null && this._ammoWeapon.Value.Amount >= 0)
			{
				ammoWeapon.Amount += this._ammoWeapon.Value.Amount;
			}
			this._ammoWeapon = new MissionWeapon.MissionSubWeapon(ammoWeapon);
			this.ReloadPhase = reloadPhase;
		}

		// Token: 0x06002A73 RID: 10867 RVA: 0x000A20A4 File Offset: 0x000A02A4
		public void AttachWeapon(MissionWeapon attachedWeapon, ref MatrixFrame attachFrame)
		{
			if (this._attachedWeapons == null)
			{
				this._attachedWeapons = new List<MissionWeapon.MissionSubWeapon>();
				this._attachedWeaponFrames = new List<MatrixFrame>();
			}
			this._attachedWeapons.Add(new MissionWeapon.MissionSubWeapon(attachedWeapon));
			this._attachedWeaponFrames.Add(attachFrame);
		}

		// Token: 0x06002A74 RID: 10868 RVA: 0x000A20F1 File Offset: 0x000A02F1
		public void RemoveAttachedWeapon(int attachmentIndex)
		{
			this._attachedWeapons.RemoveAt(attachmentIndex);
			this._attachedWeaponFrames.RemoveAt(attachmentIndex);
		}

		// Token: 0x06002A75 RID: 10869 RVA: 0x000A210B File Offset: 0x000A030B
		public bool HasEnoughSpaceForAmount(int amount)
		{
			return (int)(this.ModifiedMaxAmount - this.Amount) >= amount;
		}

		// Token: 0x06002A76 RID: 10870 RVA: 0x000A2120 File Offset: 0x000A0320
		public void SetRandomGlossMultiplier(int seed)
		{
			Random random = new Random(seed);
			float glossMultiplier = 1f + (random.NextFloat() * 2f - 1f) * 0.3f;
			this.GlossMultiplier = glossMultiplier;
		}

		// Token: 0x06002A77 RID: 10871 RVA: 0x000A215A File Offset: 0x000A035A
		public void AddExtraModifiedMaxValue(short extraValue)
		{
			this._modifiedMaxDataValue += extraValue;
		}

		// Token: 0x04001039 RID: 4153
		public const short ReloadPhaseCountMax = 10;

		// Token: 0x0400103A RID: 4154
		public static MissionWeapon.OnGetWeaponDataDelegate OnGetWeaponDataHandler;

		// Token: 0x0400103B RID: 4155
		public static readonly MissionWeapon Invalid = new MissionWeapon(null, null, null);

		// Token: 0x0400103E RID: 4158
		private readonly List<WeaponComponentData> _weapons;

		// Token: 0x0400103F RID: 4159
		public int CurrentUsageIndex;

		// Token: 0x04001040 RID: 4160
		private bool _hasAnyConsumableUsage;

		// Token: 0x04001041 RID: 4161
		private short _dataValue;

		// Token: 0x04001042 RID: 4162
		private short _modifiedMaxDataValue;

		// Token: 0x04001046 RID: 4166
		private MissionWeapon.MissionSubWeapon _ammoWeapon;

		// Token: 0x04001047 RID: 4167
		private List<MissionWeapon.MissionSubWeapon> _attachedWeapons;

		// Token: 0x04001048 RID: 4168
		private List<MatrixFrame> _attachedWeaponFrames;

		// Token: 0x020005C0 RID: 1472
		public struct ImpactSoundModifier
		{
			// Token: 0x04001F49 RID: 8009
			public const string ModifierName = "impactModifier";

			// Token: 0x04001F4A RID: 8010
			public const float None = 0f;

			// Token: 0x04001F4B RID: 8011
			public const float ActiveBlock = 0.1f;

			// Token: 0x04001F4C RID: 8012
			public const float ChamberBlocked = 0.2f;

			// Token: 0x04001F4D RID: 8013
			public const float CrushThrough = 0.3f;
		}

		// Token: 0x020005C1 RID: 1473
		private class MissionSubWeapon
		{
			// Token: 0x17000A96 RID: 2710
			// (get) Token: 0x06003EC1 RID: 16065 RVA: 0x000F7755 File Offset: 0x000F5955
			// (set) Token: 0x06003EC2 RID: 16066 RVA: 0x000F775D File Offset: 0x000F595D
			public MissionWeapon Value { get; private set; }

			// Token: 0x06003EC3 RID: 16067 RVA: 0x000F7766 File Offset: 0x000F5966
			public MissionSubWeapon(MissionWeapon subWeapon)
			{
				this.Value = subWeapon;
			}
		}

		// Token: 0x020005C2 RID: 1474
		// (Invoke) Token: 0x06003EC5 RID: 16069
		public delegate void OnGetWeaponDataDelegate(ref WeaponData weaponData, MissionWeapon weapon, bool isFemale, Banner banner, bool needBatchedVersion);
	}
}
