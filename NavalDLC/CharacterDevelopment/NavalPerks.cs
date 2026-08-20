using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.Core;

namespace NavalDLC.CharacterDevelopment
{
	// Token: 0x0200015F RID: 351
	public class NavalPerks
	{
		// Token: 0x170003E8 RID: 1000
		// (get) Token: 0x060016F3 RID: 5875 RVA: 0x0009CC65 File Offset: 0x0009AE65
		private static NavalPerks Instance
		{
			get
			{
				return NavalDLCManager.Instance.NavalPerks;
			}
		}

		// Token: 0x060016F4 RID: 5876 RVA: 0x0009CC71 File Offset: 0x0009AE71
		public NavalPerks()
		{
			this.RegisterAll();
			this.InitializeAll();
		}

		// Token: 0x060016F5 RID: 5877 RVA: 0x0009CC88 File Offset: 0x0009AE88
		private void RegisterAll()
		{
			this._rollingThunder = this.Create("RollingThunder");
			this._piratesProwess = this.Create("PiratesProwess");
			this._forceful = this.Create("Forceful");
			this._bruteForce = this.Create("BruteForce");
			this._axeOfTheNorthwind = this.Create("AxeOfTheNorthwind");
			this._sunnyDisposition = this.Create("SunnyDisposition");
			this._enemyOfTheWood = this.Create("EnemyOfTheWood");
			this._navalFightingTraining = this.Create("NavalFightingTraining");
			this._terrorOfTheSeas = this.Create("TerrorOfTheSeas");
			this._rallyingCry = this.Create("RallyingCry");
			this._shatteringBlow = this.Create("ShatteringBlow");
			this._shatteringVolley = this.Create("ShatteringVolley");
			this._arr = this.Create("Arr");
			this._pirateHunter = this.Create("PirateHunter");
			this._boardingMaster = this.Create("BoardingMaster");
			this._homeTurfAdvantage = this.Create("HomeTurfAdvantage");
			this._mightyBlows = this.Create("MightyBlows");
			this._crewOfSpears = this.Create("CrewOfSpears");
			this._theSkysFury = this.Create("TheSkysFury");
			this._warriorsMight = this.Create("WarriorsMight");
			this._merchantPrince = this.Create("MerchantPrince");
			this._masterShipwright = this.Create("MasterShipwright");
			this._streamlinedOperations = this.Create("StreamlinedOperations");
			this._wellStocked = this.Create("WellStocked");
			this._navalHorde = this.Create("NavalHorde");
			this._optimization = this.Create("Optimization");
			this._gildedPurse = this.Create("GildedPurse");
			this._veteransWisdom = this.Create("VeteransWisdom");
			this._shipwrightsInsight = this.Create("ShipwrightsInsight");
			this._specialArrows = this.Create("SpecialArrows");
			this._smoothOperator = this.Create("SmoothOperator");
			this._accuracyTraining = this.Create("Accuracytraining");
			this._efficientCaptain = this.Create("EfficientCaptain");
			this._popularCaptain = this.Create("PopularCaptain");
			this._portAuthority = this.Create("PortAuthority");
			this._blessingsOfTheSea = this.Create("BlessingsOfTheSea");
			this._shipwrightsHand = this.Create("ShipwrightsHand");
			this._salvage = this.Create("Salvage");
			this._merchantFleet = this.Create("MerchantFleet");
			this._resilience = this.Create("Resilience");
			this._navalBombardment = this.Create("NavalBombardment");
			this._masterAngler = this.Create("MasterAngler");
			this._oldSaltsTouch = this.Create("OldSaltsTouch");
			this._ghostShip = this.Create("GhostShip");
			this._windRider = this.Create("WindRider");
			this._riverRaider = this.Create("RiverRaider");
			this._nightRaider = this.Create("NightRaider");
			this._windborne = this.Create("Windborne");
			this._shockAndAwe = this.Create("ShockAndAwe");
			this._theHelmsmansShield = this.Create("TheHelmsmansShield");
			this._ravenEye = this.Create("RavenEye");
			this._fairWinds = this.Create("FairWinds");
			this._favorableTide = this.Create("FavorableTide");
			this._unflinching = this.Create("Unflinching");
			this._shoreMaster = this.Create("ShoreMaster");
			this._fleetCommander = this.Create("FleetCommander");
			this._chainToOars = this.Create("ChainToOars");
			this._stormrider = this.Create("Stormrider");
			this._masterAndCommander = this.Create("MasterAndCommander");
			this._theCorsairsEdge = this.Create("TheCorsairsEdge");
			this._seaborneFortress = this.Create("SeaborneFortress");
			this._commodore = this.Create("Commodore");
		}

