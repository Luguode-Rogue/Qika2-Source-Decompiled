using System;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;

namespace TaleWorlds.CampaignSystem.Naval
{
	// Token: 0x0200023A RID: 570
	public class DefaultFigureheads
	{
		// Token: 0x1700086B RID: 2155
		// (get) Token: 0x060022B9 RID: 8889 RVA: 0x000994FF File Offset: 0x000976FF
		public static DefaultFigureheads Instance
		{
			get
			{
				return Campaign.Current.DefaultFigureheads;
			}
		}

		// Token: 0x1700086C RID: 2156
		// (get) Token: 0x060022BA RID: 8890 RVA: 0x0009950B File Offset: 0x0009770B
		public static Figurehead Hawk
		{
			get
			{
				return DefaultFigureheads.Instance._hawk;
			}
		}

		// Token: 0x1700086D RID: 2157
		// (get) Token: 0x060022BB RID: 8891 RVA: 0x00099517 File Offset: 0x00097717
		public static Figurehead Lion
		{
			get
			{
				return DefaultFigureheads.Instance._lion;
			}
		}

		// Token: 0x1700086E RID: 2158
		// (get) Token: 0x060022BC RID: 8892 RVA: 0x00099523 File Offset: 0x00097723
		public static Figurehead Dragon
		{
			get
			{
				return DefaultFigureheads.Instance._dragon;
			}
		}

		// Token: 0x1700086F RID: 2159
		// (get) Token: 0x060022BD RID: 8893 RVA: 0x0009952F File Offset: 0x0009772F
		public static Figurehead WingsOfVictory
		{
			get
			{
				return DefaultFigureheads.Instance._wingsOfVictory;
			}
		}

		// Token: 0x17000870 RID: 2160
		// (get) Token: 0x060022BE RID: 8894 RVA: 0x0009953B File Offset: 0x0009773B
		public static Figurehead Ram
		{
			get
			{
				return DefaultFigureheads.Instance._ram;
			}
		}

		// Token: 0x17000871 RID: 2161
		// (get) Token: 0x060022BF RID: 8895 RVA: 0x00099547 File Offset: 0x00097747
		public static Figurehead SeaSerpent
		{
			get
			{
				return DefaultFigureheads.Instance._seaSerpent;
			}
		}

		// Token: 0x17000872 RID: 2162
		// (get) Token: 0x060022C0 RID: 8896 RVA: 0x00099553 File Offset: 0x00097753
		public static Figurehead Viper
		{
			get
			{
				return DefaultFigureheads.Instance._viper;
			}
		}

		// Token: 0x17000873 RID: 2163
		// (get) Token: 0x060022C1 RID: 8897 RVA: 0x0009955F File Offset: 0x0009775F
		public static Figurehead SaberToothTiger
		{
			get
			{
				return DefaultFigureheads.Instance._saberToothTiger;
			}
		}

		// Token: 0x17000874 RID: 2164
		// (get) Token: 0x060022C2 RID: 8898 RVA: 0x0009956B File Offset: 0x0009776B
		public static Figurehead Siren
		{
			get
			{
				return DefaultFigureheads.Instance._siren;
			}
		}

		// Token: 0x17000875 RID: 2165
		// (get) Token: 0x060022C3 RID: 8899 RVA: 0x00099577 File Offset: 0x00097777
		public static Figurehead Horse
		{
			get
			{
				return DefaultFigureheads.Instance._horse;
			}
		}

		// Token: 0x17000876 RID: 2166
		// (get) Token: 0x060022C4 RID: 8900 RVA: 0x00099583 File Offset: 0x00097783
		public static Figurehead Turtle
		{
			get
			{
				return DefaultFigureheads.Instance._turtle;
			}
		}

		// Token: 0x17000877 RID: 2167
		// (get) Token: 0x060022C5 RID: 8901 RVA: 0x0009958F File Offset: 0x0009778F
		public static Figurehead Boar
		{
			get
			{
				return DefaultFigureheads.Instance._boar;
			}
		}

		// Token: 0x17000878 RID: 2168
		// (get) Token: 0x060022C6 RID: 8902 RVA: 0x0009959B File Offset: 0x0009779B
		public static Figurehead Oxen
		{
			get
			{
				return DefaultFigureheads.Instance._oxen;
			}
		}

		// Token: 0x17000879 RID: 2169
		// (get) Token: 0x060022C7 RID: 8903 RVA: 0x000995A7 File Offset: 0x000977A7
		public static Figurehead Swan
		{
			get
			{
				return DefaultFigureheads.Instance._swan;
			}
		}

		// Token: 0x1700087A RID: 2170
		// (get) Token: 0x060022C8 RID: 8904 RVA: 0x000995B3 File Offset: 0x000977B3
		public static Figurehead Deer
		{
			get
			{
				return DefaultFigureheads.Instance._deer;
			}
		}

