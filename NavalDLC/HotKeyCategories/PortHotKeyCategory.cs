using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.InputSystem;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.HotKeyCategories
{
	// Token: 0x02000104 RID: 260
	public class PortHotKeyCategory : GameKeyContext
	{
		// Token: 0x0600132D RID: 4909 RVA: 0x0008C67C File Offset: 0x0008A87C
		public PortHotKeyCategory() : base("PortHotKeyCategory", 0, GameKeyContext.GameKeyContextType.Default)
		{
			this.RegisterHotKeys();
			this.RegisterGameAxisKeys();
		}

		// Token: 0x0600132E RID: 4910 RVA: 0x0008C698 File Offset: 0x0008A898
		private void RegisterHotKeys()
		{
			base.RegisterHotKey(new HotKey("SelectLeftRoster", "PortHotKeyCategory", InputKey.ControllerLTrigger, HotKey.Modifiers.None, HotKey.Modifiers.None), true);
			base.RegisterHotKey(new HotKey("SelectRightRoster", "PortHotKeyCategory", InputKey.ControllerRTrigger, HotKey.Modifiers.None, HotKey.Modifiers.None), true);
			base.RegisterHotKey(new HotKey("ControllerDeviateLeft", "PortHotKeyCategory", InputKey.ControllerLBumper, HotKey.Modifiers.None, HotKey.Modifiers.None), true);
			base.RegisterHotKey(new HotKey("ControllerDeviateRight", "PortHotKeyCategory", InputKey.ControllerRBumper, HotKey.Modifiers.None, HotKey.Modifiers.None), true);
			base.RegisterHotKey(new HotKey("ControllerZoomIn", "PortHotKeyCategory", InputKey.ControllerRTrigger, HotKey.Modifiers.None, HotKey.Modifiers.None), true);
			base.RegisterHotKey(new HotKey("ControllerZoomOut", "PortHotKeyCategory", InputKey.ControllerLTrigger, HotKey.Modifiers.None, HotKey.Modifiers.None), true);
			List<Key> keys = new List<Key>
			{
				new Key(InputKey.RightMouseButton),
				new Key(InputKey.ControllerLThumb)
			};
			base.RegisterHotKey(new HotKey("ToggleCameraMovement", "PortHotKeyCategory", keys, HotKey.Modifiers.None, HotKey.Modifiers.None), true);
			keys = new List<Key>
			{
				new Key(InputKey.R),
				new Key(InputKey.ControllerRThumb)
			};
			base.RegisterHotKey(new HotKey("ResetCamera", "PortHotKeyCategory", keys, HotKey.Modifiers.None, HotKey.Modifiers.None), true);
		}

		// Token: 0x0600132F RID: 4911 RVA: 0x0008C7D0 File Offset: 0x0008A9D0
		private void RegisterGameAxisKeys()
		{
			GameAxisKey gameKey = GenericGameKeyContext.Current.RegisteredGameAxisKeys.First((GameAxisKey g) => g.Id.Equals("CameraAxisX"));
			GameAxisKey gameKey2 = GenericGameKeyContext.Current.RegisteredGameAxisKeys.First((GameAxisKey g) => g.Id.Equals("CameraAxisY"));
			GameAxisKey gameKey3 = GenericGameKeyContext.Current.RegisteredGameAxisKeys.First((GameAxisKey g) => g.Id.Equals("MovementAxisX"));
			GameAxisKey gameKey4 = GenericGameKeyContext.Current.RegisteredGameAxisKeys.First((GameAxisKey g) => g.Id.Equals("MovementAxisY"));
			base.RegisterGameAxisKey(gameKey, true);
			base.RegisterGameAxisKey(gameKey2, true);
			base.RegisterGameAxisKey(gameKey3, true);
			base.RegisterGameAxisKey(gameKey4, true);
		}

		// Token: 0x04000B03 RID: 2819
		public const string CategoryId = "PortHotKeyCategory";

		// Token: 0x04000B04 RID: 2820
		public const string SelectLeftRoster = "SelectLeftRoster";

		// Token: 0x04000B05 RID: 2821
		public const string SelectRightRoster = "SelectRightRoster";

		// Token: 0x04000B06 RID: 2822
		public const string ToggleCameraMovement = "ToggleCameraMovement";

		// Token: 0x04000B07 RID: 2823
		public const string ResetCamera = "ResetCamera";

		// Token: 0x04000B08 RID: 2824
		public const string ControllerDeviateLeft = "ControllerDeviateLeft";

		// Token: 0x04000B09 RID: 2825
		public const string ControllerDeviateRight = "ControllerDeviateRight";

		// Token: 0x04000B0A RID: 2826
		public const string ControllerZoomIn = "ControllerZoomIn";

		// Token: 0x04000B0B RID: 2827
		public const string ControllerZoomOut = "ControllerZoomOut";

		// Token: 0x04000B0C RID: 2828
		public const string ControllerHorizontalRotationAxis = "CameraAxisX";

		// Token: 0x04000B0D RID: 2829
		public const string ControllerVerticalRotationAxis = "CameraAxisY";

		// Token: 0x04000B0E RID: 2830
		public const string CameraTargetDeviationAxis = "MovementAxisX";

		// Token: 0x04000B0F RID: 2831
		public const string ZoomAxis = "MovementAxisY";
	}
}
