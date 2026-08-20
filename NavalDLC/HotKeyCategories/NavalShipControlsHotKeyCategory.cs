using System;
using System.Linq;
using TaleWorlds.InputSystem;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.HotKeyCategories
{
	// Token: 0x02000103 RID: 259
	public class NavalShipControlsHotKeyCategory : GameKeyContext
	{
		// Token: 0x0600132C RID: 4908 RVA: 0x0008C518 File Offset: 0x0008A718
		public NavalShipControlsHotKeyCategory() : base("NavalShipControlsHotKeyCategory", 116, GameKeyContext.GameKeyContextType.Default)
		{
			GameAxisKey gameKey = GenericGameKeyContext.Current.RegisteredGameAxisKeys.First((GameAxisKey g) => g.Id.Equals("MovementAxisY"));
			GameAxisKey gameKey2 = GenericGameKeyContext.Current.RegisteredGameAxisKeys.First((GameAxisKey g) => g.Id.Equals("MovementAxisX"));
			base.RegisterGameAxisKey(gameKey, true);
			base.RegisterGameAxisKey(gameKey2, true);
			base.RegisterGameKey(new GameKey(110, "ToggleSail", "NavalShipControlsHotKeyCategory", InputKey.Z, InputKey.ControllerLUp, GameKeyMainCategories.ShipControlsCategory), true);
			base.RegisterGameKey(new GameKey(111, "ToggleOarsmen", "NavalShipControlsHotKeyCategory", InputKey.X, InputKey.ControllerLDown, GameKeyMainCategories.ShipControlsCategory), true);
			base.RegisterGameKey(new GameKey(112, "ChangeShipCamera", "NavalShipControlsHotKeyCategory", InputKey.C, InputKey.ControllerLRight, GameKeyMainCategories.ShipControlsCategory), true);
			base.RegisterGameKey(new GameKey(113, "SelectShip", "NavalShipControlsHotKeyCategory", InputKey.E, InputKey.ControllerLThumb, GameKeyMainCategories.ShipControlsCategory), true);
			base.RegisterGameKey(new GameKey(114, "AttemptBoarding", "NavalShipControlsHotKeyCategory", InputKey.R, InputKey.ControllerRThumb, GameKeyMainCategories.ShipControlsCategory), true);
			base.RegisterGameKey(new GameKey(115, "ToggleRangedWeaponOrderMode", "NavalShipControlsHotKeyCategory", InputKey.RightMouseButton, InputKey.ControllerLTrigger, GameKeyMainCategories.ShipControlsCategory), true);
		}

		// Token: 0x04000AFA RID: 2810
		public const string CategoryId = "NavalShipControlsHotKeyCategory";

		// Token: 0x04000AFB RID: 2811
		public const string AccelerationAxis = "MovementAxisY";

		// Token: 0x04000AFC RID: 2812
		public const string TurnAxis = "MovementAxisX";

		// Token: 0x04000AFD RID: 2813
		public const int ToggleSail = 110;

		// Token: 0x04000AFE RID: 2814
		public const int ToggleOarsmen = 111;

		// Token: 0x04000AFF RID: 2815
		public const int ChangeShipCamera = 112;

		// Token: 0x04000B00 RID: 2816
		public const int SelectShip = 113;

		// Token: 0x04000B01 RID: 2817
		public const int AttemptBoarding = 114;

		// Token: 0x04000B02 RID: 2818
		public const int ToggleRangedWeaponOrderMode = 115;
	}
}
