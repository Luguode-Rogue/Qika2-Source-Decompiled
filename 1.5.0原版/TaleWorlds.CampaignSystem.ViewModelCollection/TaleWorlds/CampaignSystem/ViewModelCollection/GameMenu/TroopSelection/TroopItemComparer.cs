using System;
using System.Collections.Generic;

namespace TaleWorlds.CampaignSystem.ViewModelCollection.GameMenu.TroopSelection
{
	// Token: 0x020000A7 RID: 167
	public class TroopItemComparer : IComparer<TroopSelectionItemVM>
	{
		// Token: 0x06000FE8 RID: 4072 RVA: 0x00041DFC File Offset: 0x0003FFFC
		public int Compare(TroopSelectionItemVM x, TroopSelectionItemVM y)
		{
			int result;
			if (y.Troop.Character.IsPlayerCharacter)
			{
				result = 1;
			}
			else if (y.Troop.Character.IsHero)
			{
				if (x.Troop.Character.IsPlayerCharacter)
				{
					result = -1;
				}
				else if (x.Troop.Character.IsHero)
				{
					result = y.Troop.Character.Level - x.Troop.Character.Level;
				}
				else
				{
					result = 1;
				}
			}
			else if (x.Troop.Character.IsPlayerCharacter || x.Troop.Character.IsHero)
			{
				result = -1;
			}
			else
			{
				result = y.Troop.Character.Level - x.Troop.Character.Level;
			}
			return result;
		}
	}
}
