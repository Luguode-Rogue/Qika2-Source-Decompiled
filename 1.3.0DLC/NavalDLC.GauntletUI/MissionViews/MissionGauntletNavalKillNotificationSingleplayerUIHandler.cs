using System;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Missions.Objects;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade.GauntletUI.Mission.Singleplayer;
using TaleWorlds.MountAndBlade.View;
using TaleWorlds.MountAndBlade.View.MissionViews.Singleplayer;

namespace NavalDLC.GauntletUI.MissionViews
{
	// Token: 0x02000018 RID: 24
	[OverrideView(typeof(MissionSingleplayerKillNotificationUIHandler))]
	internal class MissionGauntletNavalKillNotificationSingleplayerUIHandler : MissionGauntletKillNotificationSingleplayerUIHandler
	{
		// Token: 0x0600008E RID: 142 RVA: 0x000068DD File Offset: 0x00004ADD
		public override void OnMissionScreenInitialize()
		{
			base.OnMissionScreenInitialize();
			this._navalShipsLogic = base.Mission.GetMissionBehavior<NavalShipsLogic>();
			if (this._navalShipsLogic != null)
			{
				this._navalShipsLogic.ShipRammingEvent += this.OnShipRamming;
			}
		}

		// Token: 0x0600008F RID: 143 RVA: 0x00006915 File Offset: 0x00004B15
		public override void OnMissionScreenFinalize()
		{
			base.OnMissionScreenFinalize();
			if (this._navalShipsLogic != null)
			{
				this._navalShipsLogic.ShipRammingEvent -= this.OnShipRamming;
			}
		}

		// Token: 0x06000090 RID: 144 RVA: 0x0000693C File Offset: 0x00004B3C
		private void OnShipRamming(MissionShip rammingShip, MissionShip rammedShip, float damagePercent, bool isFirstImpact, CapsuleData capsuleData, int ramQuality)
		{
			if (this._isPersonalFeedEnabled && this._dataSource != null && isFirstImpact && damagePercent > 0f && rammingShip != null && rammedShip != null && rammingShip.IsPlayerShip && rammingShip.CanDealDamage(rammedShip))
			{
				string message;
				switch (ramQuality)
				{
				case 1:
					message = new TextObject("{=P49bHPbv}Ineffective Ram!", null).ToString();
					break;
				case 2:
					message = new TextObject("{=SdAhadD3}Weak Ram!", null).ToString();
					break;
				case 3:
					message = new TextObject("{=CbaYmAuR}Average Ram!", null).ToString();
					break;
				case 4:
					message = new TextObject("{=GaCMFRjH}Good Ram!", null).ToString();
					break;
				case 5:
					message = new TextObject("{=DKukCkai}Excellent Ram!", null).ToString();
					break;
				default:
					Debug.FailedAssert("Ram quality is out of bounds!", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC.GauntletUI\\MissionViews\\MissionGauntletNavalKillNotificationSingleplayerUIHandler.cs", "OnShipRamming", 70);
					message = new TextObject("{=CbaYmAuR}Average Ram!", null).ToString();
					break;
				}
				this._dataSource.OnPersonalMessage(message);
			}
		}

		// Token: 0x04000050 RID: 80
		private NavalShipsLogic _navalShipsLogic;
	}
}
