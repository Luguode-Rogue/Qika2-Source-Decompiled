using System;
using NavalDLC.Storyline;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Locations;

namespace NavalDLC.GameComponents
{
	// Token: 0x0200011D RID: 285
	public class NavalDLCHeroAgentLocationModel : HeroAgentLocationModel
	{
		// Token: 0x06001480 RID: 5248 RVA: 0x00092814 File Offset: 0x00090A14
		public override Location GetLocationForHero(Hero hero, Settlement settlement, out HeroAgentLocationModel.HeroLocationDetail heroSpawnDetail)
		{
			if (NavalStorylineData.IsNavalStorylineHero(hero))
			{
				if (NavalStorylineData.HasCompletedLast(NavalStorylineData.NavalStorylineStage.Act3Quest5) && hero == NavalStorylineData.Gunnar && settlement.IsVillage && hero.Occupation == Occupation.Special)
				{
					heroSpawnDetail = HeroAgentLocationModel.HeroLocationDetail.Notable;
					return settlement.LocationComplex.GetLocationWithId("village_center");
				}
				heroSpawnDetail = HeroAgentLocationModel.HeroLocationDetail.NobleBelongingToNoParty;
				if (NavalStorylineData.HasCompletedLast(NavalStorylineData.NavalStorylineStage.None) && hero == NavalStorylineData.Purig && !hero.IsDead)
				{
					return settlement.LocationComplex.GetLocationWithId("tavern");
				}
				if (hero == NavalStorylineData.Gunnar && NavalStorylineData.HasCompletedLast(NavalStorylineData.NavalStorylineStage.None))
				{
					return null;
				}
				return settlement.LocationComplex.GetLocationWithId("port");
			}
			else
			{
				if (NavalStorylineData.IsNavalStoryLineActive())
				{
					heroSpawnDetail = HeroAgentLocationModel.HeroLocationDetail.None;
					return null;
				}
				return base.BaseModel.GetLocationForHero(hero, settlement, out heroSpawnDetail);
			}
		}

		// Token: 0x06001481 RID: 5249 RVA: 0x000928CB File Offset: 0x00090ACB
		public override bool WillBeListedInOverlay(LocationCharacter locationCharacter)
		{
			return (NavalStorylineData.IsNavalStoryLineActive() && locationCharacter.Character.IsHero && NavalStorylineData.IsNavalStorylineHero(locationCharacter.Character.HeroObject)) || base.BaseModel.WillBeListedInOverlay(locationCharacter);
		}
	}
}
