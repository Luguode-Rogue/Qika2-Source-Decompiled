using System;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000256 RID: 598
	public struct CompassItemUpdateParams
	{
		// Token: 0x06002227 RID: 8743 RVA: 0x0007879C File Offset: 0x0007699C
		public CompassItemUpdateParams(object item, TargetIconType targetType, Vec3 worldPosition, uint color, uint color2)
		{
			this = default(CompassItemUpdateParams);
			this.Item = item;
			this.TargetType = targetType;
			this.WorldPosition = worldPosition;
			this.Color = color;
			this.Color2 = color2;
			this.IsAttacker = false;
			this.IsAlly = false;
		}

		// Token: 0x06002228 RID: 8744 RVA: 0x000787D8 File Offset: 0x000769D8
		public CompassItemUpdateParams(object item, TargetIconType targetType, Vec3 worldPosition, Banner banner, bool isAttacker, bool isAlly)
		{
			this = default(CompassItemUpdateParams);
			this.Item = item;
			this.TargetType = targetType;
			this.WorldPosition = worldPosition;
			this.Banner = banner;
			this.IsAttacker = isAttacker;
			this.IsAlly = isAlly;
		}

		// Token: 0x04000D30 RID: 3376
		public readonly object Item;

		// Token: 0x04000D31 RID: 3377
		public readonly TargetIconType TargetType;

		// Token: 0x04000D32 RID: 3378
		public readonly Vec3 WorldPosition;

		// Token: 0x04000D33 RID: 3379
		public readonly uint Color;

		// Token: 0x04000D34 RID: 3380
		public readonly uint Color2;

		// Token: 0x04000D35 RID: 3381
		public readonly Banner Banner;

		// Token: 0x04000D36 RID: 3382
		public readonly bool IsAttacker;

		// Token: 0x04000D37 RID: 3383
		public readonly bool IsAlly;
	}
}
