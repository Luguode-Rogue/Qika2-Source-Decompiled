using System;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.ObjectSystem;

namespace TaleWorlds.MountAndBlade.Missions.Multiplayer
{
	// Token: 0x020003ED RID: 1005
	public readonly struct MultiplayerBattleColors
	{
		// Token: 0x06003784 RID: 14212 RVA: 0x000E5F8E File Offset: 0x000E418E
		public MultiplayerBattleColors(MultiplayerBattleColors.MultiplayerCultureColorInfo attackerColors, MultiplayerBattleColors.MultiplayerCultureColorInfo defenderColors)
		{
			this.AttackerColors = attackerColors;
			this.DefenderColors = defenderColors;
		}

		// Token: 0x06003785 RID: 14213 RVA: 0x000E5F9E File Offset: 0x000E419E
		public static MultiplayerBattleColors CreateWith(BasicCultureObject attackerCulture, BasicCultureObject defenderCulture)
		{
			return MultiplayerBattleColors.GetCultureColors(attackerCulture, defenderCulture);
		}

		// Token: 0x06003786 RID: 14214 RVA: 0x000E5FA8 File Offset: 0x000E41A8
		public MultiplayerBattleColors.MultiplayerCultureColorInfo GetPeerColors(MissionPeer peer)
		{
			if (peer == null)
			{
				return this.AttackerColors;
			}
			if (this.AttackerColors.Culture == this.DefenderColors.Culture)
			{
				if (peer.Team == null)
				{
					return this.AttackerColors;
				}
				if (peer.Team.Side != BattleSideEnum.Attacker)
				{
					return this.DefenderColors;
				}
				return this.AttackerColors;
			}
			else
			{
				if (peer.Culture != this.AttackerColors.Culture)
				{
					return this.DefenderColors;
				}
				return this.AttackerColors;
			}
		}

		// Token: 0x06003787 RID: 14215 RVA: 0x000E6024 File Offset: 0x000E4224
		private static MultiplayerBattleColors GetCultureColors(BasicCultureObject attackerCulture, BasicCultureObject defenderCulture)
		{
			if (attackerCulture == null)
			{
				attackerCulture = MultiplayerBattleColors.GetFallbackCulture();
			}
			if (defenderCulture == null)
			{
				defenderCulture = MultiplayerBattleColors.GetFallbackCulture();
			}
			bool swapColors = !string.IsNullOrEmpty(attackerCulture.StringId) && !string.IsNullOrEmpty(defenderCulture.StringId) && attackerCulture.StringId == defenderCulture.StringId;
			MultiplayerBattleColors.MultiplayerCultureColorInfo attackerColors = new MultiplayerBattleColors.MultiplayerCultureColorInfo(attackerCulture, false);
			MultiplayerBattleColors.MultiplayerCultureColorInfo defenderColors = new MultiplayerBattleColors.MultiplayerCultureColorInfo(defenderCulture, swapColors);
			return new MultiplayerBattleColors(attackerColors, defenderColors);
		}

		// Token: 0x06003788 RID: 14216 RVA: 0x000E608C File Offset: 0x000E428C
		private static BasicCultureObject GetFallbackCulture()
		{
			MBReadOnlyList<BasicCultureObject> objectTypeList = MBObjectManager.Instance.GetObjectTypeList<BasicCultureObject>();
			if (objectTypeList != null && objectTypeList.Count > 0)
			{
				return objectTypeList.FirstOrDefault<BasicCultureObject>();
			}
			Debug.FailedAssert("No culture objects in the object manager", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\Missions\\Multiplayer\\MultiplayerBattleColors.cs", "GetFallbackCulture", 114);
			return null;
		}

		// Token: 0x040017E5 RID: 6117
		public readonly MultiplayerBattleColors.MultiplayerCultureColorInfo AttackerColors;

		// Token: 0x040017E6 RID: 6118
		public readonly MultiplayerBattleColors.MultiplayerCultureColorInfo DefenderColors;

		// Token: 0x020006A1 RID: 1697
		public readonly struct MultiplayerCultureColorInfo
		{
			// Token: 0x0600423D RID: 16957 RVA: 0x000FED0C File Offset: 0x000FCF0C
			public MultiplayerCultureColorInfo(BasicCultureObject culture, bool swapColors)
			{
				this.Culture = culture;
				this.Color1 = Color.FromUint(this.Color1Uint = ((swapColors ? ((culture != null) ? new uint?(culture.Color2) : null) : ((culture != null) ? new uint?(culture.Color) : null)) ?? 0U));
				this.Color2 = Color.FromUint(this.Color2Uint = ((swapColors ? ((culture != null) ? new uint?(culture.Color) : null) : ((culture != null) ? new uint?(culture.Color2) : null)) ?? 0U));
				this.ClothingColor1 = Color.FromUint(this.ClothingColor1Uint = ((swapColors ? ((culture != null) ? new uint?(culture.Color2) : null) : ((culture != null) ? new uint?(culture.Color) : null)) ?? 0U));
				this.ClothingColor2 = Color.FromUint(this.ClothingColor2Uint = ((swapColors ? ((culture != null) ? new uint?(culture.Color) : null) : ((culture != null) ? new uint?(culture.Color2) : null)) ?? 0U));
				this.BannerBackgroundColor = Color.FromUint(this.BannerBackgroundColorUint = ((swapColors ? ((culture != null) ? new uint?(culture.BackgroundColor2) : null) : ((culture != null) ? new uint?(culture.BackgroundColor1) : null)) ?? 0U));
				this.BannerForegroundColor = Color.FromUint(this.BannerForegroundColorUint = ((swapColors ? ((culture != null) ? new uint?(culture.ForegroundColor2) : null) : ((culture != null) ? new uint?(culture.ForegroundColor1) : null)) ?? 0U));
			}

			// Token: 0x04002308 RID: 8968
			public readonly BasicCultureObject Culture;

			// Token: 0x04002309 RID: 8969
			public readonly Color Color1;

			// Token: 0x0400230A RID: 8970
			public readonly uint Color1Uint;

			// Token: 0x0400230B RID: 8971
			public readonly Color Color2;

			// Token: 0x0400230C RID: 8972
			public readonly uint Color2Uint;

			// Token: 0x0400230D RID: 8973
			public readonly Color ClothingColor1;

			// Token: 0x0400230E RID: 8974
			public readonly uint ClothingColor1Uint;

			// Token: 0x0400230F RID: 8975
			public readonly Color ClothingColor2;

			// Token: 0x04002310 RID: 8976
			public readonly uint ClothingColor2Uint;

			// Token: 0x04002311 RID: 8977
			public readonly Color BannerBackgroundColor;

			// Token: 0x04002312 RID: 8978
			public readonly uint BannerBackgroundColorUint;

			// Token: 0x04002313 RID: 8979
			public readonly Color BannerForegroundColor;

			// Token: 0x04002314 RID: 8980
			public readonly uint BannerForegroundColorUint;
		}
	}
}
