using System;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace NavalDLC.CharacterDevelopment
{
	// Token: 0x02000162 RID: 354
	public class NavalSkills
	{
		// Token: 0x170003F0 RID: 1008
		// (get) Token: 0x0600173A RID: 5946 RVA: 0x0009E7A2 File Offset: 0x0009C9A2
		private static NavalSkills Instance
		{
			get
			{
				return NavalDLCManager.Instance.NavalSkills;
			}
		}

		// Token: 0x170003F1 RID: 1009
		// (get) Token: 0x0600173B RID: 5947 RVA: 0x0009E7AE File Offset: 0x0009C9AE
		public static SkillObject Mariner
		{
			get
			{
				return NavalSkills.Instance._skillMariner;
			}
		}

		// Token: 0x170003F2 RID: 1010
		// (get) Token: 0x0600173C RID: 5948 RVA: 0x0009E7BA File Offset: 0x0009C9BA
		public static SkillObject Boatswain
		{
			get
			{
				return NavalSkills.Instance._skillBoatswain;
			}
		}

		// Token: 0x170003F3 RID: 1011
		// (get) Token: 0x0600173D RID: 5949 RVA: 0x0009E7C6 File Offset: 0x0009C9C6
		public static SkillObject Shipmaster
		{
			get
			{
				return NavalSkills.Instance._skillShipmaster;
			}
		}

		// Token: 0x0600173E RID: 5950 RVA: 0x0009E7D2 File Offset: 0x0009C9D2
		private SkillObject Create(string stringId)
		{
			return Game.Current.ObjectManager.RegisterPresumedObject<SkillObject>(new SkillObject(stringId));
		}

		// Token: 0x0600173F RID: 5951 RVA: 0x0009E7EC File Offset: 0x0009C9EC
		private void InitializeAll()
		{
			this._skillMariner.Initialize(new TextObject("{=bOhiqquf}Mariner", null), new TextObject("{=JSvE81Iw}Enhances your personal combat prowess during naval engagements and bolsters your effectiveness in leading troops and employing tactics in sea battles.", null), new CharacterAttribute[]
			{
				DefaultCharacterAttributes.Endurance,
				DefaultCharacterAttributes.Cunning
			});
			this._skillBoatswain.Initialize(new TextObject("{=olTmdP9j}Boatswain", null), new TextObject("{=SZ0BH8b1}Governs the well-being and discipline of your ship's crew, as well as the vessel's overall combat readiness, including rigging and supplies.", null), new CharacterAttribute[]
			{
				DefaultCharacterAttributes.Control,
				DefaultCharacterAttributes.Social
			});
			this._skillShipmaster.Initialize(new TextObject("{=SSLTboWZ}Shipmaster", null), new TextObject("{=CmXMqtcU}Improves your navigational abilities, the effectiveness of naval siege engines under your command, and the speed and quality of ship repairs and upgrades.", null), new CharacterAttribute[]
			{
				DefaultCharacterAttributes.Vigor,
				DefaultCharacterAttributes.Intelligence
			});
		}

		// Token: 0x06001740 RID: 5952 RVA: 0x0009E8A1 File Offset: 0x0009CAA1
		public NavalSkills()
		{
			this.RegisterAll();
		}

		// Token: 0x06001741 RID: 5953 RVA: 0x0009E8AF File Offset: 0x0009CAAF
		private void RegisterAll()
		{
			this._skillMariner = this.Create("Mariner");
			this._skillBoatswain = this.Create("Boatswain");
			this._skillShipmaster = this.Create("Shipmaster");
			this.InitializeAll();
		}

		// Token: 0x04000C16 RID: 3094
		private SkillObject _skillMariner;

		// Token: 0x04000C17 RID: 3095
		private SkillObject _skillBoatswain;

		// Token: 0x04000C18 RID: 3096
		private SkillObject _skillShipmaster;
	}
}
