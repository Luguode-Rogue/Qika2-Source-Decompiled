using System;
using TaleWorlds.CampaignSystem.AdvancedStartOptions;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace SandBox.AdvancedStartOptions
{
	// Token: 0x02000111 RID: 273
	public abstract class AdvancedStartOption
	{
		// Token: 0x1700012E RID: 302
		// (get) Token: 0x06000D8F RID: 3471 RVA: 0x0006216F File Offset: 0x0006036F
		public string StringId
		{
			get
			{
				return this._defaultValue.StringId;
			}
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x06000D90 RID: 3472 RVA: 0x0006217C File Offset: 0x0006037C
		public string CategoryId
		{
			get
			{
				return this._defaultValue.CategoryId;
			}
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x06000D91 RID: 3473 RVA: 0x00062189 File Offset: 0x00060389
		public AdvancedStartData Value
		{
			get
			{
				return this._value;
			}
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x06000D92 RID: 3474 RVA: 0x00062191 File Offset: 0x00060391
		public AdvancedStartData DefaultValue
		{
			get
			{
				return this._defaultValue;
			}
		}

		// Token: 0x06000D93 RID: 3475 RVA: 0x00062199 File Offset: 0x00060399
		public virtual bool HasValueChanged()
		{
			return !object.Equals(this._value.GetData(), this._defaultValue.GetData());
		}

		// Token: 0x06000D94 RID: 3476 RVA: 0x000621BC File Offset: 0x000603BC
		public void SetValue<T>(T data)
		{
			AdvancedStartData<T> advancedStartData;
			if ((advancedStartData = (this._value as AdvancedStartData<T>)) != null)
			{
				advancedStartData.Value = data;
				return;
			}
			Debug.FailedAssert("Wrong generic type", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\SandBox\\AdvancedStartOptions\\AdvancedStartOption.cs", "SetValue", 38);
		}

		// Token: 0x06000D95 RID: 3477 RVA: 0x000621F8 File Offset: 0x000603F8
		public T GetValue<T>()
		{
			AdvancedStartData<T> advancedStartData;
			if ((advancedStartData = (this._value as AdvancedStartData<T>)) != null)
			{
				return advancedStartData.Value;
			}
			Debug.FailedAssert("Wrong generic type", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\SandBox\\AdvancedStartOptions\\AdvancedStartOption.cs", "GetValue", 50);
			return default(T);
		}

		// Token: 0x06000D96 RID: 3478 RVA: 0x0006223C File Offset: 0x0006043C
		public T GetDefaultValue<T>()
		{
			AdvancedStartData<T> advancedStartData;
			if ((advancedStartData = (this._defaultValue as AdvancedStartData<T>)) != null)
			{
				return advancedStartData.Value;
			}
			Debug.FailedAssert("Wrong generic type", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\SandBox\\AdvancedStartOptions\\AdvancedStartOption.cs", "GetDefaultValue", 63);
			return default(T);
		}

		// Token: 0x06000D97 RID: 3479 RVA: 0x00062280 File Offset: 0x00060480
		internal TextObject GetItemName()
		{
			object data = this.Value.GetData();
			if (data == null)
			{
				return TextObject.GetEmpty();
			}
			string variation;
			if ((variation = (data as string)) != null)
			{
				return Module.CurrentModule.GlobalTextManager.FindText("str_campaign_starting_options_item_name", variation);
			}
			object obj;
			if ((obj = data) is bool)
			{
				return new TextObject(((bool)obj) ? "1" : "0", null);
			}
			return new TextObject(data.ToString(), null);
		}

		// Token: 0x06000D98 RID: 3480 RVA: 0x000622F5 File Offset: 0x000604F5
		protected AdvancedStartOption(AdvancedStartData defaultValue, AdvancedStartOption.AdvancedStartOptionCondition onCondition)
		{
			this._onCondition = onCondition;
			this._value = defaultValue.Clone();
			this._defaultValue = defaultValue;
		}

		// Token: 0x06000D99 RID: 3481 RVA: 0x00062317 File Offset: 0x00060517
		public bool GetIsHidden(AdvancedStartOptions options)
		{
			return this._onCondition != null && this._onCondition(options);
		}

		// Token: 0x040005C9 RID: 1481
		private const string ItemTextId = "str_campaign_starting_options_item_name";

		// Token: 0x040005CA RID: 1482
		private readonly AdvancedStartOption.AdvancedStartOptionCondition _onCondition;

		// Token: 0x040005CB RID: 1483
		private readonly AdvancedStartData _value;

		// Token: 0x040005CC RID: 1484
		private readonly AdvancedStartData _defaultValue;

		// Token: 0x0200023D RID: 573
		// (Invoke) Token: 0x06001484 RID: 5252
		public delegate bool AdvancedStartOptionCondition(AdvancedStartOptions options);
	}
}