		// Token: 0x1700087B RID: 2171
		// (get) Token: 0x060022C9 RID: 8905 RVA: 0x000995BF File Offset: 0x000977BF
		public static Figurehead Raven
		{
			get
			{
				return DefaultFigureheads.Instance._raven;
			}
		}

		// Token: 0x060022CA RID: 8906 RVA: 0x000995CB File Offset: 0x000977CB
		public DefaultFigureheads()
		{
			this.RegisterAll();
		}

		// Token: 0x060022CB RID: 8907 RVA: 0x000995DC File Offset: 0x000977DC
		private void RegisterAll()
		{
			this._hawk = MBObjectManager.Instance.RegisterPresumedObject<Figurehead>(new Figurehead("hawk"));
			this._lion = MBObjectManager.Instance.RegisterPresumedObject<Figurehead>(new Figurehead("lion"));
			this._dragon = MBObjectManager.Instance.RegisterPresumedObject<Figurehead>(new Figurehead("dragon"));
			this._wingsOfVictory = MBObjectManager.Instance.RegisterPresumedObject<Figurehead>(new Figurehead("wings_of_victory"));
			this._ram = MBObjectManager.Instance.RegisterPresumedObject<Figurehead>(new Figurehead("ram"));
			this._seaSerpent = MBObjectManager.Instance.RegisterPresumedObject<Figurehead>(new Figurehead("sea_serpent"));
			this._viper = MBObjectManager.Instance.RegisterPresumedObject<Figurehead>(new Figurehead("viper"));
			this._saberToothTiger = MBObjectManager.Instance.RegisterPresumedObject<Figurehead>(new Figurehead("saber_tooth_tiger"));
			this._siren = MBObjectManager.Instance.RegisterPresumedObject<Figurehead>(new Figurehead("siren"));
			this._horse = MBObjectManager.Instance.RegisterPresumedObject<Figurehead>(new Figurehead("horse"));
			this._turtle = MBObjectManager.Instance.RegisterPresumedObject<Figurehead>(new Figurehead("turtle"));
			this._boar = MBObjectManager.Instance.RegisterPresumedObject<Figurehead>(new Figurehead("boar"));
			this._oxen = MBObjectManager.Instance.RegisterPresumedObject<Figurehead>(new Figurehead("oxen"));
			this._swan = MBObjectManager.Instance.RegisterPresumedObject<Figurehead>(new Figurehead("swan"));
			this._deer = MBObjectManager.Instance.RegisterPresumedObject<Figurehead>(new Figurehead("deer"));
			this._raven = MBObjectManager.Instance.RegisterPresumedObject<Figurehead>(new Figurehead("raven"));
			this.InitializeAll();
		}