		// Token: 0x060016F6 RID: 5878 RVA: 0x0009D0B4 File Offset: 0x0009B2B4
		private void InitializeAll()
		{
			this._rollingThunder.Initialize("{=AtNKfDDP}Rolling Thunder", NavalSkills.Mariner, NavalPerks.GetTierCost(1), this._piratesProwess, "{=aYaJGhh9}{VALUE}% accuracy penalty from ship roll.", PartyRole.Personal, -0.3f, EffectIncrementType.AddFactor, "{=mbcN7l2f}{VALUE}% conformity gain for pirate prisoners in your party while at sea.", PartyRole.PartyLeader, 0.5f, EffectIncrementType.AddFactor, TroopUsageFlags.Ranged, TroopUsageFlags.Undefined, PerkObject.EffectEnvironment.NavalOnly, PerkObject.EffectEnvironment.NavalOnly);
			this._piratesProwess.Initialize("{=csEbtEj5}Pirate's Prowess", NavalSkills.Mariner, NavalPerks.GetTierCost(1), this._rollingThunder, "{=7MtEpwKM}{VALUE}% melee weapon handling.", PartyRole.Personal, 0.25f, EffectIncrementType.AddFactor, "{=bNZPW3qe}{VALUE}% loot from defeated merchant convoys.", PartyRole.PartyLeader, 0.3f, EffectIncrementType.AddFactor, TroopUsageFlags.Melee, TroopUsageFlags.Undefined, PerkObject.EffectEnvironment.NavalOnly, PerkObject.EffectEnvironment.NavalOnly);
			this._forceful.Initialize("{=DeWp2GjP}Shield Breaker", NavalSkills.Mariner, NavalPerks.GetTierCost(2), this._bruteForce, "{=yfpyCOuu}{VALUE}% damage to shields dealt by crew.", PartyRole.Captain, 0.3f, EffectIncrementType.AddFactor, "{=S4GbRzTr}{VALUE}% naval raid speed.", PartyRole.PartyLeader, 0.25f, EffectIncrementType.Add, TroopUsageFlags.Any, TroopUsageFlags.Undefined, PerkObject.EffectEnvironment.NavalOnly, PerkObject.EffectEnvironment.NavalOnly);
			this._bruteForce.Initialize("{=DLcRb2jH}Brute Force", NavalSkills.Mariner, NavalPerks.GetTierCost(2), this._forceful, "{=Jbc2m29I}{VALUE}% kicking and bashing damage.", PartyRole.Personal, 0.5f, EffectIncrementType.AddFactor, "{=YzZr0gtE}{VALUE}% more loot from naval raids.", PartyRole.PartyLeader, 0.2f, EffectIncrementType.AddFactor, TroopUsageFlags.Melee, TroopUsageFlags.Undefined, PerkObject.EffectEnvironment.NavalOnly, PerkObject.EffectEnvironment.NavalOnly);
			this._axeOfTheNorthwind.Initialize("{=mhzGQYl9}Axe of the North Wind", NavalSkills.Mariner, NavalPerks.GetTierCost(3), this._sunnyDisposition, "{=SlnKlVOl}{VALUE}% damage dealt by axes.", PartyRole.Personal, 0.2f, EffectIncrementType.AddFactor, "{=8STt46ci}{VALUE} morale for mariner troops at start of battle.", PartyRole.PartyLeader, 20f, EffectIncrementType.Add, TroopUsageFlags.Melee, TroopUsageFlags.Undefined, PerkObject.EffectEnvironment.NavalOnly, PerkObject.EffectEnvironment.NavalOnly);
			this._sunnyDisposition.Initialize("{=MKOmGiqt}Sunny Disposition", NavalSkills.Mariner, NavalPerks.GetTierCost(3), this._axeOfTheNorthwind, "{=VB9rTE73}{VALUE}% damage dealt by swords.", PartyRole.Personal, 0.2f, EffectIncrementType.AddFactor, "{=BYY8MiFe}{VALUE} morale for regular troops at start of battle.", PartyRole.PartyLeader, 20f, EffectIncrementType.Add, TroopUsageFlags.Melee, TroopUsageFlags.Undefined, PerkObject.EffectEnvironment.NavalOnly, PerkObject.EffectEnvironment.NavalOnly);
			this._enemyOfTheWood.Initialize("{=Tf7zOvfL}Enemy of the Wood", NavalSkills.Mariner, NavalPerks.GetTierCost(4), this._navalFightingTraining, "{=McqgoySh}{VALUE} morale to enemy for each ship destroyed in battle.", PartyRole.ArmyCommander, -10f, EffectIncrementType.Add, "{=6YsSNwTW}{VALUE}% fire damage dealt by your ship and crew to enemy sails.", PartyRole.Captain, 0.25f, EffectIncrementType.AddFactor, TroopUsageFlags.Any, TroopUsageFlags.Any, PerkObject.EffectEnvironment.NavalOnly, PerkObject.EffectEnvironment.NavalOnly);
			this._navalFightingTraining.Initialize("{=cvOhFtKn}Naval Fighting Training", NavalSkills.Mariner, NavalPerks.GetTierCost(4), this._enemyOfTheWood, "{=pRTSU12h}{VALUE}% to xp gained by party companions after each naval battle.", PartyRole.PartyLeader, 0.1f, EffectIncrementType.AddFactor, "{=F8cJJlZn}{VALUE}% Increase to militia veterancy in coastal settlements.", PartyRole.Governor, 0.1f, EffectIncrementType.AddFactor, TroopUsageFlags.Undefined, TroopUsageFlags.Undefined, PerkObject.EffectEnvironment.NavalOnly, PerkObject.EffectEnvironment.All);
			this._terrorOfTheSeas.Initialize("{=nUUAag3J}Terror of the Seas", NavalSkills.Mariner, NavalPerks.GetTierCost(5), this._rallyingCry, "{=VAFEpyau}{VALUE}% to morale loss suffered by enemy ships in battle.", PartyRole.PartyLeader, 0.2f, EffectIncrementType.AddFactor, "{=hMFAmWkE}{VALUE}% melee damage taken by crew while on enemy ships.", PartyRole.Captain, -0.1f, EffectIncrementType.AddFactor, TroopUsageFlags.Any, TroopUsageFlags.Any, PerkObject.EffectEnvironment.NavalOnly, PerkObject.EffectEnvironment.NavalOnly);
			this._rallyingCry.Initialize("{=5S1QiUvh}Rallying Cry", NavalSkills.Mariner, NavalPerks.GetTierCost(5), this._terrorOfTheSeas, "{=GTY1d7RX}{VALUE}% morale boost for crew while on own ship.", PartyRole.Captain, 0.2f, EffectIncrementType.AddFactor, "{=GX5M0gbo}{VALUE}% melee damage taken by crew while on own ships.", PartyRole.Captain, -0.1f, EffectIncrementType.AddFactor, TroopUsageFlags.Any, TroopUsageFlags.Any, PerkObject.EffectEnvironment.NavalOnly, PerkObject.EffectEnvironment.NavalOnly);
			this._shatteringBlow.Initialize("{=mbaYZ0QB}Shattering Blow", NavalSkills.Mariner, NavalPerks.GetTierCost(6), this._shatteringVolley, "{=MUsv10MO}{VALUE}% armor penetration for melee weapons.", PartyRole.Personal, 0.5f, EffectIncrementType.AddFactor, "{=vmBVfzVL}{VALUE}% armor penetration for melee weapons wielded by crew.", PartyRole.Captain, 0.5f, EffectIncrementType.AddFactor, TroopUsageFlags.Melee, TroopUsageFlags.Melee, PerkObject.EffectEnvironment.NavalOnly, PerkObject.EffectEnvironment.NavalOnly);
			this._shatteringVolley.Initialize("{=InUgc3PT}Shattering Volley", NavalSkills.Mariner, NavalPerks.GetTierCost(6), this._shatteringBlow, "{=pKk0fKba}{VALUE}% armor penetration for ranged weapons.", PartyRole.Personal, 0.5f, EffectIncrementType.AddFactor, "{=MzQBOs13}{VALUE}% armor penetration for ranged weapons wielded by crew.", PartyRole.Captain, 0.5f, EffectIncrementType.AddFactor, TroopUsageFlags.Ranged, TroopUsageFlags.Ranged, PerkObject.EffectEnvironment.NavalOnly, PerkObject.EffectEnvironment.NavalOnly);
			this._arr.Initialize("{=OlvwVG3b}Arr!", NavalSkills.Mariner, NavalPerks.GetTierCost(7), this._pirateHunter, "{=Sa7FPVnT}Surrendering pirate parties can be recruited.", PartyRole.Personal, 0f, EffectIncrementType.Add, "{=eHg3h3j7}{VALUE}% xp gain after each battle for mariner troops under character's command.", PartyRole.Captain, 0.15f, EffectIncrementType.AddFactor, TroopUsageFlags.Undefined, TroopUsageFlags.Any, PerkObject.EffectEnvironment.NavalOnly, PerkObject.EffectEnvironment.NavalOnly);
			this._pirateHunter.Initialize("{=qlMgDT7y}Pirate Hunter", NavalSkills.Mariner, NavalPerks.GetTierCost(7), this._arr, "{=HnyLGFbu}{VALUE}% bonus when crew is sent to confront pirates.", PartyRole.PartyLeader, 0.2f, EffectIncrementType.AddFactor, "{=sIOdlPOA}{VALUE}% xp gain after each battle for regular troops under character's command.", PartyRole.Captain, 0.1f, EffectIncrementType.AddFactor, TroopUsageFlags.Undefined, TroopUsageFlags.Any, PerkObject.EffectEnvironment.NavalOnly, PerkObject.EffectEnvironment.NavalOnly);
			this._boardingMaster.Initialize("{=gkJ1fRSM}Boarding Master", NavalSkills.Mariner, NavalPerks.GetTierCost(8), this._homeTurfAdvantage, "{=HAbSFYFz}{VALUE}% melee damage dealt by character when fighting on other ships.", PartyRole.Personal, 0.15f, EffectIncrementType.AddFactor, "{=pR8afW3c}{VALUE}% melee damage dealt by crew when fighting on other ships.", PartyRole.Captain, 0.15f, EffectIncrementType.AddFactor, TroopUsageFlags.Melee, TroopUsageFlags.Melee, PerkObject.EffectEnvironment.NavalOnly, PerkObject.EffectEnvironment.NavalOnly);
			this._homeTurfAdvantage.Initialize("{=n5g7EvDQ}Home Turf Advantage", NavalSkills.Mariner, NavalPerks.GetTierCost(8), this._boardingMaster, "{=RLrenzWj}{VALUE}% melee damage dealt by character when fighting on own ship.", PartyRole.Personal, 0.2f, EffectIncrementType.AddFactor, "{=8Qp9IKuG}{VALUE}% melee damage dealt by crew when fighting on own ship.", PartyRole.Captain, 0.2f, EffectIncrementType.AddFactor, TroopUsageFlags.Melee, TroopUsageFlags.Melee, PerkObject.EffectEnvironment.NavalOnly, PerkObject.EffectEnvironment.NavalOnly);
			this._mightyBlows.Initialize("{=RSMwW4mr}Mighty Blows", NavalSkills.Mariner, NavalPerks.GetTierCost(9), this._crewOfSpears, "{=YbAddajR}Better cleave with two handed weapons swings. (Two handed weapons lose {VALUE}% less damage when they cut through the first opponent.)", PartyRole.Personal, -0.5f, EffectIncrementType.AddFactor, "{=fjettvEU}{VALUE}% melee damage dealt by crew armed with two-handed weapons.", PartyRole.Captain, 0.15f, EffectIncrementType.AddFactor, TroopUsageFlags.TwoHandedUser, TroopUsageFlags.TwoHandedUser, PerkObject.EffectEnvironment.NavalOnly, PerkObject.EffectEnvironment.NavalOnly);
			this._crewOfSpears.Initialize("{=BDp8MzPJ}Crew of Spears", NavalSkills.Mariner, NavalPerks.GetTierCost(9), this._mightyBlows, "{=IQhRdMoc}Impale shields with thrown javelins, and throwing axes deals damage after if they break a shield.", PartyRole.Personal, 0f, EffectIncrementType.Add, "{=wMwRA172}{VALUE}% ranged damage dealt by crew armed with throwing weapons.", PartyRole.Captain, 0.15f, EffectIncrementType.AddFactor, TroopUsageFlags.ThrownUser, TroopUsageFlags.ThrownUser, PerkObject.EffectEnvironment.NavalOnly, PerkObject.EffectEnvironment.NavalOnly);
			this._theSkysFury.Initialize("{=fS6ZrhCH}The Sky's Fury", NavalSkills.Mariner, NavalPerks.GetTierCost(10), this._warriorsMight, "{=aP1gxbRF}{VALUE}% ranged damage dealt by character.", PartyRole.Personal, 0.15f, EffectIncrementType.AddFactor, "{=MHC4pkJE}{VALUE}% to bow and crossbow damage dealt by crew.", PartyRole.Captain, 0.15f, EffectIncrementType.AddFactor, TroopUsageFlags.Ranged, TroopUsageFlags.BowUser | TroopUsageFlags.CrossbowUser, PerkObject.EffectEnvironment.NavalOnly, PerkObject.EffectEnvironment.NavalOnly);
			this._warriorsMight.Initialize("{=CuNzwLc3}Warrior's Might", NavalSkills.Mariner, NavalPerks.GetTierCost(10), this._theSkysFury, "{=H7Hs2E3D}{VALUE}% melee damage dealt by character.", PartyRole.Personal, 0.2f, EffectIncrementType.AddFactor, "{=KvGLih9i}{VALUE}% to throwing damage dealt by crew.", PartyRole.Captain, 0.2f, EffectIncrementType.AddFactor, TroopUsageFlags.Melee, TroopUsageFlags.ThrownUser, PerkObject.EffectEnvironment.NavalOnly, PerkObject.EffectEnvironment.NavalOnly);
			this._merchantPrince.Initialize("{=P79raYEW}Merchant Prince", NavalSkills.Boatswain, NavalPerks.GetTierCost(1), this._masterShipwright, "{=UL4LyWhF}{VALUE}% to ship repair cost", PartyRole.FirstMate, -0.3f, EffectIncrementType.AddFactor, "{=bQ5iyRiM}{VALUE} denars for each ship bought or sold in governed settlement.", PartyRole.Governor, 500f, EffectIncrementType.Add, TroopUsageFlags.Undefined, TroopUsageFlags.Undefined, PerkObject.EffectEnvironment.All, PerkObject.EffectEnvironment.All);
			this._masterShipwright.Initialize("{=DQ7KWQJq}Master Shipwright", NavalSkills.Boatswain, NavalPerks.GetTierCost(1), this._merchantPrince, "{=R0akt6jI}{VALUE}% to cost of ship upgrades", PartyRole.FirstMate, -0.3f, EffectIncrementType.AddFactor, "{=WvBaUVAr}{VALUE} denars from each ship repaired at governed settlement", PartyRole.Governor, 30f, EffectIncrementType.Add, TroopUsageFlags.Undefined, TroopUsageFlags.Undefined, PerkObject.EffectEnvironment.All, PerkObject.EffectEnvironment.All);
			this._streamlinedOperations.Initialize("{=oUtZ27Id}Streamlined Operations", NavalSkills.Boatswain, NavalPerks.GetTierCost(2), this._wellStocked, "{=Trsw67ag}{VALUE}% ballista reload time.", PartyRole.Captain, 0.1f, EffectIncrementType.AddFactor, "{=ZWOY78k2}{VALUE}% to shipyard production rate in governed settlement.", PartyRole.Governor, 0.2f, EffectIncrementType.AddFactor, TroopUsageFlags.Any, TroopUsageFlags.Undefined, PerkObject.EffectEnvironment.NavalOnly, PerkObject.EffectEnvironment.All);
			this._wellStocked.Initialize("{=ReTUWtie}Well Stocked", NavalSkills.Boatswain, NavalPerks.GetTierCost(2), this._streamlinedOperations, "{=Myea2YPh}{VALUE}% ammunition per stack for crew under command.", PartyRole.FirstMate, 0.3f, EffectIncrementType.AddFactor, "{=4XCAUAee}{VALUE} extra ammunition per stack for thrown weapons of the crew.", PartyRole.FirstMate, 2f, EffectIncrementType.Add, TroopUsageFlags.Any, TroopUsageFlags.ThrownUser, PerkObject.EffectEnvironment.NavalOnly, PerkObject.EffectEnvironment.NavalOnly);
			this._navalHorde.Initialize("{=1uWha4cw}Naval Horde", NavalSkills.Boatswain, NavalPerks.GetTierCost(3), this._optimization, "{=1aCQf9Xf}{VALUE}% to wages for cavalry troops while at sea.", PartyRole.FirstMate, -0.3f, EffectIncrementType.AddFactor, "{=9Hsd1fuX}{VALUE}% to weight of mounts when in ship's cargo.", PartyRole.FirstMate, -0.3f, EffectIncrementType.AddFactor, TroopUsageFlags.Undefined, TroopUsageFlags.Undefined, PerkObject.EffectEnvironment.NavalOnly, PerkObject.EffectEnvironment.NavalOnly);
			this._optimization.Initialize("{=ON5j1Gwp}Optimization", NavalSkills.Boatswain, NavalPerks.GetTierCost(3), this._navalHorde, "{=KVrphJkB}{VALUE}% to wages of non-mariner troops while at sea.", PartyRole.FirstMate, -0.1f, EffectIncrementType.AddFactor, "{=wdnSjdLE}{VALUE}% to weight of pack animals and livestock when in ship's cargo", PartyRole.FirstMate, -0.3f, EffectIncrementType.AddFactor, TroopUsageFlags.Undefined, TroopUsageFlags.Undefined, PerkObject.EffectEnvironment.NavalOnly, PerkObject.EffectEnvironment.NavalOnly);
			this._gildedPurse.Initialize("{=tXOmhbFz}Gilded Purse", NavalSkills.Boatswain, NavalPerks.GetTierCost(4), this._veteransWisdom, "{=xI8UK8Wp}{VALUE}% to chance of capturing ships after battle.", PartyRole.PartyLeader, 0.25f, EffectIncrementType.AddFactor, "{=bUXtraYH}{VALUE}% to weight of trade goods in ship's cargo.", PartyRole.FirstMate, -0.15f, EffectIncrementType.AddFactor, TroopUsageFlags.Undefined, TroopUsageFlags.Undefined, PerkObject.EffectEnvironment.NavalOnly, PerkObject.EffectEnvironment.NavalOnly);
			this._veteransWisdom.Initialize("{=Nlz7g0GX}Veteran's Wisdom", NavalSkills.Boatswain, NavalPerks.GetTierCost(4), this._gildedPurse, "{=ziKgHMqy}Daily bonus of {VALUE}x character level xp to companions.", PartyRole.PartyLeader, 10f, EffectIncrementType.Add, "{=jzwCbxni}{VALUE}% overburden penalty for ships with too much cargo.", PartyRole.FirstMate, -0.2f, EffectIncrementType.AddFactor, TroopUsageFlags.Undefined, TroopUsageFlags.Undefined, PerkObject.EffectEnvironment.NavalOnly, PerkObject.EffectEnvironment.NavalOnly);
			this._shipwrightsInsight.Initialize("{=6gQTNK1Q}Shipwright's Insight", NavalSkills.Boatswain, NavalPerks.GetTierCost(5), this._specialArrows, "{=fEiCOPxK}{VALUE}% damage to hulls of enemy ships dealt by ballista.", PartyRole.Personal, 0.3f, EffectIncrementType.AddFactor, "{=9WinSM8I}{VALUE}% extra ammo for crew.", PartyRole.Captain, 0.25f, EffectIncrementType.AddFactor, TroopUsageFlags.Any, TroopUsageFlags.Ranged, PerkObject.EffectEnvironment.NavalOnly, PerkObject.EffectEnvironment.NavalOnly);
			this._specialArrows.Initialize("{=sSwzYLVp}Special Arrows", NavalSkills.Boatswain, NavalPerks.GetTierCost(5), this._shipwrightsInsight, "{=KqEZ5bht}{VALUE} armor for low-tier troops.", PartyRole.Captain, 5f, EffectIncrementType.Add, "{=8kHlbgJZ}{VALUE}% damage dealt by crew to enemy sails.", PartyRole.FirstMate, 0.4f, EffectIncrementType.AddFactor, TroopUsageFlags.Any, TroopUsageFlags.Any, PerkObject.EffectEnvironment.NavalOnly, PerkObject.EffectEnvironment.NavalOnly);
			this._smoothOperator.Initialize("{=k5xfZsXE}Smooth Operator", NavalSkills.Boatswain, NavalPerks.GetTierCost(6), this._accuracyTraining, "{=elLNH0Ys}{VALUE} ammo for ballista.", PartyRole.Captain, 5f, EffectIncrementType.Add, "{=JLP7pNIv}{VALUE}% food consumption at sea.", PartyRole.FirstMate, -0.3f, EffectIncrementType.AddFactor, TroopUsageFlags.Any, TroopUsageFlags.Undefined, PerkObject.EffectEnvironment.NavalOnly, PerkObject.EffectEnvironment.NavalOnly);
			this._accuracyTraining.Initialize("{=09T5s6fh}Accuracy Training", NavalSkills.Boatswain, NavalPerks.GetTierCost(6), this._smoothOperator, "{=TAcbw7Ac}{VALUE}% damage dealt to shields with ranged weapons wielded by crew.", PartyRole.Captain, 0.3f, EffectIncrementType.AddFactor, "{=MDDAbNbX}{VALUE} militia in coastal towns and villages.", PartyRole.Governor, 2f, EffectIncrementType.Add, TroopUsageFlags.Ranged, TroopUsageFlags.Undefined, PerkObject.EffectEnvironment.NavalOnly, PerkObject.EffectEnvironment.All);
			this._efficientCaptain.Initialize("{=bb4nRJwq}Efficient Captain", NavalSkills.Boatswain, NavalPerks.GetTierCost(7), this._popularCaptain, "{=OFa86K25}{VALUE}% upgrade cost for mariner troops.", PartyRole.PartyLeader, -0.3f, EffectIncrementType.AddFactor, "{=VbWCb1JQ}{VALUE} morale for the party while waiting in a port.", PartyRole.PartyLeader, 5f, EffectIncrementType.Add, TroopUsageFlags.Undefined, TroopUsageFlags.Undefined, PerkObject.EffectEnvironment.All, PerkObject.EffectEnvironment.NavalOnly);
			this._popularCaptain.Initialize("{=di0OsDy8}Popular Captain", NavalSkills.Boatswain, NavalPerks.GetTierCost(7), this._efficientCaptain, "{=V4ornHeA}{VALUE}% recruitment cost for mariner troops.", PartyRole.PartyLeader, -0.3f, EffectIncrementType.AddFactor, "{=oIWHDTkm}{VALUE}% combat deck size for the ship under the character's command.", PartyRole.PartyLeader, 0.05f, EffectIncrementType.AddFactor, TroopUsageFlags.Undefined, TroopUsageFlags.Any, PerkObject.EffectEnvironment.All, PerkObject.EffectEnvironment.NavalOnly);
			this._portAuthority.Initialize("{=MATYHBox}Port Authority", NavalSkills.Boatswain, NavalPerks.GetTierCost(8), this._blessingsOfTheSea, "{=2mzGeKT1}{VALUE} ship to command limit.", PartyRole.PartyLeader, 1f, EffectIncrementType.Add, "{=dW9eIKTx}{VALUE}% to production of walrus ivory and whale oil at villages of the governed settlement.", PartyRole.Governor, 0.15f, EffectIncrementType.AddFactor, TroopUsageFlags.Undefined, TroopUsageFlags.Undefined, PerkObject.EffectEnvironment.NavalOnly, PerkObject.EffectEnvironment.All);
			this._blessingsOfTheSea.Initialize("{=eeY1vDcp}Blessings Of The Sea", NavalSkills.Boatswain, NavalPerks.GetTierCost(8), this._portAuthority, "{=2mzGeKT1}{VALUE} ship to command limit.", PartyRole.PartyLeader, 1f, EffectIncrementType.Add, "{=astRi69P}{VALUE}% to production of fish at villages governed of the governed settlement.", PartyRole.Governor, 0.25f, EffectIncrementType.AddFactor, TroopUsageFlags.Undefined, TroopUsageFlags.Undefined, PerkObject.EffectEnvironment.NavalOnly, PerkObject.EffectEnvironment.All);
			this._shipwrightsHand.Initialize("{=2DY8xbnU}Shipwright's Hand", NavalSkills.Boatswain, NavalPerks.GetTierCost(9), this._salvage, "{=MsFlwAwg}Discarded ships repair party ships.", PartyRole.PartyLeader, 0f, EffectIncrementType.Add, "{=XSAXjPX3}{VALUE} recruit to garrison for each merchant convoy entering port.", PartyRole.Governor, 1f, EffectIncrementType.Add, TroopUsageFlags.Undefined, TroopUsageFlags.Undefined, PerkObject.EffectEnvironment.All, PerkObject.EffectEnvironment.All);
			this._salvage.Initialize("{=LkaTaAyq}Salvage", NavalSkills.Boatswain, NavalPerks.GetTierCost(9), this._shipwrightsHand, "{=0zuAboaA}Discarded ships provide influence.", PartyRole.PartyLeader, 0f, EffectIncrementType.Add, "{=L7uvT9VN}{VALUE} denars gained for each merchant convoy entering port", PartyRole.Governor, 40f, EffectIncrementType.Add, TroopUsageFlags.Undefined, TroopUsageFlags.Undefined, PerkObject.EffectEnvironment.All, PerkObject.EffectEnvironment.All);
			this._merchantFleet.Initialize("{=0xz4b4wl}Merchant Fleet", NavalSkills.Boatswain, NavalPerks.GetTierCost(10), this._resilience, "{=Iu7QpMVa}{VALUE} to command limit of ships in battle.", PartyRole.PartyLeader, 1f, EffectIncrementType.Add, "{=JfZESBwx}{VALUE} influence gained for each ship built in the governed settlement.", PartyRole.Governor, 5f, EffectIncrementType.Add, TroopUsageFlags.Undefined, TroopUsageFlags.Undefined, PerkObject.EffectEnvironment.NavalOnly, PerkObject.EffectEnvironment.All);
			this._resilience.Initialize("{=9mNUfKMo}Resilience", NavalSkills.Boatswain, NavalPerks.GetTierCost(10), this._merchantFleet, "{=qVyf6an2}{VALUE}% of the health points lost in a battle are recovered after a victory.", PartyRole.Personal, 0.3f, EffectIncrementType.AddFactor, "{=KkCqaWLc}{VALUE}% to troops' healing rate while at sea.", PartyRole.FirstMate, 0.3f, EffectIncrementType.AddFactor, TroopUsageFlags.Undefined, TroopUsageFlags.Undefined, PerkObject.EffectEnvironment.NavalOnly, PerkObject.EffectEnvironment.NavalOnly);
			this._navalBombardment.Initialize("{=21meODRf}Naval Bombardment", NavalSkills.Boatswain, NavalPerks.GetTierCost(11), null, "{=61FfgHSc}Shipboard ballistas fire during sieges", PartyRole.PartyLeader, 0f, EffectIncrementType.Add, "", PartyRole.None, 0f, EffectIncrementType.Invalid, TroopUsageFlags.Undefined, TroopUsageFlags.Undefined, PerkObject.EffectEnvironment.NavalOnly, PerkObject.EffectEnvironment.All);
			this._masterAngler.Initialize("{=DWBiOEdQ}Master Angler", NavalSkills.Shipmaster, NavalPerks.GetTierCost(1), this._oldSaltsTouch, "{=DrNqwl3D}{VALUE}% chance per hour of campaign time to catch fish while sailing on campaign map.", PartyRole.Navigator, 0.25f, EffectIncrementType.AddFactor, "{=CHCbc79h}{VALUE}% to catch brought in by fishing boats from settlements.", PartyRole.Governor, 0.15f, EffectIncrementType.AddFactor, TroopUsageFlags.Undefined, TroopUsageFlags.Undefined, PerkObject.EffectEnvironment.NavalOnly, PerkObject.EffectEnvironment.All);
			this._oldSaltsTouch.Initialize("{=vcyysBJb}Old Salt's Touch", NavalSkills.Shipmaster, NavalPerks.GetTierCost(1), this._masterAngler, "{=l6P2ivTu}{VALUE}% to travel speed at sea.", PartyRole.Navigator, 0.02f, EffectIncrementType.AddFactor, "{=1UIq6BRz}{VALUE}% to swimming endurance of crew", PartyRole.Captain, 0.3f, EffectIncrementType.AddFactor, TroopUsageFlags.Undefined, TroopUsageFlags.Any, PerkObject.EffectEnvironment.NavalOnly, PerkObject.EffectEnvironment.NavalOnly);
			this._ghostShip.Initialize("{=Sya9pgBv}Ghost Ship", NavalSkills.Shipmaster, NavalPerks.GetTierCost(2), this._windRider, "{=nTPPc5CT}{VALUE}% fewer troops lost when running a blockade and {VALUE}% chance to avoid leaving ships behind when escaping engagements.", PartyRole.Navigator, 0.2f, EffectIncrementType.AddFactor, "{=B9AfUcsl}{VALUE}% to campaign map speed of town's fishing boats.", PartyRole.Governor, 0.2f, EffectIncrementType.AddFactor, TroopUsageFlags.Undefined, TroopUsageFlags.Undefined, PerkObject.EffectEnvironment.NavalOnly, PerkObject.EffectEnvironment.All);
			this._windRider.Initialize("{=bIFiogWa}Wind Rider", NavalSkills.Shipmaster, NavalPerks.GetTierCost(2), this._ghostShip, "{=kIb7qvy8}{VALUE}% to deck movement penalty.", PartyRole.Personal, -0.5f, EffectIncrementType.AddFactor, "{=m2ZMZ27i}{VALUE}% to deck movement penalty for crew.", PartyRole.Captain, -0.5f, EffectIncrementType.AddFactor, TroopUsageFlags.Any, TroopUsageFlags.Any, PerkObject.EffectEnvironment.NavalOnly, PerkObject.EffectEnvironment.NavalOnly);
			this._riverRaider.Initialize("{=46X8OsCn}River Raider", NavalSkills.Shipmaster, NavalPerks.GetTierCost(3), this._nightRaider, "{=fMe3Yas2}{VALUE}% to coastal movement speed penalty.", PartyRole.Navigator, -0.03f, EffectIncrementType.AddFactor, "{=XbbSGawE}{VALUE}% to chance of capturing enemy troops as prisoners.", PartyRole.PartyLeader, 0.1f, EffectIncrementType.AddFactor, TroopUsageFlags.Undefined, TroopUsageFlags.Any, PerkObject.EffectEnvironment.NavalOnly, PerkObject.EffectEnvironment.NavalOnly);
			this._nightRaider.Initialize("{=MQlcI2bf}Night Raider", NavalSkills.Shipmaster, NavalPerks.GetTierCost(3), this._riverRaider, "{=CRSaWc9S}{VALUE}% to night spotting range penalty on campaign map.", PartyRole.Navigator, -0.5f, EffectIncrementType.AddFactor, "{=tYqawD5G}{VALUE} fish per day produced by coastal villages.", PartyRole.Governor, 5f, EffectIncrementType.Add, TroopUsageFlags.Undefined, TroopUsageFlags.Undefined, PerkObject.EffectEnvironment.NavalOnly, PerkObject.EffectEnvironment.All);
			this._windborne.Initialize("{=49NFcwEM}Windborne", NavalSkills.Shipmaster, NavalPerks.GetTierCost(4), this._shockAndAwe, "{=6JZ8ZAqD}{VALUE}% to sail forces in missions.", PartyRole.Captain, 0.2f, EffectIncrementType.AddFactor, "{=dnCVmLuI}{VALUE}% to duration of disorganized state while at sea.", PartyRole.Navigator, -0.5f, EffectIncrementType.AddFactor, TroopUsageFlags.Any, TroopUsageFlags.Undefined, PerkObject.EffectEnvironment.NavalOnly, PerkObject.EffectEnvironment.NavalOnly);
			this._shockAndAwe.Initialize("{=M1RMMBzF}Shock and Awe", NavalSkills.Shipmaster, NavalPerks.GetTierCost(4), this._windborne, "{=nxYOlJuf}{VALUE}% morale boost when ship rams enemy ship.", PartyRole.Captain, 0.3f, EffectIncrementType.AddFactor, "{=YEpGBEOb}{VALUE}% to speed on campaign map when against the wind.", PartyRole.Navigator, 0.1f, EffectIncrementType.AddFactor, TroopUsageFlags.Any, TroopUsageFlags.Undefined, PerkObject.EffectEnvironment.NavalOnly, PerkObject.EffectEnvironment.NavalOnly);
			this._theHelmsmansShield.Initialize("{=nO4nrVeF}The Helmsman's Shield", NavalSkills.Shipmaster, NavalPerks.GetTierCost(5), this._ravenEye, "{=IEQgidZB}{VALUE}% to ranged damage suffered by character while steering the ship.", PartyRole.Personal, -0.5f, EffectIncrementType.AddFactor, "{=ZV0bkXpX}{VALUE} prosperity for each fishing boat returning to port.", PartyRole.Governor, 1f, EffectIncrementType.Add, TroopUsageFlags.Any, TroopUsageFlags.Undefined, PerkObject.EffectEnvironment.NavalOnly, PerkObject.EffectEnvironment.All);
			this._ravenEye.Initialize("{=NMgbVLbx}Raven Eye", NavalSkills.Shipmaster, NavalPerks.GetTierCost(5), this._theHelmsmansShield, "{=zEJLYSYa}{VALUE}% to spotting range on campaign map.", PartyRole.Navigator, 0.2f, EffectIncrementType.AddFactor, "{=5bFACRPa}{VALUE} loyalty for each fishing boat returning to port.", PartyRole.Governor, 1f, EffectIncrementType.Add, TroopUsageFlags.Undefined, TroopUsageFlags.Undefined, PerkObject.EffectEnvironment.NavalOnly, PerkObject.EffectEnvironment.All);
			this._fairWinds.Initialize("{=LOZkPSV1}Fair Winds", NavalSkills.Shipmaster, NavalPerks.GetTierCost(6), this._favorableTide, "{=qC0VbVsB}{VALUE}% to campaign map travel speed when running before the wind.", PartyRole.Navigator, 0.1f, EffectIncrementType.AddFactor, "{=alTcdq2M}{VALUE}% to hearth growth rate in coastal villages", PartyRole.Governor, 0.1f, EffectIncrementType.AddFactor, TroopUsageFlags.Undefined, TroopUsageFlags.Undefined, PerkObject.EffectEnvironment.NavalOnly, PerkObject.EffectEnvironment.All);
			this._favorableTide.Initialize("{=uZo1RgiX}Favorable Tide", NavalSkills.Shipmaster, NavalPerks.GetTierCost(6), this._fairWinds, "{=MgNvqdV5}{VALUE}% to campaign map travel speed ", PartyRole.Navigator, 0.05f, EffectIncrementType.AddFactor, "{=5fwthk1U}{VALUE} building material in settlement for each merchant convoy visiting port", PartyRole.Governor, 1f, EffectIncrementType.Add, TroopUsageFlags.Undefined, TroopUsageFlags.Undefined, PerkObject.EffectEnvironment.NavalOnly, PerkObject.EffectEnvironment.All);
			this._unflinching.Initialize("{=WdFTSzc1}Unflinching", NavalSkills.Shipmaster, NavalPerks.GetTierCost(7), this._shoreMaster, "{=dpCdggb6}Halves disembarkation time", PartyRole.PartyLeader, -0.5f, EffectIncrementType.AddFactor, "", PartyRole.None, 0f, EffectIncrementType.Invalid, TroopUsageFlags.Undefined, TroopUsageFlags.Undefined, PerkObject.EffectEnvironment.All, PerkObject.EffectEnvironment.All);
			this._shoreMaster.Initialize("{=YluQBFDG}Shore Master", NavalSkills.Shipmaster, NavalPerks.GetTierCost(7), this._unflinching, "{=qhsfjbv6}{VALUE}% to ship recall time.", PartyRole.PartyLeader, -0.5f, EffectIncrementType.AddFactor, "{=mbT5BIx3}{VALUE}% to fleet size penalty for campaign map movement", PartyRole.Navigator, -0.3f, EffectIncrementType.AddFactor, TroopUsageFlags.Undefined, TroopUsageFlags.Undefined, PerkObject.EffectEnvironment.All, PerkObject.EffectEnvironment.NavalOnly);
			this._fleetCommander.Initialize("{=ZJyEHWfa}Fleet Commander", NavalSkills.Shipmaster, NavalPerks.GetTierCost(8), this._chainToOars, "{=mbT5BIx3}{VALUE}% to fleet size penalty for campaign map movement", PartyRole.PartyLeader, -0.3f, EffectIncrementType.AddFactor, "{=F4zoUlg1}{VALUE}% to skeleton crew requirement for any ship in party", PartyRole.PartyLeader, -0.2f, EffectIncrementType.AddFactor, TroopUsageFlags.Undefined, TroopUsageFlags.Undefined, PerkObject.EffectEnvironment.NavalOnly, PerkObject.EffectEnvironment.All);
			this._chainToOars.Initialize("{=R1izgjgK}Chain to Oars", NavalSkills.Shipmaster, NavalPerks.GetTierCost(8), this._fleetCommander, "{=vSJEt7l8}{VALUE}% to oar force in mission", PartyRole.Captain, 0.2f, EffectIncrementType.AddFactor, "{=vRjKbjOa}Prisoners help meet skeleton crew requirement", PartyRole.PartyLeader, 0f, EffectIncrementType.Add, TroopUsageFlags.Any, TroopUsageFlags.Undefined, PerkObject.EffectEnvironment.NavalOnly, PerkObject.EffectEnvironment.All);
			this._stormrider.Initialize("{=uLPXg0qS}Stormrider", NavalSkills.Shipmaster, NavalPerks.GetTierCost(9), this._masterAndCommander, "{=EAlm5gSh}{VALUE} xp gained by each troop once per day when entering storms", PartyRole.PartyLeader, 30f, EffectIncrementType.Add, "{=2mzGeKT1}{VALUE} ship to command limit.", PartyRole.PartyLeader, 1f, EffectIncrementType.Add, TroopUsageFlags.Undefined, TroopUsageFlags.Undefined, PerkObject.EffectEnvironment.NavalOnly, PerkObject.EffectEnvironment.NavalOnly);
			this._masterAndCommander.Initialize("{=tivTy0RA}Master and commander", NavalSkills.Shipmaster, NavalPerks.GetTierCost(9), this._stormrider, "{=dGZAPFdQ}{VALUE} xp gained by each troop per hour at sea", PartyRole.PartyLeader, 1f, EffectIncrementType.Add, "{=2mzGeKT1}{VALUE} ship to command limit.", PartyRole.PartyLeader, 1f, EffectIncrementType.Add, TroopUsageFlags.Undefined, TroopUsageFlags.Undefined, PerkObject.EffectEnvironment.NavalOnly, PerkObject.EffectEnvironment.NavalOnly);
			this._theCorsairsEdge.Initialize("{=JvwosrT8}The Corsair's Edge", NavalSkills.Shipmaster, NavalPerks.GetTierCost(10), this._seaborneFortress, "{=QUI46tx7}{VALUE}% damage when wielding one-handed weapons at sea", PartyRole.Personal, 0.1f, EffectIncrementType.AddFactor, "{=DRb8Us5b}{VALUE} fishing boat produced by each coastal settlement.", PartyRole.Governor, 1f, EffectIncrementType.Add, TroopUsageFlags.OneHandedUser, TroopUsageFlags.Undefined, PerkObject.EffectEnvironment.NavalOnly, PerkObject.EffectEnvironment.All);
			this._seaborneFortress.Initialize("{=Dyy3HcUI}Seaborne Fortress", NavalSkills.Shipmaster, NavalPerks.GetTierCost(10), this._theCorsairsEdge, "{=kAajH6yd}{VALUE}% to damage sustained by ships when crew is sent to confront the enemies.", PartyRole.PartyLeader, -0.1f, EffectIncrementType.AddFactor, "{=OszgWi0t}{VALUE}% to ranged damage taken by crew if not boarded.", PartyRole.Captain, -0.2f, EffectIncrementType.AddFactor, TroopUsageFlags.Undefined, TroopUsageFlags.Any, PerkObject.EffectEnvironment.NavalOnly, PerkObject.EffectEnvironment.NavalOnly);
			this._commodore.Initialize("{=NbZeB1RT}Commodore", NavalSkills.Shipmaster, NavalPerks.GetTierCost(11), null, "{=1g9TufnU}Flagship figurehead provides bonus to all allied ships.", PartyRole.ArmyCommander, 0f, EffectIncrementType.Add, "", PartyRole.None, 0f, EffectIncrementType.Invalid, TroopUsageFlags.Undefined, TroopUsageFlags.Undefined, PerkObject.EffectEnvironment.NavalOnly, PerkObject.EffectEnvironment.All);
		}

