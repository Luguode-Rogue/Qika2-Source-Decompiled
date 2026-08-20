using System;
using TaleWorlds.InputSystem;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000238 RID: 568
	public sealed class PollHotkeyCategory : GameKeyContext
	{
		// Token: 0x06002142 RID: 8514 RVA: 0x0007664D File Offset: 0x0007484D
		public PollHotkeyCategory() : base("PollHotkeyCategory", 116, GameKeyContext.GameKeyContextType.Default)
		{
			this.RegisterGameKeys();
		}

		// Token: 0x06002143 RID: 8515 RVA: 0x00076664 File Offset: 0x00074864
		private void RegisterGameKeys()
		{
			base.RegisterGameKey(new GameKey(108, "AcceptPoll", "PollHotkeyCategory", InputKey.F10, InputKey.ControllerLBumper, GameKeyMainCategories.PollCategory), true);
			base.RegisterGameKey(new GameKey(109, "DeclinePoll", "PollHotkeyCategory", InputKey.F11, InputKey.ControllerRBumper, GameKeyMainCategories.PollCategory), true);
		}

		// Token: 0x04000CB2 RID: 3250
		public const string CategoryId = "PollHotkeyCategory";

		// Token: 0x04000CB3 RID: 3251
		public const int AcceptPoll = 108;

		// Token: 0x04000CB4 RID: 3252
		public const int DeclinePoll = 109;
	}
}
