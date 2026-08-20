using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace NavalDLC.CharacterDevelopment
{
	// Token: 0x02000160 RID: 352
	public class NavalSkillEffects
	{
		// Token: 0x170003E9 RID: 1001
		// (get) Token: 0x060016FA RID: 5882 RVA: 0x0009E086 File Offset: 0x0009C286
		private static NavalSkillEffects Instance
		{
			get
			{
				return NavalDLCManager.Instance.NavalSkillEffects;
			}
		}

		// Token: 0x170003EA RID: 1002
		// (get) Token: 0x060016FB RID: 5883 RVA: 0x0009E092 File Offset: 0x0009C292
		public static SkillEffect WindBonus
		{
			get
			{
				return NavalSkillEffects.Instance._effectWindBonus;
			}
		}

		// Token: 0x170003EB RID: 1003
		// (get) Token: 0x060016FC RID: 5884 RVA: 0x0009E09E File Offset: 0x0009C29E
		public static SkillEffect NavalAutoBattleSimulationAdvantage
		{
			get
			{
				return NavalSkillEffects.Instance._effectNavalAutoBattleSimulationAdvantage;
			}
		}

		// Token: 0x170003EC RID: 1004
		// (get) Token: 0x060016FD RID: 5885 RVA: 0x0009E0AA File Offset: 0x0009C2AA
		public static SkillEffect NavalAutoBattleCombatPenaltyNegation
		{
			get
			{
				return NavalSkillEffects.Instance._effectNavalAutoBattleCombatPenaltyNegation;
			}
		}

		// Token: 0x170003ED RID: 1005
		// (get) Token: 0x060016FE RID: 5886 RVA: 0x0009E0B6 File Offset: 0x0009C2B6
		public static SkillEffect NavalBattleCombatPenaltyNegation
		{
			get
			{
				return NavalSkillEffects.Instance._effectNavalBattleCombatPenaltyNegation;
			}
		}

		// Token: 0x170003EE RID: 1006
		// (get) Token: 0x060016FF RID: 5887 RVA: 0x0009E0C2 File Offset: 0x0009C2C2
		public static SkillEffect NavalBattleUnderwaterBreathingDurationBonus
		{
			get
			{
				return NavalSkillEffects.Instance._effectNavalBattleUnderwaterBreathingDurationBonus;
			}
		}

		// Token: 0x170003EF RID: 1007
		// (get) Token: 0x06001700 RID: 5888 RVA: 0x0009E0CE File Offset: 0x0009C2CE
		public static SkillEffect ShipDamageReduction
		{
			get
			{
				return NavalSkillEffects.Instance._effectShipDamageReduction;
			}
		}

		// Token: 0x06001701 RID: 5889 RVA: 0x0009E0DA File Offset: 0x0009C2DA
		public NavalSkillEffects()
		{
			this.RegisterAll();
		}

		// Token: 0x06001702 RID: 5890 RVA: 0x0009E0E8 File Offset: 0x0009C2E8
		private void RegisterAll()
		{
			this._effectWindBonus = this.Create("WindBonus");
			this._effectNavalAutoBattleSimulationAdvantage = this.Create("NavalAutoBattleSimulationAdvantage");
			this._effectNavalAutoBattleCombatPenaltyNegation = this.Create("NavalAutoBattleCombatPenaltyNegation");
			this._effectNavalBattleCombatPenaltyNegation = this.Create("NavalBattleCombatPenaltyNegation");
			this._effectNavalBattleUnderwaterBreathingDurationBonus = this.Create("NavalBattleUnderwaterBreathingDurationBonus");
			this._effectShipDamageReduction = this.Create("ShipDamageReduction");
			this.InitializeAll();
		}

		// Token: 0x06001703 RID: 5891 RVA: 0x0009E161 File Offset: 0x0009C361
		private SkillEffect Create(string stringId)
		{
			return Game.Current.ObjectManager.RegisterPresumedObject<SkillEffect>(new SkillEffect(stringId));
		}

		// Token: 0x06001704 RID: 5892 RVA: 0x0009E178 File Offset: 0x0009C378
		private void InitializeAll()
		{
			this._effectWindBonus.Initialize(new TextObject("{=LxA3WTjm}Sailing speed increased by {a0}%", null), NavalSkills.Shipmaster, PartyRole.Navigator, 0.0005f, EffectIncrementType.AddFactor, 0f, float.MinValue, float.MaxValue);
			this._effectNavalAutoBattleSimulationAdvantage.Initialize(new TextObject("{=Z2uaBxah}Naval simulation advantage: +{a0}%", null), NavalSkills.Mariner, PartyRole.PartyLeader, 0.001f, EffectIncrementType.AddFactor, 0f, float.MinValue, float.MaxValue);
			this._effectNavalAutoBattleCombatPenaltyNegation.Initialize(new TextObject("{=7XMyYI9e}Naval Auto Battle Combat Penalty Negation Effect", null), NavalSkills.Mariner, PartyRole.PartyLeader, 0.5f, EffectIncrementType.AddFactor, 0f, float.MinValue, float.MaxValue);
			this._effectNavalBattleCombatPenaltyNegation.Initialize(new TextObject("{=k6EubLby}Naval Battle Combat Penalty Negation Effect", null), NavalSkills.Mariner, PartyRole.Personal, -0.005f, EffectIncrementType.AddFactor, 0f, -1f, float.MaxValue);
			this._effectNavalBattleUnderwaterBreathingDurationBonus.Initialize(new TextObject("{=95kCGbUp}Naval battle underwater breathing duration: +{a0} Seconds", null), NavalSkills.Mariner, PartyRole.Personal, 0.005f, EffectIncrementType.AddFactor, 0f, 0f, 20f);
			this._effectShipDamageReduction.Initialize(new TextObject("{=CyZvyfRa}Reduce ships' received damage by {a0}%", null), NavalSkills.Boatswain, PartyRole.FirstMate, -0.0025f, EffectIncrementType.AddFactor, 0f, float.MinValue, float.MaxValue);
		}

		// Token: 0x04000C0E RID: 3086
		private SkillEffect _effectWindBonus;

		// Token: 0x04000C0F RID: 3087
		private SkillEffect _effectNavalAutoBattleSimulationAdvantage;

		// Token: 0x04000C10 RID: 3088
		private SkillEffect _effectNavalAutoBattleCombatPenaltyNegation;

		// Token: 0x04000C11 RID: 3089
		private SkillEffect _effectNavalBattleCombatPenaltyNegation;

		// Token: 0x04000C12 RID: 3090
		private SkillEffect _effectNavalBattleUnderwaterBreathingDurationBonus;

		// Token: 0x04000C13 RID: 3091
		private SkillEffect _effectShipDamageReduction;
	}
}
