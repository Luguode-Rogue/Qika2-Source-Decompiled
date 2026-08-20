using System;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.GameState
{
	// Token: 0x020003A0 RID: 928
	public class BarberState : GameState
	{
		// Token: 0x17000CAD RID: 3245
		// (get) Token: 0x06003692 RID: 13970 RVA: 0x000DEE8F File Offset: 0x000DD08F
		public override bool IsMenuState
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000CAE RID: 3246
		// (get) Token: 0x06003693 RID: 13971 RVA: 0x000DEE92 File Offset: 0x000DD092
		// (set) Token: 0x06003694 RID: 13972 RVA: 0x000DEE9A File Offset: 0x000DD09A
		public IFaceGeneratorCustomFilter Filter { get; private set; }

		// Token: 0x06003695 RID: 13973 RVA: 0x000DEEA3 File Offset: 0x000DD0A3
		public BarberState()
		{
		}

		// Token: 0x06003696 RID: 13974 RVA: 0x000DEEAB File Offset: 0x000DD0AB
		public BarberState(BasicCharacterObject character, IFaceGeneratorCustomFilter filter)
		{
			this.Character = character;
			this.Filter = filter;
		}

		// Token: 0x04000F4E RID: 3918
		public BasicCharacterObject Character;
	}
}
