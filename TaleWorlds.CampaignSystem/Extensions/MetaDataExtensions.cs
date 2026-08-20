using System;
using TaleWorlds.SaveSystem;

namespace TaleWorlds.CampaignSystem.Extensions
{
	// Token: 0x0200017B RID: 379
	public static class MetaDataExtensions
	{
		// Token: 0x06001BE1 RID: 7137 RVA: 0x000902E0 File Offset: 0x0008E4E0
		public static string GetUniqueGameId(this MetaData metaData)
		{
			string result;
			if (metaData == null || !metaData.TryGetValue("UniqueGameId", out result))
			{
				return "";
			}
			return result;
		}

		// Token: 0x06001BE2 RID: 7138 RVA: 0x00090308 File Offset: 0x0008E508
		public static int GetMainHeroLevel(this MetaData metaData)
		{
			string s;
			if (metaData == null || !metaData.TryGetValue("MainHeroLevel", out s))
			{
				return 0;
			}
			return int.Parse(s);
		}

		// Token: 0x06001BE3 RID: 7139 RVA: 0x00090330 File Offset: 0x0008E530
		public static float GetMainPartyFood(this MetaData metaData)
		{
			string s;
			if (metaData == null || !metaData.TryGetValue("MainPartyFood", out s))
			{
				return 0f;
			}
			return float.Parse(s);
		}

		// Token: 0x06001BE4 RID: 7140 RVA: 0x0009035C File Offset: 0x0008E55C
		public static int GetMainHeroGold(this MetaData metaData)
		{
			string s;
			if (metaData == null || !metaData.TryGetValue("MainHeroGold", out s))
			{
				return 0;
			}
			return int.Parse(s);
		}

		// Token: 0x06001BE5 RID: 7141 RVA: 0x00090384 File Offset: 0x0008E584
		public static float GetClanInfluence(this MetaData metaData)
		{
			string s;
			if (metaData == null || !metaData.TryGetValue("ClanInfluence", out s))
			{
				return 0f;
			}
			return float.Parse(s);
		}

		// Token: 0x06001BE6 RID: 7142 RVA: 0x000903B0 File Offset: 0x0008E5B0
		public static int GetClanFiefs(this MetaData metaData)
		{
			string s;
			if (metaData == null || !metaData.TryGetValue("ClanFiefs", out s))
			{
				return 0;
			}
			return int.Parse(s);
		}

		// Token: 0x06001BE7 RID: 7143 RVA: 0x000903D8 File Offset: 0x0008E5D8
		public static int GetMainPartyShipCount(this MetaData metaData)
		{
			string s;
			if (metaData == null || !metaData.TryGetValue("MainPartyShipCount", out s))
			{
				return 0;
			}
			return int.Parse(s);
		}

		// Token: 0x06001BE8 RID: 7144 RVA: 0x00090400 File Offset: 0x0008E600
		public static int GetMainPartyHealthyMemberCount(this MetaData metaData)
		{
			string s;
			if (metaData == null || !metaData.TryGetValue("MainPartyHealthyMemberCount", out s))
			{
				return 0;
			}
			return int.Parse(s);
		}

		// Token: 0x06001BE9 RID: 7145 RVA: 0x00090428 File Offset: 0x0008E628
		public static int GetMainPartyPrisonerMemberCount(this MetaData metaData)
		{
			string s;
			if (metaData == null || !metaData.TryGetValue("MainPartyPrisonerMemberCount", out s))
			{
				return 0;
			}
			return int.Parse(s);
		}

		// Token: 0x06001BEA RID: 7146 RVA: 0x00090450 File Offset: 0x0008E650
		public static int GetMainPartyWoundedMemberCount(this MetaData metaData)
		{
			string s;
			if (metaData == null || !metaData.TryGetValue("MainPartyWoundedMemberCount", out s))
			{
				return 0;
			}
			return int.Parse(s);
		}

		// Token: 0x06001BEB RID: 7147 RVA: 0x00090478 File Offset: 0x0008E678
		public static string GetClanBannerCode(this MetaData metaData)
		{
			string result;
			if (metaData == null || !metaData.TryGetValue("ClanBannerCode", out result))
			{
				return "";
			}
			return result;
		}

		// Token: 0x06001BEC RID: 7148 RVA: 0x000904A0 File Offset: 0x0008E6A0
		public static string GetCharacterName(this MetaData metaData)
		{
			string result;
			if (metaData == null || !metaData.TryGetValue("CharacterName", out result))
			{
				return "";
			}
			return result;
		}

		// Token: 0x06001BED RID: 7149 RVA: 0x000904C8 File Offset: 0x0008E6C8
		public static string GetCharacterVisualCode(this MetaData metaData)
		{
			string result;
			if (metaData == null || !metaData.TryGetValue("MainHeroVisual", out result))
			{
				return "";
			}
			return result;
		}

		// Token: 0x06001BEE RID: 7150 RVA: 0x000904F0 File Offset: 0x0008E6F0
		public static double GetDayLong(this MetaData metaData)
		{
			string s;
			if (metaData == null || !metaData.TryGetValue("DayLong", out s))
			{
				return 0.0;
			}
			return double.Parse(s);
		}

		// Token: 0x06001BEF RID: 7151 RVA: 0x00090520 File Offset: 0x0008E720
		public static bool GetIronmanMode(this MetaData metaData)
		{
			string s;
			int num;
			return metaData != null && metaData.TryGetValue("IronmanMode", out s) && int.TryParse(s, out num) && num == 1;
		}

		// Token: 0x06001BF0 RID: 7152 RVA: 0x00090550 File Offset: 0x0008E750
		public static int GetPlayerHealthPercentage(this MetaData metaData)
		{
			string s;
			int result;
			if (metaData == null || !metaData.TryGetValue("HealthPercentage", out s) || !int.TryParse(s, out result))
			{
				return 100;
			}
			return result;
		}
	}
}