		// Token: 0x060016F7 RID: 5879 RVA: 0x0009E04B File Offset: 0x0009C24B
		private PerkObject Create(string stringId)
		{
			return Game.Current.ObjectManager.RegisterPresumedObject<PerkObject>(new PerkObject(stringId));
		}

		// Token: 0x060016F8 RID: 5880 RVA: 0x0009E062 File Offset: 0x0009C262
		private static int GetTierCost(int tierIndex)
		{
			return NavalPerks.TierSkillRequirements[tierIndex - 1];
		}

		// Token: 0x04000BCF RID: 3023
		private static readonly int[] TierSkillRequirements = new int[]
		{
			25,
			50,
			75,
			100,
			125,
			150,
			175,
			200,
			225,
			250,
			275,
			300
		};

		// Token: 0x04000BD0 RID: 3024
		private PerkObject _rollingThunder;

		// Token: 0x04000BD1 RID: 3025
		private PerkObject _piratesProwess;

		// Token: 0x04000BD2 RID: 3026
		private PerkObject _forceful;

		// Token: 0x04000BD3 RID: 3027
		private PerkObject _bruteForce;

		// Token: 0x04000BD4 RID: 3028
		private PerkObject _axeOfTheNorthwind;

		// Token: 0x04000BD5 RID: 3029
		private PerkObject _sunnyDisposition;

