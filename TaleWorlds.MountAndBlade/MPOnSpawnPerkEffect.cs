using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Xml;
using TaleWorlds.MountAndBlade.Network.Gameplay.Perks;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000310 RID: 784
	public abstract class MPOnSpawnPerkEffect : MPOnSpawnPerkEffectBase
	{
		// Token: 0x06002D0B RID: 11531 RVA: 0x000AE48C File Offset: 0x000AC68C
		static MPOnSpawnPerkEffect()
		{
			foreach (Type type in from t in PerkAssemblyCollection.GetPerkAssemblyTypes()
			where t.IsClass && !t.IsAbstract && t.IsSubclassOf(typeof(MPOnSpawnPerkEffect))
			select t)
			{
				FieldInfo field = type.GetField("StringType", BindingFlags.Static | BindingFlags.NonPublic);
				string key = (string)((field != null) ? field.GetValue(null) : null);
				MPOnSpawnPerkEffect.Registered.Add(key, type);
			}
		}

		// Token: 0x06002D0C RID: 11532 RVA: 0x000AE51C File Offset: 0x000AC71C
		public static MPOnSpawnPerkEffect CreateFrom(XmlNode node)
		{
			string text;
			if (node == null)
			{
				text = null;
			}
			else
			{
				XmlAttributeCollection attributes = node.Attributes;
				if (attributes == null)
				{
					text = null;
				}
				else
				{
					XmlAttribute xmlAttribute = attributes["type"];
					text = ((xmlAttribute != null) ? xmlAttribute.Value : null);
				}
			}
			string key = text;
			MPOnSpawnPerkEffect mponSpawnPerkEffect = (MPOnSpawnPerkEffect)Activator.CreateInstance(MPOnSpawnPerkEffect.Registered[key], BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, null, CultureInfo.InvariantCulture);
			mponSpawnPerkEffect.Deserialize(node);
			return mponSpawnPerkEffect;
		}

		// Token: 0x040011E0 RID: 4576
		protected static Dictionary<string, Type> Registered = new Dictionary<string, Type>();
	}
}
