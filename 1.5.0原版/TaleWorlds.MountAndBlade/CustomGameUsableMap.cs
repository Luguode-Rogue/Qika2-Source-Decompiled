using System;
using System.Collections.Generic;
using System.Linq;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020002ED RID: 749
	public class CustomGameUsableMap
	{
		// Token: 0x17000815 RID: 2069
		// (get) Token: 0x06002B40 RID: 11072 RVA: 0x000A7136 File Offset: 0x000A5336
		// (set) Token: 0x06002B41 RID: 11073 RVA: 0x000A713E File Offset: 0x000A533E
		public string Map { get; private set; }

		// Token: 0x17000816 RID: 2070
		// (get) Token: 0x06002B42 RID: 11074 RVA: 0x000A7147 File Offset: 0x000A5347
		// (set) Token: 0x06002B43 RID: 11075 RVA: 0x000A714F File Offset: 0x000A534F
		public bool IsCompatibleWithAllGameTypes { get; private set; }

		// Token: 0x17000817 RID: 2071
		// (get) Token: 0x06002B44 RID: 11076 RVA: 0x000A7158 File Offset: 0x000A5358
		// (set) Token: 0x06002B45 RID: 11077 RVA: 0x000A7160 File Offset: 0x000A5360
		public List<string> CompatibleGameTypes { get; private set; }

		// Token: 0x06002B46 RID: 11078 RVA: 0x000A7169 File Offset: 0x000A5369
		public CustomGameUsableMap(string map, bool isCompatibleWithAllGameTypes, List<string> compatibleGameTypes)
		{
			this.Map = map;
			this.IsCompatibleWithAllGameTypes = isCompatibleWithAllGameTypes;
			this.CompatibleGameTypes = compatibleGameTypes;
		}

		// Token: 0x06002B47 RID: 11079 RVA: 0x000A7188 File Offset: 0x000A5388
		public override bool Equals(object obj)
		{
			CustomGameUsableMap customGameUsableMap;
			if ((customGameUsableMap = (obj as CustomGameUsableMap)) != null)
			{
				return !(customGameUsableMap.Map != this.Map) && customGameUsableMap.IsCompatibleWithAllGameTypes == this.IsCompatibleWithAllGameTypes && (((this.CompatibleGameTypes == null || this.CompatibleGameTypes.Count == 0) && (customGameUsableMap.CompatibleGameTypes == null || customGameUsableMap.CompatibleGameTypes.Count == 0)) || (this.CompatibleGameTypes != null && this.CompatibleGameTypes.Count != 0 && customGameUsableMap.CompatibleGameTypes != null && customGameUsableMap.CompatibleGameTypes.Count != 0 && this.CompatibleGameTypes.SequenceEqual(customGameUsableMap.CompatibleGameTypes)));
			}
			return base.Equals(obj);
		}

		// Token: 0x06002B48 RID: 11080 RVA: 0x000A7238 File Offset: 0x000A5438
		public override int GetHashCode()
		{
			return (((this.Map != null) ? this.Map.GetHashCode() : 0) * 397 ^ this.IsCompatibleWithAllGameTypes.GetHashCode()) * 397 ^ ((this.CompatibleGameTypes != null) ? this.CompatibleGameTypes.GetHashCode() : 0);
		}
	}
}