		// Token: 0x04000BD6 RID: 3030
		private PerkObject _enemyOfTheWood;

		// Token: 0x04000BD7 RID: 3031
		private PerkObject _navalFightingTraining;

		// Token: 0x04000BD8 RID: 3032
		private PerkObject _terrorOfTheSeas;

		// Token: 0x04000BD9 RID: 3033
		private PerkObject _rallyingCry;

		// Token: 0x04000BDA RID: 3034
		private PerkObject _shatteringBlow;

		// Token: 0x04000BDB RID: 3035
		private PerkObject _shatteringVolley;

		// Token: 0x04000BDC RID: 3036
		private PerkObject _arr;

		// Token: 0x04000BDD RID: 3037
		private PerkObject _pirateHunter;

		// Token: 0x04000BDE RID: 3038
		private PerkObject _boardingMaster;

		// Token: 0x04000BDF RID: 3039
		private PerkObject _homeTurfAdvantage;

		// Token: 0x04000BE0 RID: 3040
		private PerkObject _mightyBlows;

		// Token: 0x04000BE1 RID: 3041
		private PerkObject _crewOfSpears;

		// Token: 0x04000BE2 RID: 3042
		private PerkObject _theSkysFury;

		// Token: 0x04000BE3 RID: 3043
		private PerkObject _warriorsMight;

