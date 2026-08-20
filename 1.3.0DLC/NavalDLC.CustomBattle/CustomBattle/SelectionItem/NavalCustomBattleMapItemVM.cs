using System;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Selector;
using TaleWorlds.Library;

namespace NavalDLC.CustomBattle.CustomBattle.SelectionItem
{
	// Token: 0x0200001F RID: 31
	public class NavalCustomBattleMapItemVM : SelectorItemVM
	{
		// Token: 0x170000AB RID: 171
		// (get) Token: 0x060001E0 RID: 480 RVA: 0x00008FE8 File Offset: 0x000071E8
		// (set) Token: 0x060001E1 RID: 481 RVA: 0x00008FF0 File Offset: 0x000071F0
		public string MapName { get; private set; }

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x060001E2 RID: 482 RVA: 0x00008FF9 File Offset: 0x000071F9
		// (set) Token: 0x060001E3 RID: 483 RVA: 0x00009001 File Offset: 0x00007201
		public string MapId { get; private set; }

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x060001E4 RID: 484 RVA: 0x0000900A File Offset: 0x0000720A
		// (set) Token: 0x060001E5 RID: 485 RVA: 0x00009012 File Offset: 0x00007212
		public TerrainType Terrain { get; private set; }

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x060001E6 RID: 486 RVA: 0x0000901B File Offset: 0x0000721B
		// (set) Token: 0x060001E7 RID: 487 RVA: 0x00009023 File Offset: 0x00007223
		public string ForcedSceneLevel { get; private set; }

		// Token: 0x060001E8 RID: 488 RVA: 0x0000902C File Offset: 0x0000722C
		public NavalCustomBattleMapItemVM(string mapName, string mapId, TerrainType terrain, string forcedSceneLevel) : base(mapName)
		{
			this.MapName = mapName;
			this.MapId = mapId;
			this.NameText = mapName;
			this.Terrain = terrain;
			this.ForcedSceneLevel = forcedSceneLevel;
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x0000905C File Offset: 0x0000725C
		public void UpdateSearchedText(string searchedText)
		{
			this._searchedText = searchedText;
			string text = null;
			if (this.MapName.IndexOf(this._searchedText, StringComparison.OrdinalIgnoreCase) != -1)
			{
				text = this.MapName.Substring(this.MapName.IndexOf(this._searchedText, StringComparison.OrdinalIgnoreCase), this._searchedText.Length);
			}
			if (!string.IsNullOrEmpty(text))
			{
				this.NameText = this.MapName.Replace(text, "<a>" + text + "</a>");
				return;
			}
			this.NameText = this.MapName;
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x060001EA RID: 490 RVA: 0x000090E7 File Offset: 0x000072E7
		// (set) Token: 0x060001EB RID: 491 RVA: 0x000090EF File Offset: 0x000072EF
		[DataSourceProperty]
		public string NameText
		{
			get
			{
				return this._nameText;
			}
			set
			{
				if (this._nameText != value)
				{
					this._nameText = value;
					base.OnPropertyChangedWithValue<string>(value, "NameText");
				}
			}
		}

		// Token: 0x040000E7 RID: 231
		private string _searchedText;

		// Token: 0x040000EC RID: 236
		public string _nameText;
	}
}
