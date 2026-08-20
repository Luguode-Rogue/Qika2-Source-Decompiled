using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Locations;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.Encounters
{
	// Token: 0x020002FE RID: 766
	public class LocationEncounter
	{
		// Token: 0x17000A40 RID: 2624
		// (get) Token: 0x06002AC6 RID: 10950 RVA: 0x000B1472 File Offset: 0x000AF672
		public Settlement Settlement { get; }

		// Token: 0x17000A41 RID: 2625
		// (get) Token: 0x06002AC7 RID: 10951 RVA: 0x000B147A File Offset: 0x000AF67A
		// (set) Token: 0x06002AC8 RID: 10952 RVA: 0x000B1482 File Offset: 0x000AF682
		public List<AccompanyingCharacter> CharactersAccompanyingPlayer { get; private set; }

		// Token: 0x06002AC9 RID: 10953 RVA: 0x000B148B File Offset: 0x000AF68B
		protected LocationEncounter(Settlement settlement)
		{
			this.Settlement = settlement;
			this.CharactersAccompanyingPlayer = new List<AccompanyingCharacter>();
		}

		// Token: 0x06002ACA RID: 10954 RVA: 0x000B14A8 File Offset: 0x000AF6A8
		public void AddAccompanyingCharacter(LocationCharacter locationCharacter, bool isFollowing = false)
		{
			if (!this.CharactersAccompanyingPlayer.Any((AccompanyingCharacter x) => x.LocationCharacter.Character == locationCharacter.Character))
			{
				AccompanyingCharacter item = new AccompanyingCharacter(locationCharacter, isFollowing);
				this.CharactersAccompanyingPlayer.Add(item);
			}
		}

		// Token: 0x06002ACB RID: 10955 RVA: 0x000B14F4 File Offset: 0x000AF6F4
		public AccompanyingCharacter GetAccompanyingCharacter(LocationCharacter locationCharacter)
		{
			return this.CharactersAccompanyingPlayer.Find((AccompanyingCharacter x) => x.LocationCharacter == locationCharacter);
		}

		// Token: 0x06002ACC RID: 10956 RVA: 0x000B1528 File Offset: 0x000AF728
		public AccompanyingCharacter GetAccompanyingCharacter(CharacterObject character)
		{
			return this.CharactersAccompanyingPlayer.Find(delegate(AccompanyingCharacter x)
			{
				LocationCharacter locationCharacter = x.LocationCharacter;
				return ((locationCharacter != null) ? locationCharacter.Character : null) == character;
			});
		}

		// Token: 0x06002ACD RID: 10957 RVA: 0x000B155C File Offset: 0x000AF75C
		public void RemoveAccompanyingCharacter(LocationCharacter locationCharacter)
		{
			if (this.CharactersAccompanyingPlayer.Any((AccompanyingCharacter x) => x.LocationCharacter == locationCharacter))
			{
				AccompanyingCharacter item = this.CharactersAccompanyingPlayer.Find((AccompanyingCharacter x) => x.LocationCharacter == locationCharacter);
				this.CharactersAccompanyingPlayer.Remove(item);
			}
		}

		// Token: 0x06002ACE RID: 10958 RVA: 0x000B15B4 File Offset: 0x000AF7B4
		public void RemoveAccompanyingCharacter(Hero hero)
		{
			for (int i = this.CharactersAccompanyingPlayer.Count - 1; i >= 0; i--)
			{
				if (this.CharactersAccompanyingPlayer[i].LocationCharacter.Character.IsHero && this.CharactersAccompanyingPlayer[i].LocationCharacter.Character.HeroObject == hero)
				{
					this.CharactersAccompanyingPlayer.Remove(this.CharactersAccompanyingPlayer[i]);
					return;
				}
			}
		}

		// Token: 0x06002ACF RID: 10959 RVA: 0x000B162D File Offset: 0x000AF82D
		public void RemoveAllAccompanyingCharacters()
		{
			this.CharactersAccompanyingPlayer.Clear();
		}

		// Token: 0x06002AD0 RID: 10960 RVA: 0x000B163A File Offset: 0x000AF83A
		public void OnCharacterLocationChanged(LocationCharacter locationCharacter, Location fromLocation, Location toLocation)
		{
			if ((fromLocation == CampaignMission.Current.Location && toLocation == null) || (fromLocation == null && toLocation == CampaignMission.Current.Location))
			{
				CampaignMission.Current.OnCharacterLocationChanged(locationCharacter, fromLocation, toLocation);
			}
		}

		// Token: 0x06002AD1 RID: 10961 RVA: 0x000B1669 File Offset: 0x000AF869
		public virtual bool IsWorkshopLocation(Location location)
		{
			return false;
		}

		// Token: 0x06002AD2 RID: 10962 RVA: 0x000B166C File Offset: 0x000AF86C
		public virtual bool IsTavern(Location location)
		{
			return false;
		}

		// Token: 0x06002AD3 RID: 10963 RVA: 0x000B166F File Offset: 0x000AF86F
		public virtual IMission CreateAndOpenMissionController(Location nextLocation, Location previousLocation = null, CharacterObject talkToChar = null, string playerSpecialSpawnTag = null)
		{
			return null;
		}

		// Token: 0x04000C41 RID: 3137
		public bool IsInsideOfASettlement;
	}
}
