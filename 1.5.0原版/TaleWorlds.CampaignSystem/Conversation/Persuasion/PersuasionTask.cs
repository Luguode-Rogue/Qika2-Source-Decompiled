using System;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.Conversation.Persuasion
{
	// Token: 0x020002B0 RID: 688
	public class PersuasionTask
	{
		// Token: 0x060024E5 RID: 9445 RVA: 0x0009F6AF File Offset: 0x0009D8AF
		public PersuasionTask(int reservationType)
		{
			this.Options = new MBList<PersuasionOptionArgs>();
			this.ReservationType = reservationType;
		}

		// Token: 0x060024E6 RID: 9446 RVA: 0x0009F6C9 File Offset: 0x0009D8C9
		public void AddOptionToTask(PersuasionOptionArgs option)
		{
			this.Options.Add(option);
		}

		// Token: 0x060024E7 RID: 9447 RVA: 0x0009F6D8 File Offset: 0x0009D8D8
		public void BlockAllOptions()
		{
			foreach (PersuasionOptionArgs persuasionOptionArgs in this.Options)
			{
				persuasionOptionArgs.BlockTheOption(true);
			}
		}

		// Token: 0x060024E8 RID: 9448 RVA: 0x0009F72C File Offset: 0x0009D92C
		public void UnblockAllOptions()
		{
			foreach (PersuasionOptionArgs persuasionOptionArgs in this.Options)
			{
				persuasionOptionArgs.BlockTheOption(false);
			}
		}

		// Token: 0x060024E9 RID: 9449 RVA: 0x0009F780 File Offset: 0x0009D980
		public void ApplyEffects(float moveToNextStageChance, float blockRandomOptionChance)
		{
			if (moveToNextStageChance > MBRandom.RandomFloat)
			{
				this.BlockAllOptions();
				return;
			}
			if (blockRandomOptionChance > MBRandom.RandomFloat)
			{
				PersuasionOptionArgs randomElementWithPredicate = this.Options.GetRandomElementWithPredicate((PersuasionOptionArgs x) => !x.IsBlocked);
				if (randomElementWithPredicate == null)
				{
					return;
				}
				randomElementWithPredicate.BlockTheOption(true);
			}
		}

		// Token: 0x04000B20 RID: 2848
		public readonly MBList<PersuasionOptionArgs> Options;

		// Token: 0x04000B21 RID: 2849
		public TextObject SpokenLine;

		// Token: 0x04000B22 RID: 2850
		public TextObject ImmediateFailLine;

		// Token: 0x04000B23 RID: 2851
		public TextObject FinalFailLine;

		// Token: 0x04000B24 RID: 2852
		public TextObject TryLaterLine;

		// Token: 0x04000B25 RID: 2853
		public readonly int ReservationType;
	}
}
