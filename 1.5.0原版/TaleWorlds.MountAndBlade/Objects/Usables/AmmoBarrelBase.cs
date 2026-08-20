using System;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.InputSystem;
using TaleWorlds.Localization;

namespace TaleWorlds.MountAndBlade.Objects.Usables
{
	// Token: 0x020003A9 RID: 937
	public abstract class AmmoBarrelBase : UsableMachine
	{
		// Token: 0x170009F0 RID: 2544
		// (get) Token: 0x06003584 RID: 13700 RVA: 0x000DC759 File Offset: 0x000DA959
		private int PickupSoundFromBarrelCache
		{
			get
			{
				if (this._pickupSoundFromBarrel == -1)
				{
					this._pickupSoundFromBarrel = this.GetSoundEvent();
				}
				return this._pickupSoundFromBarrel;
			}
		}

		// Token: 0x06003585 RID: 13701 RVA: 0x000DC776 File Offset: 0x000DA976
		public AmmoBarrelBase()
		{
			this._requiredWeaponClasses = this.GetRequiredWeaponClasses();
		}

		// Token: 0x06003586 RID: 13702 RVA: 0x000DC798 File Offset: 0x000DA998
		protected internal override void OnInit()
		{
			base.OnInit();
			foreach (StandingPoint standingPoint in base.StandingPoints)
			{
				(standingPoint as StandingPointWithWeaponRequirement).InitRequiredWeaponClasses(this._requiredWeaponClasses);
			}
			base.SetScriptComponentToTick(this.GetTickRequirement());
			this.MakeVisibilityCheck = false;
			this._isVisible = base.GameEntity.IsVisibleIncludeParents();
		}

		// Token: 0x06003587 RID: 13703
		protected abstract WeaponClass[] GetRequiredWeaponClasses();

		// Token: 0x06003588 RID: 13704 RVA: 0x000DC820 File Offset: 0x000DAA20
		public override void OnDeploymentFinished()
		{
			if (base.StandingPoints != null)
			{
				foreach (StandingPoint standingPoint in base.StandingPoints)
				{
					standingPoint.LockUserFrames = false;
				}
			}
		}

		// Token: 0x06003589 RID: 13705
		protected abstract int GetSoundEvent();

		// Token: 0x0600358A RID: 13706 RVA: 0x000DC87C File Offset: 0x000DAA7C
		public override TextObject GetActionTextForStandingPoint(UsableMissionObject usableGameObject)
		{
			TextObject textObject = new TextObject("{=bNYm3K6b}{KEY} Pick Up", null);
			textObject.SetTextVariable("KEY", HyperlinkTexts.GetKeyHyperlinkText(HotKeyManager.GetHotKeyId("CombatHotKeyCategory", 13), 1f));
			return textObject;
		}

		// Token: 0x0600358B RID: 13707
		public abstract override TextObject GetDescriptionText(WeakGameEntity gameEntity);

		// Token: 0x0600358C RID: 13708 RVA: 0x000DC8AB File Offset: 0x000DAAAB
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			if (GameNetwork.IsClientOrReplay)
			{
				return base.GetTickRequirement();
			}
			return ScriptComponentBehavior.TickRequirement.Tick | ScriptComponentBehavior.TickRequirement.TickParallel | base.GetTickRequirement();
		}

		// Token: 0x0600358D RID: 13709 RVA: 0x000DC8C3 File Offset: 0x000DAAC3
		protected internal override void OnTickParallel(float dt)
		{
			this.TickAux(true);
		}

		// Token: 0x0600358E RID: 13710 RVA: 0x000DC8CC File Offset: 0x000DAACC
		protected internal override void OnTick(float dt)
		{
			base.OnTick(dt);
			if (this._needsSingleThreadTickOnce)
			{
				this._needsSingleThreadTickOnce = false;
				this.TickAux(false);
			}
		}

		// Token: 0x0600358F RID: 13711 RVA: 0x000DC8EC File Offset: 0x000DAAEC
		private void TickAux(bool isParallel)
		{
			if (this._isVisible && !GameNetwork.IsClientOrReplay)
			{
				foreach (StandingPoint standingPoint in base.StandingPoints)
				{
					if (standingPoint.HasUser)
					{
						Agent userAgent = standingPoint.UserAgent;
						ActionIndexCache currentAction = userAgent.GetCurrentAction(0);
						ActionIndexCache currentAction2 = userAgent.GetCurrentAction(1);
						if (!(currentAction2 == ActionIndexCache.act_none) || (!(currentAction == ActionIndexCache.act_pickup_down_begin) && !(currentAction == ActionIndexCache.act_pickup_down_begin_left_stance)))
						{
							if (currentAction2 == ActionIndexCache.act_none && (currentAction == ActionIndexCache.act_pickup_down_end || currentAction == ActionIndexCache.act_pickup_down_end_left_stance))
							{
								if (isParallel)
								{
									this._needsSingleThreadTickOnce = true;
								}
								else
								{
									for (EquipmentIndex equipmentIndex = EquipmentIndex.WeaponItemBeginSlot; equipmentIndex < EquipmentIndex.NumAllWeaponSlots; equipmentIndex++)
									{
										if (!userAgent.Equipment[equipmentIndex].IsEmpty && this._requiredWeaponClasses.Contains(userAgent.Equipment[equipmentIndex].CurrentUsageItem.WeaponClass) && userAgent.Equipment[equipmentIndex].Amount < userAgent.Equipment[equipmentIndex].ModifiedMaxAmount)
										{
											userAgent.SetWeaponAmountInSlot(equipmentIndex, userAgent.Equipment[equipmentIndex].ModifiedMaxAmount, true);
											Mission.Current.MakeSoundOnlyOnRelatedPeer(this.PickupSoundFromBarrelCache, userAgent.Position, userAgent.Index);
										}
									}
									userAgent.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
								}
							}
							else
							{
								if (!(currentAction2 != ActionIndexCache.act_none))
								{
									Agent agent = userAgent;
									int channelNo = 0;
									ActionIndexCache actionIndexCache = userAgent.GetIsLeftStance() ? ActionIndexCache.act_pickup_down_begin_left_stance : ActionIndexCache.act_pickup_down_begin;
									if (agent.SetActionChannel(channelNo, actionIndexCache, false, (AnimFlags)0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true))
									{
										continue;
									}
								}
								if (isParallel)
								{
									this._needsSingleThreadTickOnce = true;
								}
								else
								{
									userAgent.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06003590 RID: 13712 RVA: 0x000DCB20 File Offset: 0x000DAD20
		public override OrderType GetOrder(BattleSideEnum side)
		{
			return OrderType.None;
		}

		// Token: 0x040016B6 RID: 5814
		private readonly WeaponClass[] _requiredWeaponClasses;

		// Token: 0x040016B7 RID: 5815
		private int _pickupSoundFromBarrel = -1;

		// Token: 0x040016B8 RID: 5816
		private bool _isVisible = true;

		// Token: 0x040016B9 RID: 5817
		private bool _needsSingleThreadTickOnce;
	}
}
