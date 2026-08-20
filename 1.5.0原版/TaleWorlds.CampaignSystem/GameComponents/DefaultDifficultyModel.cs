using System;
using TaleWorlds.CampaignSystem.ComponentInterfaces;

namespace TaleWorlds.CampaignSystem.GameComponents
{
	// Token: 0x02000116 RID: 278
	public class DefaultDifficultyModel : DifficultyModel
	{
		// Token: 0x06001803 RID: 6147 RVA: 0x0007188C File Offset: 0x0006FA8C
		public override float GetPlayerTroopsReceivedDamageMultiplier()
		{
			switch (CampaignOptions.PlayerTroopsReceivedDamage)
			{
			case CampaignOptions.Difficulty.VeryEasy:
				return 0.5f;
			case CampaignOptions.Difficulty.Easy:
				return 0.75f;
			case CampaignOptions.Difficulty.Realistic:
				return 1f;
			default:
				return 1f;
			}
		}

		// Token: 0x06001804 RID: 6148 RVA: 0x000718CC File Offset: 0x0006FACC
		public override int GetPlayerRecruitSlotBonus()
		{
			switch (CampaignOptions.RecruitmentDifficulty)
			{
			case CampaignOptions.Difficulty.VeryEasy:
				return 2;
			case CampaignOptions.Difficulty.Easy:
				return 1;
			case CampaignOptions.Difficulty.Realistic:
				return 0;
			default:
				return 0;
			}
		}

		// Token: 0x06001805 RID: 6149 RVA: 0x000718FC File Offset: 0x0006FAFC
		public override float GetPlayerMapMovementSpeedBonusMultiplier()
		{
			switch (CampaignOptions.PlayerMapMovementSpeed)
			{
			case CampaignOptions.Difficulty.VeryEasy:
				return 0.1f;
			case CampaignOptions.Difficulty.Easy:
				return 0.05f;
			case CampaignOptions.Difficulty.Realistic:
				return 0f;
			default:
				return 0f;
			}
		}

		// Token: 0x06001806 RID: 6150 RVA: 0x0007193C File Offset: 0x0006FB3C
		public override float GetStealthDifficultyMultiplier()
		{
			switch (CampaignOptions.StealthAndDisguiseDifficulty)
			{
			case CampaignOptions.Difficulty.VeryEasy:
				return 0.5f;
			case CampaignOptions.Difficulty.Easy:
				return 0.75f;
			case CampaignOptions.Difficulty.Realistic:
				return 1f;
			default:
				return 0f;
			}
		}

		// Token: 0x06001807 RID: 6151 RVA: 0x0007197C File Offset: 0x0006FB7C
		public override float GetDisguiseDifficultyMultiplier()
		{
			switch (CampaignOptions.StealthAndDisguiseDifficulty)
			{
			case CampaignOptions.Difficulty.VeryEasy:
				return 0.4f;
			case CampaignOptions.Difficulty.Easy:
				return 1f;
			case CampaignOptions.Difficulty.Realistic:
				return 1.2f;
			default:
				return 0f;
			}
		}

		// Token: 0x06001808 RID: 6152 RVA: 0x000719BC File Offset: 0x0006FBBC
		public override float GetCombatAIDifficultyMultiplier()
		{
			switch (CampaignOptions.CombatAIDifficulty)
			{
			case CampaignOptions.Difficulty.VeryEasy:
				return 0f;
			case CampaignOptions.Difficulty.Easy:
				return 0.5f;
			}
			return 1f;
		}

		// Token: 0x06001809 RID: 6153 RVA: 0x000719F4 File Offset: 0x0006FBF4
		public override float GetPersuasionBonusChance()
		{
			switch (CampaignOptions.PersuasionSuccessChance)
			{
			case CampaignOptions.Difficulty.VeryEasy:
				return 0.1f;
			case CampaignOptions.Difficulty.Easy:
				return 0.05f;
			case CampaignOptions.Difficulty.Realistic:
				return 0f;
			default:
				return 0f;
			}
		}

		// Token: 0x0600180A RID: 6154 RVA: 0x00071A34 File Offset: 0x0006FC34
		public override float GetClanMemberDeathChanceMultiplier()
		{
			switch (CampaignOptions.ClanMemberDeathChance)
			{
			case CampaignOptions.Difficulty.VeryEasy:
				return -1f;
			case CampaignOptions.Difficulty.Easy:
				return -0.5f;
			case CampaignOptions.Difficulty.Realistic:
				return 0f;
			default:
				return 0f;
			}
		}
	}
}
