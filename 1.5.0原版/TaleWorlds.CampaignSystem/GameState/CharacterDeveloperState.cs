using System;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.GameState
{
	// Token: 0x020003A1 RID: 929
	public class CharacterDeveloperState : GameState
	{
		// Token: 0x17000CAF RID: 3247
		// (get) Token: 0x06003697 RID: 13975 RVA: 0x000DEEC1 File Offset: 0x000DD0C1
		public override bool IsMenuState
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000CB0 RID: 3248
		// (get) Token: 0x06003698 RID: 13976 RVA: 0x000DEEC4 File Offset: 0x000DD0C4
		// (set) Token: 0x06003699 RID: 13977 RVA: 0x000DEECC File Offset: 0x000DD0CC
		public Hero InitialSelectedHero { get; private set; }

		// Token: 0x0600369A RID: 13978 RVA: 0x000DEED5 File Offset: 0x000DD0D5
		public CharacterDeveloperState()
		{
		}

		// Token: 0x0600369B RID: 13979 RVA: 0x000DEEDD File Offset: 0x000DD0DD
		public CharacterDeveloperState(Hero initialSelectedHero)
		{
			this.InitialSelectedHero = initialSelectedHero;
		}

		// Token: 0x17000CB1 RID: 3249
		// (get) Token: 0x0600369C RID: 13980 RVA: 0x000DEEEC File Offset: 0x000DD0EC
		// (set) Token: 0x0600369D RID: 13981 RVA: 0x000DEEF4 File Offset: 0x000DD0F4
		public ICharacterDeveloperStateHandler Handler
		{
			get
			{
				return this._handler;
			}
			set
			{
				this._handler = value;
			}
		}

		// Token: 0x04000F51 RID: 3921
		private ICharacterDeveloperStateHandler _handler;
	}
}
