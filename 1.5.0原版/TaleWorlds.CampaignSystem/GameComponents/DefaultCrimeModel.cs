using System;
using System.Linq;
using Helpers;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.GameComponents
{
	// Token: 0x02000111 RID: 273
	public class DefaultCrimeModel : CrimeModel
	{
		// Token: 0x060017EA RID: 6122 RVA: 0x000712F6 File Offset: 0x0006F4F6
		public override bool DoesPlayerHaveAnyCrimeRating(IFaction faction)
		{
			return faction.MainHeroCrimeRating > 0f;
		}

		// Token: 0x060017EB RID: 6123 RVA: 0x00071305 File Offset: 0x0006F505
		public override bool IsPlayerCrimeRatingSevere(IFaction faction)
		{
			return faction.MainHeroCrimeRating >= 65f;
		}

		// Token: 0x060017EC RID: 6124 RVA: 0x00071317 File Offset: 0x0006F517
		public override bool IsPlayerCrimeRatingModerate(IFaction faction)
		{
			return faction.MainHeroCrimeRating > 30f && faction.MainHeroCrimeRating <= 65f;
		}

		// Token: 0x060017ED RID: 6125 RVA: 0x00071338 File Offset: 0x0006F538
		public override bool IsPlayerCrimeRatingMild(IFaction faction)
		{
			return faction.MainHeroCrimeRating > 0f && faction.MainHeroCrimeRating <= 30f;
		}

		// Token: 0x060017EE RID: 6126 RVA: 0x0007135C File Offset: 0x0006F55C
		public override float GetCost(IFaction faction, CrimeModel.PaymentMethod paymentMethod, float minimumCrimeRating)
		{
			float x = MathF.Max(0f, faction.MainHeroCrimeRating - minimumCrimeRating);
			if (paymentMethod == CrimeModel.PaymentMethod.Gold)
			{
				return (float)((int)(MathF.Pow(x, 1.2f) * 100f));
			}
			if (paymentMethod != CrimeModel.PaymentMethod.Influence)
			{
				return 0f;
			}
			return MathF.Pow(x, 1.2f);
		}

		// Token: 0x060017EF RID: 6127 RVA: 0x000713AC File Offset: 0x0006F5AC
		public override ExplainedNumber GetEffectiveCrimeChange(IFaction faction, float deltaCrimeRating)
		{
			ExplainedNumber result = new ExplainedNumber(deltaCrimeRating, false, null);
			if (deltaCrimeRating > 0f)
			{
				TraitEffectHelper.ApplyTraitEffect(Hero.MainHero, DefaultPersonalityTraitEffects.HonorCrimeIncreaseSlowEffect, ref result);
			}
			result.Add(faction.MainHeroCrimeRating, null, null);
			result.LimitMin(0f);
			result.LimitMax(Campaign.Current.Models.CrimeModel.GetMaxCrimeRating(), null);
			return result;
		}

		// Token: 0x060017F0 RID: 6128 RVA: 0x00071414 File Offset: 0x0006F614
		public override ExplainedNumber GetDailyCrimeRatingChange(IFaction faction, bool includeDescriptions = false)
		{
			ExplainedNumber result = new ExplainedNumber(0f, includeDescriptions, null);
			int num = faction.Settlements.Count(delegate(Settlement x)
			{
				if (x.IsTown)
				{
					return x.Alleys.Any((Alley y) => y.Owner == Hero.MainHero);
				}
				return false;
			});
			result.Add((float)num * Campaign.Current.Models.AlleyModel.GetDailyCrimeRatingOfAlley, includeDescriptions ? new TextObject("{=t87T82jq}Owned alleys", null) : null, null);
			if (faction.MainHeroCrimeRating.ApproximatelyEqualsTo(0f, 1E-05f))
			{
				return result;
			}
			Clan clan;
			if (Hero.MainHero.Clan == faction)
			{
				result.Add(-5f, includeDescriptions ? new TextObject("{=eNtRt6F5}Your own Clan", null) : null, null);
			}
			else if (faction.IsKingdomFaction && faction.Leader == Hero.MainHero)
			{
				result.Add(-5f, includeDescriptions ? new TextObject("{=xer2bta5}Your own Kingdom", null) : null, null);
			}
			else if (Hero.MainHero.MapFaction == faction)
			{
				result.Add(-1.5f, includeDescriptions ? new TextObject("{=QRwaQIbm}Is in Kingdom", null) : null, null);
			}
			else if ((clan = (faction as Clan)) != null && Hero.MainHero.MapFaction == clan.Kingdom)
			{
				result.Add(-1.25f, includeDescriptions ? new TextObject("{=hXGByLG9}Sharing the same Kingdom", null) : null, null);
			}
			else if (Hero.MainHero.Clan.IsAtWarWith(faction))
			{
				result.Add(-0.25f, includeDescriptions ? new TextObject("{=BYTrUJyj}In War", null) : null, null);
			}
			else
			{
				result.Add(-1f, includeDescriptions ? new TextObject("{=basevalue}Base", null) : null, null);
			}
			TraitEffectHelper.ApplyTraitEffect(Hero.MainHero, DefaultPersonalityTraitEffects.HonorCrimeDecaySlowEffect, ref result);
			PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Roguery.WhiteLies, BattleEnvironment.Any, Hero.MainHero.CharacterObject, true, ref result);
			return result;
		}

		// Token: 0x1700066D RID: 1645
		// (get) Token: 0x060017F1 RID: 6129 RVA: 0x000715F2 File Offset: 0x0006F7F2
		public override float DeclareWarCrimeRatingThreshold
		{
			get
			{
				return 60f;
			}
		}

		// Token: 0x060017F2 RID: 6130 RVA: 0x000715F9 File Offset: 0x0006F7F9
		public override float GetMaxCrimeRating()
		{
			return 100f;
		}

		// Token: 0x060017F3 RID: 6131 RVA: 0x00071600 File Offset: 0x0006F800
		public override float GetMinAcceptableCrimeRating(IFaction faction)
		{
			if (faction != Hero.MainHero.MapFaction)
			{
				return 30f;
			}
			return 20f;
		}

		// Token: 0x060017F4 RID: 6132 RVA: 0x0007161A File Offset: 0x0006F81A
		public override float GetCrimeRatingAfterPunishment()
		{
			return 25f;
		}

		// Token: 0x040007FD RID: 2045
		private const float ModerateCrimeRatingThreshold = 30f;

		// Token: 0x040007FE RID: 2046
		private const float SevereCrimeRatingThreshold = 65f;
	}
}
