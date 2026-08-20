using System;
using System.Collections.Generic;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.CharacterCreationContent
{
	// Token: 0x0200021C RID: 540
	public sealed class NarrativeMenu
	{
		// Token: 0x170007F6 RID: 2038
		// (get) Token: 0x060020BF RID: 8383 RVA: 0x00093B17 File Offset: 0x00091D17
		public List<NarrativeMenuCharacter> Characters
		{
			get
			{
				return this._characters;
			}
		}

		// Token: 0x170007F7 RID: 2039
		// (get) Token: 0x060020C0 RID: 8384 RVA: 0x00093B1F File Offset: 0x00091D1F
		public MBReadOnlyList<NarrativeMenuOption> CharacterCreationMenuOptions
		{
			get
			{
				return this._characterCreationMenuOptions;
			}
		}

		// Token: 0x060020C1 RID: 8385 RVA: 0x00093B28 File Offset: 0x00091D28
		public NarrativeMenu(string stringId, string inputMenuId, string outputMenuId, TextObject title, TextObject description, List<NarrativeMenuCharacter> characters, NarrativeMenu.GetNarrativeMenuCharacterArgsDelegate getNarrativeMenuCharacterArgs)
		{
			this.StringId = stringId;
			this.InputMenuId = inputMenuId;
			this.OutputMenuId = outputMenuId;
			this.Title = title;
			this.Description = description;
			this._characters = characters;
			this.GetNarrativeMenuCharacterArgs = getNarrativeMenuCharacterArgs;
			this._characterCreationMenuOptions = new MBList<NarrativeMenuOption>();
		}

		// Token: 0x060020C2 RID: 8386 RVA: 0x00093B7B File Offset: 0x00091D7B
		public void AddNarrativeMenuOption(NarrativeMenuOption narrativeMenuOption)
		{
			this._characterCreationMenuOptions.Add(narrativeMenuOption);
		}

		// Token: 0x060020C3 RID: 8387 RVA: 0x00093B89 File Offset: 0x00091D89
		public void RemoveNarrativeMenuOption(NarrativeMenuOption narrativeMenuOption)
		{
			this._characterCreationMenuOptions.Remove(narrativeMenuOption);
		}

		// Token: 0x04000984 RID: 2436
		public readonly string StringId;

		// Token: 0x04000985 RID: 2437
		public readonly string InputMenuId;

		// Token: 0x04000986 RID: 2438
		public readonly string OutputMenuId;

		// Token: 0x04000987 RID: 2439
		public readonly TextObject Title;

		// Token: 0x04000988 RID: 2440
		public readonly TextObject Description;

		// Token: 0x04000989 RID: 2441
		private readonly List<NarrativeMenuCharacter> _characters;

		// Token: 0x0400098A RID: 2442
		private readonly MBList<NarrativeMenuOption> _characterCreationMenuOptions;

		// Token: 0x0400098B RID: 2443
		public readonly NarrativeMenu.GetNarrativeMenuCharacterArgsDelegate GetNarrativeMenuCharacterArgs;

		// Token: 0x02000636 RID: 1590
		// (Invoke) Token: 0x0600532F RID: 21295
		public delegate List<NarrativeMenuCharacterArgs> GetNarrativeMenuCharacterArgsDelegate(CultureObject culture, string occupationType, CharacterCreationManager characterCreationManager);
	}
}
