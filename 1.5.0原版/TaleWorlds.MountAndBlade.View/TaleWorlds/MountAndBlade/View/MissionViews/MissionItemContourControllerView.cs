using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.View.MissionViews
{
	// Token: 0x02000076 RID: 118
	public class MissionItemContourControllerView : MissionView
	{
		// Token: 0x1700007A RID: 122
		// (get) Token: 0x06000473 RID: 1139 RVA: 0x000215B0 File Offset: 0x0001F7B0
		private static bool IsAllowedByOption
		{
			get
			{
				return !BannerlordConfig.HideBattleUI || GameNetwork.IsMultiplayer;
			}
		}

		// Token: 0x06000474 RID: 1140 RVA: 0x000215C0 File Offset: 0x0001F7C0
		public override void OnMissionScreenFinalize()
		{
			base.OnMissionScreenFinalize();
			this.RemoveContourFromAllItems();
			this._contourItemContainer.ClearRegularContourEntities();
			this._contourItemContainer.ClearAdditionalontourEntities();
		}

		// Token: 0x06000475 RID: 1141 RVA: 0x000215E4 File Offset: 0x0001F7E4
		public override void OnMissionScreenTick(float dt)
		{
			base.OnMissionScreenTick(dt);
			if (MissionItemContourControllerView.IsAllowedByOption)
			{
				if (Agent.Main != null && base.MissionScreen.InputManager.IsGameKeyDown(5))
				{
					this.RemoveContourFromAllItems();
					this.PopulateContourListWithNearbyItems();
					this.ApplyContourToAllItems();
					this._lastItemQueryTime = base.Mission.CurrentTime;
				}
				else
				{
					this.RemoveContourFromAllItems();
					this._contourItemContainer.ClearRegularContourEntities();
				}
				if (this._isContourAppliedToAllItems)
				{
					float currentTime = base.Mission.CurrentTime;
					if (currentTime - this._lastItemQueryTime > 1f)
					{
						this.RemoveContourFromAllItems();
						this.PopulateContourListWithNearbyItems();
						this._lastItemQueryTime = currentTime;
					}
				}
			}
		}

		// Token: 0x06000476 RID: 1142 RVA: 0x00021688 File Offset: 0x0001F888
		public override void OnFocusGained(Agent agent, IFocusable focusableObject, bool isInteractable)
		{
			base.OnFocusGained(agent, focusableObject, isInteractable);
			if (MissionItemContourControllerView.IsAllowedByOption && focusableObject != this._currentFocusedObject && isInteractable)
			{
				this._currentFocusedObject = focusableObject;
				UsableMissionObject usableMissionObject;
				if ((usableMissionObject = (focusableObject as UsableMissionObject)) != null)
				{
					SpawnedItemEntity spawnedItemEntity;
					if ((spawnedItemEntity = (usableMissionObject as SpawnedItemEntity)) != null)
					{
						this._focusedGameEntity = GameEntity.CreateFromWeakEntity(spawnedItemEntity.GameEntity);
					}
					else if (!string.IsNullOrEmpty(usableMissionObject.ActionMessage.ToString()) && !string.IsNullOrEmpty(usableMissionObject.DescriptionMessage.ToString()))
					{
						this._focusedGameEntity = GameEntity.CreateFromWeakEntity(usableMissionObject.GameEntity);
					}
					else
					{
						UsableMachine usableMachineFromPoint = this.GetUsableMachineFromPoint(usableMissionObject);
						if (usableMachineFromPoint != null)
						{
							this._focusedGameEntity = GameEntity.CreateFromWeakEntity(usableMachineFromPoint.GameEntity);
						}
					}
				}
				this.AddContourToFocusedItem();
			}
		}

		// Token: 0x06000477 RID: 1143 RVA: 0x00021744 File Offset: 0x0001F944
		public override void OnFocusLost(Agent agent, IFocusable focusableObject)
		{
			base.OnFocusLost(agent, focusableObject);
			if (MissionItemContourControllerView.IsAllowedByOption)
			{
				if (this._focusedGameEntity != null && this._isContourAppliedToFocusedItem)
				{
					this.RemoveContourFromItem(this._focusedGameEntity);
					this._isContourAppliedToFocusedItem = false;
				}
				this._currentFocusedObject = null;
				this._focusedGameEntity = null;
			}
		}

		// Token: 0x06000478 RID: 1144 RVA: 0x00021797 File Offset: 0x0001F997
		public void AddAdditionalContourEntity(WeakGameEntity entity)
		{
			this._contourItemContainer.AddAdditionalContourEntity(entity);
		}

		// Token: 0x06000479 RID: 1145 RVA: 0x000217A5 File Offset: 0x0001F9A5
		public void RemoveAdditionalContourEntity(WeakGameEntity entity)
		{
			this.RemoveContourFromItem(entity);
			this._contourItemContainer.RemoveAdditionalContourEntity(entity);
		}

		// Token: 0x0600047A RID: 1146 RVA: 0x000217BC File Offset: 0x0001F9BC
		private void PopulateContourListWithNearbyItems()
		{
			this._contourItemContainer.ClearRegularContourEntities();
			float num = GameNetwork.IsSessionActive ? 1f : 3f;
			Agent main = Agent.Main;
			float num2 = main.GetMaximumForwardUnlimitedSpeed() * num;
			Vec3 vec = main.Position - new Vec3(num2, num2, 1f, -1f);
			Vec3 vec2 = main.Position + new Vec3(num2, num2, 2.5f, -1f);
			Vec3 position = base.MissionScreen.CombatCamera.Position;
			Vec3 position2 = main.Position;
			float num3 = new Vec3(position.x, position.y, 0f, -1f).Distance(new Vec3(position2.x, position2.y, 0f, -1f));
			Vec3 vec3 = position * (1f - num3) + (position + base.MissionScreen.CombatCamera.Direction) * num3;
			int num4 = base.Mission.Scene.SelectEntitiesInBoxWithScriptComponent<SpawnedItemEntity>(ref vec, ref vec2, this._tempPickableEntities, this._pickableItemsId, false);
			for (int i = 0; i < num4; i++)
			{
				WeakGameEntity weakGameEntity = this._tempPickableEntities[i];
				SpawnedItemEntity firstScriptOfType = weakGameEntity.GetFirstScriptOfType<SpawnedItemEntity>();
				if (firstScriptOfType != null)
				{
					Vec3 vec4 = weakGameEntity.ComputeGlobalPhysicsBoundingBoxCenter();
					Vec3 v = (vec4 - vec3).NormalizedCopy();
					Vec3 globalPosition = weakGameEntity.GlobalPosition;
					Vec3 v2 = (globalPosition - vec3).NormalizedCopy();
					float num5;
					WeakGameEntity weakGameEntity2;
					WeakGameEntity weakGameEntity3;
					if ((base.Mission.Scene.RayCastForClosestEntityOrTerrain(vec3 + v * 0.2f, vec4, out num5, out weakGameEntity2, 0.2f, BodyFlags.CommonFocusRayCastExcludeFlags) && weakGameEntity2.IsValid && weakGameEntity2 == weakGameEntity) || (base.Mission.Scene.RayCastForClosestEntityOrTerrain(vec3 + v2 * 0.2f, globalPosition, out num5, out weakGameEntity3, 0.2f, BodyFlags.CommonFocusRayCastExcludeFlags) && weakGameEntity3.IsValid && weakGameEntity3 == weakGameEntity))
					{
						if (firstScriptOfType.IsBanner())
						{
							if (MissionGameModels.Current.BattleBannerBearersModel.IsInteractableFormationBanner(firstScriptOfType, main))
							{
								this._contourItemContainer.AddRegularContourEntity(GameEntity.CreateFromWeakEntity(weakGameEntity));
							}
						}
						else
						{
							this._contourItemContainer.AddRegularContourEntity(GameEntity.CreateFromWeakEntity(weakGameEntity));
						}
					}
				}
			}
			int num6 = base.Mission.Scene.SelectEntitiesInBoxWithScriptComponent<SpawnedItemEntity>(ref vec, ref vec2, this._tempPickableEntities, this._pickableItemsId, true);
			for (int j = 0; j < num6; j++)
			{
				WeakGameEntity weakGameEntity4 = this._tempPickableEntities[j];
				SpawnedItemEntity firstScriptOfType2 = weakGameEntity4.GetFirstScriptOfType<SpawnedItemEntity>();
				if (firstScriptOfType2 != null)
				{
					Vec3 vec5 = weakGameEntity4.ComputeGlobalPhysicsBoundingBoxCenter();
					Vec3 v3 = (vec5 - vec3).NormalizedCopy();
					Vec3 globalPosition2 = weakGameEntity4.GlobalPosition;
					Vec3 v4 = (globalPosition2 - vec3).NormalizedCopy();
					float num5;
					WeakGameEntity weakGameEntity5;
					WeakGameEntity weakGameEntity6;
					if ((base.Mission.Scene.RayCastForClosestEntityOrTerrainFixedPhysics(vec3 + v3 * 0.2f, vec5, out num5, out weakGameEntity5, 0.2f, BodyFlags.CommonFocusRayCastExcludeFlags) && weakGameEntity5.IsValid && weakGameEntity5 == weakGameEntity4) || (base.Mission.Scene.RayCastForClosestEntityOrTerrainFixedPhysics(vec3 + v4 * 0.2f, globalPosition2, out num5, out weakGameEntity6, 0.2f, BodyFlags.CommonFocusRayCastExcludeFlags) && weakGameEntity6.IsValid && weakGameEntity6 == weakGameEntity4))
					{
						if (firstScriptOfType2.IsBanner())
						{
							if (MissionGameModels.Current.BattleBannerBearersModel.IsInteractableFormationBanner(firstScriptOfType2, main))
							{
								this._contourItemContainer.AddRegularContourEntity(GameEntity.CreateFromWeakEntity(weakGameEntity4));
							}
						}
						else
						{
							this._contourItemContainer.AddRegularContourEntity(GameEntity.CreateFromWeakEntity(weakGameEntity4));
						}
					}
				}
			}
			int num7 = base.Mission.Scene.SelectEntitiesInBoxWithScriptComponent<UsableMachine>(ref vec, ref vec2, this._tempPickableEntities, this._pickableItemsId, false);
			for (int k = 0; k < num7; k++)
			{
				WeakGameEntity weakEntity = this._tempPickableEntities[k];
				UsableMachine firstScriptOfType3 = weakEntity.GetFirstScriptOfType<UsableMachine>();
				if (firstScriptOfType3 != null && !firstScriptOfType3.IsDisabled)
				{
					WeakGameEntity validStandingPointForAgentWithoutDistanceCheck = firstScriptOfType3.GetValidStandingPointForAgentWithoutDistanceCheck(main);
					if (validStandingPointForAgentWithoutDistanceCheck.IsValid && !(validStandingPointForAgentWithoutDistanceCheck.GetFirstScriptOfType<UsableMissionObject>() is SpawnedItemEntity))
					{
						IFocusable focusable;
						if ((focusable = (validStandingPointForAgentWithoutDistanceCheck.GetScriptComponents().FirstOrDefault((ScriptComponentBehavior sc) => sc is IFocusable) as IFocusable)) != null && focusable is UsableMissionObject)
						{
							this._contourItemContainer.AddRegularContourEntity(GameEntity.CreateFromWeakEntity(weakEntity));
						}
					}
				}
			}
		}

		// Token: 0x0600047B RID: 1147 RVA: 0x00021C68 File Offset: 0x0001FE68
		private void ApplyContourToAllItems()
		{
			if (!this._isContourAppliedToAllItems)
			{
				foreach (GameEntity gameEntity in this._contourItemContainer.GetAllEligibleContourItems())
				{
					uint nonFocusedColor = this.GetNonFocusedColor(gameEntity);
					uint value = (gameEntity == this._focusedGameEntity) ? this._focusedContourColor : nonFocusedColor;
					gameEntity.SetContourColor(new uint?(value), true);
				}
				this._isContourAppliedToAllItems = true;
			}
		}

		// Token: 0x0600047C RID: 1148 RVA: 0x00021CF8 File Offset: 0x0001FEF8
		private uint GetNonFocusedColor(GameEntity entity)
		{
			SpawnedItemEntity firstScriptOfType = entity.GetFirstScriptOfType<SpawnedItemEntity>();
			ItemObject itemObject = (firstScriptOfType != null) ? firstScriptOfType.WeaponCopy.Item : null;
			WeaponComponentData weaponComponentData = (itemObject != null) ? itemObject.PrimaryWeapon : null;
			ItemObject.ItemTypeEnum? itemTypeEnum = (itemObject != null) ? new ItemObject.ItemTypeEnum?(itemObject.ItemType) : null;
			if (itemObject != null && itemObject.HasBannerComponent)
			{
				return this._nonFocusedBannerContourColor;
			}
			if (weaponComponentData == null || !weaponComponentData.IsAmmo)
			{
				ItemObject.ItemTypeEnum? itemTypeEnum2 = itemTypeEnum;
				ItemObject.ItemTypeEnum itemTypeEnum3 = ItemObject.ItemTypeEnum.Arrows;
				if (!(itemTypeEnum2.GetValueOrDefault() == itemTypeEnum3 & itemTypeEnum2 != null))
				{
					itemTypeEnum2 = itemTypeEnum;
					itemTypeEnum3 = ItemObject.ItemTypeEnum.Bolts;
					if (!(itemTypeEnum2.GetValueOrDefault() == itemTypeEnum3 & itemTypeEnum2 != null))
					{
						itemTypeEnum2 = itemTypeEnum;
						itemTypeEnum3 = ItemObject.ItemTypeEnum.SlingStones;
						if (!(itemTypeEnum2.GetValueOrDefault() == itemTypeEnum3 & itemTypeEnum2 != null))
						{
							itemTypeEnum2 = itemTypeEnum;
							itemTypeEnum3 = ItemObject.ItemTypeEnum.Bullets;
							if (!(itemTypeEnum2.GetValueOrDefault() == itemTypeEnum3 & itemTypeEnum2 != null))
							{
								itemTypeEnum2 = itemTypeEnum;
								itemTypeEnum3 = ItemObject.ItemTypeEnum.Thrown;
								if (itemTypeEnum2.GetValueOrDefault() == itemTypeEnum3 & itemTypeEnum2 != null)
								{
									return this._nonFocusedThrowableContourColor;
								}
								return this._nonFocusedDefaultContourColor;
							}
						}
					}
				}
			}
			return this._nonFocusedAmmoContourColor;
		}

		// Token: 0x0600047D RID: 1149 RVA: 0x00021E00 File Offset: 0x00020000
		private void RemoveContourFromAllItems()
		{
			if (this._isContourAppliedToAllItems)
			{
				foreach (GameEntity gameEntity in this._contourItemContainer.GetAllEligibleContourItems())
				{
					if (this._focusedGameEntity == null || gameEntity != this._focusedGameEntity)
					{
						gameEntity.SetContourColor(null, true);
					}
				}
				this._isContourAppliedToAllItems = false;
			}
		}

		// Token: 0x0600047E RID: 1150 RVA: 0x00021E8C File Offset: 0x0002008C
		private void AddContourToFocusedItem()
		{
			if (this._focusedGameEntity != null && !this._isContourAppliedToFocusedItem)
			{
				this._focusedGameEntity.SetContourColor(new uint?(this._focusedContourColor), true);
				this._isContourAppliedToFocusedItem = true;
			}
		}

		// Token: 0x0600047F RID: 1151 RVA: 0x00021EC4 File Offset: 0x000200C4
		private void RemoveContourFromItem(WeakGameEntity entity)
		{
			if (!entity.IsValid)
			{
				return;
			}
			GameEntity entity2 = GameEntity.CreateFromWeakEntity(entity);
			this.RemoveContourFromItem(entity2);
		}

		// Token: 0x06000480 RID: 1152 RVA: 0x00021EEC File Offset: 0x000200EC
		private void RemoveContourFromItem(GameEntity entity)
		{
			if (entity == null)
			{
				return;
			}
			if (this._contourItemContainer.GetAllEligibleContourItems().Contains(entity))
			{
				entity.SetContourColor(new uint?(this._nonFocusedDefaultContourColor), true);
				return;
			}
			entity.SetContourColor(null, true);
		}

		// Token: 0x06000481 RID: 1153 RVA: 0x00021F3C File Offset: 0x0002013C
		private UsableMachine GetUsableMachineFromPoint(UsableMissionObject standingPoint)
		{
			WeakGameEntity weakGameEntity = standingPoint.GameEntity;
			while (weakGameEntity.IsValid && !weakGameEntity.HasScriptOfType<UsableMachine>())
			{
				weakGameEntity = weakGameEntity.Parent;
			}
			if (weakGameEntity.IsValid)
			{
				UsableMachine firstScriptOfType = weakGameEntity.GetFirstScriptOfType<UsableMachine>();
				if (firstScriptOfType != null)
				{
					return firstScriptOfType;
				}
			}
			return null;
		}

		// Token: 0x0400028E RID: 654
		private const float SceneItemQueryFreq = 1f;

		// Token: 0x0400028F RID: 655
		private readonly WeakGameEntity[] _tempPickableEntities = new WeakGameEntity[128];

		// Token: 0x04000290 RID: 656
		private readonly UIntPtr[] _pickableItemsId = new UIntPtr[128];

		// Token: 0x04000291 RID: 657
		private readonly MissionItemContourControllerView.ContourItemContainer _contourItemContainer = new MissionItemContourControllerView.ContourItemContainer();

		// Token: 0x04000292 RID: 658
		private GameEntity _focusedGameEntity;

		// Token: 0x04000293 RID: 659
		private IFocusable _currentFocusedObject;

		// Token: 0x04000294 RID: 660
		private bool _isContourAppliedToAllItems;

		// Token: 0x04000295 RID: 661
		private bool _isContourAppliedToFocusedItem;

		// Token: 0x04000296 RID: 662
		private readonly uint _nonFocusedDefaultContourColor = new Color(0.85f, 0.85f, 0.85f, 1f).ToUnsignedInteger();

		// Token: 0x04000297 RID: 663
		private readonly uint _nonFocusedAmmoContourColor = new Color(0f, 0.73f, 1f, 1f).ToUnsignedInteger();

		// Token: 0x04000298 RID: 664
		private readonly uint _nonFocusedThrowableContourColor = new Color(0.051f, 0.988f, 0.18f, 1f).ToUnsignedInteger();

		// Token: 0x04000299 RID: 665
		private readonly uint _nonFocusedBannerContourColor = new Color(0.521f, 0.988f, 0.521f, 1f).ToUnsignedInteger();

		// Token: 0x0400029A RID: 666
		private readonly uint _focusedContourColor = new Color(1f, 0.84f, 0.35f, 1f).ToUnsignedInteger();

		// Token: 0x0400029B RID: 667
		private float _lastItemQueryTime;

		// Token: 0x020000DC RID: 220
		private class ContourItemContainer
		{
			// Token: 0x06000643 RID: 1603 RVA: 0x0002ACB4 File Offset: 0x00028EB4
			public void AddRegularContourEntity(GameEntity entity)
			{
				this._regularContourEntities.Add(entity);
			}

			// Token: 0x06000644 RID: 1604 RVA: 0x0002ACC2 File Offset: 0x00028EC2
			public void RemoveRegularContourEntity(GameEntity entity)
			{
				this._regularContourEntities.Remove(entity);
			}

			// Token: 0x06000645 RID: 1605 RVA: 0x0002ACD1 File Offset: 0x00028ED1
			public void ClearRegularContourEntities()
			{
				this._regularContourEntities.Clear();
			}

			// Token: 0x06000646 RID: 1606 RVA: 0x0002ACDE File Offset: 0x00028EDE
			public void AddAdditionalContourEntity(WeakGameEntity entity)
			{
				this._additionalContourEntities.Add(entity);
			}

			// Token: 0x06000647 RID: 1607 RVA: 0x0002ACEC File Offset: 0x00028EEC
			public void RemoveAdditionalContourEntity(WeakGameEntity entity)
			{
				this._additionalContourEntities.Remove(entity);
			}

			// Token: 0x06000648 RID: 1608 RVA: 0x0002ACFB File Offset: 0x00028EFB
			public void ClearAdditionalontourEntities()
			{
				this._additionalContourEntities.Clear();
			}

			// Token: 0x06000649 RID: 1609 RVA: 0x0002AD08 File Offset: 0x00028F08
			public List<GameEntity> GetAllEligibleContourItems()
			{
				this._allEligibleContourItemsCache.Clear();
				for (int i = 0; i < this._regularContourEntities.Count; i++)
				{
					this._allEligibleContourItemsCache.Add(this._regularContourEntities[i]);
				}
				for (int j = 0; j < this._additionalContourEntities.Count; j++)
				{
					GameEntity item = GameEntity.CreateFromWeakEntity(this._additionalContourEntities[j]);
					this._allEligibleContourItemsCache.Add(item);
				}
				return this._allEligibleContourItemsCache;
			}

			// Token: 0x040003E0 RID: 992
			private readonly List<WeakGameEntity> _additionalContourEntities = new List<WeakGameEntity>();

			// Token: 0x040003E1 RID: 993
			private readonly List<GameEntity> _regularContourEntities = new List<GameEntity>();

			// Token: 0x040003E2 RID: 994
			private readonly List<GameEntity> _allEligibleContourItemsCache = new List<GameEntity>();
		}
	}
}
