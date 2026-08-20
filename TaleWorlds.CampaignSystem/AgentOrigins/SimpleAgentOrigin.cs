using System;
using Helpers;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.AgentOrigins
{
	// Token: 0x020004B1 RID: 1201
	public class SimpleAgentOrigin : IAgentOriginBase
	{
		// Token: 0x17000F1A RID: 3866
		// (get) Token: 0x06004CBC RID: 19644 RVA: 0x001843B8 File Offset: 0x001825B8
		public BasicCharacterObject Troop
		{
			get
			{
				return this._troop;
			}
		}

		// Token: 0x17000F1B RID: 3867
		// (get) Token: 0x06004CBD RID: 19645 RVA: 0x001843C0 File Offset: 0x001825C0
		bool IAgentOriginBase.HasThrownWeapon
		{
			get
			{
				return this._hasThrownWeapon;
			}
		}

		// Token: 0x17000F1C RID: 3868
		// (get) Token: 0x06004CBE RID: 19646 RVA: 0x001843C8 File Offset: 0x001825C8
		bool IAgentOriginBase.HasHeavyArmor
		{
			get
			{
				return this._hasHeavyArmor;
			}
		}

		// Token: 0x17000F1D RID: 3869
		// (get) Token: 0x06004CBF RID: 19647 RVA: 0x001843D0 File Offset: 0x001825D0
		bool IAgentOriginBase.HasShield
		{
			get
			{
				return this._hasShield;
			}
		}

		// Token: 0x17000F1E RID: 3870
		// (get) Token: 0x06004CC0 RID: 19648 RVA: 0x001843D8 File Offset: 0x001825D8
		bool IAgentOriginBase.HasSpear
		{
			get
			{
				return this._hasSpear;
			}
		}

		// Token: 0x17000F1F RID: 3871
		// (get) Token: 0x06004CC1 RID: 19649 RVA: 0x001843E0 File Offset: 0x001825E0
		public bool IsUnderPlayersCommand
		{
			get
			{
				PartyBase party = this.Party;
				return party != null && (party == PartyBase.MainParty || party.Owner == Hero.MainHero || party.MapFaction.Leader == Hero.MainHero);
			}
		}

		// Token: 0x17000F20 RID: 3872
		// (get) Token: 0x06004CC2 RID: 19650 RVA: 0x00184424 File Offset: 0x00182624
		public bool IsInSameArmyAsPlayer
		{
			get
			{
				PartyBase party = this.Party;
				MobileParty mobileParty;
				Army army;
				return party != null && (mobileParty = party.MobileParty) != null && (army = mobileParty.Army) != null && army == MobileParty.MainParty.Army && (army.LeaderParty == mobileParty || mobileParty.AttachedTo == army.LeaderParty) && (army.LeaderParty == MobileParty.MainParty || MobileParty.MainParty.AttachedTo == army.LeaderParty);
			}
		}

		// Token: 0x17000F21 RID: 3873
		// (get) Token: 0x06004CC3 RID: 19651 RVA: 0x00184496 File Offset: 0x00182696
		public uint FactionColor
		{
			get
			{
				if (this.Party != null)
				{
					return this.Party.MapFaction.Color;
				}
				if (this._troop.IsHero)
				{
					return this._troop.HeroObject.MapFaction.Color;
				}
				return 0U;
			}
		}

		// Token: 0x17000F22 RID: 3874
		// (get) Token: 0x06004CC4 RID: 19652 RVA: 0x001844D5 File Offset: 0x001826D5
		public uint FactionColor2
		{
			get
			{
				if (this.Party != null)
				{
					return this.Party.MapFaction.Color2;
				}
				if (this._troop.IsHero)
				{
					return this._troop.HeroObject.MapFaction.Color2;
				}
				return 0U;
			}
		}

		// Token: 0x17000F23 RID: 3875
		// (get) Token: 0x06004CC5 RID: 19653 RVA: 0x00184514 File Offset: 0x00182714
		public int Seed
		{
			get
			{
				if (this.Party != null)
				{
					return CharacterHelper.GetPartyMemberFaceSeed(this.Party, this._troop, this.Rank);
				}
				return CharacterHelper.GetDefaultFaceSeed(this._troop, this.Rank);
			}
		}

		// Token: 0x17000F24 RID: 3876
		// (get) Token: 0x06004CC6 RID: 19654 RVA: 0x00184547 File Offset: 0x00182747
		public PartyBase Party
		{
			get
			{
				if (!this._troop.IsHero || this._troop.HeroObject.PartyBelongedTo == null)
				{
					return null;
				}
				return this._troop.HeroObject.PartyBelongedTo.Party;
			}
		}

		// Token: 0x17000F25 RID: 3877
		// (get) Token: 0x06004CC7 RID: 19655 RVA: 0x0018457F File Offset: 0x0018277F
		public IBattleCombatant BattleCombatant
		{
			get
			{
				return this.Party;
			}
		}

		// Token: 0x17000F26 RID: 3878
		// (get) Token: 0x06004CC8 RID: 19656 RVA: 0x00184587 File Offset: 0x00182787
		public Banner Banner
		{
			get
			{
				return this._banner;
			}
		}

		// Token: 0x17000F27 RID: 3879
		// (get) Token: 0x06004CC9 RID: 19657 RVA: 0x0018458F File Offset: 0x0018278F
		// (set) Token: 0x06004CCA RID: 19658 RVA: 0x00184597 File Offset: 0x00182797
		public int Rank { get; private set; }

		// Token: 0x17000F28 RID: 3880
		// (get) Token: 0x06004CCB RID: 19659 RVA: 0x001845A0 File Offset: 0x001827A0
		public int UniqueSeed
		{
			get
			{
				return this._descriptor.UniqueSeed;
			}
		}

		// Token: 0x06004CCC RID: 19660 RVA: 0x001845B0 File Offset: 0x001827B0
		public SimpleAgentOrigin(BasicCharacterObject troop, int rank = -1, Banner banner = null, UniqueTroopDescriptor descriptor = default(UniqueTroopDescriptor))
		{
			this._troop = (CharacterObject)troop;
			this._descriptor = descriptor;
			this.Rank = ((rank == -1) ? MBRandom.RandomInt(10000) : rank);
			this._banner = banner;
			AgentOriginUtilities.GetDefaultTroopTraits(this._troop, out this._hasThrownWeapon, out this._hasSpear, out this._hasShield, out this._hasHeavyArmor);
		}

		// Token: 0x06004CCD RID: 19661 RVA: 0x00184618 File Offset: 0x00182818
		public void SetWounded()
		{
		}

		// Token: 0x06004CCE RID: 19662 RVA: 0x0018461A File Offset: 0x0018281A
		public void SetKilled()
		{
			if (this._troop.IsHero)
			{
				KillCharacterAction.ApplyByBattle(this._troop.HeroObject, null, true);
			}
		}

		// Token: 0x06004CCF RID: 19663 RVA: 0x0018463B File Offset: 0x0018283B
		public void SetRouted(bool isOrderRetreat)
		{
		}

		// Token: 0x06004CD0 RID: 19664 RVA: 0x0018463D File Offset: 0x0018283D
		public void OnAgentRemoved(float agentHealth)
		{
		}

		// Token: 0x06004CD1 RID: 19665 RVA: 0x00184640 File Offset: 0x00182840
		void IAgentOriginBase.OnScoreHit(BasicCharacterObject victim, BasicCharacterObject formationCaptain, int damage, bool isFatal, bool isTeamKill, WeaponComponentData attackerWeapon)
		{
			if (isTeamKill)
			{
				CharacterObject troop = this._troop;
				ExplainedNumber xpFromHit = Campaign.Current.Models.CombatXpModel.GetXpFromHit(troop, (CharacterObject)formationCaptain, (CharacterObject)victim, this.Party, damage, isFatal, CombatXpModel.MissionTypeEnum.Battle);
				if (troop.IsHero && attackerWeapon != null)
				{
					SkillObject skillForWeapon = Campaign.Current.Models.CombatXpModel.GetSkillForWeapon(attackerWeapon, false);
					troop.HeroObject.AddSkillXp(skillForWeapon, (float)xpFromHit.RoundedResultNumber);
				}
			}
		}

		// Token: 0x06004CD2 RID: 19666 RVA: 0x001846BC File Offset: 0x001828BC
		public void SetBanner(Banner banner)
		{
			this._banner = banner;
		}

		// Token: 0x06004CD3 RID: 19667 RVA: 0x001846C5 File Offset: 0x001828C5
		TroopTraitsMask IAgentOriginBase.GetTraitsMask()
		{
			return AgentOriginUtilities.GetDefaultTraitsMask(this);
		}

		// Token: 0x04001551 RID: 5457
		private CharacterObject _troop;

		// Token: 0x04001552 RID: 5458
		private bool _hasThrownWeapon;

		// Token: 0x04001553 RID: 5459
		private bool _hasHeavyArmor;

		// Token: 0x04001554 RID: 5460
		private bool _hasShield;

		// Token: 0x04001555 RID: 5461
		private bool _hasSpear;

		// Token: 0x04001556 RID: 5462
		private Banner _banner;

		// Token: 0x04001558 RID: 5464
		private UniqueTroopDescriptor _descriptor;
	}
}