		// Token: 0x04000BE4 RID: 3044
		private PerkObject _merchantPrince;

		// Token: 0x04000BE5 RID: 3045
		private PerkObject _masterShipwright;

		// Token: 0x04000BE6 RID: 3046
		private PerkObject _streamlinedOperations;

		// Token: 0x04000BE7 RID: 3047
		private PerkObject _wellStocked;

		// Token: 0x04000BE8 RID: 3048
		private PerkObject _navalHorde;

		// Token: 0x04000BE9 RID: 3049
		private PerkObject _optimization;

		// Token: 0x04000BEA RID: 3050
		private PerkObject _gildedPurse;

		// Token: 0x04000BEB RID: 3051
		private PerkObject _veteransWisdom;

		// Token: 0x04000BEC RID: 3052
		private PerkObject _shipwrightsInsight;

		// Token: 0x04000BED RID: 3053
		private PerkObject _specialArrows;

		// Token: 0x04000BEE RID: 3054
		private PerkObject _smoothOperator;

		// Token: 0x04000BEF RID: 3055
		private PerkObject _accuracyTraining;

		// Token: 0x04000BF0 RID: 3056
		private PerkObject _efficientCaptain;

		// Token: 0x04000BF1 RID: 3057
		private PerkObject _popularCaptain;

