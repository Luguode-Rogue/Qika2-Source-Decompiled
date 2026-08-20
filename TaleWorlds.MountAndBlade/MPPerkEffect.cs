using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Xml;
using TaleWorlds.MountAndBlade.Network.Gameplay.Perks;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000315 RID: 789
	public abstract class MPPerkEffect : MPPerkEffectBase
	{
		// Token: 0x06002D25 RID: 11557 RVA: 0x000AE930 File Offset: 0x000ACB30
		static MPPerkEffect()
		{
			foreach (Type type in from t in PerkAssemblyCollection.GetPerkAssemblyTypes()
			where t.IsClass && !t.IsAbstract && t.IsSubclassOf(typeof(MPPerkEffect))
			select t)
			{
				FieldInfo field = type.GetField("StringType", BindingFlags.Static | BindingFlags.NonPublic);
				string key = (string)((field != null) ? field.GetValue(null) : null);
				MPPerkEffect.Registered.Add(key, type);
			}
		}

		// Token: 0x06002D26 RID: 11558 RVA: 0x000AE9C0 File Offset: 0x000ACBC0
		public static MPPerkEffect CreateFrom(XmlNode node)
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
			MPPerkEffect mpperkEffect = (MPPerkEffect)Activator.CreateInstance(MPPerkEffect.Registered[key], BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, null, CultureInfo.InvariantCulture);
			mpperkEffect.Deserialize(node);
			return mpperkEffect;
		}

		// Token: 0x040011E3 RID: 4579
		protected static Dictionary<string, Type> Registered = new Dictionary<string, Type>();
	}
}
