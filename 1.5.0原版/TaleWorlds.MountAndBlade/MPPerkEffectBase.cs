using System;
using System.Collections.Generic;
using System.Xml;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000316 RID: 790
	public abstract class MPPerkEffectBase
	{
		// Token: 0x1700085E RID: 2142
		// (get) Token: 0x06002D28 RID: 11560 RVA: 0x000AEA24 File Offset: 0x000ACC24
		public virtual bool IsTickRequired
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700085F RID: 2143
		// (get) Token: 0x06002D29 RID: 11561 RVA: 0x000AEA27 File Offset: 0x000ACC27
		// (set) Token: 0x06002D2A RID: 11562 RVA: 0x000AEA2F File Offset: 0x000ACC2F
		public bool IsDisabledInWarmup { get; protected set; }

		// Token: 0x06002D2B RID: 11563 RVA: 0x000AEA38 File Offset: 0x000ACC38
		public virtual void OnUpdate(Agent agent, bool newState)
		{
		}

		// Token: 0x06002D2C RID: 11564 RVA: 0x000AEA3C File Offset: 0x000ACC3C
		public virtual void OnTick(MissionPeer peer, int tickCount)
		{
			if (MultiplayerOptions.OptionType.NumberOfBotsPerFormation.GetIntValue(MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions) > 0)
			{
				MBReadOnlyList<IFormationUnit> mbreadOnlyList;
				if (peer == null)
				{
					mbreadOnlyList = null;
				}
				else
				{
					Formation controlledFormation = peer.ControlledFormation;
					mbreadOnlyList = ((controlledFormation != null) ? controlledFormation.Arrangement.GetAllUnits() : null);
				}
				MBReadOnlyList<IFormationUnit> mbreadOnlyList2 = mbreadOnlyList;
				if (mbreadOnlyList2 == null)
				{
					return;
				}
				using (List<IFormationUnit>.Enumerator enumerator = mbreadOnlyList2.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						Agent agent;
						if ((agent = (enumerator.Current as Agent)) != null && agent.IsActive())
						{
							this.OnTick(agent, tickCount);
						}
					}
					return;
				}
			}
			if (peer != null)
			{
				Agent controlledAgent = peer.ControlledAgent;
				bool? flag = (controlledAgent != null) ? new bool?(controlledAgent.IsActive()) : null;
				bool flag2 = true;
				if (flag.GetValueOrDefault() == flag2 & flag != null)
				{
					this.OnTick(peer.ControlledAgent, tickCount);
				}
			}
		}

		// Token: 0x06002D2D RID: 11565 RVA: 0x000AEB14 File Offset: 0x000ACD14
		public virtual void OnTick(Agent agent, int tickCount)
		{
		}

		// Token: 0x06002D2E RID: 11566 RVA: 0x000AEB16 File Offset: 0x000ACD16
		public virtual float GetDamage(WeaponComponentData attackerWeapon, DamageTypes damageType, bool isAlternativeAttack)
		{
			return 0f;
		}

		// Token: 0x06002D2F RID: 11567 RVA: 0x000AEB1D File Offset: 0x000ACD1D
		public virtual float GetMountDamage(WeaponComponentData attackerWeapon, DamageTypes damageType, bool isAlternativeAttack)
		{
			return 0f;
		}

		// Token: 0x06002D30 RID: 11568 RVA: 0x000AEB24 File Offset: 0x000ACD24
		public virtual float GetDamageTaken(WeaponComponentData attackerWeapon, DamageTypes damageType)
		{
			return 0f;
		}

		// Token: 0x06002D31 RID: 11569 RVA: 0x000AEB2B File Offset: 0x000ACD2B
		public virtual float GetMountDamageTaken(WeaponComponentData attackerWeapon, DamageTypes damageType)
		{
			return 0f;
		}

		// Token: 0x06002D32 RID: 11570 RVA: 0x000AEB32 File Offset: 0x000ACD32
		public virtual float GetSpeedBonusEffectiveness(Agent attacker, WeaponComponentData attackerWeapon, DamageTypes damageType)
		{
			return 0f;
		}

		// Token: 0x06002D33 RID: 11571 RVA: 0x000AEB39 File Offset: 0x000ACD39
		public virtual float GetShieldDamage(bool isCorrectSideBlock)
		{
			return 0f;
		}

		// Token: 0x06002D34 RID: 11572 RVA: 0x000AEB40 File Offset: 0x000ACD40
		public virtual float GetShieldDamageTaken(bool isCorrectSideBlock)
		{
			return 0f;
		}

		// Token: 0x06002D35 RID: 11573 RVA: 0x000AEB47 File Offset: 0x000ACD47
		public virtual float GetRangedAccuracy()
		{
			return 0f;
		}

		// Token: 0x06002D36 RID: 11574 RVA: 0x000AEB4E File Offset: 0x000ACD4E
		public virtual float GetThrowingWeaponSpeed(WeaponComponentData attackerWeapon)
		{
			return 0f;
		}

		// Token: 0x06002D37 RID: 11575 RVA: 0x000AEB55 File Offset: 0x000ACD55
		public virtual float GetDamageInterruptionThreshold()
		{
			return 0f;
		}

		// Token: 0x06002D38 RID: 11576 RVA: 0x000AEB5C File Offset: 0x000ACD5C
		public virtual float GetMountManeuver()
		{
			return 0f;
		}

		// Token: 0x06002D39 RID: 11577 RVA: 0x000AEB63 File Offset: 0x000ACD63
		public virtual float GetMountSpeed()
		{
			return 0f;
		}

		// Token: 0x06002D3A RID: 11578 RVA: 0x000AEB6A File Offset: 0x000ACD6A
		public virtual float GetRangedHeadShotDamage()
		{
			return 0f;
		}

		// Token: 0x06002D3B RID: 11579 RVA: 0x000AEB71 File Offset: 0x000ACD71
		public virtual int GetGoldOnKill(float attackerValue, float victimValue)
		{
			return 0;
		}

		// Token: 0x06002D3C RID: 11580 RVA: 0x000AEB74 File Offset: 0x000ACD74
		public virtual int GetGoldOnAssist()
		{
			return 0;
		}

		// Token: 0x06002D3D RID: 11581 RVA: 0x000AEB77 File Offset: 0x000ACD77
		public virtual int GetRewardedGoldOnAssist()
		{
			return 0;
		}

		// Token: 0x06002D3E RID: 11582 RVA: 0x000AEB7A File Offset: 0x000ACD7A
		public virtual bool GetIsTeamRewardedOnDeath()
		{
			return false;
		}

		// Token: 0x06002D3F RID: 11583 RVA: 0x000AEB7D File Offset: 0x000ACD7D
		public virtual void CalculateRewardedGoldOnDeath(Agent agent, List<ValueTuple<MissionPeer, int>> teamMembers)
		{
		}

		// Token: 0x06002D40 RID: 11584 RVA: 0x000AEB7F File Offset: 0x000ACD7F
		public virtual float GetDrivenPropertyBonus(DrivenProperty drivenProperty, float baseValue)
		{
			return 0f;
		}

		// Token: 0x06002D41 RID: 11585 RVA: 0x000AEB86 File Offset: 0x000ACD86
		public virtual float GetEncumbrance(bool isOnBody)
		{
			return 0f;
		}

		// Token: 0x06002D42 RID: 11586
		protected abstract void Deserialize(XmlNode node);
	}
}