		// Token: 0x04000BF2 RID: 3058
		private PerkObject _portAuthority;

		// Token: 0x04000BF3 RID: 3059
		private PerkObject _blessingsOfTheSea;

		// Token: 0x04000BF4 RID: 3060
		private PerkObject _shipwrightsHand;

		// Token: 0x04000BF5 RID: 3061
		private PerkObject _salvage;

		// Token: 0x04000BF6 RID: 3062
		private PerkObject _merchantFleet;

		// Token: 0x04000BF7 RID: 3063
		private PerkObject _resilience;

		// Token: 0x04000BF8 RID: 3064
		private PerkObject _navalBombardment;

		// Token: 0x04000BF9 RID: 3065
		private PerkObject _masterAngler;

		// Token: 0x04000BFA RID: 3066
		private PerkObject _oldSaltsTouch;

		// Token: 0x04000BFB RID: 3067
		private PerkObject _ghostShip;

		// Token: 0x04000BFC RID: 3068
		private PerkObject _windRider;

		// Token: 0x04000BFD RID: 3069
		private PerkObject _riverRaider;

		// Token: 0x04000BFE RID: 3070
		private PerkObject _nightRaider;

		// Token: 0x04000BFF RID: 3071
		private PerkObject _windborne;

		// Token: 0x04000C00 RID: 3072
		private PerkObject _shockAndAwe;

		// Token: 0x04000C01 RID: 3073
		private PerkObject _theHelmsmansShield;

		// Token: 0x04000C02 RID: 3074
		private PerkObject _ravenEye;

		// Token: 0x04000C03 RID: 3075
		private PerkObject _fairWinds;

		// Token: 0x04000C04 RID: 3076
		private PerkObject _favorableTide;

		// Token: 0x04000C05 RID: 3077
		private PerkObject _unflinching;

		// Token: 0x04000C06 RID: 3078
		private PerkObject _shoreMaster;

		// Token: 0x04000C07 RID: 3079
		private PerkObject _fleetCommander;

		// Token: 0x04000C08 RID: 3080
		private PerkObject _chainToOars;

		// Token: 0x04000C09 RID: 3081
		private PerkObject _stormrider;

		// Token: 0x04000C0A RID: 3082
		private PerkObject _masterAndCommander;

		// Token: 0x04000C0B RID: 3083
		private PerkObject _theCorsairsEdge;

		// Token: 0x04000C0C RID: 3084
		private PerkObject _seaborneFortress;

		// Token: 0x04000C0D RID: 3085
		private PerkObject _commodore;

		// Token: 0x020002A0 RID: 672
		public class Mariner
		{
			// Token: 0x17000428 RID: 1064
			// (get) Token: 0x06001D35 RID: 7477 RVA: 0x000C2415 File Offset: 0x000C0615
			public static PerkObject RollingThunder
			{
				get
				{
					return NavalPerks.Instance._rollingThunder;
				}
			}

			// Token: 0x17000429 RID: 1065
			// (get) Token: 0x06001D36 RID: 7478 RVA: 0x000C2421 File Offset: 0x000C0621
			public static PerkObject PiratesProwess
			{
				get
				{
					return NavalPerks.Instance._piratesProwess;
				}
			}

