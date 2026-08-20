using System;
using System.Collections.Generic;
using System.Globalization;

namespace TaleWorlds.Library
{
	// Token: 0x02000076 RID: 118
	public class ParameterContainer
	{
		// Token: 0x06000436 RID: 1078 RVA: 0x0000EE4A File Offset: 0x0000D04A
		public ParameterContainer()
		{
			this._parameters = new Dictionary<string, string>();
		}

		// Token: 0x06000437 RID: 1079 RVA: 0x0000EE5D File Offset: 0x0000D05D
		public void AddParameter(string key, string value, bool overwriteIfExists)
		{
			if (this._parameters.ContainsKey(key))
			{
				if (overwriteIfExists)
				{
					this._parameters[key] = value;
					return;
				}
			}
			else
			{
				this._parameters.Add(key, value);
			}
		}

		// Token: 0x06000438 RID: 1080 RVA: 0x0000EE8C File Offset: 0x0000D08C
		public void AddParameterConcurrent(string key, string value, bool overwriteIfExists)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>(this._parameters);
			if (dictionary.ContainsKey(key))
			{
				if (overwriteIfExists)
				{
					dictionary[key] = value;
				}
			}
			else
			{
				dictionary.Add(key, value);
			}
			this._parameters = dictionary;
		}

		// Token: 0x06000439 RID: 1081 RVA: 0x0000EECC File Offset: 0x0000D0CC
		public void AddParametersConcurrent(IEnumerable<KeyValuePair<string, string>> parameters, bool overwriteIfExists)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>(this._parameters);
			foreach (KeyValuePair<string, string> keyValuePair in parameters)
			{
				if (dictionary.ContainsKey(keyValuePair.Key))
				{
					if (overwriteIfExists)
					{
						dictionary[keyValuePair.Key] = keyValuePair.Value;
					}
				}
				else
				{
					dictionary.Add(keyValuePair.Key, keyValuePair.Value);
				}
			}
			this._parameters = dictionary;
		}

		// Token: 0x0600043A RID: 1082 RVA: 0x0000EF5C File Offset: 0x0000D15C
		public void ClearParameters()
		{
			this._parameters = new Dictionary<string, string>();
		}

		// Token: 0x0600043B RID: 1083 RVA: 0x0000EF69 File Offset: 0x0000D169
		public bool TryGetParameter(string key, out string outValue)
		{
			return this._parameters.TryGetValue(key, out outValue);
		}

		// Token: 0x0600043C RID: 1084 RVA: 0x0000EF78 File Offset: 0x0000D178
		public bool TryGetParameterAsBool(string key, out bool outValue)
		{
			outValue = false;
			string a;
			if (this.TryGetParameter(key, out a))
			{
				outValue = (a == "true" || a == "True");
				return true;
			}
			return false;
		}

		// Token: 0x0600043D RID: 1085 RVA: 0x0000EFB4 File Offset: 0x0000D1B4
		public bool TryGetParameterAsInt(string key, out int outValue)
		{
			outValue = 0;
			string value;
			if (this.TryGetParameter(key, out value))
			{
				outValue = Convert.ToInt32(value);
				return true;
			}
			return false;
		}

		// Token: 0x0600043E RID: 1086 RVA: 0x0000EFDC File Offset: 0x0000D1DC
		public bool TryGetParameterAsUInt16(string key, out ushort outValue)
		{
			outValue = 0;
			string value;
			if (this.TryGetParameter(key, out value))
			{
				outValue = Convert.ToUInt16(value);
				return true;
			}
			return false;
		}

		// Token: 0x0600043F RID: 1087 RVA: 0x0000F004 File Offset: 0x0000D204
		public bool TryGetParameterAsFloat(string key, out float outValue)
		{
			outValue = 0f;
			string value;
			if (this.TryGetParameter(key, out value))
			{
				outValue = Convert.ToSingle(value, CultureInfo.InvariantCulture);
				return true;
			}
			return false;
		}

		// Token: 0x06000440 RID: 1088 RVA: 0x0000F034 File Offset: 0x0000D234
		public bool TryGetParameterAsByte(string key, out byte outValue)
		{
			outValue = 0;
			string value;
			if (this.TryGetParameter(key, out value))
			{
				outValue = Convert.ToByte(value);
				return true;
			}
			return false;
		}

		// Token: 0x06000441 RID: 1089 RVA: 0x0000F05C File Offset: 0x0000D25C
		public bool TryGetParameterAsSByte(string key, out sbyte outValue)
		{
			outValue = 0;
			string value;
			if (this.TryGetParameter(key, out value))
			{
				outValue = Convert.ToSByte(value);
				return true;
			}
			return false;
		}

		// Token: 0x06000442 RID: 1090 RVA: 0x0000F084 File Offset: 0x0000D284
		public bool TryGetParameterAsVec3(string key, out Vec3 outValue)
		{
			outValue = default(Vec3);
			string text;
			if (this.TryGetParameter(key, out text))
			{
				string[] array = text.Split(new char[]
				{
					';'
				});
				float x = Convert.ToSingle(array[0], CultureInfo.InvariantCulture);
				float y = Convert.ToSingle(array[1], CultureInfo.InvariantCulture);
				float z = Convert.ToSingle(array[2], CultureInfo.InvariantCulture);
				outValue = new Vec3(x, y, z, -1f);
				return true;
			}
			return false;
		}

		// Token: 0x06000443 RID: 1091 RVA: 0x0000F0F4 File Offset: 0x0000D2F4
		public bool TryGetParameterAsVec2(string key, out Vec2 outValue)
		{
			outValue = default(Vec2);
			string text;
			if (this.TryGetParameter(key, out text))
			{
				string[] array = text.Split(new char[]
				{
					';'
				});
				float a = Convert.ToSingle(array[0], CultureInfo.InvariantCulture);
				float b = Convert.ToSingle(array[1], CultureInfo.InvariantCulture);
				outValue = new Vec2(a, b);
				return true;
			}
			return false;
		}

		// Token: 0x06000444 RID: 1092 RVA: 0x0000F14F File Offset: 0x0000D34F
		public string GetParameter(string key)
		{
			return this._parameters[key];
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x06000445 RID: 1093 RVA: 0x0000F15D File Offset: 0x0000D35D
		public IEnumerable<KeyValuePair<string, string>> Iterator
		{
			get
			{
				return this._parameters;
			}
		}

		// Token: 0x06000446 RID: 1094 RVA: 0x0000F168 File Offset: 0x0000D368
		public ParameterContainer Clone()
		{
			ParameterContainer parameterContainer = new ParameterContainer();
			foreach (KeyValuePair<string, string> keyValuePair in this._parameters)
			{
				parameterContainer._parameters.Add(keyValuePair.Key, keyValuePair.Value);
			}
			return parameterContainer;
		}

		// Token: 0x0400014F RID: 335
		private Dictionary<string, string> _parameters;
	}
}
