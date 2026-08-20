using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200020D RID: 525
	public class CustomBattleCombatant : IBattleCombatant
	{
		// Token: 0x1700061C RID: 1564
		// (get) Token: 0x06001E7C RID: 7804 RVA: 0x00068F70 File Offset: 0x00067170
		// (set) Token: 0x06001E7D RID: 7805 RVA: 0x00068F78 File Offset: 0x00067178
		public TextObject Name { get; private set; }

		// Token: 0x1700061D RID: 1565
		// (get) Token: 0x06001E7E RID: 7806 RVA: 0x00068F81 File Offset: 0x00067181
		// (set) Token: 0x06001E7F RID: 7807 RVA: 0x00068F89 File Offset: 0x00067189
		public BattleSideEnum Side { get; set; }

		// Token: 0x1700061E RID: 1566
		// (get) Token: 0x06001E80 RID: 7808 RVA: 0x00068F92 File Offset: 0x00067192
		public BasicCharacterObject General
		{
			get
			{
				return this._general;
			}
		}

		// Token: 0x1700061F RID: 1567
		// (get) Token: 0x06001E81 RID: 7809 RVA: 0x00068F9A File Offset: 0x0006719A
		// (set) Token: 0x06001E82 RID: 7810 RVA: 0x00068FA2 File Offset: 0x000671A2
		public BasicCultureObject BasicCulture { get; private set; }

		// Token: 0x17000620 RID: 1568
		// (get) Token: 0x06001E83 RID: 7811 RVA: 0x00068FAB File Offset: 0x000671AB
		public Tuple<uint, uint> PrimaryColorPair
		{
			get
			{
				return new Tuple<uint, uint>(this.Banner.GetPrimaryColor(), this.Banner.GetFirstIconColor());
			}
		}

		// Token: 0x17000621 RID: 1569
		// (get) Token: 0x06001E84 RID: 7812 RVA: 0x00068FC8 File Offset: 0x000671C8
		public Tuple<uint, uint> AlternativeColorPair
		{
			get
			{
				return new Tuple<uint, uint>(this.Banner.GetFirstIconColor(), this.Banner.GetPrimaryColor());
			}
		}

		// Token: 0x17000622 RID: 1570
		// (get) Token: 0x06001E85 RID: 7813 RVA: 0x00068FE5 File Offset: 0x000671E5
		// (set) Token: 0x06001E86 RID: 7814 RVA: 0x00068FED File Offset: 0x000671ED
		public Banner Banner { get; private set; }

		// Token: 0x17000623 RID: 1571
		// (get) Token: 0x06001E87 RID: 7815 RVA: 0x00068FF6 File Offset: 0x000671F6
		public IEnumerable<BasicCharacterObject> Characters
		{
			get
			{
				return this._characters.AsReadOnly();
			}
		}

		// Token: 0x17000624 RID: 1572
		// (get) Token: 0x06001E88 RID: 7816 RVA: 0x00069003 File Offset: 0x00067203
		public int CountOfCharacters
		{
			get
			{
				return this._characters.Count<BasicCharacterObject>();
			}
		}

		// Token: 0x17000625 RID: 1573
		// (get) Token: 0x06001E89 RID: 7817 RVA: 0x00069010 File Offset: 0x00067210
		// (set) Token: 0x06001E8A RID: 7818 RVA: 0x00069018 File Offset: 0x00067218
		public int NumberOfAllMembers { get; private set; }

		// Token: 0x17000626 RID: 1574
		// (get) Token: 0x06001E8B RID: 7819 RVA: 0x00069021 File Offset: 0x00067221
		public int NumberOfHealthyMembers
		{
			get
			{
				return this._characters.Count;
			}
		}

		// Token: 0x17000627 RID: 1575
		// (get) Token: 0x06001E8C RID: 7820 RVA: 0x0006902E File Offset: 0x0006722E
		public BattleEnvironment CurrentBattleEnvironment { get; }

		// Token: 0x06001E8D RID: 7821 RVA: 0x00069036 File Offset: 0x00067236
		public CustomBattleCombatant(TextObject name, BasicCultureObject culture, Banner banner, BattleEnvironment battleEnvironment = BattleEnvironment.Land)
		{
			this.Name = name;
			this.BasicCulture = culture;
			this.Banner = banner;
			this.CurrentBattleEnvironment = battleEnvironment;
			this._characters = new List<BasicCharacterObject>();
			this._general = null;
		}

		// Token: 0x06001E8E RID: 7822 RVA: 0x00069070 File Offset: 0x00067270
		public void AddCharacter(BasicCharacterObject characterObject, int number)
		{
			for (int i = 0; i < number; i++)
			{
				this._characters.Add(characterObject);
			}
			this.NumberOfAllMembers += number;
		}

		// Token: 0x06001E8F RID: 7823 RVA: 0x000690A3 File Offset: 0x000672A3
		public void SetGeneral(BasicCharacterObject generalCharacter)
		{
			this._general = generalCharacter;
		}

		// Token: 0x06001E90 RID: 7824 RVA: 0x000690AC File Offset: 0x000672AC
		public int GetTacticsSkillAmount()
		{
			if (this._characters.Count > 0)
			{
				return this._characters.Max((BasicCharacterObject h) => h.GetSkillValue(DefaultSkills.Tactics));
			}
			return 0;
		}

		// Token: 0x06001E91 RID: 7825 RVA: 0x000690E8 File Offset: 0x000672E8
		public int GetNumberOfMissionReadyTroops()
		{
			return this.NumberOfHealthyMembers;
		}

		// Token: 0x06001E92 RID: 7826 RVA: 0x000690F0 File Offset: 0x000672F0
		public bool IsUnderPlayersCommand(BattleSideEnum playerSide)
		{
			return this.Side == playerSide && this.General.IsPlayerCharacter;
		}

		// Token: 0x04000A6D RID: 2669
		private List<BasicCharacterObject> _characters;

		// Token: 0x04000A6E RID: 2670
		private BasicCharacterObject _general;
	}
}