		// Token: 0x060022CC RID: 8908 RVA: 0x00099790 File Offset: 0x00097990
		private void InitializeAll()
		{
			this._hawk.Initialize(new TextObject("{=VKFTub9a}Hawk", null), new TextObject("{=ku2DXiY9}Crew ranged accuracy {EFFECT_AMOUNT}%", null), 0.15f, MBObjectManager.Instance.GetObject<CultureObject>("aserai"), EffectIncrementType.AddFactor);
			this._lion.Initialize(new TextObject("{=D0SX1cFQ}Lion", null), new TextObject("{=EjjAmdXp}Crew battle morale {EFFECT_AMOUNT}", null), 10f, MBObjectManager.Instance.GetObject<CultureObject>("vlandia"), EffectIncrementType.Add);
			this._dragon.Initialize(new TextObject("{=GkvX7z6Y}Dragon", null), new TextObject("{=4Ok7GnHs}Boarded enemy crew morale {EFFECT_AMOUNT}", null), -5f, MBObjectManager.Instance.GetObject<CultureObject>("nord"), EffectIncrementType.Add);
			this._wingsOfVictory.Initialize(new TextObject("{=ci0npfYB}Wings Of Victory", null), new TextObject("{=mQuaMNVb}Party battle experience {EFFECT_AMOUNT}%", null), 0.15f, MBObjectManager.Instance.GetObject<CultureObject>("empire"), EffectIncrementType.AddFactor);
			this._ram.Initialize(new TextObject("{=shipFigureheadRam}Ram", null), new TextObject("{=eJ4MC1KO}Ramming ship and morale damage {EFFECT_AMOUNT}%.", null), 0.2f, MBObjectManager.Instance.GetObject<CultureObject>("empire"), EffectIncrementType.AddFactor);
			this._seaSerpent.Initialize(new TextObject("{=fsb5EEbg}Sea Serpent", null), new TextObject("{=OraB7RjB}Fire damage resistance {EFFECT_AMOUNT}%", null), 0.4f, MBObjectManager.Instance.GetObject<CultureObject>("nord"), EffectIncrementType.AddFactor);
			this._viper.Initialize(new TextObject("{=LTOaBiw3}Viper", null), new TextObject("{=NxIUg152}Ballista reload speed {EFFECT_AMOUNT}", null), 0.25f, MBObjectManager.Instance.GetObject<CultureObject>("aserai"), EffectIncrementType.AddFactor);
			this._saberToothTiger.Initialize(new TextObject("{=113F2KC5}Saber Tooth Tiger", null), new TextObject("{=qWDM0Oa1}Archer armor penetration {EFFECT_AMOUNT}", null), 0.1f, MBObjectManager.Instance.GetObject<CultureObject>("vlandia"), EffectIncrementType.AddFactor);
			this._siren.Initialize(new TextObject("{=wrwdRGkW}Siren", null), new TextObject("{=iBPMtWzZ}Boarded enemy crew melee damage {EFFECT_AMOUNT}%", null), -0.1f, MBObjectManager.Instance.GetObject<CultureObject>("sturgia"), EffectIncrementType.AddFactor);
			this._horse.Initialize(new TextObject("{=LwfILaRH}Horse", null), new TextObject("{=sMCpa5Sk}Ship travel speed {EFFECT_AMOUNT}%", null), 0.1f, MBObjectManager.Instance.GetObject<CultureObject>("khuzait"), EffectIncrementType.AddFactor);
			this._turtle.Initialize(new TextObject("{=Ni8CSaxD}Turtle", null), new TextObject("{=bAWHXCsb}Crew shield hitpoints {EFFECT_AMOUNT}%", null), 0.4f, MBObjectManager.Instance.GetObject<CultureObject>("sturgia"), EffectIncrementType.AddFactor);
			this._boar.Initialize(new TextObject("{=0OrIliBh}Boar", null), new TextObject("{=FPZ9QOGl}Crew armor {EFFECT_AMOUNT}%", null), 0.1f, MBObjectManager.Instance.GetObject<CultureObject>("battania"), EffectIncrementType.AddFactor);
			this._oxen.Initialize(new TextObject("{=mGy1EcUd}Oxen", null), new TextObject("{=D2ZA2XT6}Crew hitpoints {EFFECT_AMOUNT}", null), 10f, MBObjectManager.Instance.GetObject<CultureObject>("battania"), EffectIncrementType.Add);
			this._swan.Initialize(new TextObject("{=ZSA1mySL}Swan", null), new TextObject("{=JJTWn3zs}Sail force {EFFECT_AMOUNT}%", null), 0.1f, MBObjectManager.Instance.GetObject<CultureObject>("empire"), EffectIncrementType.AddFactor);
			this._deer.Initialize(new TextObject("{=XbNVQdZN}Deer", null), new TextObject("{=foC3qNav}Oar force {EFFECT_AMOUNT}%", null), 0.15f, MBObjectManager.Instance.GetObject<CultureObject>("sturgia"), EffectIncrementType.AddFactor);
			this._raven.Initialize(new TextObject("{=NVKwvl1G}Raven", null), new TextObject("{=QsR8WTpA}Crew throwing weapon damage {EFFECT_AMOUNT}%", null), 0.1f, MBObjectManager.Instance.GetObject<CultureObject>("nord"), EffectIncrementType.AddFactor);
		}

		// Token: 0x04000A02 RID: 2562
		private Figurehead _hawk;

		// Token: 0x04000A03 RID: 2563
		private Figurehead _lion;

		// Token: 0x04000A04 RID: 2564
		private Figurehead _dragon;

		// Token: 0x04000A05 RID: 2565
		private Figurehead _wingsOfVictory;

		// Token: 0x04000A06 RID: 2566
		private Figurehead _ram;

		// Token: 0x04000A07 RID: 2567
		private Figurehead _seaSerpent;

		// Token: 0x04000A08 RID: 2568
		private Figurehead _viper;

		// Token: 0x04000A09 RID: 2569
		private Figurehead _saberToothTiger;

		// Token: 0x04000A0A RID: 2570
		private Figurehead _siren;

		// Token: 0x04000A0B RID: 2571
		private Figurehead _horse;

		// Token: 0x04000A0C RID: 2572
		private Figurehead _turtle;

		// Token: 0x04000A0D RID: 2573
		private Figurehead _boar;

		// Token: 0x04000A0E RID: 2574
		private Figurehead _oxen;

		// Token: 0x04000A0F RID: 2575
		private Figurehead _swan;

		// Token: 0x04000A10 RID: 2576
		private Figurehead _deer;

		// Token: 0x04000A11 RID: 2577
		private Figurehead _raven;
	}
}
