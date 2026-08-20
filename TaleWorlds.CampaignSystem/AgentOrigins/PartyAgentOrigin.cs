using System;
using Helpers;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.CampaignSystem.AgentOrigins
{
	// Token: 0x020004AF RID: 1199
	public class PartyAgentOrigin : IAgentOriginBase
	{
		// Token: 0x17000EFA RID: 3834
		// (get) Token: 0x06004C8A RID: 19594 RVA: 0x00183CD0 File Offset: 0x00181ED0
		// (set) Token: 0x06004C8B RID: 19595 RVA: 0x00183D31 File Offset: 0x00181F31
		public PartyBase Party
		{
			get
			{
				PartyBase party = this._party;
				if (this._troop.IsHero && this._troop.HeroObject.PartyBelongedTo != null && this._troop.HeroObject.PartyBelongedTo.Party != null)
				{
					party = this._troop.HeroObject.PartyBelongedTo.Party;
				}
				return party;
			}
			set
			{
				this._party = value;
			}
		}

		// Token: 0x17000EFB RID: 3835
		// (get) Token: 0x06004C8C RID: 19596 RVA: 0x00183D3A File Offset: 0x00181F3A
		public IBattleCombatant BattleCombatant
		{
			get
			{
				return this.Party;
			}
		}

		// Token: 0x17000EFC RID: 3836
		// (get) Token: 0x06004C8D RID: 19597 RVA: 0x00183D44 File Offset: 0x00181F44
		public Banner Banner
		{
			get
			{
				Banner result;
				if ((result = this._banner) == null)
				{
					if (this.Party == null)
					{
						if (!this._troop.IsHero)
						{
							return null;
						}
						return this._troop.HeroObject.MapFaction.Banner;
					}
					else
					{
						if (this.Party.LeaderHero == null)
						{
							return this.Party.MapFaction.Banner;
						}
						result = this.Party.LeaderHero.ClanBanner;
					}
				}
				return result;
			}
		}

		// Token: 0x17000EFD RID: 3837
		// (get) Token: 0x06004C8E RID: 19598 RVA: 0x00183DB6 File Offset: 0x00181FB6
		bool IAgentOriginBase.HasThrownWeapon
		{
			get
			{
				return this._hasThrownWeapon;
			}
		}

		// Token: 0x17000EFE RID: 3838
		// (get) Token: 0x06004C8F RID: 19599 RVA: 0x00183DBE File Offset: 0x00181FBE
		bool IAgentOriginBase.HasHeavyArmor
		{
			get
			{
				return this._hasHeavyArmor;
			}
		}

		// Token: 0x17000EFF RID: 3839
		// (get) Token: 0x06004C90 RID: 19600 RVA: 0x00183DC6 File Offset: 0x00181FC6
		bool IAgentOriginBase.HasShield
		{
			get
			{
				return this._hasShield;
			}
		}

		// Token: 0x17000F00 RID: 3840
		// (get) Token: 0x06004C91 RID: 19601 RVA: 0x00183DCE File Offset: 0x00181FCE
		bool IAgentOriginBase.HasSpear
		{
			get
			{
				return this._hasSpear;
			}
		}

		// Token: 0x17000F01 RID: 3841
		// (get) Token: 0x06004C92 RID: 19602 RVA: 0x00183DD6 File Offset: 0x00181FD6
		public BasicCharacterObject Troop
		{
			get
			{
				return this._troop;
			}
		}

		// Token: 0x17000F02 RID: 3842
		// (get) Token: 0x06004C93 RID: 19603 RVA: 0x00183DDE File Offset: 0x00181FDE
		// (set) Token: 0x06004C94 RID: 19604 RVA: 0x00183DE6 File Offset: 0x00181FE6
		public int Rank { get; private set; }

		// Token: 0x17000F03 RID: 3843
		// (get) Token: 0x06004C95 RID: 19605 RVA: 0x00183DF0 File Offset: 0x00181FF0
		public bool IsUnderPlayersCommand
		{
			get
			{
				PartyBase party = this.Party;
				return (party != null && party == PartyBase.MainParty) || party.Owner == Hero.MainHero || party.MapFaction.Leader == Hero.MainHero;
			}
		}

		// Token: 0x17000F04 RID: 3844
		// (get) Token: 0x06004C96 RID: 19606 RVA: 0x00183E30 File Offset: 0x00182030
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

		// Token: 0x17000F05 RID: 3845
		// (get) Token: 0x06004C97 RID: 19607 RVA: 0x00183EA2 File Offset: 0x001820A2
		public uint FactionColor
		{
			get
			{
				if (this.Party == null)
				{
					return this._troop.HeroObject.MapFaction.Color;
				}
				return this.Party.MapFaction.Color2;
			}
		}

		// Token: 0x17000F06 RID: 3846
		// (get) Token: 0x06004C98 RID: 19608 RVA: 0x00183ED2 File Offset: 0x001820D2
		public uint FactionColor2
		{
			get
			{
				if (this.Party == null)
				{
					return this._troop.HeroObject.MapFaction.Color2;
				}
				return this.Party.MapFaction.Color2;
			}
		}

		// Token: 0x17000F07 RID: 3847
		// (get) Token: 0x06004C99 RID: 19609 RVA: 0x00183F02 File Offset: 0x00182102
		public int Seed
		{
			get
			{
				if (this.Party == null)
				{
					return 0;
				}
				return CharacterHelper.GetPartyMemberFaceSeed(this.Party, this._troop, this.Rank);
			}
		}

		// Token: 0x17000F08 RID: 3848
		// (get) Token: 0x06004C9A RID: 19610 RVA: 0x00183F28 File Offset: 0x00182128
		public int UniqueSeed
		{
			get
			{
				return this._descriptor.UniqueSeed;
			}
		}

		// Token: 0x06004C9B RID: 19611 RVA: 0x00183F44 File Offset: 0x00182144
		public PartyAgentOrigin(PartyBase partyBase, CharacterObject characterObject, int rank = -1, UniqueTroopDescriptor uniqueNo = default(UniqueTroopDescriptor), bool alwaysWounded = false, bool isInvincible = false)
		{
			this.Party = partyBase;
			this._troop = characterObject;
			this._descriptor = ((!uniqueNo.IsValid) ? new UniqueTroopDescriptor(Game.Current.NextUniqueTroopSeed) : uniqueNo);
			this.Rank = ((rank == -1) ? MBRandom.RandomInt(10000) : rank);
			this._alwaysWounded = alwaysWounded;
			this._isInvincible = isInvincible;
			AgentOriginUtilities.GetDefaultTroopTraits(this.Troop, out this._hasThrownWeapon, out this._hasSpear, out this._hasShield, out this._hasHeavyArmor);
		}

		// Token: 0x06004C9C RID: 19612 RVA: 0x00183FD4 File Offset: 0x001821D4
		public void SetWounded()
		{
			if (!this._isInvincible)
			{
				if (this._troop.IsHero)
				{
					this._troop.HeroObject.MakeWounded(null, KillCharacterAction.KillCharacterActionDetail.None);
				}
				if (this.Party != null)
				{
					this.Party.MemberRoster.AddToCounts(this._troop, 0, false, 1, 0, true, -1);
				}
			}
		}

		// Token: 0x06004C9D RID: 19613 RVA: 0x00184030 File Offset: 0x00182230
		public void SetKilled()
		{
			if (!this._isInvincible)
			{
				if (this._alwaysWounded)
				{
					this.SetWounded();
					return;
				}
				if (this._troop.IsHero)
				{
					KillCharacterAction.ApplyByBattle(this._troop.HeroObject, null, true);
					return;
				}
				if (!this._troop.IsHero)
				{
					PartyBase party = this.Party;
					if (party == null)
					{
						return;
					}
					party.MemberRoster.AddToCounts(this._troop, -1, false, 0, 0, true, -1);
				}
			}
		}

		// Token: 0x06004C9E RID: 19614 RVA: 0x001840A3 File Offset: 0x001822A3
		public void SetRouted(bool isOrderRetreat)
		{
		}

		// Token: 0x06004C9F RID: 19615 RVA: 0x001840A8 File Offset: 0x001822A8
		public void OnAgentRemoved(float agentHealth)
		{
			if (this._troop.IsHero && this._troop.HeroObject.HeroState != Hero.CharacterStates.Dead && !this._isInvincible)
			{
				this._troop.HeroObject.HitPoints = MathF.Max(1, MathF.Round(agentHealth));
			}
		}

		// Token: 0x06004CA0 RID: 19616 RVA: 0x001840F9 File Offset: 0x001822F9
		void IAgentOriginBase.OnScoreHit(BasicCharacterObject victim, BasicCharacterObject captain, int damage, bool isFatal, bool isTeamKill, WeaponComponentData attackerWeapon)
		{
		}

		// Token: 0x06004CA1 RID: 19617 RVA: 0x001840FB File Offset: 0x001822FB
		public void SetBanner(Banner banner)
		{
			this._banner = banner;
		}

		// Token: 0x06004CA2 RID: 19618 RVA: 0x00184104 File Offset: 0x00182304
		TroopTraitsMask IAgentOriginBase.GetTraitsMask()
		{
			return AgentOriginUtilities.GetDefaultTraitsMask(this);
		}

		// Token: 0x0400153E RID: 5438
		private PartyBase _party;

		// Token: 0x0400153F RID: 5439
		private Banner _banner;

		// Token: 0x04001540 RID: 5440
		private CharacterObject _troop;

		// Token: 0x04001541 RID: 5441
		private bool _hasThrownWeapon;

		// Token: 0x04001542 RID: 5442
		private bool _hasHeavyArmor;

		// Token: 0x04001543 RID: 5443
		private bool _hasShield;

		// Token: 0x04001544 RID: 5444
		private bool _hasSpear;

		// Token: 0x04001546 RID: 5446
		private readonly UniqueTroopDescriptor _descriptor;

		// Token: 0x04001547 RID: 5447
		private readonly bool _alwaysWounded;

		// Token: 0x04001548 RID: 5448
		private readonly bool _isInvincible;
	}
}
