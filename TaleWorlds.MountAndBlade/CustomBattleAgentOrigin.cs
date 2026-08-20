using System;
using TaleWorlds.Core;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000103 RID: 259
	public class CustomBattleAgentOrigin : IAgentOriginBase
	{
		// Token: 0x1700033E RID: 830
		// (get) Token: 0x06000D26 RID: 3366 RVA: 0x00017B2B File Offset: 0x00015D2B
		// (set) Token: 0x06000D27 RID: 3367 RVA: 0x00017B33 File Offset: 0x00015D33
		public CustomBattleCombatant CustomBattleCombatant { get; private set; }

		// Token: 0x1700033F RID: 831
		// (get) Token: 0x06000D28 RID: 3368 RVA: 0x00017B3C File Offset: 0x00015D3C
		IBattleCombatant IAgentOriginBase.BattleCombatant
		{
			get
			{
				return this.CustomBattleCombatant;
			}
		}

		// Token: 0x17000340 RID: 832
		// (get) Token: 0x06000D29 RID: 3369 RVA: 0x00017B44 File Offset: 0x00015D44
		// (set) Token: 0x06000D2A RID: 3370 RVA: 0x00017B4C File Offset: 0x00015D4C
		public BasicCharacterObject Troop { get; private set; }

		// Token: 0x17000341 RID: 833
		// (get) Token: 0x06000D2B RID: 3371 RVA: 0x00017B55 File Offset: 0x00015D55
		bool IAgentOriginBase.HasThrownWeapon
		{
			get
			{
				return this._hasThrownWeapon;
			}
		}

		// Token: 0x17000342 RID: 834
		// (get) Token: 0x06000D2C RID: 3372 RVA: 0x00017B5D File Offset: 0x00015D5D
		bool IAgentOriginBase.HasHeavyArmor
		{
			get
			{
				return this._hasHeavyArmor;
			}
		}

		// Token: 0x17000343 RID: 835
		// (get) Token: 0x06000D2D RID: 3373 RVA: 0x00017B65 File Offset: 0x00015D65
		bool IAgentOriginBase.HasShield
		{
			get
			{
				return this._hasShield;
			}
		}

		// Token: 0x17000344 RID: 836
		// (get) Token: 0x06000D2E RID: 3374 RVA: 0x00017B6D File Offset: 0x00015D6D
		bool IAgentOriginBase.HasSpear
		{
			get
			{
				return this._hasSpear;
			}
		}

		// Token: 0x17000345 RID: 837
		// (get) Token: 0x06000D2F RID: 3375 RVA: 0x00017B75 File Offset: 0x00015D75
		// (set) Token: 0x06000D30 RID: 3376 RVA: 0x00017B7D File Offset: 0x00015D7D
		public int Rank { get; private set; }

		// Token: 0x17000346 RID: 838
		// (get) Token: 0x06000D31 RID: 3377 RVA: 0x00017B86 File Offset: 0x00015D86
		public Banner Banner
		{
			get
			{
				return this.CustomBattleCombatant.Banner;
			}
		}

		// Token: 0x17000347 RID: 839
		// (get) Token: 0x06000D32 RID: 3378 RVA: 0x00017B93 File Offset: 0x00015D93
		public bool IsUnderPlayersCommand
		{
			get
			{
				return this._isPlayerSide;
			}
		}

		// Token: 0x17000348 RID: 840
		// (get) Token: 0x06000D33 RID: 3379 RVA: 0x00017B9B File Offset: 0x00015D9B
		public bool IsInSameArmyAsPlayer
		{
			get
			{
				return this._isPlayerSide;
			}
		}

		// Token: 0x17000349 RID: 841
		// (get) Token: 0x06000D34 RID: 3380 RVA: 0x00017BA3 File Offset: 0x00015DA3
		public uint FactionColor
		{
			get
			{
				return this.CustomBattleCombatant.BasicCulture.Color;
			}
		}

		// Token: 0x1700034A RID: 842
		// (get) Token: 0x06000D35 RID: 3381 RVA: 0x00017BB5 File Offset: 0x00015DB5
		public uint FactionColor2
		{
			get
			{
				return this.CustomBattleCombatant.BasicCulture.Color2;
			}
		}

		// Token: 0x1700034B RID: 843
		// (get) Token: 0x06000D36 RID: 3382 RVA: 0x00017BC7 File Offset: 0x00015DC7
		public int Seed
		{
			get
			{
				return this.Troop.GetDefaultFaceSeed(this.Rank);
			}
		}

		// Token: 0x1700034C RID: 844
		// (get) Token: 0x06000D37 RID: 3383 RVA: 0x00017BDC File Offset: 0x00015DDC
		public int UniqueSeed
		{
			get
			{
				return this._descriptor.UniqueSeed;
			}
		}

		// Token: 0x06000D38 RID: 3384 RVA: 0x00017BF8 File Offset: 0x00015DF8
		public CustomBattleAgentOrigin(CustomBattleCombatant customBattleCombatant, BasicCharacterObject characterObject, CustomBattleTroopSupplier troopSupplier, bool isPlayerSide, int rank = -1, UniqueTroopDescriptor uniqueNo = default(UniqueTroopDescriptor))
		{
			this.CustomBattleCombatant = customBattleCombatant;
			this.Troop = characterObject;
			this._descriptor = ((!uniqueNo.IsValid) ? new UniqueTroopDescriptor(Game.Current.NextUniqueTroopSeed) : uniqueNo);
			this.Rank = ((rank == -1) ? MBRandom.RandomInt(10000) : rank);
			this._troopSupplier = troopSupplier;
			this._isPlayerSide = isPlayerSide;
			AgentOriginUtilities.GetDefaultTroopTraits(this.Troop, out this._hasThrownWeapon, out this._hasSpear, out this._hasShield, out this._hasHeavyArmor);
		}

		// Token: 0x06000D39 RID: 3385 RVA: 0x00017C86 File Offset: 0x00015E86
		public void SetWounded()
		{
			if (!this._isRemoved)
			{
				this._troopSupplier.OnTroopWounded();
				this._isRemoved = true;
			}
		}

		// Token: 0x06000D3A RID: 3386 RVA: 0x00017CA2 File Offset: 0x00015EA2
		public void SetKilled()
		{
			if (!this._isRemoved)
			{
				this._troopSupplier.OnTroopKilled();
				this._isRemoved = true;
			}
		}

		// Token: 0x06000D3B RID: 3387 RVA: 0x00017CBE File Offset: 0x00015EBE
		public void SetRouted(bool isOrderRetreat)
		{
			if (!this._isRemoved)
			{
				this._troopSupplier.OnTroopRouted();
				this._isRemoved = true;
			}
		}

		// Token: 0x06000D3C RID: 3388 RVA: 0x00017CDA File Offset: 0x00015EDA
		public void OnAgentRemoved(float agentHealth)
		{
		}

		// Token: 0x06000D3D RID: 3389 RVA: 0x00017CDC File Offset: 0x00015EDC
		void IAgentOriginBase.OnScoreHit(BasicCharacterObject victim, BasicCharacterObject captain, int damage, bool isFatal, bool isTeamKill, WeaponComponentData attackerWeapon)
		{
		}

		// Token: 0x06000D3E RID: 3390 RVA: 0x00017CDE File Offset: 0x00015EDE
		public void SetBanner(Banner banner)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000D3F RID: 3391 RVA: 0x00017CE5 File Offset: 0x00015EE5
		TroopTraitsMask IAgentOriginBase.GetTraitsMask()
		{
			return AgentOriginUtilities.GetDefaultTraitsMask(this);
		}

		// Token: 0x040002D5 RID: 725
		private readonly UniqueTroopDescriptor _descriptor;

		// Token: 0x040002D6 RID: 726
		private readonly bool _isPlayerSide;

		// Token: 0x040002D7 RID: 727
		private CustomBattleTroopSupplier _troopSupplier;

		// Token: 0x040002D8 RID: 728
		private bool _isRemoved;

		// Token: 0x040002D9 RID: 729
		private bool _hasThrownWeapon;

		// Token: 0x040002DA RID: 730
		private bool _hasHeavyArmor;

		// Token: 0x040002DB RID: 731
		private bool _hasShield;

		// Token: 0x040002DC RID: 732
		private bool _hasSpear;
	}
}
