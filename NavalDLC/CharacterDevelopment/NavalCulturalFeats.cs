using System;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.Core;

namespace NavalDLC.CharacterDevelopment
{
	// Token: 0x0200015E RID: 350
	public class NavalCulturalFeats
	{
		// Token: 0x170003E3 RID: 995
		// (get) Token: 0x060016EA RID: 5866 RVA: 0x0009CB2E File Offset: 0x0009AD2E
		public static NavalCulturalFeats Instance
		{
			get
			{
				return NavalDLCManager.Instance.NavalCulturalFeats;
			}
		}

		// Token: 0x170003E4 RID: 996
		// (get) Token: 0x060016EB RID: 5867 RVA: 0x0009CB3A File Offset: 0x0009AD3A
		public static FeatObject NordHostileActionBonusFeat
		{
			get
			{
				return NavalCulturalFeats.Instance._nordHostileActionBonusLootFeat;
			}
		}

		// Token: 0x170003E5 RID: 997
		// (get) Token: 0x060016EC RID: 5868 RVA: 0x0009CB46 File Offset: 0x0009AD46
		public static FeatObject NordHostileActionSpeedFeat
		{
			get
			{
				return NavalCulturalFeats.Instance._nordHostileActionSpeedFeat;
			}
		}

		// Token: 0x170003E6 RID: 998
		// (get) Token: 0x060016ED RID: 5869 RVA: 0x0009CB52 File Offset: 0x0009AD52
		public static FeatObject NordShipMovementFeat
		{
			get
			{
				return NavalCulturalFeats.Instance._nordShipMovementFeat;
			}
		}

		// Token: 0x170003E7 RID: 999
		// (get) Token: 0x060016EE RID: 5870 RVA: 0x0009CB5E File Offset: 0x0009AD5E
		public static FeatObject NordArmyCohesionFeat
		{
			get
			{
				return NavalCulturalFeats.Instance._nordArmyCohesionFeat;
			}
		}

		// Token: 0x060016EF RID: 5871 RVA: 0x0009CB6A File Offset: 0x0009AD6A
		public NavalCulturalFeats()
		{
			this.RegisterAll();
			this.InitializeAll();
		}

		// Token: 0x060016F0 RID: 5872 RVA: 0x0009CB80 File Offset: 0x0009AD80
		private void RegisterAll()
		{
			this._nordHostileActionBonusLootFeat = this.Create("nord_hostile_action_bonus");
			this._nordHostileActionSpeedFeat = this.Create("nord_hostile_action_speed");
			this._nordShipMovementFeat = this.Create("nord_ship_movemenet_increase");
			this._nordArmyCohesionFeat = this.Create("nord_decreased_cohesion_rate");
		}

		// Token: 0x060016F1 RID: 5873 RVA: 0x0009CBD1 File Offset: 0x0009ADD1
		private FeatObject Create(string stringId)
		{
			return Game.Current.ObjectManager.RegisterPresumedObject<FeatObject>(new FeatObject(stringId));
		}

		// Token: 0x060016F2 RID: 5874 RVA: 0x0009CBE8 File Offset: 0x0009ADE8
		private void InitializeAll()
		{
			this._nordHostileActionSpeedFeat.Initialize("{=!}nord_hostile_action_speed", "{=eI8zKXld}20% raid speed bonus while raiding.", 0.2f, true, FeatObject.AdditionType.AddFactor);
			this._nordHostileActionBonusLootFeat.Initialize("{=!}nord_hostile_action_bonus", "{=hUSnaX6O}+30% more loot from villages, villagers and caravans.", 0.3f, true, FeatObject.AdditionType.AddFactor);
			this._nordShipMovementFeat.Initialize("{=!}nord_ship_movemenet_increase", "{=bEw6FNpM}20% ship movement speed in rivers and coastal seas.", 0.1f, true, FeatObject.AdditionType.AddFactor);
			this._nordArmyCohesionFeat.Initialize("{=!}nord_decreased_cohesion_rate", "{=AnanB4d6}Armies that are commanded by a Nord commander lose 30% more cohesion on land.", -0.3f, false, FeatObject.AdditionType.AddFactor);
		}

		// Token: 0x04000BCB RID: 3019
		private FeatObject _nordHostileActionBonusLootFeat;

		// Token: 0x04000BCC RID: 3020
		private FeatObject _nordHostileActionSpeedFeat;

		// Token: 0x04000BCD RID: 3021
		private FeatObject _nordShipMovementFeat;

		// Token: 0x04000BCE RID: 3022
		private FeatObject _nordArmyCohesionFeat;
	}
}
