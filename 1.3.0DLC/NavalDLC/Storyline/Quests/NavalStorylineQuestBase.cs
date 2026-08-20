using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;

namespace NavalDLC.Storyline.Quests
{
	// Token: 0x0200003B RID: 59
	public abstract class NavalStorylineQuestBase : QuestBase
	{
		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x06000412 RID: 1042 RVA: 0x0001D4B9 File Offset: 0x0001B6B9
		public sealed override bool IsRemainingTimeHidden
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x06000413 RID: 1043 RVA: 0x0001D4BC File Offset: 0x0001B6BC
		public override string SpecialQuestType
		{
			get
			{
				return "NavalStoryline";
			}
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x06000414 RID: 1044
		public abstract NavalStorylineData.NavalStorylineStage Stage { get; }

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x06000415 RID: 1045
		public abstract bool WillProgressStoryline { get; }

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x06000416 RID: 1046
		protected abstract string MainPartyTemplateStringId { get; }

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x06000417 RID: 1047 RVA: 0x0001D4C3 File Offset: 0x0001B6C3
		public PartyTemplateObject Template
		{
			get
			{
				if (string.IsNullOrEmpty(this.MainPartyTemplateStringId))
				{
					return null;
				}
				return Campaign.Current.ObjectManager.GetObject<PartyTemplateObject>(this.MainPartyTemplateStringId);
			}
		}

		// Token: 0x06000418 RID: 1048 RVA: 0x0001D4E9 File Offset: 0x0001B6E9
		protected NavalStorylineQuestBase(string questId, Hero questGiver, CampaignTime duration, int rewardGold) : base(questId, questGiver, duration, rewardGold)
		{
		}

		// Token: 0x06000419 RID: 1049 RVA: 0x0001D4F6 File Offset: 0x0001B6F6
		protected sealed override void RegisterEvents()
		{
			NavalDLCEvents.OnNavalStorylineActivityChangedEvent.AddNonSerializedListener(this, new Action<bool>(this.OnNavalStorylineActivityChanged));
			NavalDLCEvents.IsNavalQuestPartyEvent.AddNonSerializedListener(this, new Action<PartyBase, NavalStorylinePartyData>(this.IsNavalQuestParty));
			this.RegisterEventsInternal();
		}

		// Token: 0x0600041A RID: 1050 RVA: 0x0001D52C File Offset: 0x0001B72C
		private void IsNavalQuestParty(PartyBase partyBase, NavalStorylinePartyData data)
		{
			if (partyBase == PartyBase.MainParty)
			{
				data.IsQuestParty = true;
				data.Template = this.Template;
				if (data.Template != null)
				{
					data.PartySize = (int)NavalDLCHelpers.GetMaxPartySizeLimitFromTemplate(data.Template).ResultNumber + 2;
				}
			}
			this.IsNavalQuestPartyInternal(partyBase, data);
		}

		// Token: 0x0600041B RID: 1051 RVA: 0x0001D580 File Offset: 0x0001B780
		protected virtual void IsNavalQuestPartyInternal(PartyBase partyBase, NavalStorylinePartyData data)
		{
		}

		// Token: 0x0600041C RID: 1052 RVA: 0x0001D582 File Offset: 0x0001B782
		private void OnNavalStorylineActivityChanged(bool activity)
		{
			if (base.IsOngoing && !activity)
			{
				this.ResetQuest();
			}
			this.OnNavalStorylineActivityChangedInternal(activity);
		}

		// Token: 0x0600041D RID: 1053 RVA: 0x0001D59C File Offset: 0x0001B79C
		protected virtual void OnNavalStorylineActivityChangedInternal(bool activity)
		{
		}

		// Token: 0x0600041E RID: 1054
		protected abstract void RegisterEventsInternal();

		// Token: 0x0600041F RID: 1055 RVA: 0x0001D59E File Offset: 0x0001B79E
		public void ResetQuest()
		{
			base.CompleteQuestWithCancel(null);
		}

		// Token: 0x06000420 RID: 1056 RVA: 0x0001D5A7 File Offset: 0x0001B7A7
		protected sealed override void OnStartQuest()
		{
			if (this.WillProgressStoryline)
			{
				NavalStorylineData.OnStorylineProgress(this);
			}
			this.OnStartQuestInternal();
		}

		// Token: 0x06000421 RID: 1057 RVA: 0x0001D5BD File Offset: 0x0001B7BD
		protected sealed override void OnFinalize()
		{
			this.OnFinalizeInternal();
		}

		// Token: 0x06000422 RID: 1058 RVA: 0x0001D5C5 File Offset: 0x0001B7C5
		protected sealed override void InitializeQuestOnGameLoad()
		{
			this.InitializeQuestOnGameLoadInternal();
		}

		// Token: 0x06000423 RID: 1059 RVA: 0x0001D5CD File Offset: 0x0001B7CD
		protected virtual void InitializeQuestOnGameLoadInternal()
		{
		}

		// Token: 0x06000424 RID: 1060 RVA: 0x0001D5CF File Offset: 0x0001B7CF
		protected virtual void OnStartQuestInternal()
		{
		}

		// Token: 0x06000425 RID: 1061 RVA: 0x0001D5D1 File Offset: 0x0001B7D1
		protected virtual void OnFinalizeInternal()
		{
		}

		// Token: 0x06000426 RID: 1062 RVA: 0x0001D5D3 File Offset: 0x0001B7D3
		public sealed override void OnCanceled()
		{
			this.OnCanceledInternal();
		}

		// Token: 0x06000427 RID: 1063 RVA: 0x0001D5DB File Offset: 0x0001B7DB
		protected virtual void OnCanceledInternal()
		{
		}

		// Token: 0x06000428 RID: 1064 RVA: 0x0001D5DD File Offset: 0x0001B7DD
		public sealed override void OnFailed()
		{
			this.OnFailedInternal();
		}

		// Token: 0x06000429 RID: 1065 RVA: 0x0001D5E5 File Offset: 0x0001B7E5
		protected virtual void OnFailedInternal()
		{
		}

		// Token: 0x0600042A RID: 1066 RVA: 0x0001D5E7 File Offset: 0x0001B7E7
		protected sealed override void OnCompleteWithSuccess()
		{
			this.OnCompleteWithSuccessInternal();
		}

		// Token: 0x0600042B RID: 1067 RVA: 0x0001D5EF File Offset: 0x0001B7EF
		protected virtual void OnCompleteWithSuccessInternal()
		{
		}
	}
}
