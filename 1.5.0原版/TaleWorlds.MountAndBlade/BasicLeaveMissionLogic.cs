using System;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000277 RID: 631
	public class BasicLeaveMissionLogic : MissionLogic
	{
		// Token: 0x06002395 RID: 9109 RVA: 0x0007EE27 File Offset: 0x0007D027
		public BasicLeaveMissionLogic() : this(false)
		{
		}

		// Token: 0x06002396 RID: 9110 RVA: 0x0007EE30 File Offset: 0x0007D030
		public BasicLeaveMissionLogic(bool askBeforeLeave) : this(askBeforeLeave, 5)
		{
		}

		// Token: 0x06002397 RID: 9111 RVA: 0x0007EE3A File Offset: 0x0007D03A
		public BasicLeaveMissionLogic(bool askBeforeLeave, int minRetreatDistance)
		{
			this._askBeforeLeave = askBeforeLeave;
			this._minRetreatDistance = minRetreatDistance;
		}

		// Token: 0x06002398 RID: 9112 RVA: 0x0007EE50 File Offset: 0x0007D050
		public override bool MissionEnded(ref MissionResult missionResult)
		{
			return base.Mission.MainAgent != null && !base.Mission.MainAgent.IsActive();
		}

		// Token: 0x06002399 RID: 9113 RVA: 0x0007EE74 File Offset: 0x0007D074
		public override InquiryData OnEndMissionRequest(out bool canPlayerLeave)
		{
			canPlayerLeave = true;
			if (base.Mission.MainAgent != null && base.Mission.MainAgent.IsActive() && (float)this._minRetreatDistance > 0f && base.Mission.IsPlayerCloseToAnEnemy((float)this._minRetreatDistance))
			{
				canPlayerLeave = false;
				MBInformationManager.AddQuickInformation(GameTexts.FindText("str_can_not_retreat", null), 0, null, null, "");
			}
			else if (this._askBeforeLeave)
			{
				return new InquiryData("", GameTexts.FindText("str_give_up_fight", null).ToString(), true, true, GameTexts.FindText("str_ok", null).ToString(), GameTexts.FindText("str_cancel", null).ToString(), new Action(base.Mission.OnEndMissionResult), null, "", 0f, null, null, null);
			}
			return null;
		}

		// Token: 0x04000DA8 RID: 3496
		private readonly bool _askBeforeLeave;

		// Token: 0x04000DA9 RID: 3497
		private readonly int _minRetreatDistance;
	}
}
