using System;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.KillFeed.General;
using TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.KillFeed.Personal;

namespace TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.KillFeed
{
	// Token: 0x02000089 RID: 137
	public class MPKillFeedVM : ViewModel
	{
		// Token: 0x06000D68 RID: 3432 RVA: 0x0002937C File Offset: 0x0002757C
		public MPKillFeedVM()
		{
			this.GeneralCasualty = new MPGeneralKillNotificationVM();
			this.PersonalCasualty = new MPPersonalKillNotificationVM();
		}

		// Token: 0x06000D69 RID: 3433 RVA: 0x0002939C File Offset: 0x0002759C
		public void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, bool isPersonalFeedEnabled)
		{
			Agent assistedAgent = this.GetAssistedAgent(affectedAgent, affectorAgent);
			if (assistedAgent != null && assistedAgent.IsMainAgent && isPersonalFeedEnabled)
			{
				string victimAgentName = affectedAgent.Name;
				if (affectedAgent.MissionPeer != null)
				{
					victimAgentName = affectedAgent.MissionPeer.DisplayedName;
				}
				this.OnPersonalAssist(victimAgentName);
			}
			this.GeneralCasualty.OnAgentRemoved(affectedAgent, affectorAgent, assistedAgent);
		}

		// Token: 0x06000D6A RID: 3434 RVA: 0x000293F2 File Offset: 0x000275F2
		private void OnPersonalAssist(string victimAgentName)
		{
			this.PersonalCasualty.OnPersonalAssist(victimAgentName);
		}

		// Token: 0x06000D6B RID: 3435 RVA: 0x00029400 File Offset: 0x00027600
		public void OnPersonalDamage(int damageAmount, bool isFatal, bool isMountDamage, bool isFriendlyDamage, bool isHeadshot, string killedAgentName)
		{
			this.PersonalCasualty.OnPersonalHit(damageAmount, isFatal, isMountDamage, isFriendlyDamage, isHeadshot, killedAgentName);
		}

		// Token: 0x06000D6C RID: 3436 RVA: 0x00029416 File Offset: 0x00027616
		private Agent GetAssistedAgent(Agent affectedAgent, Agent affectorAgent)
		{
			if (affectedAgent == null)
			{
				return null;
			}
			Agent.Hitter assistingHitter = affectedAgent.GetAssistingHitter((affectorAgent != null) ? affectorAgent.MissionPeer : null);
			if (assistingHitter == null)
			{
				return null;
			}
			MissionPeer hitterPeer = assistingHitter.HitterPeer;
			if (hitterPeer == null)
			{
				return null;
			}
			return hitterPeer.ControlledAgent;
		}

		// Token: 0x17000464 RID: 1124
		// (get) Token: 0x06000D6D RID: 3437 RVA: 0x00029445 File Offset: 0x00027645
		// (set) Token: 0x06000D6E RID: 3438 RVA: 0x0002944D File Offset: 0x0002764D
		[DataSourceProperty]
		public MPGeneralKillNotificationVM GeneralCasualty
		{
			get
			{
				return this._generalCasualty;
			}
			set
			{
				if (value != this._generalCasualty)
				{
					this._generalCasualty = value;
					base.OnPropertyChangedWithValue<MPGeneralKillNotificationVM>(value, "GeneralCasualty");
				}
			}
		}

		// Token: 0x17000465 RID: 1125
		// (get) Token: 0x06000D6F RID: 3439 RVA: 0x0002946B File Offset: 0x0002766B
		// (set) Token: 0x06000D70 RID: 3440 RVA: 0x00029473 File Offset: 0x00027673
		[DataSourceProperty]
		public MPPersonalKillNotificationVM PersonalCasualty
		{
			get
			{
				return this._personalCasualty;
			}
			set
			{
				if (value != this._personalCasualty)
				{
					this._personalCasualty = value;
					base.OnPropertyChangedWithValue<MPPersonalKillNotificationVM>(value, "PersonalCasualty");
				}
			}
		}

		// Token: 0x04000621 RID: 1569
		private MPGeneralKillNotificationVM _generalCasualty;

		// Token: 0x04000622 RID: 1570
		private MPPersonalKillNotificationVM _personalCasualty;
	}
}
