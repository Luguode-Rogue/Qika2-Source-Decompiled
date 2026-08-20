using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Xml;
using TaleWorlds.MountAndBlade.Network.Gameplay.Perks;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000313 RID: 787
	public abstract class MPPerkCondition
	{
		// Token: 0x06002D19 RID: 11545 RVA: 0x000AE658 File Offset: 0x000AC858
		static MPPerkCondition()
		{
			foreach (Type type in from t in PerkAssemblyCollection.GetPerkAssemblyTypes()
			where t.IsClass && !t.IsAbstract && t.IsSubclassOf(typeof(MPPerkCondition))
			select t)
			{
				FieldInfo field = type.GetField("StringType", BindingFlags.Static | BindingFlags.NonPublic);
				string key = (string)((field != null) ? field.GetValue(null) : null);
				MPPerkCondition.Registered.Add(key, type);
			}
		}

		// Token: 0x1700085B RID: 2139
		// (get) Token: 0x06002D1A RID: 11546 RVA: 0x000AE6E8 File Offset: 0x000AC8E8
		public virtual MPPerkCondition.PerkEventFlags EventFlags
		{
			get
			{
				return MPPerkCondition.PerkEventFlags.None;
			}
		}

		// Token: 0x1700085C RID: 2140
		// (get) Token: 0x06002D1B RID: 11547 RVA: 0x000AE6EB File Offset: 0x000AC8EB
		public virtual bool IsPeerCondition
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06002D1C RID: 11548
		public abstract bool Check(MissionPeer peer);

		// Token: 0x06002D1D RID: 11549
		public abstract bool Check(Agent agent);

		// Token: 0x06002D1E RID: 11550 RVA: 0x000AE6EE File Offset: 0x000AC8EE
		protected virtual bool IsGameModesValid(List<string> gameModes)
		{
			return true;
		}

		// Token: 0x06002D1F RID: 11551
		protected abstract void Deserialize(XmlNode node);

		// Token: 0x06002D20 RID: 11552 RVA: 0x000AE6F4 File Offset: 0x000AC8F4
		public static MPPerkCondition CreateFrom(List<string> gameModes, XmlNode node)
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
			MPPerkCondition mpperkCondition = (MPPerkCondition)Activator.CreateInstance(MPPerkCondition.Registered[key], BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, null, CultureInfo.InvariantCulture);
			mpperkCondition.Deserialize(node);
			return mpperkCondition;
		}

		// Token: 0x040011E2 RID: 4578
		protected static Dictionary<string, Type> Registered = new Dictionary<string, Type>();

		// Token: 0x020005FF RID: 1535
		[Flags]
		public enum PerkEventFlags
		{
			// Token: 0x04002054 RID: 8276
			None = 0,
			// Token: 0x04002055 RID: 8277
			MoraleChange = 1,
			// Token: 0x04002056 RID: 8278
			FlagCapture = 2,
			// Token: 0x04002057 RID: 8279
			FlagRemoval = 4,
			// Token: 0x04002058 RID: 8280
			HealthChange = 8,
			// Token: 0x04002059 RID: 8281
			AliveBotCountChange = 16,
			// Token: 0x0400205A RID: 8282
			PeerControlledAgentChange = 32,
			// Token: 0x0400205B RID: 8283
			BannerPickUp = 64,
			// Token: 0x0400205C RID: 8284
			BannerDrop = 128,
			// Token: 0x0400205D RID: 8285
			SpawnEnd = 256,
			// Token: 0x0400205E RID: 8286
			MountHealthChange = 512,
			// Token: 0x0400205F RID: 8287
			MountChange = 1024,
			// Token: 0x04002060 RID: 8288
			AgentEventsMask = 1576
		}
	}
}
