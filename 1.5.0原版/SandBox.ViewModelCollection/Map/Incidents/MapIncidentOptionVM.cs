using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem.ViewModelCollection;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace SandBox.ViewModelCollection.Map.Incidents
{
	// Token: 0x0200004B RID: 75
	public class MapIncidentOptionVM : ViewModel
	{
		// Token: 0x060004A9 RID: 1193 RVA: 0x00012616 File Offset: 0x00010816
		public MapIncidentOptionVM(TextObject description, List<TextObject> hints, int index, Action<MapIncidentOptionVM> onSelected, Action<MapIncidentOptionVM> onFocused)
		{
			this.Index = index;
			this._descriptionText = description;
			this._hints = hints.ToList<TextObject>();
			this._onSelected = onSelected;
			this._onFocused = onFocused;
		}

		// Token: 0x060004AA RID: 1194 RVA: 0x00012648 File Offset: 0x00010848
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.Description = this._descriptionText.ToString();
			this.Hint = CampaignUIHelper.MergeTextObjectsWithNewline(this._hints);
		}

		// Token: 0x060004AB RID: 1195 RVA: 0x00012672 File Offset: 0x00010872
		public override void OnFinalize()
		{
			base.OnFinalize();
		}

		// Token: 0x060004AC RID: 1196 RVA: 0x0001267A File Offset: 0x0001087A
		public void ExecuteSelect()
		{
			this._onSelected(this);
		}

		// Token: 0x060004AD RID: 1197 RVA: 0x00012688 File Offset: 0x00010888
		public void ExecuteFocus()
		{
			this._onFocused(this);
		}

		// Token: 0x060004AE RID: 1198 RVA: 0x00012696 File Offset: 0x00010896
		public void ExecuteUnfocus()
		{
			this._onFocused(null);
		}

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x060004AF RID: 1199 RVA: 0x000126A4 File Offset: 0x000108A4
		// (set) Token: 0x060004B0 RID: 1200 RVA: 0x000126AC File Offset: 0x000108AC
		[DataSourceProperty]
		public bool IsSelected
		{
			get
			{
				return this._isSelected;
			}
			set
			{
				if (value != this._isSelected)
				{
					this._isSelected = value;
					base.OnPropertyChangedWithValue(value, "IsSelected");
				}
			}
		}

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x060004B1 RID: 1201 RVA: 0x000126CA File Offset: 0x000108CA
		// (set) Token: 0x060004B2 RID: 1202 RVA: 0x000126D2 File Offset: 0x000108D2
		[DataSourceProperty]
		public bool IsFocused
		{
			get
			{
				return this._isFocused;
			}
			set
			{
				if (value != this._isFocused)
				{
					this._isFocused = value;
					base.OnPropertyChangedWithValue(value, "IsFocused");
				}
			}
		}

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x060004B3 RID: 1203 RVA: 0x000126F0 File Offset: 0x000108F0
		// (set) Token: 0x060004B4 RID: 1204 RVA: 0x000126F8 File Offset: 0x000108F8
		[DataSourceProperty]
		public string Description
		{
			get
			{
				return this._description;
			}
			set
			{
				if (value != this._description)
				{
					this._description = value;
					base.OnPropertyChangedWithValue<string>(value, "Description");
				}
			}
		}

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x060004B5 RID: 1205 RVA: 0x0001271B File Offset: 0x0001091B
		// (set) Token: 0x060004B6 RID: 1206 RVA: 0x00012723 File Offset: 0x00010923
		[DataSourceProperty]
		public string Hint
		{
			get
			{
				return this._hint;
			}
			set
			{
				if (value != this._hint)
				{
					this._hint = value;
					base.OnPropertyChangedWithValue<string>(value, "Hint");
				}
			}
		}

		// Token: 0x04000258 RID: 600
		public readonly int Index;

		// Token: 0x04000259 RID: 601
		private readonly TextObject _descriptionText;

		// Token: 0x0400025A RID: 602
		private readonly List<TextObject> _hints;

		// Token: 0x0400025B RID: 603
		private readonly Action<MapIncidentOptionVM> _onSelected;

		// Token: 0x0400025C RID: 604
		private readonly Action<MapIncidentOptionVM> _onFocused;

		// Token: 0x0400025D RID: 605
		private bool _isSelected;

		// Token: 0x0400025E RID: 606
		private bool _isFocused;

		// Token: 0x0400025F RID: 607
		private string _description;

		// Token: 0x04000260 RID: 608
		private string _hint;
	}
}