			// Token: 0x1700042A RID: 1066
			// (get) Token: 0x06001D37 RID: 7479 RVA: 0x000C242D File Offset: 0x000C062D
			public static PerkObject Forceful
			{
				get
				{
					return NavalPerks.Instance._forceful;
				}
			}

			// Token: 0x1700042B RID: 1067
			// (get) Token: 0x06001D38 RID: 7480 RVA: 0x000C2439 File Offset: 0x000C0639
			public static PerkObject BruteForce
			{
				get
				{
					return NavalPerks.Instance._bruteForce;
				}
			}

			// Token: 0x1700042C RID: 1068
			// (get) Token: 0x06001D39 RID: 7481 RVA: 0x000C2445 File Offset: 0x000C0645
			public static PerkObject AxeOfTheNorthwind
			{
				get
				{
					return NavalPerks.Instance._axeOfTheNorthwind;
				}
			}

			// Token: 0x1700042D RID: 1069
			// (get) Token: 0x06001D3A RID: 7482 RVA: 0x000C2451 File Offset: 0x000C0651
			public static PerkObject SunnyDisposition
			{
				get
				{
					return NavalPerks.Instance._sunnyDisposition;
				}
			}

			// Token: 0x1700042E RID: 1070
			// (get) Token: 0x06001D3B RID: 7483 RVA: 0x000C245D File Offset: 0x000C065D
			public static PerkObject EnemyOfTheWood
			{
				get
				{
					return NavalPerks.Instance._enemyOfTheWood;
				}
			}

			// Token: 0x1700042F RID: 1071
			// (get) Token: 0x06001D3C RID: 7484 RVA: 0x000C2469 File Offset: 0x000C0669
			public static PerkObject NavalFightingTraining
			{
				get
				{
					return NavalPerks.Instance._navalFightingTraining;
				}
			}

			// Token: 0x17000430 RID: 1072
			// (get) Token: 0x06001D3D RID: 7485 RVA: 0x000C2475 File Offset: 0x000C0675
			public static PerkObject TerrorOfTheSeas
			{
				get
				{
					return NavalPerks.Instance._terrorOfTheSeas;
				}
			}

			// Token: 0x17000431 RID: 1073
			// (get) Token: 0x06001D3E RID: 7486 RVA: 0x000C2481 File Offset: 0x000C0681
			public static PerkObject RallyingCry
			{
				get
				{
					return NavalPerks.Instance._rallyingCry;
				}
			}

			// Token: 0x17000432 RID: 1074
			// (get) Token: 0x06001D3F RID: 7487 RVA: 0x000C248D File Offset: 0x000C068D
			public static PerkObject ShatteringBlow
			{
				get
				{
					return NavalPerks.Instance._shatteringBlow;
				}
			}

			// Token: 0x17000433 RID: 1075
			// (get) Token: 0x06001D40 RID: 7488 RVA: 0x000C2499 File Offset: 0x000C0699
			public static PerkObject ShatteringVolley
			{
				get
				{
					return NavalPerks.Instance._shatteringVolley;
				}
			}

			// Token: 0x17000434 RID: 1076
			// (get) Token: 0x06001D41 RID: 7489 RVA: 0x000C24A5 File Offset: 0x000C06A5
			public static PerkObject Arr
			{
				get
				{
					return NavalPerks.Instance._arr;
				}
			}

			// Token: 0x17000435 RID: 1077
			// (get) Token: 0x06001D42 RID: 7490 RVA: 0x000C24B1 File Offset: 0x000C06B1
			public static PerkObject PirateHunter
			{
				get
				{
					return NavalPerks.Instance._pirateHunter;
				}
			}

			// Token: 0x17000436 RID: 1078
			// (get) Token: 0x06001D43 RID: 7491 RVA: 0x000C24BD File Offset: 0x000C06BD
			public static PerkObject BoardingMaster
			{
				get
				{
					return NavalPerks.Instance._boardingMaster;
				}
			}

			// Token: 0x17000437 RID: 1079
			// (get) Token: 0x06001D44 RID: 7492 RVA: 0x000C24C9 File Offset: 0x000C06C9
			public static PerkObject HomeTurfAdvantage
			{
				get
				{
					return NavalPerks.Instance._homeTurfAdvantage;
				}
			}

			// Token: 0x17000438 RID: 1080
			// (get) Token: 0x06001D45 RID: 7493 RVA: 0x000C24D5 File Offset: 0x000C06D5
			public static PerkObject MightyBlows
			{
				get
				{
					return NavalPerks.Instance._mightyBlows;
				}
			}

			// Token: 0x17000439 RID: 1081
			// (get) Token: 0x06001D46 RID: 7494 RVA: 0x000C24E1 File Offset: 0x000C06E1
			public static PerkObject CrewOfSpears
			{
				get
				{
					return NavalPerks.Instance._crewOfSpears;
				}
			}

			// Token: 0x1700043A RID: 1082
			// (get) Token: 0x06001D47 RID: 7495 RVA: 0x000C24ED File Offset: 0x000C06ED
			public static PerkObject TheSkysFury
			{
				get
				{
					return NavalPerks.Instance._theSkysFury;
				}
			}

			// Token: 0x1700043B RID: 1083
			// (get) Token: 0x06001D48 RID: 7496 RVA: 0x000C24F9 File Offset: 0x000C06F9
			public static PerkObject WarriorsMight
			{
				get
				{
					return NavalPerks.Instance._warriorsMight;
				}
			}
		}

		// Token: 0x020002A1 RID: 673
		public class Boatswain
		{
			// Token: 0x1700043C RID: 1084
			// (get) Token: 0x06001D4A RID: 7498 RVA: 0x000C250D File Offset: 0x000C070D
			public static PerkObject MerchantPrince
			{
				get
				{
					return NavalPerks.Instance._merchantPrince;
				}
			}

			// Token: 0x1700043D RID: 1085
			// (get) Token: 0x06001D4B RID: 7499 RVA: 0x000C2519 File Offset: 0x000C0719
			public static PerkObject MasterShipwright
			{
				get
				{
					return NavalPerks.Instance._masterShipwright;
				}
			}

			// Token: 0x1700043E RID: 1086
			// (get) Token: 0x06001D4C RID: 7500 RVA: 0x000C2525 File Offset: 0x000C0725
			public static PerkObject StreamlinedOperations
			{
				get
				{
					return NavalPerks.Instance._streamlinedOperations;
				}
			}

			// Token: 0x1700043F RID: 1087
			// (get) Token: 0x06001D4D RID: 7501 RVA: 0x000C2531 File Offset: 0x000C0731
			public static PerkObject WellStocked
			{
				get
				{
					return NavalPerks.Instance._wellStocked;
				}
			}

			// Token: 0x17000440 RID: 1088
			// (get) Token: 0x06001D4E RID: 7502 RVA: 0x000C253D File Offset: 0x000C073D
			public static PerkObject NavalHorde
			{
				get
				{
					return NavalPerks.Instance._navalHorde;
				}
			}

			// Token: 0x17000441 RID: 1089
			// (get) Token: 0x06001D4F RID: 7503 RVA: 0x000C2549 File Offset: 0x000C0749
			public static PerkObject Optimization
			{
				get
				{
					return NavalPerks.Instance._optimization;
				}
			}

			// Token: 0x17000442 RID: 1090
			// (get) Token: 0x06001D50 RID: 7504 RVA: 0x000C2555 File Offset: 0x000C0755
			public static PerkObject GildedPurse
			{
				get
				{
					return NavalPerks.Instance._gildedPurse;
				}
			}

			// Token: 0x17000443 RID: 1091
			// (get) Token: 0x06001D51 RID: 7505 RVA: 0x000C2561 File Offset: 0x000C0761
			public static PerkObject VeteransWisdom
			{
				get
				{
					return NavalPerks.Instance._veteransWisdom;
				}
			}

			// Token: 0x17000444 RID: 1092
			// (get) Token: 0x06001D52 RID: 7506 RVA: 0x000C256D File Offset: 0x000C076D
			public static PerkObject ShipwrightsInsight
			{
				get
				{
					return NavalPerks.Instance._shipwrightsInsight;
				}
			}

			// Token: 0x17000445 RID: 1093
			// (get) Token: 0x06001D53 RID: 7507 RVA: 0x000C2579 File Offset: 0x000C0779
			public static PerkObject SpecialArrows
			{
				get
				{
					return NavalPerks.Instance._specialArrows;
				}
			}

			// Token: 0x17000446 RID: 1094
			// (get) Token: 0x06001D54 RID: 7508 RVA: 0x000C2585 File Offset: 0x000C0785
			public static PerkObject SmoothOperator
			{
				get
				{
					return NavalPerks.Instance._smoothOperator;
				}
			}

			// Token: 0x17000447 RID: 1095
			// (get) Token: 0x06001D55 RID: 7509 RVA: 0x000C2591 File Offset: 0x000C0791
			public static PerkObject AccuracyTraining
			{
				get
				{
					return NavalPerks.Instance._accuracyTraining;
				}
			}

