using System;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.Source.Missions.Handlers
{
	// Token: 0x020003DC RID: 988
	public class BasicMissionHandler : MissionLogic
	{
		// Token: 0x17000A0E RID: 2574
		// (get) Token: 0x060036F7 RID: 14071 RVA: 0x000E3FBB File Offset: 0x000E21BB
		// (set) Token: 0x060036F8 RID: 14072 RVA: 0x000E3FC3 File Offset: 0x000E21C3
		public bool IsWarningWidgetOpened { get; private set; }

		// Token: 0x060036F9 RID: 14073 RVA: 0x000E3FCC File Offset: 0x000E21CC
		public override void OnBehaviorInitialize()
		{
			base.OnBehaviorInitialize();
			this.IsWarningWidgetOpened = false;
		}

		// Token: 0x060036FA RID: 14074 RVA: 0x000E3FDB File Offset: 0x000E21DB
		public void CreateWarningWidgetForResult(BattleEndLogic.ExitResult result)
		{
			if (!GameNetwork.IsClient)
			{
				MBCommon.PauseGameEngine();
			}
			this._isSurrender = (result == BattleEndLogic.ExitResult.SurrenderSiege);
			InformationManager.ShowInquiry(this._isSurrender ? this.GetSurrenderPopupData() : this.GetRetreatPopUpData(), true, false);
			this.IsWarningWidgetOpened = true;
		}

		// Token: 0x060036FB RID: 14075 RVA: 0x000E4017 File Offset: 0x000E2217
		private void CloseSelectionWidget()
		{
			if (!this.IsWarningWidgetOpened)
			{
				return;
			}
			this.IsWarningWidgetOpened = false;
			if (!GameNetwork.IsClient)
			{
				MBCommon.UnPauseGameEngine();
			}
		}

		// Token: 0x060036FC RID: 14076 RVA: 0x000E4035 File Offset: 0x000E2235
		private void OnEventCancelSelectionWidget()
		{
			this.CloseSelectionWidget();
		}

		// Token: 0x060036FD RID: 14077 RVA: 0x000E4040 File Offset: 0x000E2240
		private void OnEventAcceptSelectionWidget()
		{
			MissionLogic[] array = base.Mission.MissionLogics.ToArray();
			for (int i = 0; i < array.Length; i++)
			{
				array[i].OnBattleEnded();
			}
			this.CloseSelectionWidget();
			if (this._isSurrender)
			{
				base.Mission.SurrenderMission();
				return;
			}
			base.Mission.RetreatMission();
		}

		// Token: 0x060036FE RID: 14078 RVA: 0x000E409C File Offset: 0x000E229C
		private InquiryData GetRetreatPopUpData()
		{
			return new InquiryData("", GameTexts.FindText("str_retreat_question", null).ToString(), true, true, GameTexts.FindText("str_ok", null).ToString(), GameTexts.FindText("str_cancel", null).ToString(), new Action(this.OnEventAcceptSelectionWidget), new Action(this.OnEventCancelSelectionWidget), "", 0f, null, null, null);
		}

		// Token: 0x060036FF RID: 14079 RVA: 0x000E410C File Offset: 0x000E230C
		private InquiryData GetSurrenderPopupData()
		{
			return new InquiryData(GameTexts.FindText("str_surrender", null).ToString(), GameTexts.FindText("str_surrender_question", null).ToString(), true, true, GameTexts.FindText("str_ok", null).ToString(), GameTexts.FindText("str_cancel", null).ToString(), new Action(this.OnEventAcceptSelectionWidget), new Action(this.OnEventCancelSelectionWidget), "", 0f, null, null, null);
		}

		// Token: 0x040017A3 RID: 6051
		private bool _isSurrender;
	}
}
