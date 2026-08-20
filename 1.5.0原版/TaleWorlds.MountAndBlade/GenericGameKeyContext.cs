using System;
using TaleWorlds.InputSystem;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000230 RID: 560
	public sealed class GenericGameKeyContext : GameKeyContext
	{
		// Token: 0x170006A8 RID: 1704
		// (get) Token: 0x06002120 RID: 8480 RVA: 0x000755E0 File Offset: 0x000737E0
		// (set) Token: 0x06002121 RID: 8481 RVA: 0x000755E7 File Offset: 0x000737E7
		public static GenericGameKeyContext Current { get; private set; }

		// Token: 0x06002122 RID: 8482 RVA: 0x000755EF File Offset: 0x000737EF
		public GenericGameKeyContext() : base("Generic", 116, GameKeyContext.GameKeyContextType.Default)
		{
			GenericGameKeyContext.Current = this;
			this.RegisterHotKeys();
			this.RegisterGameKeys();
			this.RegisterGameAxisKeys();
		}

		// Token: 0x06002123 RID: 8483 RVA: 0x00075617 File Offset: 0x00073817
		private void RegisterHotKeys()
		{
		}

		// Token: 0x06002124 RID: 8484 RVA: 0x0007561C File Offset: 0x0007381C
		private void RegisterGameKeys()
		{
			GameKey gameKey = new GameKey(0, "Up", "Generic", InputKey.W, InputKey.ControllerLStickUp, GameKeyMainCategories.ActionCategory);
			GameKey gameKey2 = new GameKey(1, "Down", "Generic", InputKey.S, InputKey.ControllerLStickDown, GameKeyMainCategories.ActionCategory);
			GameKey gameKey3 = new GameKey(2, "Left", "Generic", InputKey.A, InputKey.ControllerLStickLeft, GameKeyMainCategories.ActionCategory);
			GameKey gameKey4 = new GameKey(3, "Right", "Generic", InputKey.D, InputKey.ControllerLStickRight, GameKeyMainCategories.ActionCategory);
			base.RegisterGameKey(gameKey, true);
			base.RegisterGameKey(gameKey2, true);
			base.RegisterGameKey(gameKey3, true);
			base.RegisterGameKey(gameKey4, true);
			base.RegisterGameKey(new GameKey(4, "Leave", "Generic", InputKey.Tab, InputKey.ControllerRRight, GameKeyMainCategories.ActionCategory), true);
			base.RegisterGameKey(new GameKey(5, "ShowIndicators", "Generic", InputKey.LeftAlt, InputKey.ControllerLBumper, GameKeyMainCategories.ActionCategory), true);
			base.RegisterGameAxisKey(new GameAxisKey("MovementAxisX", InputKey.ControllerLStick, gameKey4, gameKey3, GameAxisKey.AxisType.X), true);
			base.RegisterGameAxisKey(new GameAxisKey("MovementAxisY", InputKey.ControllerLStick, gameKey, gameKey2, GameAxisKey.AxisType.Y), true);
			base.RegisterGameAxisKey(new GameAxisKey("CameraAxisX", InputKey.ControllerRStick, null, null, GameAxisKey.AxisType.X), true);
			base.RegisterGameAxisKey(new GameAxisKey("CameraAxisY", InputKey.ControllerRStick, null, null, GameAxisKey.AxisType.Y), true);
		}

		// Token: 0x06002125 RID: 8485 RVA: 0x00075767 File Offset: 0x00073967
		private void RegisterGameAxisKeys()
		{
		}

		// Token: 0x04000C3B RID: 3131
		public const string CategoryId = "Generic";

		// Token: 0x04000C3C RID: 3132
		public const int Up = 0;

		// Token: 0x04000C3D RID: 3133
		public const int Down = 1;

		// Token: 0x04000C3E RID: 3134
		public const int Right = 3;

		// Token: 0x04000C3F RID: 3135
		public const int Left = 2;

		// Token: 0x04000C40 RID: 3136
		public const string MovementAxisX = "MovementAxisX";

		// Token: 0x04000C41 RID: 3137
		public const string MovementAxisY = "MovementAxisY";

		// Token: 0x04000C42 RID: 3138
		public const string CameraAxisX = "CameraAxisX";

		// Token: 0x04000C43 RID: 3139
		public const string CameraAxisY = "CameraAxisY";

		// Token: 0x04000C44 RID: 3140
		public const int Leave = 4;

		// Token: 0x04000C45 RID: 3141
		public const int ShowIndicators = 5;
	}
}
