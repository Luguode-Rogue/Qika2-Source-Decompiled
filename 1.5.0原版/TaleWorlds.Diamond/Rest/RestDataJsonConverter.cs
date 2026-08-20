using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace TaleWorlds.Diamond.Rest
{
	// Token: 0x02000033 RID: 51
	public class RestDataJsonConverter : JsonConverter<RestData>
	{
		// Token: 0x1700003D RID: 61
		// (get) Token: 0x0600012E RID: 302 RVA: 0x00003DF3 File Offset: 0x00001FF3
		public override bool CanWrite
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x0600012F RID: 303 RVA: 0x00003DF6 File Offset: 0x00001FF6
		public override bool CanRead
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000130 RID: 304 RVA: 0x00003DFC File Offset: 0x00001FFC
		private RestData Create(Type objectType, JObject jObject)
		{
			if (jObject == null)
			{
				throw new ArgumentNullException("jObject");
			}
			string text = null;
			if (jObject["TypeName"] != null)
			{
				text = jObject["TypeName"].Value<string>();
			}
			else if (jObject["typeName"] != null)
			{
				text = jObject["typeName"].Value<string>();
			}
			if (text != null)
			{
				return Activator.CreateInstance(Type.GetType(text)) as RestData;
			}
			return null;
		}

		// Token: 0x06000131 RID: 305 RVA: 0x00003E6C File Offset: 0x0000206C
		public T ReadJson<T>(string json)
		{
			return JsonConvert.DeserializeObject<T>(json);
		}

		// Token: 0x06000132 RID: 306 RVA: 0x00003E74 File Offset: 0x00002074
		public override RestData ReadJson(JsonReader reader, Type objectType, RestData existingValue, bool hasExistingValue, JsonSerializer serializer)
		{
			if (reader == null)
			{
				throw new ArgumentNullException("reader");
			}
			if (serializer == null)
			{
				throw new ArgumentNullException("serializer");
			}
			if (reader.TokenType == JsonToken.Null)
			{
				return null;
			}
			JObject jobject = JObject.Load(reader);
			RestData restData = this.Create(objectType, jobject);
			serializer.Populate(jobject.CreateReader(), restData);
			return restData;
		}

		// Token: 0x06000133 RID: 307 RVA: 0x00003EC9 File Offset: 0x000020C9
		public override void WriteJson(JsonWriter writer, RestData value, JsonSerializer serializer)
		{
			throw new NotImplementedException();
		}
	}
}
