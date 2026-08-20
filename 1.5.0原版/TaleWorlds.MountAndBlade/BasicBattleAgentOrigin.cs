using System;
using TaleWorlds.Core;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000102 RID: 258
	public class BasicBattleAgentOrigin : IAgentOriginBase
	{
		// Token: 0x17000331 RID: 817
		// (get) Token: 0x06000D11 RID: 3345 RVA: 0x00017AA5 File Offset: 0x00015CA5
		bool IAgentOriginBase.IsUnderPlayersCommand
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000332 RID: 818
		// (get) Token: 0x06000D12 RID: 3346 RVA: 0x00017AA8 File Offset: 0x00015CA8
		bool IAgentOriginBase.IsInSameArmyAsPlayer
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000333 RID: 819
		// (get) Token: 0x06000D13 RID: 3347 RVA: 0x00017AAB File Offset: 0x00015CAB
		uint IAgentOriginBase.FactionColor
		{
			get
			{
				return 0U;
			}
		}

		// Token: 0x17000334 RID: 820
		// (get) Token: 0x06000D14 RID: 3348 RVA: 0x00017AAE File Offset: 0x00015CAE
		uint IAgentOriginBase.FactionColor2
		{
			get
			{
				return 0U;
			}
		}

		// Token: 0x17000335 RID: 821
		// (get) Token: 0x06000D15 RID: 3349 RVA: 0x00017AB1 File Offset: 0x00015CB1
		IBattleCombatant IAgentOriginBase.BattleCombatant
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000336 RID: 822
		// (get) Token: 0x06000D16 RID: 3350 RVA: 0x00017AB4 File Offset: 0x00015CB4
		int IAgentOriginBase.UniqueSeed
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17000337 RID: 823
		// (get) Token: 0x06000D17 RID: 3351 RVA: 0x00017AB7 File Offset: 0x00015CB7
		int IAgentOriginBase.Seed
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17000338 RID: 824
		// (get) Token: 0x06000D18 RID: 3352 RVA: 0x00017ABA File Offset: 0x00015CBA
		Banner IAgentOriginBase.Banner
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000339 RID: 825
		// (get) Token: 0x06000D19 RID: 3353 RVA: 0x00017ABD File Offset: 0x00015CBD
		BasicCharacterObject IAgentOriginBase.Troop
		{
			get
			{
				return this._troop;
			}
		}

		// Token: 0x1700033A RID: 826
		// (get) Token: 0x06000D1A RID: 3354 RVA: 0x00017AC5 File Offset: 0x00015CC5
		bool IAgentOriginBase.HasThrownWeapon
		{
			get
			{
				return this._hasThrownWeapon;
			}
		}

		// Token: 0x1700033B RID: 827
		// (get) Token: 0x06000D1B RID: 3355 RVA: 0x00017ACD File Offset: 0x00015CCD
		bool IAgentOriginBase.HasHeavyArmor
		{
			get
			{
				return this._hasHeavyArmor;
			}
		}

		// Token: 0x1700033C RID: 828
		// (get) Token: 0x06000D1C RID: 3356 RVA: 0x00017AD5 File Offset: 0x00015CD5
		bool IAgentOriginBase.HasShield
		{
			get
			{
				return this._hasShield;
			}
		}

		// Token: 0x1700033D RID: 829
		// (get) Token: 0x06000D1D RID: 3357 RVA: 0x00017ADD File Offset: 0x00015CDD
		bool IAgentOriginBase.HasSpear
		{
			get
			{
				return this._hasSpear;
			}
		}

		// Token: 0x06000D1E RID: 3358 RVA: 0x00017AE5 File Offset: 0x00015CE5
		public BasicBattleAgentOrigin(BasicCharacterObject troop)
		{
			this._troop = troop;
			AgentOriginUtilities.GetDefaultTroopTraits(this._troop, out this._hasThrownWeapon, out this._hasSpear, out this._hasShield, out this._hasHeavyArmor);
		}

		// Token: 0x06000D1F RID: 3359 RVA: 0x00017B17 File Offset: 0x00015D17
		void IAgentOriginBase.SetWounded()
		{
		}

		// Token: 0x06000D20 RID: 3360 RVA: 0x00017B19 File Offset: 0x00015D19
		void IAgentOriginBase.SetKilled()
		{
		}

		// Token: 0x06000D21 RID: 3361 RVA: 0x00017B1B File Offset: 0x00015D1B
		void IAgentOriginBase.SetRouted(bool isOrderRetreat)
		{
		}

		// Token: 0x06000D22 RID: 3362 RVA: 0x00017B1D File Offset: 0x00015D1D
		void IAgentOriginBase.OnAgentRemoved(float agentHealth)
		{
		}

		// Token: 0x06000D23 RID: 3363 RVA: 0x00017B1F File Offset: 0x00015D1F
		void IAgentOriginBase.OnScoreHit(BasicCharacterObject victim, BasicCharacterObject captain, int damage, bool isFatal, bool isTeamKill, WeaponComponentData attackerWeapon)
		{
		}

		// Token: 0x06000D24 RID: 3364 RVA: 0x00017B21 File Offset: 0x00015D21
		void IAgentOriginBase.SetBanner(Banner banner)
		{
		}

		// Token: 0x06000D25 RID: 3365 RVA: 0x00017B23 File Offset: 0x00015D23
		TroopTraitsMask IAgentOriginBase.GetTraitsMask()
		{
			return AgentOriginUtilities.GetDefaultTraitsMask(this);
		}

		// Token: 0x040002CD RID: 717
		private BasicCharacterObject _troop;

		// Token: 0x040002CE RID: 718
		private bool _hasThrownWeapon;

		// Token: 0x040002CF RID: 719
		private bool _hasHeavyArmor;

		// Token: 0x040002D0 RID: 720
		private bool _hasShield;

		// Token: 0x040002D1 RID: 721
		private bool _hasSpear;
	}
}