			// Token: 0x17000448 RID: 1096
			// (get) Token: 0x06001D56 RID: 7510 RVA: 0x000C259D File Offset: 0x000C079D
			public static PerkObject EfficientCaptain
			{
				get
				{
					return NavalPerks.Instance._efficientCaptain;
				}
			}

			// Token: 0x17000449 RID: 1097
			// (get) Token: 0x06001D57 RID: 7511 RVA: 0x000C25A9 File Offset: 0x000C07A9
			public static PerkObject PopularCaptain
			{
				get
				{
					return NavalPerks.Instance._popularCaptain;
				}
			}

			// Token: 0x1700044A RID: 1098
			// (get) Token: 0x06001D58 RID: 7512 RVA: 0x000C25B5 File Offset: 0x000C07B5
			public static PerkObject PortAuthority
			{
				get
				{
					return NavalPerks.Instance._portAuthority;
				}
			}

			// Token: 0x1700044B RID: 1099
			// (get) Token: 0x06001D59 RID: 7513 RVA: 0x000C25C1 File Offset: 0x000C07C1
			public static PerkObject BlessingsOfTheSea
			{
				get
				{
					return NavalPerks.Instance._blessingsOfTheSea;
				}
			}

			// Token: 0x1700044C RID: 1100
			// (get) Token: 0x06001D5A RID: 7514 RVA: 0x000C25CD File Offset: 0x000C07CD
			public static PerkObject ShipwrightsHand
			{
				get
				{
					return NavalPerks.Instance._shipwrightsHand;
				}
			}

			// Token: 0x1700044D RID: 1101
			// (get) Token: 0x06001D5B RID: 7515 RVA: 0x000C25D9 File Offset: 0x000C07D9
			public static PerkObject Salvage
			{
				get
				{
					return NavalPerks.Instance._salvage;
				}
			}

			// Token: 0x1700044E RID: 1102
			// (get) Token: 0x06001D5C RID: 7516 RVA: 0x000C25E5 File Offset: 0x000C07E5
			public static PerkObject MerchantFleet
			{
				get
				{
					return NavalPerks.Instance._merchantFleet;
				}
			}

			// Token: 0x1700044F RID: 1103
			// (get) Token: 0x06001D5D RID: 7517 RVA: 0x000C25F1 File Offset: 0x000C07F1
			public static PerkObject Resilience
			{
				get
				{
					return NavalPerks.Instance._resilience;
				}
			}

			// Token: 0x17000450 RID: 1104
			// (get) Token: 0x06001D5E RID: 7518 RVA: 0x000C25FD File Offset: 0x000C07FD
			public static PerkObject NavalBombardment
			{
				get
				{
					return NavalPerks.Instance._navalBombardment;
				}
			}
		}

		// Token: 0x020002A2 RID: 674
		public class Shipmaster
		{
			// Token: 0x17000451 RID: 1105
			// (get) Token: 0x06001D60 RID: 7520 RVA: 0x000C2611 File Offset: 0x000C0811
			public static PerkObject MasterAngler
			{
				get
				{
					return NavalPerks.Instance._masterAngler;
				}
			}

			// Token: 0x17000452 RID: 1106
			// (get) Token: 0x06001D61 RID: 7521 RVA: 0x000C261D File Offset: 0x000C081D
			public static PerkObject OldSaltsTouch
			{
				get
				{
					return NavalPerks.Instance._oldSaltsTouch;
				}
			}

			// Token: 0x17000453 RID: 1107
			// (get) Token: 0x06001D62 RID: 7522 RVA: 0x000C2629 File Offset: 0x000C0829
			public static PerkObject GhostShip
			{
				get
				{
					return NavalPerks.Instance._ghostShip;
				}
			}

			// Token: 0x17000454 RID: 1108
			// (get) Token: 0x06001D63 RID: 7523 RVA: 0x000C2635 File Offset: 0x000C0835
			public static PerkObject WindRider
			{
				get
				{
					return NavalPerks.Instance._windRider;
				}
			}

			// Token: 0x17000455 RID: 1109
			// (get) Token: 0x06001D64 RID: 7524 RVA: 0x000C2641 File Offset: 0x000C0841
			public static PerkObject RiverRaider
			{
				get
				{
					return NavalPerks.Instance._riverRaider;
				}
			}

			// Token: 0x17000456 RID: 1110
			// (get) Token: 0x06001D65 RID: 7525 RVA: 0x000C264D File Offset: 0x000C084D
			public static PerkObject NightRaider
			{
				get
				{
					return NavalPerks.Instance._nightRaider;
				}
			}

			// Token: 0x17000457 RID: 1111
			// (get) Token: 0x06001D66 RID: 7526 RVA: 0x000C2659 File Offset: 0x000C0859
			public static PerkObject Windborne
			{
				get
				{
					return NavalPerks.Instance._windborne;
				}
			}

			// Token: 0x17000458 RID: 1112
			// (get) Token: 0x06001D67 RID: 7527 RVA: 0x000C2665 File Offset: 0x000C0865
			public static PerkObject ShockAndAwe
			{
				get
				{
					return NavalPerks.Instance._shockAndAwe;
				}
			}

			// Token: 0x17000459 RID: 1113
			// (get) Token: 0x06001D68 RID: 7528 RVA: 0x000C2671 File Offset: 0x000C0871
			public static PerkObject TheHelmsmansShield
			{
				get
				{
					return NavalPerks.Instance._theHelmsmansShield;
				}
			}

			// Token: 0x1700045A RID: 1114
			// (get) Token: 0x06001D69 RID: 7529 RVA: 0x000C267D File Offset: 0x000C087D
			public static PerkObject RavenEye
			{
				get
				{
					return NavalPerks.Instance._ravenEye;
				}
			}

			// Token: 0x1700045B RID: 1115
			// (get) Token: 0x06001D6A RID: 7530 RVA: 0x000C2689 File Offset: 0x000C0889
			public static PerkObject FairWinds
			{
				get
				{
					return NavalPerks.Instance._fairWinds;
				}
			}

			// Token: 0x1700045C RID: 1116
			// (get) Token: 0x06001D6B RID: 7531 RVA: 0x000C2695 File Offset: 0x000C0895
			public static PerkObject FavorableTide
			{
				get
				{
					return NavalPerks.Instance._favorableTide;
				}
			}

			// Token: 0x1700045D RID: 1117
			// (get) Token: 0x06001D6C RID: 7532 RVA: 0x000C26A1 File Offset: 0x000C08A1
			public static PerkObject Unflinching
			{
				get
				{
					return NavalPerks.Instance._unflinching;
				}
			}

			// Token: 0x1700045E RID: 1118
			// (get) Token: 0x06001D6D RID: 7533 RVA: 0x000C26AD File Offset: 0x000C08AD
			public static PerkObject ShoreMaster
			{
				get
				{
					return NavalPerks.Instance._shoreMaster;
				}
			}

			// Token: 0x1700045F RID: 1119
			// (get) Token: 0x06001D6E RID: 7534 RVA: 0x000C26B9 File Offset: 0x000C08B9
			public static PerkObject FleetCommander
			{
				get
				{
					return NavalPerks.Instance._fleetCommander;
				}
			}

			// Token: 0x17000460 RID: 1120
			// (get) Token: 0x06001D6F RID: 7535 RVA: 0x000C26C5 File Offset: 0x000C08C5
			public static PerkObject ChainToOars
			{
				get
				{
					return NavalPerks.Instance._chainToOars;
				}
			}

			// Token: 0x17000461 RID: 1121
			// (get) Token: 0x06001D70 RID: 7536 RVA: 0x000C26D1 File Offset: 0x000C08D1
			public static PerkObject Stormrider
			{
				get
				{
					return NavalPerks.Instance._stormrider;
				}
			}

			// Token: 0x17000462 RID: 1122
			// (get) Token: 0x06001D71 RID: 7537 RVA: 0x000C26DD File Offset: 0x000C08DD
			public static PerkObject MasterAndCommander
			{
				get
				{
					return NavalPerks.Instance._masterAndCommander;
				}
			}

			// Token: 0x17000463 RID: 1123
			// (get) Token: 0x06001D72 RID: 7538 RVA: 0x000C26E9 File Offset: 0x000C08E9
			public static PerkObject TheCorsairsEdge
			{
				get
				{
					return NavalPerks.Instance._theCorsairsEdge;
				}
			}

			// Token: 0x17000464 RID: 1124
			// (get) Token: 0x06001D73 RID: 7539 RVA: 0x000C26F5 File Offset: 0x000C08F5
			public static PerkObject SeaborneFortress
			{
				get
				{
					return NavalPerks.Instance._seaborneFortress;
				}
			}

			// Token: 0x17000465 RID: 1125
			// (get) Token: 0x06001D74 RID: 7540 RVA: 0x000C2701 File Offset: 0x000C0901
			public static PerkObject Commodore
			{
				get
				{
					return NavalPerks.Instance._commodore;
				}
			}
		}
	}
}
