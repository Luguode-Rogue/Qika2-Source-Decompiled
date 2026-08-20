using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x020000F4 RID: 244
	public class BattlePlayerStatsBaseJsonConverter : JsonConverter
	{
		// Token: 0x060004CE RID: 1230 RVA: 0x0000565B File Offset: 0x0000385B
		public override bool CanConvert(Type objectType)
		{
			return typeof(BattlePlayerStatsBase).IsAssignableFrom(objectType);
		}

		// Token: 0x060004CF RID: 1231 RVA: 0x00005670 File Offset: 0x00003870
		public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
		{
			if (reader.TokenType == JsonToken.Null)
			{
				return null;
			}
			JObject jobject = JObject.Load(reader);
			string a = (string)jobject["GameType"];
			BattlePlayerStatsBase battlePlayerStatsBase;
			if (a == "Skirmish")
			{
				battlePlayerStatsBase = new BattlePlayerStatsSkirmish();
			}
			else if (a == "Captain")
			{
				battlePlayerStatsBase = new BattlePlayerStatsCaptain();
			}
			else if (a == "Siege")
			{
				battlePlayerStatsBase = new BattlePlayerStatsSiege();
			}
			else if (a == "TeamDeathmatch")
			{
				battlePlayerStatsBase = new BattlePlayerStatsTeamDeathmatch();
			}
			else if (a == "Duel")
			{
				battlePlayerStatsBase = new BattlePlayerStatsDuel();
			}
			else
			{
				if (!(a == "Battle"))
				{
					return null;
				}
				battlePlayerStatsBase = new BattlePlayerStatsBattle();
			}
			serializer.Populate(jobject.CreateReader(), battlePlayerStatsBase);
			return battlePlayerStatsBase;
		}

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x060004D0 RID: 1232 RVA: 0x00005730 File Offset: 0x00003930
		public override bool CanWrite
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060004D1 RID: 1233 RVA: 0x00005733 File Offset: 0x00003933
		public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
		{
		}
	}
}
