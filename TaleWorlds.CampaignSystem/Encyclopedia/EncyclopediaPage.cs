using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;

namespace TaleWorlds.CampaignSystem.Encyclopedia
{
	// Token: 0x02000180 RID: 384
	public abstract class EncyclopediaPage
	{
		// Token: 0x06001C00 RID: 7168
		protected abstract IEnumerable<EncyclopediaListItem> InitializeListItems();

		// Token: 0x06001C01 RID: 7169
		protected abstract IEnumerable<EncyclopediaFilterGroup> InitializeFilterItems();

		// Token: 0x06001C02 RID: 7170
		protected abstract IEnumerable<EncyclopediaSortController> InitializeSortControllers();

		// Token: 0x1700070D RID: 1805
		// (get) Token: 0x06001C03 RID: 7171 RVA: 0x00090AE6 File Offset: 0x0008ECE6
		// (set) Token: 0x06001C04 RID: 7172 RVA: 0x00090AEE File Offset: 0x0008ECEE
		public int HomePageOrderIndex { get; protected set; }

		// Token: 0x1700070E RID: 1806
		// (get) Token: 0x06001C05 RID: 7173 RVA: 0x00090AF7 File Offset: 0x0008ECF7
		public EncyclopediaPage Parent { get; }

		// Token: 0x06001C06 RID: 7174 RVA: 0x00090B00 File Offset: 0x0008ED00
		public EncyclopediaPage()
		{
			this._filters = this.InitializeFilterItems();
			this._items = this.InitializeListItems();
			this._sortControllers = new List<EncyclopediaSortController>
			{
				new EncyclopediaSortController(new TextObject("{=koX9okuG}None", null), new EncyclopediaListItemNameComparer())
			};
			((List<EncyclopediaSortController>)this._sortControllers).AddRange(this.InitializeSortControllers());
			foreach (object obj in base.GetType().GetCustomAttributesSafe(typeof(EncyclopediaModel), true))
			{
				if (obj is EncyclopediaModel)
				{
					this._identifierTypes = (obj as EncyclopediaModel).PageTargetTypes;
					break;
				}
			}
			this._identifiers = new Dictionary<Type, string>();
			foreach (Type type in this._identifierTypes)
			{
				if (Game.Current.ObjectManager.HasType(type))
				{
					this._identifiers.Add(type, Game.Current.ObjectManager.FindRegisteredClassPrefix(type));
				}
				else
				{
					string text = type.Name.ToString();
					if (text == "Clan")
					{
						text = "Faction";
					}
					this._identifiers.Add(type, text);
				}
			}
		}

		// Token: 0x06001C07 RID: 7175 RVA: 0x00090C35 File Offset: 0x0008EE35
		public virtual bool IsRelevant()
		{
			return true;
		}

		// Token: 0x06001C08 RID: 7176 RVA: 0x00090C38 File Offset: 0x0008EE38
		public bool HasIdentifierType(Type identifierType)
		{
			return this._identifierTypes.Contains(identifierType);
		}

		// Token: 0x06001C09 RID: 7177 RVA: 0x00090C46 File Offset: 0x0008EE46
		internal bool HasIdentifier(string identifier)
		{
			return this._identifiers.ContainsValue(identifier);
		}

		// Token: 0x06001C0A RID: 7178 RVA: 0x00090C54 File Offset: 0x0008EE54
		public string GetIdentifier(Type identifierType)
		{
			if (this._identifiers.ContainsKey(identifierType))
			{
				return this._identifiers[identifierType];
			}
			return "";
		}

		// Token: 0x06001C0B RID: 7179 RVA: 0x00090C76 File Offset: 0x0008EE76
		public string[] GetIdentifierNames()
		{
			return this._identifiers.Values.ToArray<string>();
		}

		// Token: 0x06001C0C RID: 7180 RVA: 0x00090C88 File Offset: 0x0008EE88
		public bool IsFiltered(object o)
		{
			using (IEnumerator<EncyclopediaFilterGroup> enumerator = this.GetFilterItems().GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (!enumerator.Current.Predicate(o))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06001C0D RID: 7181 RVA: 0x00090CE4 File Offset: 0x0008EEE4
		public virtual string GetViewFullyQualifiedName()
		{
			return "";
		}

		// Token: 0x06001C0E RID: 7182 RVA: 0x00090CEB File Offset: 0x0008EEEB
		public virtual string GetStringID()
		{
			return "";
		}

		// Token: 0x06001C0F RID: 7183 RVA: 0x00090CF2 File Offset: 0x0008EEF2
		public virtual TextObject GetName()
		{
			return TextObject.GetEmpty();
		}

		// Token: 0x06001C10 RID: 7184 RVA: 0x00090CF9 File Offset: 0x0008EEF9
		public virtual MBObjectBase GetObject(string typeName, string stringID)
		{
			return MBObjectManager.Instance.GetObject(typeName, stringID);
		}

		// Token: 0x06001C11 RID: 7185 RVA: 0x00090D07 File Offset: 0x0008EF07
		public virtual bool IsValidEncyclopediaItem(object o)
		{
			return false;
		}

		// Token: 0x06001C12 RID: 7186 RVA: 0x00090D0A File Offset: 0x0008EF0A
		public virtual TextObject GetDescriptionText()
		{
			return TextObject.GetEmpty();
		}

		// Token: 0x06001C13 RID: 7187 RVA: 0x00090D11 File Offset: 0x0008EF11
		public IEnumerable<EncyclopediaListItem> GetListItems()
		{
			return this._items;
		}

		// Token: 0x06001C14 RID: 7188 RVA: 0x00090D19 File Offset: 0x0008EF19
		public IEnumerable<EncyclopediaFilterGroup> GetFilterItems()
		{
			return this._filters;
		}

		// Token: 0x06001C15 RID: 7189 RVA: 0x00090D21 File Offset: 0x0008EF21
		public IEnumerable<EncyclopediaSortController> GetSortControllers()
		{
			return this._sortControllers;
		}

		// Token: 0x0400095B RID: 2395
		private readonly Type[] _identifierTypes;

		// Token: 0x0400095C RID: 2396
		private readonly Dictionary<Type, string> _identifiers;

		// Token: 0x0400095D RID: 2397
		private IEnumerable<EncyclopediaFilterGroup> _filters;

		// Token: 0x0400095E RID: 2398
		private IEnumerable<EncyclopediaListItem> _items;

		// Token: 0x0400095F RID: 2399
		private IEnumerable<EncyclopediaSortController> _sortControllers;
	}
}
