using System;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.ImageIdentifiers;
using TaleWorlds.MountAndBlade.ViewModelCollection.HUD.Compass;

namespace TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.ClassLoadout
{
	// Token: 0x020000A7 RID: 167
	public class MPTeammateCompassTargetVM : CompassTargetVM
	{
		// Token: 0x06000FF0 RID: 4080 RVA: 0x00030EBC File Offset: 0x0002F0BC
		public MPTeammateCompassTargetVM(TargetIconType iconType, uint color, uint color2, Banner banner, bool isAlly) : base(iconType, color, color2, banner, false, isAlly)
		{
			base.IconType = iconType.ToString();
			base.IsFlag = false;
			base.Banner = ((banner != null) ? new BannerImageIdentifierVM(banner, false) : new BannerImageIdentifierVM(null, false));
		}

		// Token: 0x06000FF1 RID: 4081 RVA: 0x00030F0C File Offset: 0x0002F10C
		public void RefreshTargetIconType(TargetIconType targetIconType)
		{
			base.IconType = targetIconType.ToString();
		}

		// Token: 0x06000FF2 RID: 4082 RVA: 0x00030F21 File Offset: 0x0002F121
		public void RefreshTeam(Banner banner, bool isAlly)
		{
			base.Banner = ((banner != null) ? new BannerImageIdentifierVM(banner, false) : new BannerImageIdentifierVM(null, false));
			base.IsEnemy = !isAlly;
		}
	}
}
