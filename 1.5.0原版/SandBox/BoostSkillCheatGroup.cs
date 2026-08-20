using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Extensions;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace SandBox
{
	// Token: 0x02000010 RID: 16
	public class BoostSkillCheatGroup : GameplayCheatGroup
	{
		// Token: 0x06000030 RID: 48 RVA: 0x00003904 File Offset: 0x00001B04
		public override IEnumerable<GameplayCheatBase> GetCheats()
		{
			foreach (SkillObject skillToBoost in Skills.All)
			{
				yield return new BoostSkillCheatGroup.BoostSkillCheeat(skillToBoost);
			}
			List<SkillObject>.Enumerator enumerator = default(List<SkillObject>.Enumerator);
			yield break;
			yield break;
		}

		// Token: 0x06000031 RID: 49 RVA: 0x0000390D File Offset: 0x00001B0D
		public override TextObject GetName()
		{
			return new TextObject("{=SFn4UFd4}Boost Skill", null);
		}

		// Token: 0x0200011E RID: 286
		public class BoostSkillCheeat : GameplayCheatItem
		{
			// Token: 0x06000DCE RID: 3534 RVA: 0x00062F0F File Offset: 0x0006110F
			public BoostSkillCheeat(SkillObject skillToBoost)
			{
				this._skillToBoost = skillToBoost;
			}

			// Token: 0x06000DCF RID: 3535 RVA: 0x00062F20 File Offset: 0x00061120
			public override void ExecuteCheat()
			{
				int num = 50;
				if (Hero.MainHero.GetSkillValue(this._skillToBoost) + num > 330)
				{
					num = 330 - Hero.MainHero.GetSkillValue(this._skillToBoost);
				}
				Hero.MainHero.HeroDeveloper.ChangeSkillLevel(this._skillToBoost, num, false);
			}

			// Token: 0x06000DD0 RID: 3536 RVA: 0x00062F77 File Offset: 0x00061177
			public override TextObject GetName()
			{
				return this._skillToBoost.GetName();
			}

			// Token: 0x040005E5 RID: 1509
			private readonly SkillObject _skillToBoost;
		}
	}
}
