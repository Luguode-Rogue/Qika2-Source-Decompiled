using System;

namespace TaleWorlds.MountAndBlade.Source.Missions.Handlers
{
	// Token: 0x020003DD RID: 989
	public interface IBoardGameHandler
	{
		// Token: 0x06003701 RID: 14081
		void SwitchTurns();

		// Token: 0x06003702 RID: 14082
		void DiceRoll(int roll);

		// Token: 0x06003703 RID: 14083
		void Install();

		// Token: 0x06003704 RID: 14084
		void Uninstall();

		// Token: 0x06003705 RID: 14085
		void Activate();
	}
}
