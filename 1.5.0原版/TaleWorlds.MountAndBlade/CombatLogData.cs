using System;
using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020001F0 RID: 496
	public struct CombatLogData
	{
		// Token: 0x170005D2 RID: 1490
		// (get) Token: 0x06001CED RID: 7405 RVA: 0x00062DAC File Offset: 0x00060FAC
		private bool IsValidForPlayer
		{
			get
			{
				return this.IsImportant && (this.IsAttackerPlayer || this.IsVictimPlayer);
			}
		}

		// Token: 0x170005D3 RID: 1491
		// (get) Token: 0x06001CEE RID: 7406 RVA: 0x00062DC8 File Offset: 0x00060FC8
		private bool IsImportant
		{
			get
			{
				return this.TotalDamage > 0 || this.TotalFireDamage > 0 || this.CrushedThrough || this.Chamber;
			}
		}

		// Token: 0x170005D4 RID: 1492
		// (get) Token: 0x06001CEF RID: 7407 RVA: 0x00062DEC File Offset: 0x00060FEC
		private bool IsSpecialSelfDamage
		{
			get
			{
				return this.IsSpecialDamage && this.IsVictimAgentSameAsAttackerAgent;
			}
		}

		// Token: 0x170005D5 RID: 1493
		// (get) Token: 0x06001CF0 RID: 7408 RVA: 0x00062DFE File Offset: 0x00060FFE
		private bool IsAttackerPlayer
		{
			get
			{
				if (!this.IsAttackerAgentHuman)
				{
					return this.DoesAttackerAgentHaveRiderAgent && this.IsAttackerAgentRiderAgentMine;
				}
				return this.IsAttackerAgentMine;
			}
		}

		// Token: 0x170005D6 RID: 1494
		// (get) Token: 0x06001CF1 RID: 7409 RVA: 0x00062E1F File Offset: 0x0006101F
		private bool IsVictimPlayer
		{
			get
			{
				if (!this.IsVictimAgentHuman)
				{
					return this.DoesVictimAgentHaveRiderAgent && this.IsVictimAgentRiderAgentMine;
				}
				return this.IsVictimAgentMine;
			}
		}

		// Token: 0x170005D7 RID: 1495
		// (get) Token: 0x06001CF2 RID: 7410 RVA: 0x00062E40 File Offset: 0x00061040
		private bool IsAttackerMount
		{
			get
			{
				return this.IsAttackerAgentMount;
			}
		}

		// Token: 0x170005D8 RID: 1496
		// (get) Token: 0x06001CF3 RID: 7411 RVA: 0x00062E48 File Offset: 0x00061048
		private bool IsVictimMount
		{
			get
			{
				return this.IsVictimAgentMount;
			}
		}

		// Token: 0x170005D9 RID: 1497
		// (get) Token: 0x06001CF4 RID: 7412 RVA: 0x00062E50 File Offset: 0x00061050
		public int TotalDamage
		{
			get
			{
				return this.InflictedDamage + this.ModifiedDamage;
			}
		}

		// Token: 0x170005DA RID: 1498
		// (get) Token: 0x06001CF5 RID: 7413 RVA: 0x00062E5F File Offset: 0x0006105F
		public int TotalFireDamage
		{
			get
			{
				return this.InflictedFireDamage + this.ModifiedFireDamage;
			}
		}

		// Token: 0x170005DB RID: 1499
		// (get) Token: 0x06001CF6 RID: 7414 RVA: 0x00062E6E File Offset: 0x0006106E
		// (set) Token: 0x06001CF7 RID: 7415 RVA: 0x00062E76 File Offset: 0x00061076
		public float AttackProgress { get; internal set; }

		// Token: 0x06001CF8 RID: 7416 RVA: 0x00062E80 File Offset: 0x00061080
		public List<ValueTuple<string, uint>> GetLogString()
		{
			CombatLogData._logStringCache.Clear();
			if (this.IsValidForPlayer && !this.IsSpecialSelfDamage && ManagedOptions.GetConfig(ManagedOptions.ManagedOptionsType.ReportDamage) > 0f)
			{
				if (this.IsSneakAttack && this.IsAttackerPlayer)
				{
					CombatLogData._logStringCache.Add(ValueTuple.Create<string, uint>(GameTexts.FindText("combat_log_sneak_attack", null).ToString(), 4289612505U));
				}
				if (this.IsRangedAttack && this.IsAttackerPlayer && this.BodyPartHit == BoneBodyPartType.Head)
				{
					CombatLogData._logStringCache.Add(ValueTuple.Create<string, uint>(GameTexts.FindText("ui_head_shot", null).ToString(), 4289612505U));
				}
				if (this.IsFriendlyFire)
				{
					CombatLogData._logStringCache.Add(ValueTuple.Create<string, uint>(GameTexts.FindText("combat_log_friendly_fire", null).ToString(), 4289612505U));
				}
				if (this.CrushedThrough && !this.IsFriendlyFire)
				{
					if (this.IsAttackerPlayer)
					{
						CombatLogData._logStringCache.Add(ValueTuple.Create<string, uint>(GameTexts.FindText("combat_log_crushed_through_attacker", null).ToString(), 4289612505U));
					}
					else
					{
						CombatLogData._logStringCache.Add(ValueTuple.Create<string, uint>(GameTexts.FindText("combat_log_crushed_through_victim", null).ToString(), 4289612505U));
					}
				}
				if (this.Chamber)
				{
					CombatLogData._logStringCache.Add(ValueTuple.Create<string, uint>(GameTexts.FindText("combat_log_chamber_blocked", null).ToString(), 4289612505U));
				}
				uint item = 4290563554U;
				GameTexts.SetVariable("DAMAGE", this.TotalDamage);
				string variableName = "DAMAGE_TYPE";
				string id = "combat_log_damage_type";
				int num = (int)this.DamageType;
				GameTexts.SetVariable(variableName, GameTexts.FindText(id, num.ToString()));
				MBStringBuilder mbstringBuilder = default(MBStringBuilder);
				mbstringBuilder.Initialize(16, "GetLogString");
				TextObject textObject = null;
				if (this.IsEntityToEntityCollisionDamage)
				{
					if (this.IsAttackerPlayer)
					{
						if (this.IsSpecialDamage)
						{
							mbstringBuilder.Append<TextObject>(GameTexts.FindText("combat_log_ram_damage_delivered", null));
						}
						else
						{
							mbstringBuilder.Append<TextObject>(GameTexts.FindText("combat_log_collision_damage_delivered", null));
						}
					}
					else if (this.IsSpecialDamage)
					{
						mbstringBuilder.Append<TextObject>(GameTexts.FindText("combat_log_ram_damage_received", null));
					}
					else
					{
						mbstringBuilder.Append<TextObject>(GameTexts.FindText("combat_log_collision_damage_received", null));
					}
				}
				else if (this.IsVictimAgentSameAsAttackerAgent)
				{
					mbstringBuilder.Append<TextObject>(GameTexts.FindText("ui_received_number_damage_fall", null));
					item = 4292917946U;
				}
				else if (this.IsVictimMount)
				{
					if (this.IsVictimRiderAgentSameAsAttackerAgent)
					{
						mbstringBuilder.Append<TextObject>(GameTexts.FindText("ui_received_number_damage_fall_to_horse", null));
						item = 4292917946U;
					}
					else
					{
						mbstringBuilder.Append<TextObject>(GameTexts.FindText(this.IsAttackerPlayer ? "ui_delivered_number_damage_to_horse" : "ui_horse_received_number_damage", null));
						item = (this.IsAttackerPlayer ? 4210351871U : 4292917946U);
					}
				}
				else if (this.MissionObjectHit != null)
				{
					WeakGameEntity weakGameEntity = this.MissionObjectHit.GameEntity;
					textObject = this.MissionObjectHit.HitObjectName;
					while (weakGameEntity != null)
					{
						if (!TextObject.IsNullOrEmpty(textObject))
						{
							break;
						}
						int scriptCount = weakGameEntity.GetScriptCount();
						for (int i = 0; i < scriptCount; i++)
						{
							MissionObject missionObject;
							if ((missionObject = (weakGameEntity.GetScriptAtIndex(i) as MissionObject)) != null && TextObject.IsNullOrEmpty(textObject) && !TextObject.IsNullOrEmpty(missionObject.HitObjectName))
							{
								textObject = missionObject.HitObjectName;
								break;
							}
						}
						weakGameEntity = weakGameEntity.Parent;
					}
				}
				else if (this.IsAttackerMount)
				{
					mbstringBuilder.Append<TextObject>(GameTexts.FindText(this.IsAttackerPlayer ? "ui_horse_charged_for_number_damage" : "ui_received_number_damage", null));
					item = (this.IsAttackerPlayer ? 4210351871U : 4292917946U);
				}
				else if (this.TotalDamage > 0)
				{
					mbstringBuilder.Append<TextObject>(GameTexts.FindText(this.IsAttackerPlayer ? "ui_delivered_number_damage" : "ui_received_number_damage", null));
					item = (this.IsAttackerPlayer ? 4210351871U : 4292917946U);
				}
				if (this.MissionObjectHit != null && this.TotalDamage > 0)
				{
					mbstringBuilder.Append<TextObject>(GameTexts.FindText("ui_delivered_number_damage_to_entity", null));
				}
				if (this.BodyPartHit != BoneBodyPartType.None)
				{
					string variableName2 = "BODY_PART";
					string id2 = "body_part_type";
					num = (int)this.BodyPartHit;
					GameTexts.SetVariable(variableName2, GameTexts.FindText(id2, num.ToString()));
					mbstringBuilder.Append<string>("<Detail>");
					mbstringBuilder.Append<TextObject>(GameTexts.FindText("combat_log_detail_body_part", null));
					mbstringBuilder.Append<string>("</Detail>");
				}
				if (this.HitSpeed > 1E-05f)
				{
					GameTexts.SetVariable("SPEED", MathF.Round(this.HitSpeed, 2));
					mbstringBuilder.Append<string>("<Detail>");
					mbstringBuilder.Append<TextObject>(this.IsRangedAttack ? GameTexts.FindText("combat_log_detail_missile_speed", null) : GameTexts.FindText("combat_log_detail_move_speed", null));
					mbstringBuilder.Append<string>("</Detail>");
				}
				if (this.IsRangedAttack)
				{
					GameTexts.SetVariable("DISTANCE", MathF.Round(this.Distance, 1));
					mbstringBuilder.Append<string>("<Detail>");
					mbstringBuilder.Append<TextObject>(GameTexts.FindText("combat_log_detail_distance", null));
					mbstringBuilder.Append<string>("</Detail>");
				}
				if (this.TotalDamage > 0)
				{
					if (this.AbsorbedDamage > 0)
					{
						GameTexts.SetVariable("ABSORBED_DAMAGE", this.AbsorbedDamage);
						mbstringBuilder.Append<string>("<Detail>");
						mbstringBuilder.Append<TextObject>(GameTexts.FindText("combat_log_detail_absorbed_damage", null));
						mbstringBuilder.Append<string>("</Detail>");
					}
					if (this.ModifiedDamage != 0)
					{
						GameTexts.SetVariable("MODIFIED_DAMAGE", MathF.Abs(this.ModifiedDamage));
						mbstringBuilder.Append<string>("<Detail>");
						if (this.ModifiedDamage > 0)
						{
							mbstringBuilder.Append<TextObject>(GameTexts.FindText("combat_log_detail_extra_damage", null));
						}
						else if (this.ModifiedDamage < 0)
						{
							mbstringBuilder.Append<TextObject>(GameTexts.FindText("combat_log_detail_reduced_damage", null));
						}
						mbstringBuilder.Append<string>("</Detail>");
					}
					if (this.ReflectedDamage > 0)
					{
						GameTexts.SetVariable("REFLECTED_DAMAGE", this.ReflectedDamage);
						mbstringBuilder.Append<string>("<Detail>");
						mbstringBuilder.Append<TextObject>(GameTexts.FindText("combat_log_detail_reflected_damage", null));
						mbstringBuilder.Append<string>("</Detail>");
					}
				}
				if (this.TotalFireDamage > 0)
				{
					if (this.TotalDamage > 0 && this.TotalFireDamage > 0)
					{
						mbstringBuilder.AppendLine();
					}
					GameTexts.SetVariable("FIRE_DAMAGE", this.TotalFireDamage);
					mbstringBuilder.Append<TextObject>(GameTexts.FindText("ui_delivered_number_fire_damage_to_entity", null));
					if (this.ModifiedFireDamage != 0)
					{
						GameTexts.SetVariable("MODIFIED_DAMAGE", MathF.Abs(this.ModifiedFireDamage));
						mbstringBuilder.Append<string>("<Detail>");
						if (this.ModifiedFireDamage > 0)
						{
							mbstringBuilder.Append<TextObject>(GameTexts.FindText("combat_log_detail_extra_damage", null));
						}
						else if (this.ModifiedFireDamage < 0)
						{
							mbstringBuilder.Append<TextObject>(GameTexts.FindText("combat_log_detail_reduced_damage", null));
						}
						mbstringBuilder.Append<string>("</Detail>");
					}
				}
				if (!TextObject.IsNullOrEmpty(textObject))
				{
					GameTexts.SetVariable("OBJECT_NAME", textObject.ToString());
					mbstringBuilder.Append<string>("<Detail>");
					mbstringBuilder.Append<TextObject>(GameTexts.FindText("combat_log_detail_entity_name", null));
					mbstringBuilder.Append<string>("</Detail>");
				}
				CombatLogData._logStringCache.Add(ValueTuple.Create<string, uint>(mbstringBuilder.ToStringAndRelease(), item));
			}
			return CombatLogData._logStringCache;
		}

		// Token: 0x06001CF9 RID: 7417 RVA: 0x000635B4 File Offset: 0x000617B4
		public CombatLogData(bool isVictimAgentSameAsAttackerAgent, bool isAttackerAgentHuman, bool isAttackerAgentMine, bool doesAttackerAgentHaveRiderAgent, bool isAttackerAgentRiderAgentMine, bool isAttackerAgentMount, bool isVictimAgentHuman, bool isVictimAgentMine, bool isVictimAgentDead, bool doesVictimAgentHaveRiderAgent, bool isVictimAgentRiderAgentIsMine, bool isVictimAgentMount, MissionObject missionObjectHit, bool isVictimRiderAgentSameAsAttackerAgent, bool crushedThrough, bool chamber, float distance)
		{
			this.IsVictimAgentSameAsAttackerAgent = isVictimAgentSameAsAttackerAgent;
			this.IsAttackerAgentHuman = isAttackerAgentHuman;
			this.IsAttackerAgentMine = isAttackerAgentMine;
			this.DoesAttackerAgentHaveRiderAgent = doesAttackerAgentHaveRiderAgent;
			this.IsAttackerAgentRiderAgentMine = isAttackerAgentRiderAgentMine;
			this.IsAttackerAgentMount = isAttackerAgentMount;
			this.IsVictimAgentHuman = isVictimAgentHuman;
			this.IsVictimAgentMine = isVictimAgentMine;
			this.DoesVictimAgentHaveRiderAgent = doesVictimAgentHaveRiderAgent;
			this.IsVictimAgentRiderAgentMine = isVictimAgentRiderAgentIsMine;
			this.IsVictimAgentMount = isVictimAgentMount;
			this.MissionObjectHit = missionObjectHit;
			this.IsVictimRiderAgentSameAsAttackerAgent = isVictimRiderAgentSameAsAttackerAgent;
			this.IsFatalDamage = isVictimAgentDead;
			this.IsEntityToEntityCollisionDamage = false;
			this.IsSpecialDamage = false;
			this.DamageType = DamageTypes.Blunt;
			this.CrushedThrough = crushedThrough;
			this.Chamber = chamber;
			this.IsRangedAttack = false;
			this.IsFriendlyFire = false;
			this.IsSneakAttack = false;
			this.VictimAgentName = null;
			this.HitSpeed = 0f;
			this.InflictedDamage = 0;
			this.AbsorbedDamage = 0;
			this.ModifiedDamage = 0;
			this.InflictedFireDamage = 0;
			this.ModifiedFireDamage = 0;
			this.ReflectedDamage = 0;
			this.AttackProgress = 0f;
			this.BodyPartHit = BoneBodyPartType.None;
			this.Distance = distance;
		}

		// Token: 0x06001CFA RID: 7418 RVA: 0x000636BE File Offset: 0x000618BE
		public void SetVictimAgent(Agent victimAgent)
		{
			if (((victimAgent != null) ? victimAgent.MissionPeer : null) != null)
			{
				this.VictimAgentName = victimAgent.MissionPeer.DisplayedName;
				return;
			}
			this.VictimAgentName = ((victimAgent != null) ? victimAgent.Name : null);
		}

		// Token: 0x040009ED RID: 2541
		private const string DetailTagStart = "<Detail>";

		// Token: 0x040009EE RID: 2542
		private const string DetailTagEnd = "</Detail>";

		// Token: 0x040009EF RID: 2543
		private const uint DamageReceivedColor = 4292917946U;

		// Token: 0x040009F0 RID: 2544
		private const uint DamageDealedColor = 4210351871U;

		// Token: 0x040009F1 RID: 2545
		private static List<ValueTuple<string, uint>> _logStringCache = new List<ValueTuple<string, uint>>();

		// Token: 0x040009F2 RID: 2546
		public readonly bool IsVictimAgentSameAsAttackerAgent;

		// Token: 0x040009F3 RID: 2547
		public readonly bool IsVictimRiderAgentSameAsAttackerAgent;

		// Token: 0x040009F4 RID: 2548
		public readonly bool IsAttackerAgentHuman;

		// Token: 0x040009F5 RID: 2549
		public readonly bool IsAttackerAgentMine;

		// Token: 0x040009F6 RID: 2550
		public readonly bool DoesAttackerAgentHaveRiderAgent;

		// Token: 0x040009F7 RID: 2551
		public readonly bool IsAttackerAgentRiderAgentMine;

		// Token: 0x040009F8 RID: 2552
		public readonly bool IsAttackerAgentMount;

		// Token: 0x040009F9 RID: 2553
		public readonly bool IsVictimAgentHuman;

		// Token: 0x040009FA RID: 2554
		public readonly bool IsVictimAgentMine;

		// Token: 0x040009FB RID: 2555
		public readonly bool DoesVictimAgentHaveRiderAgent;

		// Token: 0x040009FC RID: 2556
		public readonly bool IsVictimAgentRiderAgentMine;

		// Token: 0x040009FD RID: 2557
		public readonly bool IsVictimAgentMount;

		// Token: 0x040009FE RID: 2558
		public MissionObject MissionObjectHit;

		// Token: 0x040009FF RID: 2559
		public DamageTypes DamageType;

		// Token: 0x04000A00 RID: 2560
		public bool CrushedThrough;

		// Token: 0x04000A01 RID: 2561
		public bool Chamber;

		// Token: 0x04000A02 RID: 2562
		public bool IsRangedAttack;

		// Token: 0x04000A03 RID: 2563
		public bool IsFriendlyFire;

		// Token: 0x04000A04 RID: 2564
		public bool IsFatalDamage;

		// Token: 0x04000A05 RID: 2565
		public bool IsSpecialDamage;

		// Token: 0x04000A06 RID: 2566
		public bool IsEntityToEntityCollisionDamage;

		// Token: 0x04000A07 RID: 2567
		public bool IsSneakAttack;

		// Token: 0x04000A08 RID: 2568
		public BoneBodyPartType BodyPartHit;

		// Token: 0x04000A09 RID: 2569
		public string VictimAgentName;

		// Token: 0x04000A0A RID: 2570
		public float HitSpeed;

		// Token: 0x04000A0B RID: 2571
		public int InflictedDamage;

		// Token: 0x04000A0C RID: 2572
		public int AbsorbedDamage;

		// Token: 0x04000A0D RID: 2573
		public int ModifiedDamage;

		// Token: 0x04000A0E RID: 2574
		public int InflictedFireDamage;

		// Token: 0x04000A0F RID: 2575
		public int ModifiedFireDamage;

		// Token: 0x04000A10 RID: 2576
		public int ReflectedDamage;

		// Token: 0x04000A12 RID: 2578
		public float Distance;
	}
}
