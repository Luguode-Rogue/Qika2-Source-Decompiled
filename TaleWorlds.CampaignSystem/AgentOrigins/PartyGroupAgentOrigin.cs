using System;
using Helpers;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.TroopSuppliers;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.CampaignSystem.AgentOrigins
{
	// Token: 0x020004B0 RID: 1200
	public class PartyGroupAgentOrigin : IAgentOriginBase
	{
		// Token: 0x06004CA3 RID: 19619 RVA: 0x0018410C File Offset: 0x0018230C
		internal PartyGroupAgentOrigin(PartyGroupTroopSupplier supplier, UniqueTroopDescriptor descriptor, int rank)
		{
			this._supplier = supplier;
			this._descriptor = descriptor;
			this._rank = rank;
			AgentOriginUtilities.GetDefaultTroopTraits(this.Troop, out this._hasThrownWeapon, out this._hasSpear, out this._hasShield, out this._hasHeavyArmor);
		}

		// Token: 0x17000F09 RID: 3849
		// (get) Token: 0x06004CA4 RID: 19620 RVA: 0x0018414C File Offset: 0x0018234C
		public PartyBase Party
		{
			get
			{
				return this._supplier.GetParty(this._descriptor);
			}
		}

		// Token: 0x17000F0A RID: 3850
		// (get) Token: 0x06004CA5 RID: 19621 RVA: 0x0018415F File Offset: 0x0018235F
		public IBattleCombatant BattleCombatant
		{
			get
			{
				return this.Party;
			}
		}

		// Token: 0x17000F0B RID: 3851
		// (get) Token: 0x06004CA6 RID: 19622 RVA: 0x00184167 File Offset: 0x00182367
		public Banner Banner
		{
			get
			{
				if (this.Party.LeaderHero == null)
				{
					return this.Party.MapFaction.Banner;
				}
				return this.Party.LeaderHero.ClanBanner;
			}
		}

		// Token: 0x17000F0C RID: 3852
		// (get) Token: 0x06004CA7 RID: 19623 RVA: 0x00184198 File Offset: 0x00182398
		public int UniqueSeed
		{
			get
			{
				return this._descriptor.UniqueSeed;
			}
		}

		// Token: 0x17000F0D RID: 3853
		// (get) Token: 0x06004CA8 RID: 19624 RVA: 0x001841B3 File Offset: 0x001823B3
		public CharacterObject Troop
		{
			get
			{
				return this._supplier.GetTroop(this._descriptor);
			}
		}

		// Token: 0x17000F0E RID: 3854
		// (get) Token: 0x06004CA9 RID: 19625 RVA: 0x001841C6 File Offset: 0x001823C6
		bool IAgentOriginBase.HasThrownWeapon
		{
			get
			{
				return this._hasThrownWeapon;
			}
		}

		// Token: 0x17000F0F RID: 3855
		// (get) Token: 0x06004CAA RID: 19626 RVA: 0x001841CE File Offset: 0x001823CE
		bool IAgentOriginBase.HasHeavyArmor
		{
			get
			{
				return this._hasHeavyArmor;
			}
		}

		// Token: 0x17000F10 RID: 3856
		// (get) Token: 0x06004CAB RID: 19627 RVA: 0x001841D6 File Offset: 0x001823D6
		bool IAgentOriginBase.HasShield
		{
			get
			{
				return this._hasShield;
			}
		}

		// Token: 0x17000F11 RID: 3857
		// (get) Token: 0x06004CAC RID: 19628 RVA: 0x001841DE File Offset: 0x001823DE
		bool IAgentOriginBase.HasSpear
		{
			get
			{
				return this._hasSpear;
			}
		}

		// Token: 0x17000F12 RID: 3858
		// (get) Token: 0x06004CAD RID: 19629 RVA: 0x001841E6 File Offset: 0x001823E6
		BasicCharacterObject IAgentOriginBase.Troop
		{
			get
			{
				return this.Troop;
			}
		}

		// Token: 0x17000F13 RID: 3859
		// (get) Token: 0x06004CAE RID: 19630 RVA: 0x001841EE File Offset: 0x001823EE
		public UniqueTroopDescriptor TroopDesc
		{
			get
			{
				return this._descriptor;
			}
		}

		// Token: 0x17000F14 RID: 3860
		// (get) Token: 0x06004CAF RID: 19631 RVA: 0x001841F6 File Offset: 0x001823F6
		public int Rank
		{
			get
			{
				return this._rank;
			}
		}

		// Token: 0x17000F15 RID: 3861
		// (get) Token: 0x06004CB0 RID: 19632 RVA: 0x001841FE File Offset: 0x001823FE
		public bool IsUnderPlayersCommand
		{
			get
			{
				return this.Troop == Hero.MainHero.CharacterObject || PartyBase.IsPartyUnderPlayerCommand(this.Party);
			}
		}

		// Token: 0x17000F16 RID: 3862
		// (get) Token: 0x06004CB1 RID: 19633 RVA: 0x00184220 File Offset: 0x00182420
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

		// Token: 0x17000F17 RID: 3863
		// (get) Token: 0x06004CB2 RID: 19634 RVA: 0x00184292 File Offset: 0x00182492
		public uint FactionColor
		{
			get
			{
				return this.Party.MapFaction.Color;
			}
		}

		// Token: 0x17000F18 RID: 3864
		// (get) Token: 0x06004CB3 RID: 19635 RVA: 0x001842A4 File Offset: 0x001824A4
		public uint FactionColor2
		{
			get
			{
				return this.Party.MapFaction.Color2;
			}
		}

		// Token: 0x17000F19 RID: 3865
		// (get) Token: 0x06004CB4 RID: 19636 RVA: 0x001842B6 File Offset: 0x001824B6
		public int Seed
		{
			get
			{
				return CharacterHelper.GetPartyMemberFaceSeed(this.Party, this.Troop, this.Rank);
			}
		}

		// Token: 0x06004CB5 RID: 19637 RVA: 0x001842CF File Offset: 0x001824CF
		public void SetWounded()
		{
			if (!this._isRemoved)
			{
				this._supplier.OnTroopWounded(this._descriptor);
				this._isRemoved = true;
			}
		}

		// Token: 0x06004CB6 RID: 19638 RVA: 0x001842F4 File Offset: 0x001824F4
		public void SetKilled()
		{
			if (!this._isRemoved)
			{
				this._supplier.OnTroopKilled(this._descriptor);
				if (this.Troop.IsHero)
				{
					KillCharacterAction.ApplyByBattle(this.Troop.HeroObject, null, true);
				}
				this._isRemoved = true;
			}
		}

		// Token: 0x06004CB7 RID: 19639 RVA: 0x00184340 File Offset: 0x00182540
		public void SetRouted(bool isOrderRetreat)
		{
			if (!this._isRemoved)
			{
				this._supplier.OnTroopRouted(this._descriptor, isOrderRetreat);
				this._isRemoved = true;
			}
		}

		// Token: 0x06004CB8 RID: 19640 RVA: 0x00184363 File Offset: 0x00182563
		public void OnAgentRemoved(float agentHealth)
		{
			if (this.Troop.IsHero)
			{
				this.Troop.HeroObject.HitPoints = MathF.Max(1, MathF.Round(agentHealth));
			}
		}

		// Token: 0x06004CB9 RID: 19641 RVA: 0x0018438E File Offset: 0x0018258E
		void IAgentOriginBase.OnScoreHit(BasicCharacterObject victim, BasicCharacterObject captain, int damage, bool isFatal, bool isTeamKill, WeaponComponentData attackerWeapon)
		{
			this._supplier.OnTroopScoreHit(this._descriptor, victim, damage, isFatal, isTeamKill, attackerWeapon);
		}

		// Token: 0x06004CBA RID: 19642 RVA: 0x001843A9 File Offset: 0x001825A9
		public void SetBanner(Banner banner)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06004CBB RID: 19643 RVA: 0x001843B0 File Offset: 0x001825B0
		TroopTraitsMask IAgentOriginBase.GetTraitsMask()
		{
			return AgentOriginUtilities.GetDefaultTraitsMask(this);
		}

		// Token: 0x04001549 RID: 5449
		private readonly PartyGroupTroopSupplier _supplier;

		// Token: 0x0400154A RID: 5450
		private readonly UniqueTroopDescriptor _descriptor;

		// Token: 0x0400154B RID: 5451
		private readonly int _rank;

		// Token: 0x0400154C RID: 5452
		private bool _isRemoved;

		// Token: 0x0400154D RID: 5453
		private bool _hasThrownWeapon;

		// Token: 0x0400154E RID: 5454
		private bool _hasHeavyArmor;

		// Token: 0x0400154F RID: 5455
		private bool _hasShield;

		// Token: 0x04001550 RID: 5456
		private bool _hasSpear;
	}
}
