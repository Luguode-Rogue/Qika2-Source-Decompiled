using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace TaleWorlds.Diamond
{
	// Token: 0x0200000A RID: 10
	public class FunctionResultJsonConverter : JsonConverter
	{
		// Token: 0x06000035 RID: 53 RVA: 0x0000283C File Offset: 0x00000A3C
		public override bool CanConvert(Type objectType)
		{
			return typeof(FunctionResult).IsAssignableFrom(objectType);
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00002850 File Offset: 0x00000A50
		public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
		{
			if (reader.TokenType == JsonToken.Null)
			{
				return null;
			}
			JObject jobject = JObject.Load(reader);
			string key = (string)jobject["_type"];
			Type type;
			if (FunctionResultJsonConverter._knownTypes.TryGetValue(key, out type))
			{
				FunctionResult functionResult = (FunctionResult)Activator.CreateInstance(type);
				serializer.Populate(jobject.CreateReader(), functionResult);
				return functionResult;
			}
			return null;
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000037 RID: 55 RVA: 0x000028AD File Offset: 0x00000AAD
		public override bool CanWrite
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000038 RID: 56 RVA: 0x000028B0 File Offset: 0x00000AB0
		public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
		{
			JProperty content = new JProperty("_type", value.GetType().FullName);
			JObject jobject = new JObject();
			jobject.Add(content);
			foreach (PropertyInfo propertyInfo in value.GetType().GetProperties())
			{
				if (propertyInfo.CanRead)
				{
					object value2 = propertyInfo.GetValue(value);
					if (value2 != null)
					{
						jobject.Add(propertyInfo.Name, JToken.FromObject(value2, serializer));
					}
				}
			}
			jobject.WriteTo(writer, Array.Empty<JsonConverter>());
		}

		// Token: 0x04000010 RID: 16
		private static readonly Dictionary<string, Type> _knownTypes = (from t in (from a in AppDomain.CurrentDomain.GetAssemblies()
		where !a.GlobalAssemblyCache
		select a).SelectMany((Assembly a) => a.GetTypes())
		where t.IsSubclassOf(typeof(FunctionResult))
		select t).ToDictionary((Type item) => item.FullName, (Type item) => item);
	}
}
