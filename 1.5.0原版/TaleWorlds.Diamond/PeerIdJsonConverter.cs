using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace TaleWorlds.Diamond
{
	// Token: 0x02000023 RID: 35
	public class PeerIdJsonConverter : JsonConverter
	{
		// Token: 0x060000C2 RID: 194 RVA: 0x000032CD File Offset: 0x000014CD
		public override bool CanConvert(Type objectType)
		{
			return typeof(PeerId).IsAssignableFrom(objectType);
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x000032DF File Offset: 0x000014DF
		public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
		{
			return PeerId.FromString((string)JObject.Load(reader)["_peerId"]);
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x060000C4 RID: 196 RVA: 0x00003300 File Offset: 0x00001500
		public override bool CanWrite
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x00003304 File Offset: 0x00001504
		public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
		{
			JProperty content = new JProperty("_peerId", ((PeerId)value).ToString());
			new JObject
			{
				content
			}.WriteTo(writer, Array.Empty<JsonConverter>());
		}
	}
}
