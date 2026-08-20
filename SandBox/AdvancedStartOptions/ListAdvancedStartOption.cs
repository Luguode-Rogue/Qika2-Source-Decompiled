using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TaleWorlds.CampaignSystem.AdvancedStartOptions;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace SandBox.AdvancedStartOptions
{
	// Token: 0x02000117 RID: 279
	public class ListAdvancedStartOption : AdvancedStartOption
	{
		// Token: 0x06000DB1 RID: 3505 RVA: 0x00062968 File Offset: 0x00060B68
		public ListAdvancedStartOption(string stringId, string categoryId, [TupleElementNames(new string[]
		{
			"Identifier",
			"Condition"
		})] IReadOnlyList<ValueTuple<string, ListAdvancedStartOption.ListItemCondition>> items, AdvancedStartOption.AdvancedStartOptionCondition onCondition, string defaultValue = "") : base(new AdvancedStartData<string>(stringId, categoryId, defaultValue), onCondition)
		{
			this._items = new List<ValueTuple<string, ListAdvancedStartOption.ListItemCondition>>(items);
			for (int i = 0; i < this._items.Count; i++)
			{
			}
		}

		// Token: 0x06000DB2 RID: 3506 RVA: 0x000629A8 File Offset: 0x00060BA8
		[return: TupleElementNames(new string[]
		{
			"Identifier",
			"Condition"
		})]
		public IReadOnlyList<ValueTuple<string, ListAdvancedStartOption.ListItemCondition>> GetItems()
		{
			return this._items;
		}

		// Token: 0x06000DB3 RID: 3507 RVA: 0x000629B0 File Offset: 0x00060BB0
		public void AddItem([TupleElementNames(new string[]
		{
			"Identifier",
			"Condition"
		})] ValueTuple<string, ListAdvancedStartOption.ListItemCondition> item)
		{
			for (int i = 0; i < this._items.Count; i++)
			{
				if (this._items[i].Item1 == item.Item1)
				{
					Debug.Print("Overriding start option item id: " + item.Item1, 0, Debug.DebugColor.White, 17592186044416UL);
					this._items[i] = item;
					return;
				}
			}
			this._items.Add(item);
		}

		// Token: 0x06000DB4 RID: 3508 RVA: 0x00062A2C File Offset: 0x00060C2C
		private bool TryGetItem(string identifier, [TupleElementNames(new string[]
		{
			"Identifier",
			"Condition"
		})] out ValueTuple<string, ListAdvancedStartOption.ListItemCondition> item)
		{
			if (this._items == null)
			{
				item = default(ValueTuple<string, ListAdvancedStartOption.ListItemCondition>);
				return false;
			}
			for (int i = 0; i < this._items.Count; i++)
			{
				if (this._items[i].Item1 == identifier)
				{
					item = this._items[i];
					return true;
				}
			}
			item = default(ValueTuple<string, ListAdvancedStartOption.ListItemCondition>);
			return false;
		}

		// Token: 0x06000DB5 RID: 3509 RVA: 0x00062A95 File Offset: 0x00060C95
		internal TextObject GetListItemName(string identifier)
		{
			return Module.CurrentModule.GlobalTextManager.FindText("str_campaign_starting_options_item_name", identifier);
		}

		// Token: 0x06000DB6 RID: 3510 RVA: 0x00062AAC File Offset: 0x00060CAC
		internal TextObject GetListItemDescription(string identifier)
		{
			TextObject result;
			if (Module.CurrentModule.GlobalTextManager.TryGetText("str_campaign_starting_options_item_description", identifier, out result))
			{
				return result;
			}
			return TextObject.GetEmpty();
		}

		// Token: 0x06000DB7 RID: 3511 RVA: 0x00062ADC File Offset: 0x00060CDC
		public bool GetItemCondition(string identifier, AdvancedStartOptions options, out TextObject disabledText)
		{
			bool result = false;
			disabledText = null;
			ValueTuple<string, ListAdvancedStartOption.ListItemCondition> valueTuple;
			if (this.TryGetItem(identifier, out valueTuple) && valueTuple.Item2 != null)
			{
				result = valueTuple.Item2(options, out disabledText);
			}
			return result;
		}

		// Token: 0x06000DB8 RID: 3512 RVA: 0x00062B10 File Offset: 0x00060D10
		public bool RemoveItem(string identifier)
		{
			for (int i = 0; i < this._items.Count; i++)
			{
				if (this._items[i].Item1 == identifier)
				{
					this._items.RemoveAt(i);
					return true;
				}
			}
			return false;
		}

		// Token: 0x040005D3 RID: 1491
		[TupleElementNames(new string[]
		{
			"Identifier",
			"Condition"
		})]
		private readonly List<ValueTuple<string, ListAdvancedStartOption.ListItemCondition>> _items;

		// Token: 0x0200023F RID: 575
		// (Invoke) Token: 0x0600148C RID: 5260
		public delegate bool ListItemCondition(AdvancedStartOptions options, out TextObject disabledText);
	}
}
