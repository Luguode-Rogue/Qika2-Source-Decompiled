using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Helpers;
using NavalDLC.CharacterDevelopment;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.Extensions;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Incidents;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace NavalDLC.CampaignBehaviors
{
	// Token: 0x0200016F RID: 367
	public class NavalIncidentsCampaignBehaviour : CampaignBehaviorBase, INonReadyObjectHandler
	{
		// Token: 0x0600184B RID: 6219 RVA: 0x000A6500 File Offset: 0x000A4700
		public override void RegisterEvents()
		{
			CampaignEvents.GameMenuOptionSelectedEvent.AddNonSerializedListener(this, new Action<GameMenu, GameMenuOption>(this.OnGameMenuOptionSelected));
			CampaignEvents.ConversationEnded.AddNonSerializedListener(this, new Action<IEnumerable<CharacterObject>>(this.OnConversationEnded));
			CampaignEvents.MapEventEnded.AddNonSerializedListener(this, new Action<MapEvent>(this.OnMapEventEnded));
		}

		// Token: 0x0600184C RID: 6220 RVA: 0x000A6552 File Offset: 0x000A4752
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x0600184D RID: 6221 RVA: 0x000A6554 File Offset: 0x000A4754
		void INonReadyObjectHandler.OnBeforeNonReadyObjectsDeleted()
		{
			this.InitializeIncidents();
		}

		// Token: 0x0600184E RID: 6222 RVA: 0x000A655C File Offset: 0x000A475C
		private void OnGameMenuOptionSelected(GameMenu gameMenu, GameMenuOption option)
		{
			if (gameMenu.StringId == "port_menu" && option.IdString == "sail_option" && MobileParty.MainParty.RandomFloatWithSeed((uint)CampaignTime.Now.ToMinutes) < Campaign.Current.Models.IncidentModel.GetIncidentTriggerGlobalProbability())
			{
				this.TryInvokeIncident(new Incident.IncidentTrigger(new string[]
				{
					"LeavingPort"
				}));
			}
		}

		// Token: 0x0600184F RID: 6223 RVA: 0x000A65D4 File Offset: 0x000A47D4
		private void OnConversationEnded(IEnumerable<CharacterObject> conversationCharacters)
		{
			if (PlayerEncounter.Current != null && PlayerEncounter.LeaveEncounter && MobileParty.MainParty.CurrentSettlement == null && MobileParty.MainParty.IsCurrentlyAtSea && MobileParty.MainParty.RandomFloatWithSeed((uint)CampaignTime.Now.ToMinutes) < Campaign.Current.Models.IncidentModel.GetIncidentTriggerGlobalProbability())
			{
				this.TryInvokeIncident(new Incident.IncidentTrigger(new string[]
				{
					"LeavingEncounterAtSea"
				}));
			}
		}

		// Token: 0x06001850 RID: 6224 RVA: 0x000A6650 File Offset: 0x000A4850
		private void OnMapEventEnded(MapEvent mapEvent)
		{
			if (!mapEvent.IsPlayerMapEvent || !mapEvent.IsNavalMapEvent)
			{
				return;
			}
			if (!mapEvent.HasWinner || mapEvent.DefeatedSide == mapEvent.PlayerSide || !mapEvent.IsFieldBattle)
			{
				return;
			}
			if (MobileParty.MainParty.RandomFloatWithSeed((uint)CampaignTime.Now.ToMinutes) < Campaign.Current.Models.IncidentModel.GetIncidentTriggerGlobalProbability())
			{
				this.TryInvokeIncident(new Incident.IncidentTrigger(new string[]
				{
					"LeavingNavalBattle"
				}));
			}
		}

		// Token: 0x06001851 RID: 6225 RVA: 0x000A66D4 File Offset: 0x000A48D4
		private void TryInvokeIncident(Incident.IncidentTrigger trigger)
		{
			if (trigger.HasTrigger("LeavingPort") && (MobileParty.MainParty.LastVisitedSettlement == null || MobileParty.MainParty.LastVisitedSettlement.IsSettlementBusy(this)))
			{
				return;
			}
			if (!trigger.HasTrigger("LeavingEncounterAtSea") && Campaign.Current.ConversationManager.IsConversationFlowActive)
			{
				return;
			}
			Campaign.Current.IncidentManager.TryInvokeIncident(trigger);
		}

		// Token: 0x06001852 RID: 6226 RVA: 0x000A673C File Offset: 0x000A493C
		private Incident RegisterIncident(string id, string title, string description, string triggerId, string type, CampaignTime cooldown, Func<TextObject, bool> condition)
		{
			return this.RegisterIncident(id, title, description, new string[]
			{
				triggerId
			}, type, cooldown, condition);
		}

		// Token: 0x06001853 RID: 6227 RVA: 0x000A6758 File Offset: 0x000A4958
		private Incident RegisterIncident(string id, string title, string description, string[] triggerIds, string type, CampaignTime cooldown, Func<TextObject, bool> condition)
		{
			Incident incident = Game.Current.ObjectManager.RegisterPresumedObject<Incident>(new Incident(id));
			incident.Initialize(title, description, new Incident.IncidentTrigger(triggerIds), type, cooldown, condition);
			return incident;
		}

		// Token: 0x06001854 RID: 6228 RVA: 0x000A6784 File Offset: 0x000A4984
		private void InitializeIncidents()
		{
			Incident incident = this.RegisterIncident("naval_incident_infamous_rocks", "{=*}Infamous rocks to your lee", "{=*}The entry to {TOWN_NAME} harbor is marked by a pair of jagged rocks, but the predictable sea-breezes usually make them easy to avoid. Shortly after you cut loose from the docks, however, a cold land wind starts blowing from your stern. It will move you swiftly along but push you leeward, towards the rocks, and should it suddenly shift it could drive {PLAYER_SHIP_NAME} onto them.", "LeavingPort", "NauticalHazard", CampaignTime.Days(60f), delegate(TextObject description)
			{
				if (MobileParty.MainParty.Ships.Count < 3 || !MobileParty.MainParty.LastVisitedSettlement.IsTown)
				{
					return false;
				}
				description.SetTextVariable("TOWN_NAME", MobileParty.MainParty.LastVisitedSettlement.Name);
				description.SetTextVariable("PLAYER_SHIP_NAME", NavalIncidentsCampaignBehaviour.GetPlayerShipName());
				return true;
			});
			incident.AddOption("{=*}Such a fine wind is a gift from Heaven. Fill the sails! It will not betray you.", new List<IncidentEffect>
			{
				CampaignIncidentEffects.Select(new ValueTuple<IncidentEffect, float>[]
				{
					new ValueTuple<IncidentEffect, float>(CampaignIncidentEffects.Group(new IncidentEffect[]
					{
						CampaignIncidentEffects.TraitChange(DefaultTraits.Valor, 100),
						CampaignIncidentEffects.MoraleChange(10f)
					}), 0.95f),
					new ValueTuple<IncidentEffect, float>(CampaignIncidentEffects.Group(new IncidentEffect[]
					{
						NavalIncidentEffects.FleetShipHitPointsChangeFactor(-0.2f),
						CampaignIncidentEffects.MoraleChange(-10f)
					}), 0.05f)
				})
			}, null, null);
			incident.AddOption("{=*}Cut your sails and man your oars, giving your men the tedious task of getting downwind of the rocks, so you are out of danger.", new List<IncidentEffect>
			{
				CampaignIncidentEffects.TraitChange(DefaultTraits.Calculating, 100),
				CampaignIncidentEffects.TraitChange(DefaultTraits.Valor, -100),
				CampaignIncidentEffects.MoraleChange(-10f)
			}, null, null);
			Incident incident2 = incident;
			string text56 = "{=*}Turn about and row back to the docks, and treat your men to a round of drinks while you wait for the winds to change.";
			List<IncidentEffect> list = new List<IncidentEffect>();
			list.Add(CampaignIncidentEffects.TraitChange(DefaultTraits.Generosity, 200));
			list.Add(CampaignIncidentEffects.GoldChange(() => -200));
			incident2.AddOption(text56, list, null, null);
			Incident incident3 = this.RegisterIncident("naval_incident_drift_ice", "{=*}Drift ice", "{=*}The northern seas this year are thick with drift ice. Some of your sailors say that beyond the horizon lie huge sheets of ice, and speculate that warm weather may have caused them to break up. Others say that the spirits of the deep send jagged ice shards to the surface to sink ships, so that they may eat the sailors. Either way, you need to decide what to do about them.", "LeavingEncounterAtSea", "NauticalHazard", CampaignTime.Days(60f), (TextObject description) => MobileParty.MainParty.IsActive && MobileParty.MainParty.Ships.Count > 0 && MobileParty.MainParty.GetPosition2D.y > 600f);
			incident3.AddOption("{=*}Move slowly, with oarsmen sleeping at their stations ready to backwater and men in the prow with long poles to push you off from any ice that you do not spot in time.", new List<IncidentEffect>
			{
				CampaignIncidentEffects.TraitChange(DefaultTraits.Valor, -100),
				CampaignIncidentEffects.DisorganizeParty()
			}, null, null);
			incident3.AddOption("{=*}Press on, trusting in your helmsmen's skill, your lookouts' eyes, and the strength of your hulls.", new List<IncidentEffect>
			{
				CampaignIncidentEffects.Select(new ValueTuple<IncidentEffect, float>[]
				{
					new ValueTuple<IncidentEffect, float>(CampaignIncidentEffects.TraitChange(DefaultTraits.Valor, 100), 0.9f),
					new ValueTuple<IncidentEffect, float>(CampaignIncidentEffects.Group(new IncidentEffect[]
					{
						NavalIncidentEffects.FleetShipHitPointsChangeFactor(-0.2f),
						CampaignIncidentEffects.MoraleChange(-10f)
					}), 0.1f)
				})
			}, null, null);
			Incident incident4 = this.RegisterIncident("naval_incident_bad_luck_sailor", "{=*}Sailor brings bad luck", "{=*}You've noticed that one of your crew, a {TROOP_TYPE}, has been receiving a wide berth from his mates. Through overheard conversations, you work out that the {TROOP_TYPE} sleeps with his boots lying on their sides rather than upright - an insult to whichever of the winds the bootsoles are facing, and which, if not corrected, is sure to condemn {PLAYER_SHIP_NAME} to destruction in a storm.", "LeavingEncounterAtSea", "LifeAtSea", CampaignTime.Days(60f), delegate(TextObject description)
			{
				CharacterObject characterObject = NavalIncidentsCampaignBehaviour.<>c.<>9.<InitializeIncidents>g__GetCrewMember|18_3();
				if (characterObject == null || MobileParty.MainParty.MemberRoster.TotalManCount < 40)
				{
					return false;
				}
				description.SetTextVariable("TROOP_TYPE", characterObject.Name);
				description.SetTextVariable("PLAYER_SHIP_NAME", NavalIncidentsCampaignBehaviour.GetPlayerShipName());
				return true;
			});
			incident4.AddOption("{=*}Have the offender cast into the water for his disrespect to the powers of nature and the custom of the sea.", new List<IncidentEffect>
			{
				CampaignIncidentEffects.TraitChange(DefaultTraits.Generosity, 100),
				CampaignIncidentEffects.TraitChange(DefaultTraits.Mercy, -200),
				CampaignIncidentEffects.MoraleChange(5f),
				CampaignIncidentEffects.KillTroop(new Func<CharacterObject>(NavalIncidentsCampaignBehaviour.<>c.<>9.<InitializeIncidents>g__GetCrewMember|18_3), 1)
			}, null, null);
			string text2 = "{=*}Tell the {TROOP_TYPE} to respect his crewmates' customs, or he shall be put ashore at the next port.";
			List<IncidentEffect> list2 = new List<IncidentEffect>();
			list2.Add(CampaignIncidentEffects.TraitChange(DefaultTraits.Mercy, 100));
			list2.Add(CampaignIncidentEffects.MoraleChange(-5f));
			incident4.AddOption(text2, list2, delegate(TextObject text)
			{
				CharacterObject characterObject = NavalIncidentsCampaignBehaviour.<>c.<>9.<InitializeIncidents>g__GetCrewMember|18_3();
				if (characterObject == null)
				{
					return false;
				}
				text.SetTextVariable("TROOP_TYPE", characterObject.Name);
				return true;
			}, null);
			incident4.AddOption("{=*}Do nothing. The men who signed on with you swore an oath to obey their captain, not cater to every fanciful superstition that pops into a mariner's head.", new List<IncidentEffect>
			{
				CampaignIncidentEffects.TraitChange(DefaultTraits.Honor, 100)
			}, null, null);
			incident4.AddOption("{=*}Flog the offender's mates for spreading discord, telling them that the one they should fear is not the wind-spirits but their captain.", new List<IncidentEffect>
			{
				CampaignIncidentEffects.RenownChange(25f),
				CampaignIncidentEffects.TraitChange(DefaultTraits.Mercy, -100)
			}, null, null);
			Incident incident5 = this.RegisterIncident("naval_incident_seasick_landlubbers", "{=*}Seasick landlubbers", "{=*}You set sail on an unusually choppy sea. One of your {TROOP_TYPE} is hit hard by lubber's sickness. The normally high-spirited youth already resembles a corpse, and even your veterans, who normally consider watching landsmen puke their guts out to be one of the perks of the trade, utter compassionate-sounding grunts as they climb over him.", "LeavingPort", "LifeAtSea", CampaignTime.Days(60f), delegate(TextObject description)
			{
				CharacterObject characterObject = NavalIncidentsCampaignBehaviour.<InitializeIncidents>g__GetSeasickLandlubber|18_6();
				if (characterObject == null)
				{
					return false;
				}
				description.SetTextVariable("TROOP_TYPE", characterObject.Name);
				return true;
			});
			incident5.AddOption("{=*}No one ever died of sea-sickness, however much they might want their misery to end. It's right and fit that green crewmembers learn that the sea is a harsh mistress with no tolerance for weakness.", new List<IncidentEffect>
			{
				CampaignIncidentEffects.TraitChange(DefaultTraits.Valor, 100),
				CampaignIncidentEffects.TraitChange(DefaultTraits.Mercy, -100)
			}, null, null);
			incident5.AddOption("{=*}Steer into the waves a bit to reduce the roll, even though you'll need to tack back a bit to return to your course.", new List<IncidentEffect>
			{
				CampaignIncidentEffects.TraitChange(DefaultTraits.Mercy, 100),
				CampaignIncidentEffects.DisorganizeParty()
			}, null, null);
			Incident incident6 = this.RegisterIncident("naval_incident_drunken_sailor", "{=*}Drunken sailor", "{=*}Your crew members sometimes set sail still reeling from their last night in port, and usually their watch-mates cover for their mistakes. When it's the rowing master who's had too much to sleep off properly, however, there's no concealing it. An hour's worth of offbeat time-calling, interspersed by retching, results in {PLAYER_SHIP_NAME} breaking three oars before he passes out. What shall you do with him?", "LeavingPort", "HarborWaterfront", CampaignTime.Days(60f), delegate(TextObject description)
			{
				if (!NavalIncidentsCampaignBehaviour.<InitializeIncidents>g__HasLargeGalley|18_8())
				{
					return false;
				}
				description.SetTextVariable("PLAYER_SHIP_NAME", NavalIncidentsCampaignBehaviour.GetPlayerShipName());
				return true;
			});
			incident6.AddOption("{=*}Encourage his mates to inflict one of the traditional humiliations for drunken sailors: shaving his belly with a rusty razor, or leaving him to soak in the bilge.", new List<IncidentEffect>
			{
				CampaignIncidentEffects.TraitChange(DefaultTraits.Generosity, 100),
				CampaignIncidentEffects.MoraleChange(10f)
			}, null, null);
			string text3 = "{=*}Give him a punishment that carries a real risk of death - dragging him beneath the keel from starboard to port -- knowing that this will motivate your crew to be less tolerant of negligence.";
			List<IncidentEffect> list3 = new List<IncidentEffect>();
			list3.Add(CampaignIncidentEffects.TraitChange(DefaultTraits.Calculating, 100));
			list3.Add(CampaignIncidentEffects.TraitChange(DefaultTraits.Mercy, -100));
			list3.Add(CampaignIncidentEffects.PartyExperienceChance(200));
			list3.Add(CampaignIncidentEffects.KillTroopsRandomly((TroopRosterElement x) => !x.Character.IsHero, () => 1, false).WithChance(0.4f));
			incident6.AddOption(text3, list3, null, null);
			Incident incident7 = this.RegisterIncident("naval_incident_scurvy", "{=*}Scurvy", "{=*}Your surgeon {SURGEON.NAME} informs you that some wounded crewmembers are not healing properly, and their gums are an unhealthy color. This is a common sailor's malady, especially on longer voyages. {?SURGEON.GENDER}She{?}He{\\?} believes that {?SURGEON.GENDER}she{?}he{\\?} can treat this with some rhubarb and kale growing along the shore, though it might be hard to get your crew to eat the strong-tasting plants, which some suspect to be poison.", "LeavingEncounterAtSea", "LifeAtSea", CampaignTime.Days(60f), delegate(TextObject description)
			{
				if (Campaign.Current.MapSceneWrapper.GetFaceTerrainType(MobileParty.MainParty.CurrentNavigationFace) != TerrainType.CoastalSea)
				{
					return false;
				}
				if (MobileParty.MainParty.Ships.Count < 2)
				{
					return false;
				}
				if (MobileParty.MainParty.EffectiveSurgeon == null || MobileParty.MainParty.EffectiveSurgeon == Hero.MainHero)
				{
					return false;
				}
				description.SetCharacterProperties("SURGEON", MobileParty.MainParty.EffectiveSurgeon.CharacterObject, false);
				return true;
			});
			incident7.AddOption("{=*}Harvest the herb and tell your crew the plain truth: you think this treatment will work, but aren't sure, and each can make the choice and bear the consequences.", new List<IncidentEffect>
			{
				CampaignIncidentEffects.TraitChange(DefaultTraits.Honor, 100),
				CampaignIncidentEffects.WoundTroopsRandomlyWithChanceOfDeath(0.1f, 0.05f)
			}, null, null);
			incident7.AddOption("{=*}Tell the crew that these herbs are well-known with many fine virility-restoring properties, and that the ladies of their next port of call will thank them if they consume it.", new List<IncidentEffect>
			{
				CampaignIncidentEffects.TraitChange(DefaultTraits.Calculating, 100),
				CampaignIncidentEffects.TraitChange(DefaultTraits.Honor, -100),
				CampaignIncidentEffects.WoundTroopsRandomlyWithChanceOfDeath(0.1f, 0.05f)
			}, null, null);
			string text4 = "{=*}Mix the herbs with wine, as your men will never turn down a drink. {SURGEON.NAME} doesn't know if the alcohol will weaken the herbs' properties, but as a physician and scholar {?SURGEON.GENDER}she{?}he{\\?} is always ready to experiment.";
			List<IncidentEffect> list4 = new List<IncidentEffect>();
			list4.Add(CampaignIncidentEffects.TraitChange(DefaultTraits.Calculating, 100));
			list4.Add(CampaignIncidentEffects.WoundTroopsRandomlyWithChanceOfDeath(0.15f, 0.05f));
			incident7.AddOption(text4, list4, delegate(TextObject text)
			{
				text.SetCharacterProperties("SURGEON", MobileParty.MainParty.EffectiveSurgeon.CharacterObject, false);
				return true;
			}, null);
			incident7.AddOption("{=*}Press on without stopping to harvest any herbs. Men can always be replaced. Time cannot.", new List<IncidentEffect>
			{
				CampaignIncidentEffects.WoundTroopsRandomlyWithChanceOfDeath(0.25f, 0.1f),
				CampaignIncidentEffects.SkillChange(DefaultSkills.Medicine, 100f)
			}, null, null);
			Incident incident8 = this.RegisterIncident("naval_incident_tricksters_harbor", "{=*}Tricksters' Harbor", "{=*}When you sailed into {PORT_NAME} you noted small flags sticking out of the water. These marked the harbor's infamous shoals, which shift with every storm. Sailing out, however, the flags are missing. Some fishermen pull up alongside you. It would be a great pity if {PLAYER_SHIP_NAME} were to run aground and damage its timbers, they say. But, they know these waters well and could pilot you to safety, for a fee.", "LeavingPort", "HarborWaterfront", CampaignTime.Days(60f), delegate(TextObject description)
			{
				if (Clan.PlayerClan.Tier < 2)
				{
					return false;
				}
				description.SetTextVariable("PORT_NAME", MobileParty.MainParty.LastVisitedSettlement.Name);
				description.SetTextVariable("PLAYER_SHIP_NAME", NavalIncidentsCampaignBehaviour.GetPlayerShipName());
				return true;
			});
			string text5 = "{=*}Villainy must be punished, not rewarded. You seize one of the fishermen and swordpoint and force him to guide you past the reefs, even though his colleagues will no doubt spin a story of your wickedness afterwards.";
			List<IncidentEffect> list5 = new List<IncidentEffect>();
			list5.Add(CampaignIncidentEffects.TraitChange(DefaultTraits.Honor, 100));
			list5.Add(CampaignIncidentEffects.SettlementRelationChange(() => MobileParty.MainParty.LastVisitedSettlement, -10, null));
			incident8.AddOption(text5, list5, null, null);
			string text6 = "{=*}You see this not as a danger but an opportunity for your crew to practice their skills. You command {PLAYER_SHIP_NAME} to creep ahead, watching where the locals go, casting the lead at every opportunity to judge depth and find a channel.";
			List<IncidentEffect> list6 = new List<IncidentEffect>();
			list6.Add(CampaignIncidentEffects.TraitChange(DefaultTraits.Valor, -100));
			list6.Add(CampaignIncidentEffects.PartyExperienceChance(100));
			list6.Add(CampaignIncidentEffects.DisorganizeParty());
			incident8.AddOption(text6, list6, delegate(TextObject text)
			{
				text.SetTextVariable("PLAYER_SHIP_NAME", NavalIncidentsCampaignBehaviour.GetPlayerShipName());
				return true;
			}, null);
			string text7 = "{=*}Hire a fisherman to pilot you. Tell him that you respect a man who knows his business, even if that man be a rogue, but he must share his knowledge of the local shoals with you.";
			List<IncidentEffect> list7 = new List<IncidentEffect>();
			list7.Add(CampaignIncidentEffects.TraitChange(DefaultTraits.Calculating, 100));
			list7.Add(CampaignIncidentEffects.TraitChange(DefaultTraits.Honor, -50));
			list7.Add(CampaignIncidentEffects.SkillChange(NavalSkills.Shipmaster, 200f));
			list7.Add(CampaignIncidentEffects.GoldChange(() => -500));
			incident8.AddOption(text7, list7, null, null);
			incident8.AddOption("{=*}Wait for the high tide, when the current runs against you but the shoals will be well-covered.", new List<IncidentEffect>
			{
				CampaignIncidentEffects.TraitChange(DefaultTraits.Valor, -100),
				CampaignIncidentEffects.MoraleChange(-10f),
				CampaignIncidentEffects.DisorganizeParty()
			}, null, null);
			Incident incident9 = this.RegisterIncident("naval_incident_collision_in_fog", "{=*}Collision in the fog", "{=*}A thick white fog blankets the harbor as you set sail. You proceed with regular blasts of the horn, as custom requires, but this doesn't stop a small coastal trader from careening out of the gloom and crashing into {PLAYER_SHIP_NAME}. A falling spar hits one of your {TROOP.NAME} on the head. {?TROOP.GENDER}She'll{?}He'll{\\?} live, but might not recover all his wits.", "LeavingPort", "HarborWaterfront", CampaignTime.Days(60f), delegate(TextObject description)
			{
				if (Clan.PlayerClan.Tier < 2 || NavalIncidentsCampaignBehaviour.<>c.<>9.<InitializeIncidents>g__GetInjuredCrew|18_19() == null)
				{
					return false;
				}
				description.SetTextVariable("PLAYER_SHIP_NAME", NavalIncidentsCampaignBehaviour.GetPlayerShipName());
				description.SetCharacterProperties("TROOP", NavalIncidentsCampaignBehaviour.<>c.<>9.<InitializeIncidents>g__GetInjuredCrew|18_19(), false);
				return true;
			});
			string text8 = "{=*}{TROOP.NAME} don't need a full complement of wits in their line of work, and the fog has cost you enough time already. Curse the trader's crew for the motherless lubbers that they are, and push on to the open sea.";
			List<IncidentEffect> list8 = new List<IncidentEffect>();
			list8.Add(CampaignIncidentEffects.TraitChange(DefaultTraits.Generosity, -100));
			list8.Add(CampaignIncidentEffects.WoundTroop(new Func<CharacterObject>(NavalIncidentsCampaignBehaviour.<>c.<>9.<InitializeIncidents>g__GetInjuredCrew|18_19), 1));
			incident9.AddOption(text8, list8, delegate(TextObject text)
			{
				text.SetCharacterProperties("TROOP", NavalIncidentsCampaignBehaviour.<>c.<>9.<InitializeIncidents>g__GetInjuredCrew|18_19(), false);
				return true;
			}, null);
			incident9.AddOption("{=*}File a complaint with the harbormaster as the law demands, even though you'll lose your favorable tide and have to sail with the flood.", new List<IncidentEffect>
			{
				CampaignIncidentEffects.TraitChange(DefaultTraits.Honor, 100),
				CampaignIncidentEffects.WoundTroop(new Func<CharacterObject>(NavalIncidentsCampaignBehaviour.<>c.<>9.<InitializeIncidents>g__GetInjuredCrew|18_19), 1),
				CampaignIncidentEffects.DisorganizeParty()
			}, null, null);
			string text9 = "{=*}No one can stop you from taking fair compensation right here, right now. Have your men lift everything from the trader that isn't nailed down.";
			List<IncidentEffect> list9 = new List<IncidentEffect>();
			list9.Add(CampaignIncidentEffects.ChangeItemAmount(() => DefaultItems.Grain, () => 2));
			list9.Add(CampaignIncidentEffects.SettlementRelationChange(() => MobileParty.MainParty.LastVisitedSettlement, -10, (Hero notable) => notable.IsMerchant));
			list9.Add(CampaignIncidentEffects.WoundTroop(new Func<CharacterObject>(NavalIncidentsCampaignBehaviour.<>c.<>9.<InitializeIncidents>g__GetInjuredCrew|18_19), 1));
			list9.Add(CampaignIncidentEffects.MoraleChange(10f));
			incident9.AddOption(text9, list9, null, null);
			string text10 = "{=*}Take the trader's cargo, and give its captain a knock on the head to match that received by your {TROOP.NAME}.";
			List<IncidentEffect> list10 = new List<IncidentEffect>();
			list10.Add(CampaignIncidentEffects.WoundTroop(new Func<CharacterObject>(NavalIncidentsCampaignBehaviour.<>c.<>9.<InitializeIncidents>g__GetInjuredCrew|18_19), 1));
			list10.Add(CampaignIncidentEffects.MoraleChange(20f));
			list10.Add(CampaignIncidentEffects.ChangeItemAmount(() => DefaultItems.Grain, () => 2));
			list10.Add(CampaignIncidentEffects.TraitChange(DefaultTraits.Valor, 100));
			list10.Add(CampaignIncidentEffects.TraitChange(DefaultTraits.Calculating, -200));
			list10.Add(CampaignIncidentEffects.SettlementRelationChange(() => MobileParty.MainParty.LastVisitedSettlement, -10, null));
			incident9.AddOption(text10, list10, delegate(TextObject text)
			{
				text.SetCharacterProperties("TROOP", NavalIncidentsCampaignBehaviour.<>c.<>9.<InitializeIncidents>g__GetInjuredCrew|18_19(), false);
				return true;
			}, null);
			Incident incident10 = this.RegisterIncident("naval_incident_sea_snakes", "{=*}Risky catch - Sea-snakes", "{=*}It's a calm, warm day, when shouts of excitement draw you to the prow. The sea is alive with snakes wriggling in the water. Many of your hands have seen these creatures, but never in such numbers. Some say that they make a fine stew and their bright turquoise and orange skin can be made into pouches. Despite a deadly bite, they are said to be docile enough for swimmers to harvest. Others have their doubts.", "LeavingEncounterAtSea", "NauticalHazard", CampaignTime.Days(60f), (TextObject description) => MobileParty.MainParty.IsActive && MobileParty.MainParty.Ships.Count > 0 && MobileParty.MainParty.GetPosition2D.y < 400f);
			Incident incident11 = incident10;
			string text11 = "{=*}Allow your more headstrong men to dive into the waters to try to grab the serpents by the neck, though caution them that you can do nothing to save them if they are bitten.";
			List<IncidentEffect> list11 = new List<IncidentEffect>();
			List<IncidentEffect> list12 = list11;
			IncidentEffect effectOne = CampaignIncidentEffects.MoraleChange(10f);
			IncidentEffect[] array = new IncidentEffect[2];
			array[0] = CampaignIncidentEffects.KillTroopsRandomly((TroopRosterElement x) => !x.Character.IsHero, () => 1, false);
			array[1] = CampaignIncidentEffects.MoraleChange(-10f);
			list12.Add(CampaignIncidentEffects.Select(effectOne, CampaignIncidentEffects.Group(array), 0.8f));
			incident11.AddOption(text11, list11, null, null);
			incident10.AddOption("{=*}Cast out nets to try to trap the serpents, though your ships are not really designed for this purpose and it will be tedious work.", new List<IncidentEffect>
			{
				CampaignIncidentEffects.MoraleChange(5f),
				CampaignIncidentEffects.DisorganizeParty()
			}, null, null);
			incident10.AddOption("{=*}Admire the beasts, but leave them alone.", new List<IncidentEffect>(), null, null);
			Incident incident12 = this.RegisterIncident("naval_incident_gale_from_desert", "{=*}Gale from the desert", "{=*}The mariners of the Kannic coast call it the Janaiz, the funeral wind, and it is said to carry the souls of sailors who died inland in the Nahhasa to their home far out at sea. It fills the sky with desert dust, giving everything an unearthly bronze hue. Its power can also be harnessed by a captain who is willing to risk falling spars, or men blown off the rigging.", "LeavingEncounterAtSea", "NauticalHazard", CampaignTime.Days(60f), delegate(TextObject description)
			{
				if (!MobileParty.MainParty.IsActive || MobileParty.MainParty.Ships.Count == 0)
				{
					return false;
				}
				Vec2 windForPosition = Campaign.Current.Models.MapWeatherModel.GetWindForPosition(MobileParty.MainParty.Position);
				return windForPosition.y > 0f && MathF.Abs(windForPosition.y) > MathF.Abs(windForPosition.x);
			});
			incident12.AddOption("{=*}Cut sails, lest a powerful gust damage your masts and spars, or sweep a sailor into the sea.", new List<IncidentEffect>
			{
				CampaignIncidentEffects.TraitChange(DefaultTraits.Valor, -100)
			}, null, null);
			string text12 = "{=*}Catch the wind, run out the knotted log-line, turn the sand-glass, and see what kind of speed you can reach.";
			list11 = new List<IncidentEffect>();
			list11.Add(CampaignIncidentEffects.TraitChange(DefaultTraits.Valor, 100));
			list11.Add(CampaignIncidentEffects.SkillChange(NavalSkills.Shipmaster, 200f));
			list11.Add(CampaignIncidentEffects.MoraleChange(5f));
			List<IncidentEffect> list13 = list11;
			IncidentEffect[] array2 = new IncidentEffect[2];
			array2[0] = CampaignIncidentEffects.KillTroopsRandomly((TroopRosterElement x) => !x.Character.IsHero, () => 2, false);
			array2[1] = NavalIncidentEffects.FlagShipHitPointsChange(-0.1f);
			list13.Add(CampaignIncidentEffects.Group(array2).WithChance(0.2f));
			incident12.AddOption(text12, list11, null, null);
			Incident incident13 = this.RegisterIncident("naval_incident_whaling_opportunity", "{=*}Whaling opportunity", "{=*}Your lookout cries out from the mast: there's a whale, three bowshots off your bow, and it's just sitting in the water. Usually you'd never get close to a whale in anything larger than a small boat, but this beast looks tired or sick, and {PLAYER_SHIP_NAME} might be just small enough to approach without alarming it. The fresh meat would be welcomed by your crew, andthe oil should fetch a fine price.", "LeavingEncounterAtSea", "NauticalHazard", CampaignTime.Days(60f), delegate(TextObject description)
			{
				if (!MobileParty.MainParty.Ships.Any((Ship x) => x.ShipHull.Type == ShipHull.ShipType.Light))
				{
					return false;
				}
				if (NavalIncidentsCampaignBehaviour.<>c.<>9.<InitializeIncidents>g__GetShipWithBallista|18_36() == null)
				{
					return false;
				}
				description.SetTextVariable("PLAYER_SHIP_NAME", NavalIncidentsCampaignBehaviour.GetPlayerShipName());
				return true;
			});
			Incident incident14 = incident13;
			string text13 = "{=*}Have your crew fashion makeshift harpoons and creep close under oar. Most likely the beast is not too strong enough to pull you under if it dives, and if it does, you can cut the ropes.";
			list11 = new List<IncidentEffect>();
			List<IncidentEffect> list14 = list11;
			ValueTuple<IncidentEffect, float>[] array3 = new ValueTuple<IncidentEffect, float>[3];
			int num = 0;
			IncidentEffect[] array4 = new IncidentEffect[3];
			array4[0] = CampaignIncidentEffects.MoraleChange(10f);
			array4[1] = CampaignIncidentEffects.ChangeItemAmount(new Func<ItemObject>(NavalIncidentsCampaignBehaviour.<>c.<>9.<InitializeIncidents>g__GetMeat|18_37), () => 3);
			array4[2] = CampaignIncidentEffects.ChangeItemAmount(new Func<ItemObject>(NavalIncidentsCampaignBehaviour.<>c.<>9.<InitializeIncidents>g__GetWhaleOil|18_38), () => 3);
			array3[num] = new ValueTuple<IncidentEffect, float>(CampaignIncidentEffects.Group(array4), 0.6f);
			array3[1] = new ValueTuple<IncidentEffect, float>(CampaignIncidentEffects.DisorganizeParty(), 0.35f);
			array3[2] = new ValueTuple<IncidentEffect, float>(CampaignIncidentEffects.KillTroopsRandomly((TroopRosterElement x) => !x.Character.IsHero, () => 2, false), 0.05f);
			list14.Add(CampaignIncidentEffects.Select(array3));
			incident14.AddOption(text13, list11, null, null);
			Incident incident15 = incident13;
			string text14 = "{=*}{BALLISTA_SHIP_NAME} has a ballista. None of your crew has fired the weapon with a line attached, and you can think of a half-dozen things that might go wrong, but your crew is eager to try.";
			list11 = new List<IncidentEffect>();
			List<IncidentEffect> list15 = list11;
			ValueTuple<IncidentEffect, float>[] array5 = new ValueTuple<IncidentEffect, float>[3];
			int num2 = 0;
			IncidentEffect[] array6 = new IncidentEffect[3];
			array6[0] = CampaignIncidentEffects.MoraleChange(10f);
			array6[1] = CampaignIncidentEffects.ChangeItemAmount(new Func<ItemObject>(NavalIncidentsCampaignBehaviour.<>c.<>9.<InitializeIncidents>g__GetMeat|18_37), () => 10);
			array6[2] = CampaignIncidentEffects.ChangeItemAmount(new Func<ItemObject>(NavalIncidentsCampaignBehaviour.<>c.<>9.<InitializeIncidents>g__GetWhaleOil|18_38), () => 3);
			array5[num2] = new ValueTuple<IncidentEffect, float>(CampaignIncidentEffects.Group(array6), 0.7f);
			array5[1] = new ValueTuple<IncidentEffect, float>(CampaignIncidentEffects.DisorganizeParty(), 0.25f);
			array5[2] = new ValueTuple<IncidentEffect, float>(NavalIncidentEffects.DestroyShipSiegeEngine(new Func<Ship>(NavalIncidentsCampaignBehaviour.<>c.<>9.<InitializeIncidents>g__GetShipWithBallista|18_36)), 0.05f);
			list15.Add(CampaignIncidentEffects.Select(array5));
			incident15.AddOption(text14, list11, delegate(TextObject text)
			{
				text.SetTextVariable("BALLISTA_SHIP_NAME", NavalIncidentsCampaignBehaviour.<>c.<>9.<InitializeIncidents>g__GetShipWithBallista|18_36().Name);
				return true;
			}, null);
			incident13.AddOption("{=*}Let the whale be.", new List<IncidentEffect>(), null, null);
			Incident incident16 = this.RegisterIncident("naval_incident_smugglers_deal", "{=*}Make a deal with smugglers", "{=*}The night is unusually dark as you set sail from {PORT_NAME}, with clouds covering the stars. As you glide along, you come up suddenly on a coastal trader anchored in a small cove. You hear a cry, then some splashes, and you surmise that its crew are swimming ashore and scattering. They must be smugglers, and presumably they thought your vessels belonged to the lord of the town.", "LeavingPort", "HarborWaterfront", CampaignTime.Days(60f), delegate(TextObject description)
			{
				if (Clan.PlayerClan.Tier < 2 || NavalIncidentsCampaignBehaviour.<>c.<>9.<InitializeIncidents>g__GetWine|18_49() == null)
				{
					return false;
				}
				description.SetTextVariable("PORT_NAME", MobileParty.MainParty.LastVisitedSettlement.Name);
				return true;
			});
			string text15 = "{=*}You stop, and find a number of casks of wine already unloaded on the beach. You bring them aboard, broaching one to drink a toast to the smugglers' carelessness and your good fortune.";
			List<IncidentEffect> list16 = new List<IncidentEffect>();
			list16.Add(CampaignIncidentEffects.ChangeItemAmount(new Func<ItemObject>(NavalIncidentsCampaignBehaviour.<>c.<>9.<InitializeIncidents>g__GetWine|18_49), () => 3));
			list16.Add(CampaignIncidentEffects.MoraleChange(10f));
			list16.Add(CampaignIncidentEffects.TraitChange(DefaultTraits.Honor, -300));
			incident16.AddOption(text15, list16, null, null);
			incident16.AddOption("{=*}Smugglers are lampreys on the body of honest commerce, who let other men pay to maintain the ports and markets they enjoy. You sail back to harbor and inform the authorities.", new List<IncidentEffect>
			{
				CampaignIncidentEffects.TraitChange(DefaultTraits.Honor, 100),
				CampaignIncidentEffects.DisorganizeParty()
			}, null, null);
			incident16.AddOption("{=*}Smugglers strike a blow against the grasping lords and guilds who demand shares of other men's work. You call them back so you can have a quick drink and a chat about the best ways to get in and out of harbors undetected.", new List<IncidentEffect>
			{
				CampaignIncidentEffects.TraitChange(DefaultTraits.Calculating, 100),
				CampaignIncidentEffects.TraitChange(DefaultTraits.Honor, -50),
				CampaignIncidentEffects.SkillChange(NavalSkills.Shipmaster, 100f)
			}, null, null);
			incident16.AddOption("{=*}This is none of your business, and you at any rate are pressed for time.", new List<IncidentEffect>(), null, null);
			Incident incident17 = this.RegisterIncident("naval_incident_discordancy", "{=*}Discordancy", "{=*}Usually, a bit of music on ship makes the work go faster, but lately you've found it's brought more quarrels than harmony. The {CULTURE1} say the {CULTURE2} songs are gloomy and undanceable, while {CULTURE2} says the pipes of the {CULTURE1} sound like goats bleating. The night's watch complains about the thumping and stomping when they try to sleep.", "LeavingEncounterAtSea", "LifeAtSea", CampaignTime.Days(60f), delegate(TextObject description)
			{
				ValueTuple<CultureObject, CultureObject> valueTuple = NavalIncidentsCampaignBehaviour.<InitializeIncidents>g__GetFirstTwoCrewCultures|18_52();
				if (MobileParty.MainParty.MemberRoster.TotalManCount < 40 || valueTuple.Item1 == null || valueTuple.Item2 == null)
				{
					return false;
				}
				description.SetTextVariable("CULTURE1", valueTuple.Item1.Name);
				description.SetTextVariable("CULTURE2", valueTuple.Item2.Name);
				return true;
			});
			incident17.AddOption("{=*}This is a chance to reinforce your authority. You are the captain, and you shall call the tune.", new List<IncidentEffect>
			{
				CampaignIncidentEffects.SkillChange(DefaultSkills.Leadership, 50f),
				CampaignIncidentEffects.MoraleChange(10f),
				CampaignIncidentEffects.TraitChange(DefaultTraits.Generosity, 50)
			}, null, null);
			incident17.AddOption("{=*}If the crew cannot agree, let them work in silence until they do.", new List<IncidentEffect>
			{
				CampaignIncidentEffects.TraitChange(DefaultTraits.Calculating, 100),
				CampaignIncidentEffects.TraitChange(DefaultTraits.Generosity, 100)
			}, null, null);
			string text16 = "{=*}The crew shall draw lots choosing which songs shall be played, if any. This won't stop the arguments, but at least you won't have to think about it.";
			List<IncidentEffect> list17 = new List<IncidentEffect>();
			list17.Add(CampaignIncidentEffects.TraitChange(DefaultTraits.Calculating, 50));
			list17.Add(CampaignIncidentEffects.MoraleChange(-5f));
			list17.Add(CampaignIncidentEffects.WoundTroopsRandomly((TroopRosterElement x) => !x.Character.IsHero, () => 1, false).WithChance(0.5f));
			incident17.AddOption(text16, list17, null, null);
			Incident incident18 = this.RegisterIncident("naval_incident_tuna_corraling", "{=*}Tuna corraling", "{=*}Cruising the Biscan coast, your lookout sights a cluster of boats in the open water. You are upon them before they can escape. They must be subjects of your enemy {KINGDOM}. The water is red with blood and their boats are piled high with tuna the size of cattle. They had been fishing in the traditional Biscan way, corraling the migrating fish into nets, then diving into their midst, knife in hand, to finish them off.", "LeavingEncounterAtSea", "HarborWaterfront", CampaignTime.Days(60f), delegate(TextObject description)
			{
				if (Clan.PlayerClan.Tier < 4)
				{
					return false;
				}
				Settlement settlement = SettlementHelper.FindNearestSettlementToMobileParty(MobileParty.MainParty, MobileParty.NavigationType.All, (Settlement x) => x.IsFortification && x.HasPort);
				if (settlement == null || settlement.Culture == null || settlement.Culture.StringId != "vlandia")
				{
					return false;
				}
				Kingdom kingdom = FactionHelper.GetEnemyKingdoms(Clan.PlayerClan.MapFaction).FirstOrDefault<Kingdom>();
				if (kingdom == null)
				{
					return false;
				}
				description.SetTextVariable("KINGDOM", kingdom.Name);
				return true;
			});
			string text17 = "{=*}As enemies their property is a lawful prize. Let them know that they must hand over their catch, or their blood with mingle with that of the fishes.";
			List<IncidentEffect> list18 = new List<IncidentEffect>();
			list18.Add(CampaignIncidentEffects.ChangeItemAmount(new Func<ItemObject>(NavalIncidentsCampaignBehaviour.<>c.<>9.<InitializeIncidents>g__GetFish|18_56), () => 3));
			list18.Add(CampaignIncidentEffects.GoldChange(() => 100));
			incident18.AddOption(text17, list18, null, null);
			string text18 = "{=*}It takes skill to hunt tuna this way, and there is a bond between veteran sailors that eclipses the petty quarrels of kingdoms. You buy a portion of their catch, while your crew discusses with them the finer points of lashing boats and laying nets in a tossing sea.";
			List<IncidentEffect> list19 = new List<IncidentEffect>();
			list19.Add(CampaignIncidentEffects.TraitChange(DefaultTraits.Mercy, 100));
			list19.Add(CampaignIncidentEffects.GoldChange(() => -100));
			list19.Add(CampaignIncidentEffects.ChangeItemAmount(new Func<ItemObject>(NavalIncidentsCampaignBehaviour.<>c.<>9.<InitializeIncidents>g__GetFish|18_56), () => 2));
			list19.Add(CampaignIncidentEffects.PartyExperienceChance(50));
			incident18.AddOption(text18, list19, null, null);
			Incident incident19 = this.RegisterIncident("naval_incident_on_deck_entertainments", "{=*}On-deck entertainments", "{=*}While at sea, a ship's crew has relatively few amusements. Gambling is one of them. Recently, though, you have noticed that it has become your men's obsession. In every corner of the ship you can see men who are not on duty (and sometimes a few who are) rattling dice, sometimes with a month's pay hanging on a single throw.", "LeavingEncounterAtSea", "LifeAtSea", CampaignTime.Days(60f), (TextObject description) => MobileParty.MainParty.Ships.Count >= 2);
			incident19.AddOption("{=*}You decree that gambling shall be banned, as it can spark fights and undermine the crew's sense of fellowship.", new List<IncidentEffect>
			{
				CampaignIncidentEffects.TraitChange(DefaultTraits.Calculating, 100),
				CampaignIncidentEffects.TraitChange(DefaultTraits.Generosity, -200),
				CampaignIncidentEffects.MoraleChange(-5f)
			}, null, null);
			string text19 = "{=*}Let the crew have their fun. A quarrel or two will keep them in good trim for the next battle.";
			List<IncidentEffect> list20 = new List<IncidentEffect>();
			list20.Add(CampaignIncidentEffects.TraitChange(DefaultTraits.Valor, 100));
			list20.Add(CampaignIncidentEffects.MoraleChange(5f));
			list20.Add(CampaignIncidentEffects.KillTroopsRandomly((TroopRosterElement x) => !x.Character.IsHero, () => 2, false).WithChance(0.2f));
			incident19.AddOption(text19, list20, null, null);
			incident19.AddOption("{=*}Allow your crew as little idle time as possible, having them drill at arms when not eating, sleeping or working.", new List<IncidentEffect>
			{
				CampaignIncidentEffects.PartyExperienceChance(100),
				CampaignIncidentEffects.MoraleChange(-10f)
			}, null, null);
			Incident incident20 = this.RegisterIncident("naval_incident_pearl_divers", "{=*}Pearl divers", "{=*}As you sail from {PORT_NAME} into the warm coastal waters of the south, you sight a handful of boats gathered around a light-blue streak in the water that seems to be a reef. These appear to be pearl-divers, renowned in these parts for the skill, daring and lung-power that allows them to go down 10 fathoms to the riches of the oyster-beds.", "LeavingPort", "LifeAtSea", CampaignTime.Days(60f), delegate(TextObject description)
			{
				if (Clan.PlayerClan.Tier < 2)
				{
					return false;
				}
				description.SetTextVariable("PORT_NAME", MobileParty.MainParty.LastVisitedSettlement.Name);
				return true;
			});
			string text20 = "{=*}Stop and purchase some pearls as gifts for your companions and kin.";
			List<IncidentEffect> list21 = new List<IncidentEffect>();
			list21.Add(CampaignIncidentEffects.GoldChange(() => -500));
			list21.Add(CampaignIncidentEffects.SkillChange(DefaultSkills.Trade, 200f));
			incident20.AddOption(text20, list21, null, null);
			string text21 = "{=*}Men such as these will make fine sailors. Offer any volunteers a bounty to join up, and encourage them to share their expertise with your crew.";
			List<IncidentEffect> list22 = new List<IncidentEffect>();
			list22.Add(CampaignIncidentEffects.GoldChange(() => -300));
			list22.Add(CampaignIncidentEffects.ChangeTroopAmount(new Func<CharacterObject>(NavalIncidentsCampaignBehaviour.<>c.<>9.<InitializeIncidents>g__GetSeamanTroop|18_66), 2));
			list22.Add(CampaignIncidentEffects.PartyExperienceChance(100));
			incident20.AddOption(text21, list22, null, null);
			string text22 = "{=*}You may not be at war with {KINGDOM}, but looting opportunities such as this do not come around every day. Take the pearls by force.";
			List<IncidentEffect> list23 = new List<IncidentEffect>();
			list23.Add(CampaignIncidentEffects.TraitChange(DefaultTraits.Mercy, -100));
			list23.Add(CampaignIncidentEffects.GoldChange(() => 1000));
			list23.Add(CampaignIncidentEffects.SkillChange(DefaultSkills.Roguery, 100f));
			incident20.AddOption(text22, list23, delegate(TextObject text)
			{
				Kingdom kingdom = MobileParty.MainParty.LastVisitedSettlement.OwnerClan.Kingdom;
				if (Clan.PlayerClan.MapFaction.IsAtWarWith(kingdom))
				{
					return false;
				}
				text.SetTextVariable("KINGDOM", kingdom.Name);
				return true;
			}, null);
			incident20.AddOption("{=*}Hoist sails and press on.", new List<IncidentEffect>(), null, null);
			Incident incident21 = this.RegisterIncident("naval_incident_stowaways", "{=*}Stowaways", "{=*}Soon after you sail from {PORT_NAME}, you hear a commotion in your hold. You go belowdecks to find that your crew has caught a stowaway. The hapless-looking young man was found huddled beneath some extra sailcloth. He claims that he was a carpenter's apprentice, and he boarded your ship to escape an abusive master back in port.", "LeavingPort", "LifeAtSea", CampaignTime.Days(60f), delegate(TextObject description)
			{
				if (Clan.PlayerClan.Tier < 2)
				{
					return false;
				}
				description.SetTextVariable("PORT_NAME", MobileParty.MainParty.LastVisitedSettlement.Name);
				return true;
			});
			incident21.AddOption("{=*}A ship survives on its captain's authority, and any tolerance of wrongdoing corrodes discipline. You throw him overboard, assuming that he can probably swim to shore but, whether he can or not, he is no responsibility of yours.", new List<IncidentEffect>
			{
				CampaignIncidentEffects.TraitChange(DefaultTraits.Mercy, -100),
				CampaignIncidentEffects.SkillChange(DefaultSkills.Leadership, 50f)
			}, null, null);
			incident21.AddOption("{=*}You have mercy on the poor lad, and let him come with you providing he disembarks at the next port.", new List<IncidentEffect>
			{
				CampaignIncidentEffects.TraitChange(DefaultTraits.Mercy, 100),
				CampaignIncidentEffects.MoraleChange(-5f)
			}, null, null);
			incident21.AddOption("{=*}Enlist him. He's an awkward landsman, and your crew won't like covering for his mistakes as he learns the ropes of the profession, but you're quite impressed that he managed to get on deck and into your hold without being detected.", new List<IncidentEffect>
			{
				CampaignIncidentEffects.ChangeTroopAmount(new Func<CharacterObject>(NavalIncidentsCampaignBehaviour.<>c.<>9.<InitializeIncidents>g__GetTownRecruit|18_73), 1),
				CampaignIncidentEffects.MoraleChange(-5f),
				CampaignIncidentEffects.SkillChange(DefaultSkills.Roguery, 100f)
			}, null, null);
			Incident incident22 = this.RegisterIncident("naval_incident_boatswain_bonus", "{=incident_title_captain}Captain", "{=*}Some captains mix readily with their crew, taking an interest in the men's work and the skills needed to do it. Others maintain a lofty reserve, protecting their authority. By now you've spent a great deal of time at sea. What style of command did you take?", "LeavingEncounterAtSea", "LifeAtSea", CampaignTime.Days(60f), delegate(TextObject description)
			{
				if (Clan.PlayerClan.Tier < 4)
				{
					return false;
				}
				description.SetTextVariable("PLAYER_SHIP_NAME", NavalIncidentsCampaignBehaviour.GetPlayerShipName());
				return true;
			});
			string text23 = "{=*}You caulk and scrape planks wih the carpenters, stich canvas with the sailing master, and go aloft with the lookouts. In this way, you learn the ways of {PLAYER_SHIP_NAME} and how to fight with her.";
			List<IncidentEffect> list24 = new List<IncidentEffect>();
			list24.Add(CampaignIncidentEffects.SkillChange(NavalSkills.Boatswain, 100f));
			incident22.AddOption(text23, list24, delegate(TextObject text)
			{
				text.SetTextVariable("PLAYER_SHIP_NAME", NavalIncidentsCampaignBehaviour.GetPlayerShipName());
				return true;
			}, null);
			incident22.AddOption("{=*}A captain who fraternizes undercuts a ship's discipline, becomes suspected of favoritism, and may be mocked for incompetence. You spend your days at sea in the quarterdeck with a dour expression on your face.", new List<IncidentEffect>
			{
				CampaignIncidentEffects.RenownChange(50f),
				CampaignIncidentEffects.MoraleChange(10f)
			}, null, null);
			Incident incident23 = this.RegisterIncident("naval_incident_brackish_water", "{=*}Brackish water", "{=*}Rowers on galleys such as the {PLAYER_SHIP_NAME} drink huge quantities of water during the hotter months of the year. Unfortunately, the harbor of {PORT_NAME} failed to maintain adequate stocks for all the ships coming and going. It seems that your supplier adulterated the fresh water with seawater, as many of the barrels are brackish and undrinkable.", "LeavingPort", "LifeAtSea", CampaignTime.Days(60f), delegate(TextObject description)
			{
				if (Clan.PlayerClan.Tier < 2)
				{
					return false;
				}
				if (Campaign.Current.MapSceneWrapper.GetFaceTerrainType(MobileParty.MainParty.CurrentNavigationFace) != TerrainType.CoastalSea)
				{
					return false;
				}
				description.SetTextVariable("PLAYER_SHIP_NAME", NavalIncidentsCampaignBehaviour.GetPlayerShipName());
				description.SetTextVariable("PORT_NAME", MobileParty.MainParty.LastVisitedSettlement.Name);
				return true;
			});
			incident23.AddOption("{=*}Dump the most brackish barrels and ration out the rest, might have men collapse of heatstroke.", new List<IncidentEffect>
			{
				CampaignIncidentEffects.TraitChange(DefaultTraits.Valor, 100),
				CampaignIncidentEffects.TraitChange(DefaultTraits.Generosity, -100),
				CampaignIncidentEffects.WoundTroopsRandomlyByChance(0.05f)
			}, null, null);
			incident23.AddOption("{=*}Go slowly, making as little use of your oars as possible, until you spot a stream coming to the sea where you can refill your barrels.", new List<IncidentEffect>
			{
				CampaignIncidentEffects.TraitChange(DefaultTraits.Valor, -100),
				CampaignIncidentEffects.TraitChange(DefaultTraits.Generosity, 100),
				CampaignIncidentEffects.DisorganizeParty()
			}, null, null);
			string text24 = "{=*}Return to {PORT_NAME} and demand that your barrels be refilled with whatever fresh water is available. This will take some time and annoy other shipowners, who also need the limited stocks for their voyages.";
			List<IncidentEffect> list25 = new List<IncidentEffect>();
			list25.Add(CampaignIncidentEffects.TraitChange(DefaultTraits.Honor, 100));
			list25.Add(CampaignIncidentEffects.TraitChange(DefaultTraits.Calculating, -200));
			list25.Add(CampaignIncidentEffects.SettlementRelationChange(() => MobileParty.MainParty.LastVisitedSettlement, -10, (Hero notable) => notable.IsMerchant));
			list25.Add(CampaignIncidentEffects.DisorganizeParty());
			incident23.AddOption(text24, list25, delegate(TextObject text)
			{
				text.SetTextVariable("PORT_NAME", MobileParty.MainParty.LastVisitedSettlement.Name);
				return true;
			}, null);
			Incident incident24 = this.RegisterIncident("naval_incident_sailors_tales", "{=*}Sailors' Tales", "{=*}As you prepare to sail from {PORT_NAME}, an elder sailor warns you to keep a wide berth of the headland. Beneath it, he says, there lies a huge lodestone that will suck all the nails out of the ship. It's true that most local shipping does avoid the headland, but you suspect that has more to do with the local winds than any deadly stone.", "LeavingPort", "NauticalHazard", CampaignTime.Days(60f), delegate(TextObject description)
			{
				if (Clan.PlayerClan.Tier < 2)
				{
					return false;
				}
				description.SetTextVariable("PORT_NAME", MobileParty.MainParty.LastVisitedSettlement.Name);
				return true;
			});
			incident24.AddOption("{=*}The sailor knows his duties well, if not the science of navigation. He has been a mentor to the younger crew, and you have no wish to undermine his authority. Nod sagely at the advice, and take the route he suggests.", new List<IncidentEffect>
			{
				CampaignIncidentEffects.TraitChange(DefaultTraits.Generosity, 100),
				CampaignIncidentEffects.TraitChange(DefaultTraits.Valor, -100),
				CampaignIncidentEffects.MoraleChange(5f)
			}, null, null);
			incident24.AddOption("{=*}Now is a chance to demonstrate your superior knowledge of the seas. Steer close to the headland, having your men ready to stand by the oars if the wind fails.", new List<IncidentEffect>
			{
				CampaignIncidentEffects.TraitChange(DefaultTraits.Valor, 100),
				CampaignIncidentEffects.TraitChange(DefaultTraits.Generosity, -200),
				CampaignIncidentEffects.RenownChange(50f)
			}, null, null);
			Incident incident25 = this.RegisterIncident("naval_incident_careless_fire", "{=*}Crew members careless with fire", "{=*}Your crew is taught to be extremely wary of fire on board the ship, and to warm themselves with clay boxes of embers and coals rather than open flames. On this voyage, however, the cold winds of the north have chilled your crew to their bones. You've seen men carrying coals wrapped in cloth, sometimes even taking them aloft into the rigging.", "LeavingEncounterAtSea", "LifeAtSea", CampaignTime.Days(60f), (TextObject description) => MobileParty.MainParty.IsActive && MobileParty.MainParty.Ships.Count > 0 && MobileParty.MainParty.GetPosition2D.y > 600f);
			incident25.AddOption("{=*}In a wooden ship, rigged with hemp, where everything is caulked with pine pitch, it's only a matter of time before a fire starts. Flog the next man you see violating the ship's rules.", new List<IncidentEffect>
			{
				CampaignIncidentEffects.TraitChange(DefaultTraits.Mercy, -100),
				CampaignIncidentEffects.TraitChange(DefaultTraits.Calculating, 100)
			}, null, null);
			Incident incident26 = incident25;
			string text25 = "{=*}Cold can kill too, and you trust that the veteran members of your crew will impress upon the rest how cautious they must be when carrying coals. Turn a blind eye to the violations.";
			list11 = new List<IncidentEffect>();
			list11.Add(CampaignIncidentEffects.TraitChange(DefaultTraits.Mercy, 100));
			list11.Add(CampaignIncidentEffects.TraitChange(DefaultTraits.Generosity, 100));
			List<IncidentEffect> list26 = list11;
			IncidentEffect[] array7 = new IncidentEffect[3];
			array7[0] = CampaignIncidentEffects.KillTroopsRandomly((TroopRosterElement x) => !x.Character.IsHero, () => 2, false);
			array7[1] = CampaignIncidentEffects.WoundTroopsRandomly((TroopRosterElement x) => !x.Character.IsHero, () => 5, false);
			array7[2] = NavalIncidentEffects.FlagShipHitPointsChange(-0.05f);
			list26.Add(CampaignIncidentEffects.Group(array7).WithChance(0.15f));
			incident26.AddOption(text25, list11, null, null);
			Incident incident27 = incident25;
			string text26 = "{=*}Explain to your crew that you understand their plight, but that they must stick to regulations. However, you will reduce the number of men who need to be on deck at any given time.";
			list11 = new List<IncidentEffect>();
			list11.Add(CampaignIncidentEffects.TraitChange(DefaultTraits.Mercy, 100));
			list11.Add(CampaignIncidentEffects.DisorganizeParty());
			List<IncidentEffect> list27 = list11;
			IncidentEffect[] array8 = new IncidentEffect[3];
			array8[0] = CampaignIncidentEffects.KillTroopsRandomly((TroopRosterElement x) => !x.Character.IsHero, () => 2, false);
			array8[1] = CampaignIncidentEffects.WoundTroopsRandomly((TroopRosterElement x) => !x.Character.IsHero, () => 5, false);
			array8[2] = NavalIncidentEffects.FlagShipHitPointsChange(-0.05f);
			list27.Add(CampaignIncidentEffects.Group(array8).WithChance(0.05f));
			incident27.AddOption(text26, list11, null, null);
			Incident incident28 = this.RegisterIncident("naval_incident_navigational_debate", "{=*}Navigational debate", "{=*}Among your other loot from your recent battle, you find a curious brass instrument about the size of a man's hand, with interlocking dials, marked with what appear to be ancient Kannic runes. You've heard of these devices, which match the night sky, the time of day and the time of year to help sailors know where they are.", "LeavingNavalBattle", "HarborWaterfront", CampaignTime.Days(60f), (TextObject description) => Clan.PlayerClan.Tier >= 4);
			incident28.AddOption("{=*}You decide to work out how to use this device to track how far north and south you travel, even though it will take some time and distract you from your other duties as captain.", new List<IncidentEffect>
			{
				CampaignIncidentEffects.SkillChange(NavalSkills.Shipmaster, 100f),
				CampaignIncidentEffects.MoraleChange(-10f),
				CampaignIncidentEffects.DisorganizeParty()
			}, null, null);
			string text27 = "{=*}It's already easy enough for you, as an experienced mariner, to use coastal and offshore landmarks, dead reckoning and the sun to know approximately where you are. Sell the device the next time you put into a port.";
			List<IncidentEffect> list28 = new List<IncidentEffect>();
			list28.Add(CampaignIncidentEffects.GoldChange(() => 300));
			incident28.AddOption(text27, list28, null, null);
			string text28 = "{=*}Pass the device off to a credulous merchant as an enchanted wayfinder that always points a ship home, and name a price to match the tale.";
			List<IncidentEffect> list29 = new List<IncidentEffect>();
			list29.Add(CampaignIncidentEffects.TraitChange(DefaultTraits.Honor, -200));
			list29.Add(CampaignIncidentEffects.GoldChange(() => 500));
			incident28.AddOption(text28, list29, null, null);
			Incident incident29 = this.RegisterIncident("naval_incident_sea_caves", "{=*}Sea-caves", "{=*}Ships sailing from {PORT_NAME} typically pass by several sea-caves in the cliffs. During high tide they are covered, but at low tide the waters recede, and often valuable items that have fallen overboard from passing vessels can be found. The caves are typically picked clean by fishermen as soon as the tides recede, but today they seem not to have come.", "LeavingPort", "HarborWaterfront", CampaignTime.Days(60f), delegate(TextObject description)
			{
				if (Clan.PlayerClan.Tier < 2)
				{
					return false;
				}
				description.SetTextVariable("PORT_NAME", MobileParty.MainParty.LastVisitedSettlement.Name);
				return true;
			});
			string text29 = "{=*}Send swimmers over to look for the choicest items, but leave before any locals arrive to avoid quarrels.";
			List<IncidentEffect> list30 = new List<IncidentEffect>();
			list30.Add(CampaignIncidentEffects.GoldChange(() => 300));
			list30.Add(CampaignIncidentEffects.MoraleChange(10f));
			list30.Add(CampaignIncidentEffects.DisorganizeParty());
			incident29.AddOption(text29, list30, null, null);
			string text30 = "{=*}Anchor near the caves and take the time to pick them clean, keeping away local fishermen as they arrive.";
			List<IncidentEffect> list31 = new List<IncidentEffect>();
			list31.Add(CampaignIncidentEffects.GoldChange(() => 500));
			list31.Add(CampaignIncidentEffects.MoraleChange(15f));
			list31.Add(CampaignIncidentEffects.DisorganizeParty());
			list31.Add(CampaignIncidentEffects.SettlementRelationChange(() => MobileParty.MainParty.LastVisitedSettlement, -10, null));
			incident29.AddOption(text30, list31, null, null);
			incident29.AddOption("{=*}You aren't going to waste time, or risk violating anyone's lawful claims, over a bit of soggy detritus.", new List<IncidentEffect>
			{
				CampaignIncidentEffects.TraitChange(DefaultTraits.Honor, 100)
			}, null, null);
			Incident incident30 = this.RegisterIncident("naval_incident_sudden_squall", "{=*}Sudden Squall", "{=*}The skies are clear, and you are attending to matters belowdecks when you hear frantic shouts above, and the ship suddenly heels. The {PLAYER_SHIP_NAME} was hit by a brief but violent white squall, so called because it was unaccompanied by black warning clouds. These are rare but dangerous, as they catch vessels unprepared. The ship took little damage, but two men who were in the rigging are missing.", "LeavingEncounterAtSea", "NauticalHazard", CampaignTime.Days(60f), delegate(TextObject description)
			{
				if (!MobileParty.MainParty.IsActive || MobileParty.MainParty.Ships.Count == 0 || MobileParty.MainParty.GetPosition2D.y > 600f)
				{
					return false;
				}
				description.SetTextVariable("PLAYER_SHIP_NAME", NavalIncidentsCampaignBehaviour.GetPlayerShipName());
				return true;
			});
			string text31 = "{=*}The men may be alive in the water but you will not risk another such squall while searching for them. Even white squalls can be spotted in time if lookouts are sufficiently alert, and these two clearly were not.";
			List<IncidentEffect> list32 = new List<IncidentEffect>();
			list32.Add(CampaignIncidentEffects.TraitChange(DefaultTraits.Calculating, 100));
			list32.Add(CampaignIncidentEffects.TraitChange(DefaultTraits.Mercy, -200));
			list32.Add(CampaignIncidentEffects.KillTroopsRandomly((TroopRosterElement x) => !x.Character.IsHero, () => 2, false));
			incident30.AddOption(text31, list32, null, null);
			string text32 = "{=*}You will search, but incur no additional risks. You tie everything down and cut sail before doubling back to look for your men.";
			List<IncidentEffect> list33 = new List<IncidentEffect>();
			list33.Add(CampaignIncidentEffects.TraitChange(DefaultTraits.Calculating, 100));
			list33.Add(CampaignIncidentEffects.DisorganizeParty());
			list33.Add(CampaignIncidentEffects.KillTroopsRandomly((TroopRosterElement x) => !x.Character.IsHero, () => 2, false).WithChance(0.5f));
			incident30.AddOption(text32, list33, null, null);
			string text33 = "{=*}Every minute that slips away reduces your men's chance of rescue. You turn about immediately.";
			list11 = new List<IncidentEffect>();
			list11.Add(CampaignIncidentEffects.TraitChange(DefaultTraits.Mercy, 200));
			list11.Add(CampaignIncidentEffects.TraitChange(DefaultTraits.Calculating, -200));
			List<IncidentEffect> list34 = list11;
			IncidentEffect[] array9 = new IncidentEffect[3];
			array9[0] = CampaignIncidentEffects.KillTroopsRandomly((TroopRosterElement x) => !x.Character.IsHero, () => 4, false);
			array9[1] = CampaignIncidentEffects.MoraleChange(-10f);
			array9[2] = NavalIncidentEffects.FlagShipHitPointsChange(-0.05f);
			list34.Add(CampaignIncidentEffects.Group(array9).WithChance(0.25f));
			incident30.AddOption(text33, list11, null, null);
			Incident incident31 = this.RegisterIncident("naval_incident_rival_fishermen", "{=*}Rival fishermen", "{=*}As you sail from {PORT_NAME} you are approached by a delegation of fishermen. Recently, boats visiting the rich banks a few leagues offshore have been harassed by villagers from {VILLAGE_NAME}, who say these are their ancestral waters. The men from {PORT_NAME} concede that {VILLAGE_NAME} was there first, but say it gives them no special claim. They offer you some denars for your help.", "LeavingPort", "HarborWaterfront", CampaignTime.Days(60f), delegate(TextObject description)
			{
				if (Clan.PlayerClan.Tier < 4)
				{
					return false;
				}
				description.SetTextVariable("PORT_NAME", MobileParty.MainParty.LastVisitedSettlement.Name);
				description.SetTextVariable("VILLAGE_NAME", NavalIncidentsCampaignBehaviour.<>c.<>9.<InitializeIncidents>g__GetRivalVillage|18_105().Name);
				return true;
			});
			string text34 = "{=*}There are plenty of fish in the sea, for those willing to work. Let each take what they can. You accept the money, and escort the town's fishermen to their destination to let the village know they have powerful friends.";
			List<IncidentEffect> list35 = new List<IncidentEffect>();
			list35.Add(CampaignIncidentEffects.GoldChange(() => 500));
			list35.Add(CampaignIncidentEffects.TraitChange(DefaultTraits.Calculating, -200));
			list35.Add(CampaignIncidentEffects.SettlementRelationChange(() => MobileParty.MainParty.LastVisitedSettlement, 5, null));
			list35.Add(CampaignIncidentEffects.SettlementRelationChange(new Func<Settlement>(NavalIncidentsCampaignBehaviour.<>c.<>9.<InitializeIncidents>g__GetRivalVillage|18_105), -10, null));
			incident31.AddOption(text34, list35, null, null);
			string text35 = "{=*}Fishing villages such as {VILLAGE_NAME} live and die by the size of the catch, while urban mariners have many options. The villagers were the first to fish the banks, and you ask that the townspeople respect that.";
			List<IncidentEffect> list36 = new List<IncidentEffect>();
			list36.Add(CampaignIncidentEffects.TraitChange(DefaultTraits.Honor, 100));
			list36.Add(CampaignIncidentEffects.SettlementRelationChange(() => MobileParty.MainParty.LastVisitedSettlement, -5, null));
			list36.Add(CampaignIncidentEffects.SettlementRelationChange(new Func<Settlement>(NavalIncidentsCampaignBehaviour.<>c.<>9.<InitializeIncidents>g__GetRivalVillage|18_105), 10, null));
			incident31.AddOption(text35, list36, delegate(TextObject text)
			{
				text.SetTextVariable("VILLAGE_NAME", NavalIncidentsCampaignBehaviour.<>c.<>9.<InitializeIncidents>g__GetRivalVillage|18_105().Name);
				return true;
			}, null);
			incident31.AddOption("{=*}This is a matter for the local magistrates. No doubt there are a half a dozen court cases and decrees mouldering in local archives that have already resolved this.", new List<IncidentEffect>(), null, null);
			Incident incident32 = this.RegisterIncident("naval_incident_gift_of_the_sea", "{=*}Gift of the sea", "{=*}When your lookouts first spotted it, they thought it was a great sea-serpent or whale. A close approach however revealed it to be a majestic cedar log from some coastal forest, perhaps uprooted in a landslide brought by a storm. Such logs are quite valuable, though hauling this one onto your ship will be a challenge.", "LeavingEncounterAtSea", "NauticalHazard", CampaignTime.Days(60f), delegate(TextObject description)
			{
				if (MobileParty.MainParty.IsActive && MobileParty.MainParty.GetPosition2D.y > 500f)
				{
					return MobileParty.MainParty.Ships.Any((Ship x) => x.ShipHull.Type == ShipHull.ShipType.Heavy);
				}
				return false;
			});
			incident32.AddOption("{=*}One of your northerners is a fine carver. Try to get the log onto your ship, so he can craft a figurehead in the form of a deer, inspiring your crew to row more quickly.", new List<IncidentEffect>
			{
				CampaignIncidentEffects.Select(new ValueTuple<IncidentEffect, float>[]
				{
					new ValueTuple<IncidentEffect, float>(NavalIncidentEffects.UnlockFigurehead(DefaultFigureheads.Deer), 0.8f),
					new ValueTuple<IncidentEffect, float>(NavalIncidentEffects.FlagShipHitPointsChange(-0.05f), 0.2f)
				})
			}, null, null);
			incident32.AddOption("{=*}A carpenter from one of the southern ports offers to shape the log into a figurehead of a hawk, which he says will guide your arrows in flight. Try to haul up the log.", new List<IncidentEffect>
			{
				CampaignIncidentEffects.Select(new ValueTuple<IncidentEffect, float>[]
				{
					new ValueTuple<IncidentEffect, float>(NavalIncidentEffects.UnlockFigurehead(DefaultFigureheads.Hawk), 0.8f),
					new ValueTuple<IncidentEffect, float>(NavalIncidentEffects.FlagShipHitPointsChange(-0.05f), 0.2f)
				})
			}, null, null);
			Incident incident33 = incident32;
			string text36 = "{=*}Haul the log on deck, but cut it up for timber to sell in a nearby port.";
			list11 = new List<IncidentEffect>();
			List<IncidentEffect> list37 = list11;
			ValueTuple<IncidentEffect, float>[] array10 = new ValueTuple<IncidentEffect, float>[2];
			array10[0] = new ValueTuple<IncidentEffect, float>(CampaignIncidentEffects.ChangeItemAmount(() => DefaultItems.HardWood, () => 5), 0.8f);
			array10[1] = new ValueTuple<IncidentEffect, float>(NavalIncidentEffects.FlagShipHitPointsChange(-0.05f), 0.2f);
			list37.Add(CampaignIncidentEffects.Select(array10));
			incident33.AddOption(text36, list11, null, null);
			incident32.AddOption("{=*}It will be hard to get such a heavy log on board in a tossing sea, and if it slips it could easily injury or damage.", new List<IncidentEffect>(), null, null);
			Incident incident34 = this.RegisterIncident("naval_incident_medical_stores", "{=*}Medical stores", "{=*}Your surgeon {SURGEON.NAME} gravely informs you that {?SURGEON.GENDER}she{?}he{\\?} suspects a crew member on the {PLAYER_SHIP_NAME} of raiding the medical stores and stealing some of the fortified wine used to clean wounds and the opium to dull pain. You suspect you could find the culprit, although the crew would resent an intrusive investigation.", "LeavingEncounterAtSea", "LifeAtSea", CampaignTime.Days(60f), delegate(TextObject description)
			{
				if (MobileParty.MainParty.EffectiveSurgeon == null || MobileParty.MainParty.EffectiveSurgeon == Hero.MainHero)
				{
					return false;
				}
				description.SetCharacterProperties("SURGEON", MobileParty.MainParty.EffectiveSurgeon.CharacterObject, false);
				description.SetTextVariable("PLAYER_SHIP_NAME", NavalIncidentsCampaignBehaviour.GetPlayerShipName());
				return true;
			});
			string text37 = "{=*}Stop at nothing to find and punish the thief. Order the crew to assemble while you go through their belongings, then give the culprit 50 lashes.";
			List<IncidentEffect> list38 = new List<IncidentEffect>();
			list38.Add(CampaignIncidentEffects.TraitChange(DefaultTraits.Honor, 100));
			list38.Add(CampaignIncidentEffects.MoraleChange(-10f));
			list38.Add(CampaignIncidentEffects.WoundTroopsRandomly((TroopRosterElement x) => !x.Character.IsHero, () => 1, false));
			incident34.AddOption(text37, list38, null, null);
			incident34.AddOption("{=*}Watch carefully for any crew members who appear particularly drunk or listless, then interrogate their mates. Dock their pay and give them a week of extra duties.", new List<IncidentEffect>
			{
				CampaignIncidentEffects.TraitChange(DefaultTraits.Generosity, 100)
			}, null, null);
			incident34.AddOption("{=*}Announce that there has been a theft and that it will be investigated, giving the thief ample time to throw the incriminating goods overboard.", new List<IncidentEffect>
			{
				CampaignIncidentEffects.TraitChange(DefaultTraits.Mercy, 100),
				CampaignIncidentEffects.TraitChange(DefaultTraits.Honor, -50)
			}, null, null);
			Incident incident35 = this.RegisterIncident("naval_incident_skilled_prisoners", "{=*}Skilled prisoners", "{=*}Among your prisoners from the recent battle are several from {PORT_NAME}, known for its nautical tradition. They seem skilled at stitching sails and splicing rope, and are willing to enlist. To make the most out of their skills, you would parcel them out to the different watches and designate them as master seamen, with authority to supervise and teach the others.", "LeavingNavalBattle", "LifeAtSea", CampaignTime.Days(60f), delegate(TextObject description)
			{
				if (Clan.PlayerClan.Tier < 4)
				{
					return false;
				}
				Settlement settlement = SettlementHelper.FindNearestSettlementToMobileParty(MobileParty.MainParty, MobileParty.NavigationType.All, (Settlement x) => x.IsFortification && x.HasPort);
				description.SetTextVariable("PORT_NAME", settlement.Name);
				return true;
			});
			incident35.AddOption("{=*}Enlist the prisoners as master seamen. Many in your crew will resent taking directions and criticisms from men who they defeated in battle, but they will have to swallow their pride.", new List<IncidentEffect>
			{
				CampaignIncidentEffects.ChangeTroopAmount(new Func<CharacterObject>(NavalIncidentsCampaignBehaviour.<>c.<>9.<InitializeIncidents>g__GetMasterSeamanTroop|18_118), 2),
				CampaignIncidentEffects.PartyExperienceChance(200),
				CampaignIncidentEffects.MoraleChange(-10f),
				CampaignIncidentEffects.TraitChange(DefaultTraits.Generosity, -100)
			}, null, null);
			string text38 = "{=*}Enlist the {PORT_NAME} sailors, but make it clear that they start from the bottom of the {PLAYER_SHIP_NAME}'s hierarchy and will need to work their way.";
			List<IncidentEffect> list39 = new List<IncidentEffect>();
			list39.Add(CampaignIncidentEffects.ChangeTroopAmount(new Func<CharacterObject>(NavalIncidentsCampaignBehaviour.<>c.<>9.<InitializeIncidents>g__GetMasterSeamanTroop|18_118), 2));
			list39.Add(CampaignIncidentEffects.TraitChange(DefaultTraits.Generosity, 100));
			incident35.AddOption(text38, list39, delegate(TextObject text)
			{
				Settlement settlement = SettlementHelper.FindNearestSettlementToMobileParty(MobileParty.MainParty, MobileParty.NavigationType.All, (Settlement x) => x.IsFortification && x.HasPort);
				text.SetTextVariable("PORT_NAME", settlement.Name);
				text.SetTextVariable("PLAYER_SHIP_NAME", NavalIncidentsCampaignBehaviour.GetPlayerShipName());
				return true;
			}, null);
			incident35.AddOption("{=*}Keep the prisoners for the ransom broker.", new List<IncidentEffect>
			{
				CampaignIncidentEffects.ChangePrisonerAmount(new Func<CharacterObject>(NavalIncidentsCampaignBehaviour.<>c.<>9.<InitializeIncidents>g__GetMasterSeamanTroop|18_118), 2)
			}, null, null);
			Incident incident36 = this.RegisterIncident("naval_incident_shipwreck", "{=*}Shipwreck", "{=*}Sailing out of {PORT_NAME}, you pass a beach that is strewn with wreckage. While in port you had heard of a merchant ship that foundered in a storm several days ago and capsized: this must be its remains. No doubt the local fishermen have already salvaged most of the cargo, but the ship's frame itself, though broken up, may still be of value.", "LeavingPort", "HarborWaterfront", CampaignTime.Days(60f), delegate(TextObject description)
			{
				if (Clan.PlayerClan.Tier < 2)
				{
					return false;
				}
				description.SetTextVariable("PORT_NAME", MobileParty.MainParty.LastVisitedSettlement.Name);
				return true;
			});
			string text39 = "{=*}Have your carpenters go ashore to pick out the best timbers from the wreck..";
			List<IncidentEffect> list40 = new List<IncidentEffect>();
			list40.Add(CampaignIncidentEffects.ChangeItemAmount(() => DefaultItems.HardWood, () => 5));
			list40.Add(CampaignIncidentEffects.DisorganizeParty());
			incident36.AddOption(text39, list40, null, null);
			string text40 = "{=*}Post your men around the wreck and charge the local fishermen a 'salvage fee' to pick through what remains, claiming the wreck's owner named you its warden.";
			List<IncidentEffect> list41 = new List<IncidentEffect>();
			list41.Add(CampaignIncidentEffects.TraitChange(DefaultTraits.Honor, -200));
			list41.Add(CampaignIncidentEffects.GoldChange(() => 200));
			list41.Add(CampaignIncidentEffects.SettlementRelationChange(() => MobileParty.MainParty.LastVisitedSettlement, -5, null));
			incident36.AddOption(text40, list41, null, null);
			incident36.AddOption("{=*}A handful of planks and broken masts is not worth the trouble of landing men in the surf. Sail on.", new List<IncidentEffect>(), null, null);
			Incident incident37 = this.RegisterIncident("naval_incident_rotted_timbers", "{=*}Rotted timbers", "{=*}Marine life thrives in the warm waters of the south, some of it unhealthy for wooden vessels. Your carpenters inform you that some of the planks of {PLAYER_SHIP_NAME} have been eaten by shipworm. Your carpenters think they can fashion a patch while at sea, but they caution that, should the timbers give out suddenly, {PLAYER_SHIP_NAME} could founder and sink.", "LeavingEncounterAtSea", "NauticalHazard", CampaignTime.Days(60f), delegate(TextObject description)
			{
				if (!MobileParty.MainParty.IsActive || MobileParty.MainParty.Ships.Count < 3)
				{
					return false;
				}
				description.SetTextVariable("PLAYER_SHIP_NAME", NavalIncidentsCampaignBehaviour.<>c.<>9.<InitializeIncidents>g__GetSmallestShip|18_130().Name);
				return true;
			});
			incident37.AddOption("{=*}Help your carpenters scour the inner hull for any sign of rot, patching any threatened areas with planks and tar-soaked sailcloth until you have time for a more thorough overhaul in port.", new List<IncidentEffect>
			{
				CampaignIncidentEffects.TraitChange(DefaultTraits.Valor, 100),
				CampaignIncidentEffects.SkillChange(NavalSkills.Boatswain, 100f),
				NavalIncidentEffects.DestroyShip(new Func<Ship>(NavalIncidentsCampaignBehaviour.<>c.<>9.<InitializeIncidents>g__GetSmallestShip|18_130)).WithChance(0.05f)
			}, null, null);
			string text41 = "{=*}Turn back immediately, and pay the shipwrights of {PORT_NAME} to replace the damaged timbers.";
			List<IncidentEffect> list42 = new List<IncidentEffect>();
			list42.Add(CampaignIncidentEffects.GoldChange(() => -2000));
			list42.Add(CampaignIncidentEffects.TraitChange(DefaultTraits.Valor, -100));
			incident37.AddOption(text41, list42, delegate(TextObject text)
			{
				Settlement lastVisitedSettlement = MobileParty.MainParty.LastVisitedSettlement;
				if (lastVisitedSettlement != null)
				{
					text.SetTextVariable("PORT_NAME", lastVisitedSettlement.Name);
				}
				return true;
			}, null);
			Incident incident38 = this.RegisterIncident("naval_incident_off_key_shanties", "{=*}Off-key shanties", "{=*}Your men chant songs to keep time when rowing or hauling sails. Their most recent favorite features the girls from {RANDOM_PORT_2}, who (according to the song) all smell like fish, comb their hair with kipper backbones, and fail to properly guard their virtue when tempted by lusty sailors from {RANDOM_PORT_2}. You have men from both ports in your crew.", "LeavingEncounterAtSea", "LifeAtSea", CampaignTime.Days(60f), delegate(TextObject description)
			{
				List<CultureObject> list57 = NavalIncidentsCampaignBehaviour.<InitializeIncidents>g__GetTwoCrewCultures|18_136();
				if (MobileParty.MainParty.Ships.Count < 2 || list57.Count < 2)
				{
					return false;
				}
				description.SetTextVariable("RANDOM_PORT_2", NavalIncidentsCampaignBehaviour.<InitializeIncidents>g__GetNearestPortNameOfCulture|18_137(list57[1]));
				return true;
			});
			string text42 = "{=*}Ribald sea shanties should be beneath a captain's notice, if {?PLAYER.GENDER}she{?}he{\\?} wishes to maintain {?PLAYER.GENDER}her{?}his{\\?} dignity and authority. Let the men of {PORT_NAME_1} singly loudly to drown the others out, if it bothers them.";
			List<IncidentEffect> list43 = new List<IncidentEffect>();
			list43.Add(CampaignIncidentEffects.TraitChange(DefaultTraits.Valor, 100));
			list43.Add(CampaignIncidentEffects.WoundTroopsRandomly((TroopRosterElement x) => !x.Character.IsHero, () => 4, false).WithChance(0.5f));
			incident38.AddOption(text42, list43, delegate(TextObject text)
			{
				List<CultureObject> list57 = NavalIncidentsCampaignBehaviour.<InitializeIncidents>g__GetTwoCrewCultures|18_136();
				text.SetCharacterProperties("PLAYER", Hero.MainHero.CharacterObject, false);
				text.SetTextVariable("PORT_NAME_1", NavalIncidentsCampaignBehaviour.<InitializeIncidents>g__GetNearestPortNameOfCulture|18_137(list57[0]));
				return true;
			}, null);
			string text43 = "{=*}You've seen crew members from {RANDOM_PORT_1} looking at those from {RANDOM_PORT_2} with hate their eyes, and you don't want a fight. Silence the men if they start singing that song.";
			List<IncidentEffect> list44 = new List<IncidentEffect>();
			list44.Add(CampaignIncidentEffects.TraitChange(DefaultTraits.Mercy, 100));
			list44.Add(CampaignIncidentEffects.TraitChange(DefaultTraits.Generosity, -100));
			list44.Add(CampaignIncidentEffects.MoraleChange(-5f));
			incident38.AddOption(text43, list44, delegate(TextObject text)
			{
				List<CultureObject> list57 = NavalIncidentsCampaignBehaviour.<InitializeIncidents>g__GetTwoCrewCultures|18_136();
				text.SetTextVariable("RANDOM_PORT_1", NavalIncidentsCampaignBehaviour.<InitializeIncidents>g__GetNearestPortNameOfCulture|18_137(list57[0]));
				text.SetTextVariable("RANDOM_PORT_2", NavalIncidentsCampaignBehaviour.<InitializeIncidents>g__GetNearestPortNameOfCulture|18_137(list57[1]));
				return true;
			}, null);
			incident38.AddOption("{=*}Have one of your more barrel-chested crew members lead the rest in a pious hymn to the North Star, who guides ships and keeps watch over sailors.", new List<IncidentEffect>
			{
				CampaignIncidentEffects.TraitChange(DefaultTraits.Honor, 50),
				CampaignIncidentEffects.TraitChange(DefaultTraits.Calculating, 50),
				CampaignIncidentEffects.MoraleChange(-10f)
			}, null, null);
			Incident incident39 = this.RegisterIncident("naval_incident_hellship_fugitives", "{=*}Hellship fugitives", "{=*}You are about to set sail when two of your crew approach, along with three dishevelled {TROOP.NAME}. They had met in a tavern, shortly after the three had signed on to sail with the {OTHER_SHIP_NAME} and were busy drinking away their bonus. Your men told the {TROOP.NAME} that the {OTHER_SHIP_NAME} was hell afloat, and the captain flogged his crew to break them to his will. They ask you to rescue their new friends by enlisting them.", "LeavingPort", "HarborWaterfront", CampaignTime.Days(60f), delegate(TextObject description)
			{
				if (MobileParty.MainParty.MemberRoster.TotalManCount < 40 || NavalIncidentsCampaignBehaviour.<>c.<>9.<InitializeIncidents>g__GetMarinerInfantry|18_144() == null)
				{
					return false;
				}
				description.SetCharacterProperties("TROOP", NavalIncidentsCampaignBehaviour.<>c.<>9.<InitializeIncidents>g__GetMarinerInfantry|18_144(), false);
				description.SetTextVariable("OTHER_SHIP_NAME", MobileParty.MainParty.Party.Ships.GetRandomElement<Ship>().Name);
				return true;
			});
			incident39.AddOption("{=*}If a sailor takes a captain's coin, he is bound to sail with him for at least one voyage. Refuse, and scold your men for violating the custom of the sea.", new List<IncidentEffect>
			{
				CampaignIncidentEffects.TraitChange(DefaultTraits.Honor, 200),
				CampaignIncidentEffects.TraitChange(DefaultTraits.Generosity, 100)
			}, null, null);
			string text44 = "{=*}You are touched by your men's faith in you. Bring the {TROOP.NAME} aboard, but tell them to keep a low profile to aboid being spotted.";
			List<IncidentEffect> list45 = new List<IncidentEffect>();
			list45.Add(CampaignIncidentEffects.TraitChange(DefaultTraits.Generosity, 100));
			list45.Add(CampaignIncidentEffects.TraitChange(DefaultTraits.Honor, -100));
			list45.Add(CampaignIncidentEffects.ChangeTroopAmount(new Func<CharacterObject>(NavalIncidentsCampaignBehaviour.<>c.<>9.<InitializeIncidents>g__GetMarinerInfantry|18_144), 3));
			incident39.AddOption(text44, list45, delegate(TextObject text)
			{
				text.SetCharacterProperties("TROOP", NavalIncidentsCampaignBehaviour.<>c.<>9.<InitializeIncidents>g__GetMarinerInfantry|18_144(), false);
				return true;
			}, null);
			string text45 = "{=*}Tell your men that they'll need to take up a collection to repay the signing bonus, but assist them with a contribution of your own.";
			List<IncidentEffect> list46 = new List<IncidentEffect>();
			list46.Add(CampaignIncidentEffects.TraitChange(DefaultTraits.Mercy, 100));
			list46.Add(CampaignIncidentEffects.GoldChange(() => -300));
			list46.Add(CampaignIncidentEffects.ChangeTroopAmount(new Func<CharacterObject>(NavalIncidentsCampaignBehaviour.<>c.<>9.<InitializeIncidents>g__GetMarinerInfantry|18_144), 3));
			incident39.AddOption(text45, list46, null, null);
			Incident incident40 = this.RegisterIncident("naval_incident_glimmer_in_the_deep", "{=*}A Glimmer in the Deep", "{=*}One of your {TROOP.NAME} claims {?TROOP.GENDER}she{?}he{\\?} has spotted the glint of gold in the unusually clear, cold waters of this part of the river. {?TROOP.GENDER}She{?}He{\\?} begs permission to dive in and try to find when {?TROOP.GENDER}she{?}he{\\?} believes to be a scattering of coins. You know {?TROOP.GENDER}she{?}he{\\?} is a strong swimmer, but even the best may be caught in a swift and deadly undercurrent.", "LeavingEncounterAtSea", "River", CampaignTime.Days(60f), delegate(TextObject description)
			{
				if (Clan.PlayerClan.Tier < 2 || !NavalIncidentsCampaignBehaviour.IsOnRiver())
				{
					return false;
				}
				description.SetCharacterProperties("TROOP", NavalIncidentsCampaignBehaviour.<InitializeIncidents>g__GetSwimmerTroop|18_149(), false);
				return true;
			});
			Incident incident41 = incident40;
			string text46 = "{=*}You've heard that the people of these lands frequently make offerings to the waters. Give {?TROOP.GENDER}her{?}him{\\?} permission to dive.";
			list11 = new List<IncidentEffect>();
			list11.Add(CampaignIncidentEffects.TraitChange(DefaultTraits.Generosity, 100));
			List<IncidentEffect> list47 = list11;
			IncidentEffect[] array11 = new IncidentEffect[2];
			array11[0] = CampaignIncidentEffects.MoraleChange(10f);
			array11[1] = CampaignIncidentEffects.GoldChange(() => 100);
			IncidentEffect effectOne2 = CampaignIncidentEffects.Group(array11);
			IncidentEffect[] array12 = new IncidentEffect[3];
			array12[0] = CampaignIncidentEffects.KillTroopsRandomly((TroopRosterElement x) => !x.Character.IsHero, () => 1, false);
			array12[1] = CampaignIncidentEffects.MoraleChange(-10f);
			array12[2] = CampaignIncidentEffects.TraitChange(DefaultTraits.Calculating, -200);
			list47.Add(CampaignIncidentEffects.Select(effectOne2, CampaignIncidentEffects.Select(CampaignIncidentEffects.Group(array12), CampaignIncidentEffects.Group(Array.Empty<IncidentEffect>()), 0.4f), 0.5f));
			incident41.AddOption(text46, list11, delegate(TextObject text)
			{
				text.SetCharacterProperties("TROOP", NavalIncidentsCampaignBehaviour.<InitializeIncidents>g__GetSwimmerTroop|18_149(), false);
				return true;
			}, null);
			Incident incident42 = incident40;
			string text47 = "{=*}Praise {?TROOP.GENDER}her{?}his{\\?} alertness but refuse permission. You won't allow such a promising young {?TROOP.GENDER}woman{?}man{\\?} to risk {?TROOP.GENDER}her{?}his{\\?} life like this.";
			List<IncidentEffect> list48 = new List<IncidentEffect>();
			list48.Add(CampaignIncidentEffects.TraitChange(DefaultTraits.Mercy, 100));
			incident42.AddOption(text47, list48, delegate(TextObject text)
			{
				text.SetCharacterProperties("TROOP", NavalIncidentsCampaignBehaviour.<InitializeIncidents>g__GetSwimmerTroop|18_149(), false);
				return true;
			}, null);
			incident40.AddOption("{=*}Tell him not to be a fool: everyone knows this is how the water-goblins lure in their prey.", new List<IncidentEffect>
			{
				CampaignIncidentEffects.TraitChange(DefaultTraits.Calculating, 100),
				CampaignIncidentEffects.TraitChange(DefaultTraits.Honor, -200)
			}, null, null);
			Incident incident43 = this.RegisterIncident("naval_incident_river_sirens", "{=*}River sirens", "{=*}As you round a bend in the river, you see several young fisherwomen sunning themselves on a rock. They call out to your men to come ashore, to sample the catch and a bit of home-brewed wine. One of your older hands looks at the crew's eager faces and scoffs, \"There is no easier prey than a mariner long at sea, with a heart full of yearning and pockets full of silver.\"", "LeavingEncounterAtSea", "River", CampaignTime.Days(60f), (TextObject description) => Clan.PlayerClan.Tier >= 2 && NavalIncidentsCampaignBehaviour.IsOnRiver());
			string text48 = "{=*}Tell your men to keep their wits about them, but allow them to go ashore to barter for wine and anything else that may be on offer.";
			List<IncidentEffect> list49 = new List<IncidentEffect>();
			list49.Add(CampaignIncidentEffects.TraitChange(DefaultTraits.Generosity, 100));
			list49.Add(CampaignIncidentEffects.TraitChange(DefaultTraits.Calculating, -100));
			list49.Add(CampaignIncidentEffects.MoraleChange(10f));
			list49.Add(CampaignIncidentEffects.DisorganizeParty());
			list49.Add(CampaignIncidentEffects.KillTroopsRandomly((TroopRosterElement x) => !x.Character.IsHero, () => 1, false).WithChance(0.05f));
			incident43.AddOption(text48, list49, null, null);
			incident43.AddOption("{=*}Refuse. At best you'll lose time. At worst some of your men might be lured off into the nearby woods to be robbed or ordered.", new List<IncidentEffect>
			{
				CampaignIncidentEffects.TraitChange(DefaultTraits.Calculating, 100),
				CampaignIncidentEffects.MoraleChange(-10f)
			}, null, null);
			Incident incident44 = this.RegisterIncident("naval_incident_dangerous_marshes", "{=*}Dangerous marshes", "{=*}Shortly after putting out from {PORT_NAME}, you pass a stretch of marshes. Sometimes the river here is so quiet that you can hear the wind rustling the reeds, but today there is a great cacaphony of bird calls. Every so often a huge mass of storks takes flight. It must be nesting season, which means that your crew could easily gather eggs if you stopped. Marshes, however, can be dangerous places.", "LeavingPort", "River", CampaignTime.Days(60f), delegate(TextObject description)
			{
				if (MobileParty.MainParty.GetPosition2D.y > 400f || !NavalIncidentsCampaignBehaviour.IsLastVisitedPortOnRiver())
				{
					return false;
				}
				description.SetTextVariable("PORT_NAME", MobileParty.MainParty.LastVisitedSettlement.Name);
				return true;
			});
			Incident incident45 = incident44;
			string text49 = "{=*}You allow your men to wade into maze of reedbeds, directing them to stick together lest anyone be bit by a serpent, or stalked by a leopard, or stuck fast in the ooze, his cries drowned out by the sqawking birds.";
			list11 = new List<IncidentEffect>();
			list11.Add(CampaignIncidentEffects.ChangeItemAmount(() => DefaultItems.Meat, () => 2));
			list11.Add(CampaignIncidentEffects.MoraleChange(5f));
			list11.Add(CampaignIncidentEffects.SkillChange(DefaultSkills.Scouting, 50f));
			List<IncidentEffect> list50 = list11;
			IncidentEffect[] array13 = new IncidentEffect[2];
			array13[0] = CampaignIncidentEffects.KillTroopsRandomly((TroopRosterElement x) => !x.Character.IsHero, () => 2, false);
			array13[1] = CampaignIncidentEffects.MoraleChange(-10f);
			list50.Add(CampaignIncidentEffects.Group(array13).WithChance(0.1f));
			incident45.AddOption(text49, list11, null, null);
			Incident incident46 = incident44;
			string text50 = "{=*}Eggs are all very well but the real wealth of the marshes are their leeches. You wait for the men to return, then harvest the squiggling beasts from their legs, selling them to a doctor in town who will use them for bloodletting.";
			List<IncidentEffect> list51 = new List<IncidentEffect>();
			list51.Add(CampaignIncidentEffects.GoldChange(() => 200));
			list51.Add(CampaignIncidentEffects.SkillChange(DefaultSkills.Medicine, 50f));
			list51.Add(CampaignIncidentEffects.MoraleChange(-15f));
			list51.Add(CampaignIncidentEffects.TraitChange(DefaultTraits.Generosity, -200));
			incident46.AddOption(text50, list51, null, null);
			incident44.AddOption("{=*}You are pressed for time, and sail on.", new List<IncidentEffect>(), null, null);
			Incident incident47 = this.RegisterIncident("naval_incident_deadly_shallows", "{=*}Deadly shallows", "{=*}Not far from {PORT_NAME} a huge black basalt outcrop looms over the river. It has an ominous reputation. Legend has it that beneath dwells a colony of wicked gnomes, who tear the bottom out of passing ships. Less fanciful sailors warn of of underwater rocks that can be quite dangerous when water levels are low. Today, you are in the midst of a dry spell, and tips of stone poke above the surface while whirlpools form between them.", "LeavingPort", "River", CampaignTime.Days(60f), delegate(TextObject description)
			{
				if (Clan.PlayerClan.Tier < 2 || !NavalIncidentsCampaignBehaviour.IsLastVisitedPortOnRiver())
				{
					return false;
				}
				description.SetTextVariable("PORT_NAME", MobileParty.MainParty.LastVisitedSettlement.Name);
				return true;
			});
			incident47.AddOption("{=*}You steer towards the opposite bank but proceed at normal speed, as it is good for your men to learn to put their faith in your judgment in dangerous situations.", new List<IncidentEffect>
			{
				CampaignIncidentEffects.TraitChange(DefaultTraits.Valor, 200),
				CampaignIncidentEffects.TraitChange(DefaultTraits.Calculating, -100),
				CampaignIncidentEffects.MoraleChange(10f),
				CampaignIncidentEffects.Group(new IncidentEffect[]
				{
					NavalIncidentEffects.FlagShipHitPointsChange(-0.05f),
					CampaignIncidentEffects.MoraleChange(-20f)
				}).WithChance(0.15f)
			}, null, null);
			incident47.AddOption("{=*}You give the great rock a wide berth, creeping forward slowly and repeatedly casting the lead to gauge depth.", new List<IncidentEffect>
			{
				CampaignIncidentEffects.TraitChange(DefaultTraits.Valor, -100),
				CampaignIncidentEffects.TraitChange(DefaultTraits.Calculating, 100)
			}, null, null);
			Incident incident48 = this.RegisterIncident("naval_incident_treacherous_passages", "{=*}Treacherous Passages", "{=*}The river near {PORT_NAME} is usually safe going, but a recent storm has caused landslides and sent boulders cascading into the waters. A barge laden with {TRADE_GOOD} apparently blundered into them and is now stuck fast. Its crew abandoned ship but a good portion of its cargo is still secured and dry, at least until the barge breaks up.", "LeavingPort", "River", CampaignTime.Days(60f), delegate(TextObject description)
			{
				if (!NavalIncidentsCampaignBehaviour.IsLastVisitedPortOnRiver())
				{
					return false;
				}
				description.SetTextVariable("PORT_NAME", MobileParty.MainParty.LastVisitedSettlement.Name);
				description.SetTextVariable("TRADE_GOOD", NavalIncidentsCampaignBehaviour.<>c.<>9.<InitializeIncidents>g__GetTradeGood|18_166().Name);
				return true;
			});
			Incident incident49 = incident48;
			string text51 = "{=*}You send swimmers to salvage what they can, warning them not to get dashed against a rock by the current, or get their foot wedged between two boulders and drown.";
			list11 = new List<IncidentEffect>();
			list11.Add(CampaignIncidentEffects.TraitChange(DefaultTraits.Valor, 50));
			list11.Add(CampaignIncidentEffects.TraitChange(DefaultTraits.Calculating, -100));
			List<IncidentEffect> list52 = list11;
			IncidentEffect effectOne3 = CampaignIncidentEffects.ChangeItemAmount(new Func<ItemObject>(NavalIncidentsCampaignBehaviour.<>c.<>9.<InitializeIncidents>g__GetTradeGood|18_166), () => 5);
			IncidentEffect[] array14 = new IncidentEffect[2];
			array14[0] = CampaignIncidentEffects.KillTroopsRandomly((TroopRosterElement x) => !x.Character.IsHero, () => 1, false);
			array14[1] = CampaignIncidentEffects.MoraleChange(-10f);
			list52.Add(CampaignIncidentEffects.Select(effectOne3, CampaignIncidentEffects.Group(array14), 0.75f));
			incident49.AddOption(text51, list11, null, null);
			Incident incident50 = incident48;
			string text52 = "{=*}Get as close as you can, then throw out grappling hooks to drag the barge towards you before starting to salvage the cargo. If the barge starts to break up, or you sense unseen hazards beneath the surface, then abandon the attempt.";
			List<IncidentEffect> list53 = new List<IncidentEffect>();
			list53.Add(CampaignIncidentEffects.TraitChange(DefaultTraits.Valor, -100));
			list53.Add(CampaignIncidentEffects.TraitChange(DefaultTraits.Calculating, 100));
			list53.Add(CampaignIncidentEffects.DisorganizeParty());
			list53.Add(CampaignIncidentEffects.ChangeItemAmount(new Func<ItemObject>(NavalIncidentsCampaignBehaviour.<>c.<>9.<InitializeIncidents>g__GetTradeGood|18_166), () => 5).WithChance(0.6f));
			incident50.AddOption(text52, list53, null, null);
			incident48.AddOption("{=*}Continue your voyage on the river.", new List<IncidentEffect>(), null, null);
			Incident incident51 = this.RegisterIncident("naval_incident_river_of_plenty", "{=*}River of Plenty", "{=*}At this time of year, the river outside {PORT_NAME} is thick with salmon and eel. Wherever a small stream enters the main flow, villagers are setting up nets or perching on rocks with two-pronged fishing spears. Your men would appreciate the chance to stop and spear themselves some fresh fish, though it would no doubt trespass upon some local claims.", "LeavingPort", "River", CampaignTime.Days(60f), delegate(TextObject description)
			{
				if (MobileParty.MainParty.LastVisitedSettlement.Town == null || MobileParty.MainParty.LastVisitedSettlement.Town.Villages.Count < 2)
				{
					return false;
				}
				if (Campaign.Current.MapSceneWrapper.GetFaceTerrainType(MobileParty.MainParty.LastVisitedSettlement.PortPosition.Face) != TerrainType.River)
				{
					return false;
				}
				description.SetTextVariable("PORT_NAME", MobileParty.MainParty.LastVisitedSettlement.Name);
				return true;
			});
			string text53 = "{=*}Land a party to spear fish, even if it leads to quarrels with the locals.";
			List<IncidentEffect> list54 = new List<IncidentEffect>();
			list54.Add(CampaignIncidentEffects.ChangeItemAmount(new Func<ItemObject>(NavalIncidentsCampaignBehaviour.<>c.<>9.<InitializeIncidents>g__GetFish|18_172), () => 5));
			list54.Add(CampaignIncidentEffects.MoraleChange(10f));
			list54.Add(CampaignIncidentEffects.DisorganizeParty());
			list54.Add(CampaignIncidentEffects.SettlementRelationChange(() => NavalIncidentsCampaignBehaviour.<InitializeIncidents>g__GetVillages|18_173().Item1.Settlement, -10, null));
			list54.Add(CampaignIncidentEffects.SettlementRelationChange(() => NavalIncidentsCampaignBehaviour.<InitializeIncidents>g__GetVillages|18_173().Item2.Settlement, -10, null));
			incident51.AddOption(text53, list54, null, null);
			incident51.AddOption("{=*}Continue your voyage on the river.", new List<IncidentEffect>(), null, null);
			Incident incident52 = this.RegisterIncident("naval_incident_pirates_life", "{=*}A Pirate's Life for Us", "{=*}Several of your men crewed pirate vessels. You did not know this when you signed them on, though you had your suspicions. However, they are quite proud of it, and often boast of their criminal exploits. Apparently, when ashore in {PORT_NAME}, they taunted the local tavern-goers about the fine sport they had, hunting the port's merchant vessels.", "LeavingPort", "HarborWaterfront", CampaignTime.Days(60f), delegate(TextObject description)
			{
				if (!MobileParty.MainParty.Ships.Any((Ship x) => x.ShipHull.Type == ShipHull.ShipType.Heavy))
				{
					return false;
				}
				if (MobileParty.MainParty.MemberRoster.TotalManCount < 10)
				{
					return false;
				}
				description.SetTextVariable("PORT_NAME", MobileParty.MainParty.LastVisitedSettlement.Name);
				return true;
			});
			string text54 = "{=*}Saints rarely serve on warships, and bit of swagger and bombast puts the rest of your men in a fine spirit for battle.";
			List<IncidentEffect> list55 = new List<IncidentEffect>();
			list55.Add(CampaignIncidentEffects.TraitChange(DefaultTraits.Generosity, 100));
			list55.Add(CampaignIncidentEffects.TraitChange(DefaultTraits.Valor, 100));
			list55.Add(CampaignIncidentEffects.MoraleChange(10f));
			list55.Add(CampaignIncidentEffects.TraitChange(DefaultTraits.Honor, -200));
			list55.Add(CampaignIncidentEffects.CrimeRatingChange(() => MobileParty.MainParty.LastVisitedSettlement.MapFaction, 5f));
			incident52.AddOption(text54, list55, delegate(TextObject text)
			{
				text.SetTextVariable("PORT_NAME", MobileParty.MainParty.LastVisitedSettlement.Name);
				return true;
			}, null);
			incident52.AddOption("{=*}Instruct the men to be more discrete the next time they go ashore.", new List<IncidentEffect>
			{
				CampaignIncidentEffects.TraitChange(DefaultTraits.Calculating, 100),
				CampaignIncidentEffects.TraitChange(DefaultTraits.Valor, -100)
			}, null, null);
			string text55 = "{=*}Clap the men in irons, and hand them over to the authorites in {PORT_NAME} for judgement.";
			List<IncidentEffect> list56 = new List<IncidentEffect>();
			list56.Add(CampaignIncidentEffects.TraitChange(DefaultTraits.Honor, 200));
			list56.Add(CampaignIncidentEffects.TraitChange(DefaultTraits.Generosity, -100));
			list56.Add(CampaignIncidentEffects.MoraleChange(-5f));
			list56.Add(CampaignIncidentEffects.SettlementRelationChange(() => MobileParty.MainParty.LastVisitedSettlement, 5, null));
			list56.Add(CampaignIncidentEffects.KillTroopsRandomly((TroopRosterElement element) => !element.Character.IsHero, () => 3, true));
			incident52.AddOption(text55, list56, delegate(TextObject text)
			{
				text.SetTextVariable("PORT_NAME", MobileParty.MainParty.LastVisitedSettlement.Name);
				return true;
			}, null);
		}

		// Token: 0x06001855 RID: 6229 RVA: 0x000A9E75 File Offset: 0x000A8075
		private static TextObject GetPlayerShipName()
		{
			return MobileParty.MainParty.Party.FlagShip.Name;
		}

		// Token: 0x06001856 RID: 6230 RVA: 0x000A9E8B File Offset: 0x000A808B
		private static bool IsOnRiver()
		{
			return Campaign.Current.MapSceneWrapper.GetFaceTerrainType(MobileParty.MainParty.CurrentNavigationFace) == TerrainType.River;
		}

		// Token: 0x06001857 RID: 6231 RVA: 0x000A9EAC File Offset: 0x000A80AC
		private static bool IsLastVisitedPortOnRiver()
		{
			Settlement lastVisitedSettlement = MobileParty.MainParty.LastVisitedSettlement;
			return lastVisitedSettlement != null && Campaign.Current.MapSceneWrapper.GetFaceTerrainType(lastVisitedSettlement.PortPosition.Face) == TerrainType.River;
		}

		// Token: 0x06001859 RID: 6233 RVA: 0x000A9EF4 File Offset: 0x000A80F4
		[CompilerGenerated]
		internal static CharacterObject <InitializeIncidents>g__GetSeasickLandlubber|18_6()
		{
			List<TroopRosterElement> list = new List<TroopRosterElement>();
			foreach (TroopRosterElement troopRosterElement in MobileParty.MainParty.MemberRoster.GetTroopRoster())
			{
				if (!troopRosterElement.Character.IsHero && !troopRosterElement.Character.IsMariner)
				{
					list.Add(troopRosterElement);
				}
			}
			if (list.Count == 0)
			{
				return null;
			}
			return IncidentHelper.GetSeededRandomElement<TroopRosterElement>(list, Campaign.Current.IncidentManager.ActiveIncidentSeed).Character;
		}

		// Token: 0x0600185A RID: 6234 RVA: 0x000A9F94 File Offset: 0x000A8194
		[CompilerGenerated]
		internal static bool <InitializeIncidents>g__HasLargeGalley|18_8()
		{
			return MobileParty.MainParty.Ships.Any((Ship x) => x.ShipHull.Type == ShipHull.ShipType.Heavy);
		}

		// Token: 0x0600185B RID: 6235 RVA: 0x000A9FC4 File Offset: 0x000A81C4
		[CompilerGenerated]
		internal static ValueTuple<CultureObject, CultureObject> <InitializeIncidents>g__GetFirstTwoCrewCultures|18_52()
		{
			CultureObject cultureObject = null;
			CultureObject item = null;
			foreach (TroopRosterElement troopRosterElement in MobileParty.MainParty.MemberRoster.GetTroopRoster())
			{
				if (!troopRosterElement.Character.IsHero)
				{
					if (cultureObject == null)
					{
						cultureObject = troopRosterElement.Character.Culture;
					}
					else if (troopRosterElement.Character.Culture != cultureObject)
					{
						item = troopRosterElement.Character.Culture;
						break;
					}
				}
			}
			return new ValueTuple<CultureObject, CultureObject>(cultureObject, item);
		}

		// Token: 0x0600185C RID: 6236 RVA: 0x000AA060 File Offset: 0x000A8260
		[CompilerGenerated]
		internal static List<CultureObject> <InitializeIncidents>g__GetTwoCrewCultures|18_136()
		{
			List<CultureObject> list = new List<CultureObject>();
			foreach (TroopRosterElement troopRosterElement in MobileParty.MainParty.MemberRoster.GetTroopRoster())
			{
				if (!troopRosterElement.Character.IsHero && !list.Contains(troopRosterElement.Character.Culture))
				{
					list.Add(troopRosterElement.Character.Culture);
					if (list.Count == 2)
					{
						break;
					}
				}
			}
			return list;
		}

		// Token: 0x0600185D RID: 6237 RVA: 0x000AA0F8 File Offset: 0x000A82F8
		[CompilerGenerated]
		internal static TextObject <InitializeIncidents>g__GetNearestPortNameOfCulture|18_137(CultureObject culture)
		{
			Settlement settlement = SettlementHelper.FindNearestSettlementToMobileParty(MobileParty.MainParty, MobileParty.NavigationType.All, (Settlement x) => x.IsTown && x.HasPort && x.Culture == culture);
			return ((settlement != null) ? settlement.Name : null) ?? culture.Name;
		}

		// Token: 0x0600185E RID: 6238 RVA: 0x000AA144 File Offset: 0x000A8344
		[CompilerGenerated]
		internal static CharacterObject <InitializeIncidents>g__GetSwimmerTroop|18_149()
		{
			List<TroopRosterElement> list = new List<TroopRosterElement>();
			foreach (TroopRosterElement troopRosterElement in MobileParty.MainParty.MemberRoster.GetTroopRoster())
			{
				if (!troopRosterElement.Character.IsHero)
				{
					list.Add(troopRosterElement);
				}
			}
			return IncidentHelper.GetSeededRandomElement<TroopRosterElement>(list, Campaign.Current.IncidentManager.ActiveIncidentSeed).Character;
		}

		// Token: 0x0600185F RID: 6239 RVA: 0x000AA1D0 File Offset: 0x000A83D0
		[CompilerGenerated]
		internal static ValueTuple<Village, Village> <InitializeIncidents>g__GetVillages|18_173()
		{
			Town town = MobileParty.MainParty.LastVisitedSettlement.Town;
			return new ValueTuple<Village, Village>(town.Villages[0], town.Villages[1]);
		}

		// Token: 0x04000C5C RID: 3164
		private const string PortMenuId = "port_menu";

		// Token: 0x04000C5D RID: 3165
		private const string PortSetSailOptionId = "sail_option";

		// Token: 0x04000C5E RID: 3166
		private const string WhaleOilItemId = "whale_oil";

		// Token: 0x04000C5F RID: 3167
		private const string WineItemId = "wine";

		// Token: 0x04000C60 RID: 3168
		private const string FishItemId = "fish";

		// Token: 0x04000C61 RID: 3169
		private const float NorthernWatersY = 600f;

		// Token: 0x04000C62 RID: 3170
		private const float SouthernWatersY = 400f;

		// Token: 0x020002AC RID: 684
		public static class IncidentType
		{
			// Token: 0x040011CC RID: 4556
			public const string NauticalHazard = "NauticalHazard";

			// Token: 0x040011CD RID: 4557
			public const string LifeAtSea = "LifeAtSea";

			// Token: 0x040011CE RID: 4558
			public const string HarborWaterfront = "HarborWaterfront";

			// Token: 0x040011CF RID: 4559
			public const string River = "River";

			// Token: 0x040011D0 RID: 4560
			public const string PostNavalBattleScene = "PostNavalBattleScene";
		}

		// Token: 0x020002AD RID: 685
		public static class IncidentTrigger
		{
			// Token: 0x040011D1 RID: 4561
			public const string LeavingPort = "LeavingPort";

			// Token: 0x040011D2 RID: 4562
			public const string LeavingEncounterAtSea = "LeavingEncounterAtSea";

			// Token: 0x040011D3 RID: 4563
			public const string LeavingNavalBattle = "LeavingNavalBattle";
		}
	}
}
