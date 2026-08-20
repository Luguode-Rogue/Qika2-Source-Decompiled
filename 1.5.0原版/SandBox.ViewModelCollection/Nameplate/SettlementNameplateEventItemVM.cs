using System;
using TaleWorlds.Library;

namespace SandBox.ViewModelCollection.Nameplate
{
	// Token: 0x0200001D RID: 29
	public class SettlementNameplateEventItemVM : ViewModel
	{
		// Token: 0x060002CF RID: 719 RVA: 0x0000C7B1 File Offset: 0x0000A9B1
		public SettlementNameplateEventItemVM(SettlementNameplateEventItemVM.SettlementEventType eventType)
		{
			this.EventType = eventType;
			this.Type = (int)eventType;
			this.AdditionalParameters = "";
		}

		// Token: 0x060002D0 RID: 720 RVA: 0x0000C7D2 File Offset: 0x0000A9D2
		public SettlementNameplateEventItemVM(string productionIconId = "")
		{
			this.EventType = SettlementNameplateEventItemVM.SettlementEventType.Production;
			this.Type = (int)this.EventType;
			this.AdditionalParameters = productionIconId;
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x060002D1 RID: 721 RVA: 0x0000C7F4 File Offset: 0x0000A9F4
		// (set) Token: 0x060002D2 RID: 722 RVA: 0x0000C7FC File Offset: 0x0000A9FC
		[DataSourceProperty]
		public int Type
		{
			get
			{
				return this._type;
			}
			set
			{
				if (value != this._type)
				{
					this._type = value;
					base.OnPropertyChangedWithValue(value, "Type");
				}
			}
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x060002D3 RID: 723 RVA: 0x0000C81A File Offset: 0x0000AA1A
		// (set) Token: 0x060002D4 RID: 724 RVA: 0x0000C822 File Offset: 0x0000AA22
		[DataSourceProperty]
		public string AdditionalParameters
		{
			get
			{
				return this._additionalParameters;
			}
			set
			{
				if (value != this._additionalParameters)
				{
					this._additionalParameters = value;
					base.OnPropertyChangedWithValue<string>(value, "AdditionalParameters");
				}
			}
		}

		// Token: 0x04000162 RID: 354
		public readonly SettlementNameplateEventItemVM.SettlementEventType EventType;

		// Token: 0x04000163 RID: 355
		private int _type;

		// Token: 0x04000164 RID: 356
		private string _additionalParameters;

		// Token: 0x0200008B RID: 139
		public enum SettlementEventType
		{
			// Token: 0x040003B0 RID: 944
			Tournament,
			// Token: 0x040003B1 RID: 945
			AvailableIssue,
			// Token: 0x040003B2 RID: 946
			ActiveQuest,
			// Token: 0x040003B3 RID: 947
			ActiveStoryQuest,
			// Token: 0x040003B4 RID: 948
			TrackedIssue,
			// Token: 0x040003B5 RID: 949
			TrackedStoryQuest,
			// Token: 0x040003B6 RID: 950
			Production
		}
	}
}
