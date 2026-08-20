using System;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.Issues
{
	// Token: 0x02000394 RID: 916
	public class DefaultIssueEffects
	{
		// Token: 0x17000C94 RID: 3220
		// (get) Token: 0x0600361F RID: 13855 RVA: 0x000DDFF8 File Offset: 0x000DC1F8
		private static DefaultIssueEffects Instance
		{
			get
			{
				return Campaign.Current.DefaultIssueEffects;
			}
		}

		// Token: 0x17000C95 RID: 3221
		// (get) Token: 0x06003620 RID: 13856 RVA: 0x000DE004 File Offset: 0x000DC204
		public static IssueEffect SettlementLoyalty
		{
			get
			{
				return DefaultIssueEffects.Instance._issueEffectSettlementLoyalty;
			}
		}

		// Token: 0x17000C96 RID: 3222
		// (get) Token: 0x06003621 RID: 13857 RVA: 0x000DE010 File Offset: 0x000DC210
		public static IssueEffect SettlementSecurity
		{
			get
			{
				return DefaultIssueEffects.Instance._issueEffectSettlementSecurity;
			}
		}

		// Token: 0x17000C97 RID: 3223
		// (get) Token: 0x06003622 RID: 13858 RVA: 0x000DE01C File Offset: 0x000DC21C
		public static IssueEffect SettlementMilitia
		{
			get
			{
				return DefaultIssueEffects.Instance._issueEffectSettlementMilitia;
			}
		}

		// Token: 0x17000C98 RID: 3224
		// (get) Token: 0x06003623 RID: 13859 RVA: 0x000DE028 File Offset: 0x000DC228
		public static IssueEffect SettlementProsperity
		{
			get
			{
				return DefaultIssueEffects.Instance._issueEffectSettlementProsperity;
			}
		}

		// Token: 0x17000C99 RID: 3225
		// (get) Token: 0x06003624 RID: 13860 RVA: 0x000DE034 File Offset: 0x000DC234
		public static IssueEffect VillageHearth
		{
			get
			{
				return DefaultIssueEffects.Instance._issueEffectVillageHearth;
			}
		}

		// Token: 0x17000C9A RID: 3226
		// (get) Token: 0x06003625 RID: 13861 RVA: 0x000DE040 File Offset: 0x000DC240
		public static IssueEffect SettlementFood
		{
			get
			{
				return DefaultIssueEffects.Instance._issueEffectSettlementFood;
			}
		}

		// Token: 0x17000C9B RID: 3227
		// (get) Token: 0x06003626 RID: 13862 RVA: 0x000DE04C File Offset: 0x000DC24C
		public static IssueEffect SettlementTax
		{
			get
			{
				return DefaultIssueEffects.Instance._issueEffectSettlementTax;
			}
		}

		// Token: 0x17000C9C RID: 3228
		// (get) Token: 0x06003627 RID: 13863 RVA: 0x000DE058 File Offset: 0x000DC258
		public static IssueEffect SettlementGarrison
		{
			get
			{
				return DefaultIssueEffects.Instance._issueEffectSettlementGarrison;
			}
		}

		// Token: 0x17000C9D RID: 3229
		// (get) Token: 0x06003628 RID: 13864 RVA: 0x000DE064 File Offset: 0x000DC264
		public static IssueEffect HalfVillageProduction
		{
			get
			{
				return DefaultIssueEffects.Instance._issueEffectHalfVillageProduction;
			}
		}

		// Token: 0x17000C9E RID: 3230
		// (get) Token: 0x06003629 RID: 13865 RVA: 0x000DE070 File Offset: 0x000DC270
		public static IssueEffect IssueOwnerPower
		{
			get
			{
				return DefaultIssueEffects.Instance._issueEffectIssueOwnerPower;
			}
		}

		// Token: 0x17000C9F RID: 3231
		// (get) Token: 0x0600362A RID: 13866 RVA: 0x000DE07C File Offset: 0x000DC27C
		public static IssueEffect ClanInfluence
		{
			get
			{
				return DefaultIssueEffects.Instance._clanInfluence;
			}
		}

		// Token: 0x0600362B RID: 13867 RVA: 0x000DE088 File Offset: 0x000DC288
		public DefaultIssueEffects()
		{
			this.RegisterAll();
		}

		// Token: 0x0600362C RID: 13868 RVA: 0x000DE098 File Offset: 0x000DC298
		private void RegisterAll()
		{
			this._issueEffectSettlementLoyalty = this.Create("issue_effect_settlement_loyalty");
			this._issueEffectSettlementSecurity = this.Create("issue_effect_settlement_security");
			this._issueEffectSettlementMilitia = this.Create("issue_effect_settlement_militia");
			this._issueEffectSettlementProsperity = this.Create("issue_effect_settlement_prosperity");
			this._issueEffectVillageHearth = this.Create("issue_effect_village_hearth");
			this._issueEffectSettlementFood = this.Create("issue_effect_settlement_food");
			this._issueEffectSettlementTax = this.Create("issue_effect_settlement_tax");
			this._issueEffectSettlementGarrison = this.Create("issue_effect_settlement_garrison");
			this._issueEffectHalfVillageProduction = this.Create("issue_effect_half_village_production");
			this._issueEffectIssueOwnerPower = this.Create("issue_effect_issue_owner_power");
			this._clanInfluence = this.Create("issue_effect_clan_influence");
			this.InitializeAll();
		}

		// Token: 0x0600362D RID: 13869 RVA: 0x000DE166 File Offset: 0x000DC366
		private IssueEffect Create(string stringId)
		{
			return Game.Current.ObjectManager.RegisterPresumedObject<IssueEffect>(new IssueEffect(stringId));
		}

		// Token: 0x0600362E RID: 13870 RVA: 0x000DE180 File Offset: 0x000DC380
		private void InitializeAll()
		{
			this._issueEffectSettlementLoyalty.Initialize(new TextObject("{=YO0x7ZAo}Loyalty", null), new TextObject("{=xAWvm25T}Effects settlement's loyalty.", null));
			this._issueEffectSettlementSecurity.Initialize(new TextObject("{=MqCH7R4A}Security", null), new TextObject("{=h117Qj3E}Effects settlement's security.", null));
			this._issueEffectSettlementMilitia.Initialize(new TextObject("{=gsVtO9A7}Militia", null), new TextObject("{=dTmPV82D}Effects settlement's militia.", null));
			this._issueEffectSettlementProsperity.Initialize(new TextObject("{=IagYTD5O}Prosperity", null), new TextObject("{=ETye0JMY}Effects settlement's prosperity.", null));
			this._issueEffectVillageHearth.Initialize(new TextObject("{=f5X5uU0m}Village Hearth", null), new TextObject("{=7TbVhbT9}Effects village's hearth.", null));
			this._issueEffectSettlementFood.Initialize(new TextObject("{=qSi4DlT4}Food", null), new TextObject("{=onDsUkUl}Effects settlement's food.", null));
			this._issueEffectSettlementTax.Initialize(new TextObject("{=2awf1tei}Tax", null), new TextObject("{=q2Ovtr1s}Effects settlement's tax.", null));
			this._issueEffectSettlementGarrison.Initialize(new TextObject("{=jlgjLDo7}Garrison", null), new TextObject("{=WJ7SnBgN}Effects settlement's garrison.", null));
			this._issueEffectHalfVillageProduction.Initialize(new TextObject("{=bGyrPe8c}Production", null), new TextObject("{=arbaXvQf}Effects village's production.", null));
			this._issueEffectIssueOwnerPower.Initialize(new TextObject("{=gGXelWQX}Issue owner power", null), new TextObject("{=tjudHtDB}Effects the power of issue owner in the settlement.", null));
			this._clanInfluence.Initialize(new TextObject("{=KN6khbSl}Clan Influence", null), new TextObject("{=y2aLOwOs}Effects the influence of clan.", null));
		}

		// Token: 0x04000F23 RID: 3875
		private IssueEffect _issueEffectSettlementGarrison;

		// Token: 0x04000F24 RID: 3876
		private IssueEffect _issueEffectSettlementLoyalty;

		// Token: 0x04000F25 RID: 3877
		private IssueEffect _issueEffectSettlementSecurity;

		// Token: 0x04000F26 RID: 3878
		private IssueEffect _issueEffectSettlementMilitia;

		// Token: 0x04000F27 RID: 3879
		private IssueEffect _issueEffectSettlementProsperity;

		// Token: 0x04000F28 RID: 3880
		private IssueEffect _issueEffectVillageHearth;

		// Token: 0x04000F29 RID: 3881
		private IssueEffect _issueEffectSettlementFood;

		// Token: 0x04000F2A RID: 3882
		private IssueEffect _issueEffectSettlementTax;

		// Token: 0x04000F2B RID: 3883
		private IssueEffect _issueEffectHalfVillageProduction;

		// Token: 0x04000F2C RID: 3884
		private IssueEffect _issueEffectIssueOwnerPower;

		// Token: 0x04000F2D RID: 3885
		private IssueEffect _clanInfluence;
	}
}
