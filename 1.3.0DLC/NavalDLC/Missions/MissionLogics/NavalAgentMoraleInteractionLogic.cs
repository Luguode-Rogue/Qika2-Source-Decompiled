using System;
using NavalDLC.Missions.Objects;
using NavalDLC.Missions.Objects.UsableMachines;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.MissionLogics
{
	// Token: 0x020000CD RID: 205
	public class NavalAgentMoraleInteractionLogic : MissionLogic
	{
		// Token: 0x06000F60 RID: 3936 RVA: 0x00077437 File Offset: 0x00075637
		public override void OnBehaviorInitialize()
		{
			this._navalShipsLogic = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
			this._navalShipsLogic.ShipsConnectedEvent += this.OnShipConnected;
		}

		// Token: 0x06000F61 RID: 3937 RVA: 0x00077460 File Offset: 0x00075660
		public override void OnRemoveBehavior()
		{
			base.OnRemoveBehavior();
			this._navalShipsLogic.ShipsConnectedEvent -= this.OnShipConnected;
		}

		// Token: 0x06000F62 RID: 3938 RVA: 0x00077480 File Offset: 0x00075680
		private void OnShipConnected(MissionShip ownerShip, MissionShip targetShip)
		{
			int num = 0;
			foreach (ShipAttachmentMachine shipAttachmentMachine in ownerShip.AttachmentMachines)
			{
				ShipAttachmentMachine.ShipAttachment currentAttachment = shipAttachmentMachine.CurrentAttachment;
				if (currentAttachment != null && currentAttachment.State == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected)
				{
					num++;
				}
				if (num > 1)
				{
					break;
				}
			}
			if (num == 1 && ownerShip.Team != null && ((targetShip != null) ? targetShip.Team : null) != null && ownerShip.Team.IsEnemyOf(targetShip.Team))
			{
				foreach (Agent agent in targetShip.Formation.GetUnitsWithoutDetachedOnes())
				{
					if (agent.IsAIControlled)
					{
						float delta = MissionGameModels.Current.BattleMoraleModel.CalculateMoraleOnShipsConnected(agent, ownerShip.ShipOrigin, targetShip.ShipOrigin);
						agent.ChangeMorale(delta);
					}
				}
			}
		}

		// Token: 0x06000F63 RID: 3939 RVA: 0x00077588 File Offset: 0x00075788
		public void OnShipSunk(MissionShip ship)
		{
			float delta = MissionGameModels.Current.BattleMoraleModel.CalculateMoraleChangeOnShipSunk(ship.ShipOrigin);
			if (ship.Team != null)
			{
				foreach (Agent agent in ship.Team.ActiveAgents)
				{
					if (agent.IsAIControlled)
					{
						agent.ChangeMorale(delta);
					}
				}
			}
		}

		// Token: 0x06000F64 RID: 3940 RVA: 0x00077608 File Offset: 0x00075808
		public void OnShipRammed(MissionShip rammingShip, MissionShip rammedShip)
		{
			if (((rammingShip != null) ? rammingShip.Team : null) != null && rammedShip.Team != null && rammingShip.Team.IsEnemyOf(rammedShip.Team))
			{
				foreach (Agent agent in rammingShip.Team.ActiveAgents)
				{
					if (agent.IsAIControlled)
					{
						float delta = MissionGameModels.Current.BattleMoraleModel.CalculateMoraleOnRamming(agent, rammingShip.ShipOrigin, rammedShip.ShipOrigin);
						agent.ChangeMorale(delta);
					}
				}
			}
		}

		// Token: 0x04000998 RID: 2456
		private NavalShipsLogic _navalShipsLogic;
	}
}
