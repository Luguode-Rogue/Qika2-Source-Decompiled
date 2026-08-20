using System;
using System.Collections.Generic;
using TaleWorlds.Core;

namespace TaleWorlds.MountAndBlade.Source.Missions.Handlers.Logic
{
	// Token: 0x020003E1 RID: 993
	public class AmmoSupplyLogic : MissionLogic
	{
		// Token: 0x0600372D RID: 14125 RVA: 0x000E52FE File Offset: 0x000E34FE
		public AmmoSupplyLogic(List<BattleSideEnum> sideList)
		{
			this._sideList = sideList;
		}

		// Token: 0x0600372E RID: 14126 RVA: 0x000E5310 File Offset: 0x000E3510
		public bool IsAgentEligibleForAmmoSupply(Agent agent)
		{
			if (agent.IsAIControlled && this._sideList.Contains(agent.Team.Side))
			{
				for (EquipmentIndex equipmentIndex = EquipmentIndex.WeaponItemBeginSlot; equipmentIndex < EquipmentIndex.NumAllWeaponSlots; equipmentIndex++)
				{
					if (!agent.Equipment[equipmentIndex].IsEmpty && agent.Equipment[equipmentIndex].IsAnyAmmo())
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x0600372F RID: 14127 RVA: 0x000E5378 File Offset: 0x000E3578
		public override void OnBehaviorInitialize()
		{
			this._checkTimer = new BasicMissionTimer();
		}

		// Token: 0x06003730 RID: 14128 RVA: 0x000E5388 File Offset: 0x000E3588
		public override void OnMissionTick(float dt)
		{
			if (this._checkTimer.ElapsedTime > 3f)
			{
				this._checkTimer.Reset();
				foreach (Team team in base.Mission.Teams)
				{
					if (this._sideList.IndexOf(team.Side) >= 0)
					{
						foreach (Agent agent in team.ActiveAgents)
						{
							for (EquipmentIndex equipmentIndex = EquipmentIndex.WeaponItemBeginSlot; equipmentIndex < EquipmentIndex.NumAllWeaponSlots; equipmentIndex++)
							{
								if (agent.IsAIControlled && !agent.Equipment[equipmentIndex].IsEmpty && agent.Equipment[equipmentIndex].IsAnyAmmo())
								{
									short modifiedMaxAmount = agent.Equipment[equipmentIndex].ModifiedMaxAmount;
									short amount = agent.Equipment[equipmentIndex].Amount;
									short num = modifiedMaxAmount;
									if (modifiedMaxAmount > 1)
									{
										num = modifiedMaxAmount - 1;
									}
									if (amount < num)
									{
										agent.SetWeaponAmountInSlot(equipmentIndex, num, false);
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x040017C4 RID: 6084
		private const float CheckTimePeriod = 3f;

		// Token: 0x040017C5 RID: 6085
		private readonly List<BattleSideEnum> _sideList;

		// Token: 0x040017C6 RID: 6086
		private BasicMissionTimer _checkTimer;
	}
}
