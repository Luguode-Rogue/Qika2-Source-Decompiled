using System;
using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.Siege
{
	// Token: 0x020002EE RID: 750
	public class DefaultSiegeStrategies
	{
		// Token: 0x170009E3 RID: 2531
		// (get) Token: 0x06002914 RID: 10516 RVA: 0x000AB5B5 File Offset: 0x000A97B5
		private static DefaultSiegeStrategies Instance
		{
			get
			{
				return Campaign.Current.DefaultSiegeStrategies;
			}
		}

		// Token: 0x170009E4 RID: 2532
		// (get) Token: 0x06002915 RID: 10517 RVA: 0x000AB5C1 File Offset: 0x000A97C1
		public static SiegeStrategy PreserveStrength
		{
			get
			{
				return DefaultSiegeStrategies.Instance._preserveStrength;
			}
		}

		// Token: 0x170009E5 RID: 2533
		// (get) Token: 0x06002916 RID: 10518 RVA: 0x000AB5CD File Offset: 0x000A97CD
		public static SiegeStrategy PrepareAgainstAssault
		{
			get
			{
				return DefaultSiegeStrategies.Instance._prepareAgainstAssault;
			}
		}

		// Token: 0x170009E6 RID: 2534
		// (get) Token: 0x06002917 RID: 10519 RVA: 0x000AB5D9 File Offset: 0x000A97D9
		public static SiegeStrategy CounterBombardment
		{
			get
			{
				return DefaultSiegeStrategies.Instance._counterBombardment;
			}
		}

		// Token: 0x170009E7 RID: 2535
		// (get) Token: 0x06002918 RID: 10520 RVA: 0x000AB5E5 File Offset: 0x000A97E5
		public static SiegeStrategy PrepareAssault
		{
			get
			{
				return DefaultSiegeStrategies.Instance._prepareAssault;
			}
		}

		// Token: 0x170009E8 RID: 2536
		// (get) Token: 0x06002919 RID: 10521 RVA: 0x000AB5F1 File Offset: 0x000A97F1
		public static SiegeStrategy BreachWalls
		{
			get
			{
				return DefaultSiegeStrategies.Instance._breachWalls;
			}
		}

		// Token: 0x170009E9 RID: 2537
		// (get) Token: 0x0600291A RID: 10522 RVA: 0x000AB5FD File Offset: 0x000A97FD
		public static SiegeStrategy WearOutDefenders
		{
			get
			{
				return DefaultSiegeStrategies.Instance._wearOutDefenders;
			}
		}

		// Token: 0x170009EA RID: 2538
		// (get) Token: 0x0600291B RID: 10523 RVA: 0x000AB609 File Offset: 0x000A9809
		public static SiegeStrategy Custom
		{
			get
			{
				return DefaultSiegeStrategies.Instance._custom;
			}
		}

		// Token: 0x170009EB RID: 2539
		// (get) Token: 0x0600291C RID: 10524 RVA: 0x000AB615 File Offset: 0x000A9815
		public static IEnumerable<SiegeStrategy> AllAttackerStrategies
		{
			get
			{
				yield return DefaultSiegeStrategies.PrepareAssault;
				yield return DefaultSiegeStrategies.BreachWalls;
				yield return DefaultSiegeStrategies.WearOutDefenders;
				yield return DefaultSiegeStrategies.PreserveStrength;
				yield return DefaultSiegeStrategies.Custom;
				yield break;
			}
		}

		// Token: 0x170009EC RID: 2540
		// (get) Token: 0x0600291D RID: 10525 RVA: 0x000AB61E File Offset: 0x000A981E
		public static IEnumerable<SiegeStrategy> AllDefenderStrategies
		{
			get
			{
				yield return DefaultSiegeStrategies.PrepareAgainstAssault;
				yield return DefaultSiegeStrategies.CounterBombardment;
				yield return DefaultSiegeStrategies.PreserveStrength;
				yield return DefaultSiegeStrategies.Custom;
				yield break;
			}
		}

		// Token: 0x0600291E RID: 10526 RVA: 0x000AB627 File Offset: 0x000A9827
		public DefaultSiegeStrategies()
		{
			this.RegisterAll();
		}

		// Token: 0x0600291F RID: 10527 RVA: 0x000AB638 File Offset: 0x000A9838
		private void RegisterAll()
		{
			this._preserveStrength = this.Create("siege_strategy_preserve_strength");
			this._prepareAgainstAssault = this.Create("siege_strategy_prepare_against_assault");
			this._counterBombardment = this.Create("siege_strategy_counter_bombardment");
			this._prepareAssault = this.Create("siege_strategy_prepare_assault");
			this._breachWalls = this.Create("siege_strategy_breach_walls");
			this._wearOutDefenders = this.Create("siege_strategy_wear_out_defenders");
			this._custom = this.Create("siege_strategy_custom");
			this.InitializeAll();
		}

		// Token: 0x06002920 RID: 10528 RVA: 0x000AB6C2 File Offset: 0x000A98C2
		private SiegeStrategy Create(string stringId)
		{
			return Game.Current.ObjectManager.RegisterPresumedObject<SiegeStrategy>(new SiegeStrategy(stringId));
		}

		// Token: 0x06002921 RID: 10529 RVA: 0x000AB6DC File Offset: 0x000A98DC
		private void InitializeAll()
		{
			this._custom.Initialize(new TextObject("{=!}Custom", null), new TextObject("{=!}Custom strategy that can be managed entirely.", null));
			this._preserveStrength.Initialize(new TextObject("{=!}Preserve Strength", null), new TextObject("{=!}Priority is set to preserving our strength.", null));
			this._prepareAgainstAssault.Initialize(new TextObject("{=!}Prepare Against Assault", null), new TextObject("{=!}Priority is set to keep advantage when the enemies' assault starts.", null));
			this._counterBombardment.Initialize(new TextObject("{=!}Counter Bombardment", null), new TextObject("{=!}Priority is set to countering enemy bombardment.", null));
			this._prepareAssault.Initialize(new TextObject("{=!}Prepare Assault", null), new TextObject("{=!}Priority is set to assaulting the walls.", null));
			this._breachWalls.Initialize(new TextObject("{=!}Breach Walls", null), new TextObject("{=!}Priority is set to breaching the walls.", null));
			this._wearOutDefenders.Initialize(new TextObject("{=!}Wear out Defenders", null), new TextObject("{=!}Priority is set to destroying engines of the enemy.", null));
		}

		// Token: 0x04000BDC RID: 3036
		private SiegeStrategy _preserveStrength;

		// Token: 0x04000BDD RID: 3037
		private SiegeStrategy _prepareAgainstAssault;

		// Token: 0x04000BDE RID: 3038
		private SiegeStrategy _counterBombardment;

		// Token: 0x04000BDF RID: 3039
		private SiegeStrategy _prepareAssault;

		// Token: 0x04000BE0 RID: 3040
		private SiegeStrategy _breachWalls;

		// Token: 0x04000BE1 RID: 3041
		private SiegeStrategy _wearOutDefenders;

		// Token: 0x04000BE2 RID: 3042
		private SiegeStrategy _custom;
	}
}
