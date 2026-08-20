using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using TaleWorlds.ModuleManager;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x0200013A RID: 314
	[Serializable]
	public class ModuleInfoModel
	{
		// Token: 0x1700029F RID: 671
		// (get) Token: 0x06000873 RID: 2163 RVA: 0x0000C677 File Offset: 0x0000A877
		// (set) Token: 0x06000874 RID: 2164 RVA: 0x0000C67F File Offset: 0x0000A87F
		public string Id { get; private set; }

		// Token: 0x170002A0 RID: 672
		// (get) Token: 0x06000875 RID: 2165 RVA: 0x0000C688 File Offset: 0x0000A888
		// (set) Token: 0x06000876 RID: 2166 RVA: 0x0000C690 File Offset: 0x0000A890
		public string Name { get; private set; }

		// Token: 0x170002A1 RID: 673
		// (get) Token: 0x06000877 RID: 2167 RVA: 0x0000C699 File Offset: 0x0000A899
		// (set) Token: 0x06000878 RID: 2168 RVA: 0x0000C6A1 File Offset: 0x0000A8A1
		public ModuleCategory Category { get; private set; }

		// Token: 0x170002A2 RID: 674
		// (get) Token: 0x06000879 RID: 2169 RVA: 0x0000C6AA File Offset: 0x0000A8AA
		// (set) Token: 0x0600087A RID: 2170 RVA: 0x0000C6B2 File Offset: 0x0000A8B2
		public string Version { get; private set; }

		// Token: 0x170002A3 RID: 675
		// (get) Token: 0x0600087B RID: 2171 RVA: 0x0000C6BB File Offset: 0x0000A8BB
		[JsonIgnore]
		public bool IsOptional
		{
			get
			{
				return this.Category == ModuleCategory.MultiplayerOptional;
			}
		}

		// Token: 0x0600087C RID: 2172 RVA: 0x0000C6C6 File Offset: 0x0000A8C6
		[JsonConstructor]
		private ModuleInfoModel(string id, string name, string version, ModuleCategory category)
		{
			this.Id = id;
			this.Name = name;
			this.Version = version;
			this.Category = category;
		}

		// Token: 0x0600087D RID: 2173 RVA: 0x0000C6EC File Offset: 0x0000A8EC
		internal ModuleInfoModel(ModuleInfo moduleInfo) : this(moduleInfo.Id, moduleInfo.Name, moduleInfo.Version.ToString(), moduleInfo.Category)
		{
		}

		// Token: 0x0600087E RID: 2174 RVA: 0x0000C725 File Offset: 0x0000A925
		public static bool ShouldIncludeInSession(ModuleInfo moduleInfo)
		{
			return !moduleInfo.IsOfficial && moduleInfo.HasMultiplayerCategory;
		}

		// Token: 0x0600087F RID: 2175 RVA: 0x0000C737 File Offset: 0x0000A937
		public static bool TryCreateForSession(ModuleInfo moduleInfo, out ModuleInfoModel moduleInfoModel)
		{
			if (ModuleInfoModel.ShouldIncludeInSession(moduleInfo))
			{
				moduleInfoModel = new ModuleInfoModel(moduleInfo);
				return true;
			}
			moduleInfoModel = null;
			return false;
		}

		// Token: 0x06000880 RID: 2176 RVA: 0x0000C750 File Offset: 0x0000A950
		public override bool Equals(object obj)
		{
			ModuleInfoModel moduleInfoModel;
			return (moduleInfoModel = (obj as ModuleInfoModel)) != null && this.Id == moduleInfoModel.Id && this.Version == moduleInfoModel.Version;
		}

		// Token: 0x06000881 RID: 2177 RVA: 0x0000C78D File Offset: 0x0000A98D
		public override int GetHashCode()
		{
			return (-612338121 * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Id)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Version);
		}
	}
}
