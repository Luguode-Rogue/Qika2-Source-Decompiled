using System;
using TaleWorlds.Core.ViewModelCollection.ImageIdentifiers;
using TaleWorlds.Library;

namespace SandBox.ViewModelCollection.Nameplate.NameplateNotifications
{
	// Token: 0x02000022 RID: 34
	public class SettlementNotificationItemBaseVM : ViewModel
	{
		// Token: 0x17000108 RID: 264
		// (get) Token: 0x0600034E RID: 846 RVA: 0x0000E68A File Offset: 0x0000C88A
		// (set) Token: 0x0600034F RID: 847 RVA: 0x0000E692 File Offset: 0x0000C892
		public int CreatedTick { get; set; }

		// Token: 0x06000350 RID: 848 RVA: 0x0000E69B File Offset: 0x0000C89B
		public SettlementNotificationItemBaseVM(Action<SettlementNotificationItemBaseVM> onRemove, int createdTick)
		{
			this._onRemove = onRemove;
			this.RelationType = 0;
			this.CreatedTick = createdTick;
		}

		// Token: 0x06000351 RID: 849 RVA: 0x0000E6B8 File Offset: 0x0000C8B8
		public void ExecuteRemove()
		{
			this._onRemove(this);
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x06000352 RID: 850 RVA: 0x0000E6C6 File Offset: 0x0000C8C6
		// (set) Token: 0x06000353 RID: 851 RVA: 0x0000E6CE File Offset: 0x0000C8CE
		public string CharacterName
		{
			get
			{
				return this._characterName;
			}
			set
			{
				if (value != this._characterName)
				{
					this._characterName = value;
					base.OnPropertyChangedWithValue<string>(value, "CharacterName");
				}
			}
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x06000354 RID: 852 RVA: 0x0000E6F1 File Offset: 0x0000C8F1
		// (set) Token: 0x06000355 RID: 853 RVA: 0x0000E6F9 File Offset: 0x0000C8F9
		public int RelationType
		{
			get
			{
				return this._relationType;
			}
			set
			{
				if (value != this._relationType)
				{
					this._relationType = value;
					base.OnPropertyChangedWithValue(value, "RelationType");
				}
			}
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x06000356 RID: 854 RVA: 0x0000E717 File Offset: 0x0000C917
		// (set) Token: 0x06000357 RID: 855 RVA: 0x0000E71F File Offset: 0x0000C91F
		public string Text
		{
			get
			{
				return this._text;
			}
			set
			{
				if (value != this._text)
				{
					this._text = value;
					base.OnPropertyChangedWithValue<string>(value, "Text");
				}
			}
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x06000358 RID: 856 RVA: 0x0000E742 File Offset: 0x0000C942
		// (set) Token: 0x06000359 RID: 857 RVA: 0x0000E74A File Offset: 0x0000C94A
		public CharacterImageIdentifierVM CharacterVisual
		{
			get
			{
				return this._characterVisual;
			}
			set
			{
				if (value != this._characterVisual)
				{
					this._characterVisual = value;
					base.OnPropertyChangedWithValue<CharacterImageIdentifierVM>(value, "CharacterVisual");
				}
			}
		}

		// Token: 0x040001B1 RID: 433
		private readonly Action<SettlementNotificationItemBaseVM> _onRemove;

		// Token: 0x040001B3 RID: 435
		private CharacterImageIdentifierVM _characterVisual;

		// Token: 0x040001B4 RID: 436
		private string _text;

		// Token: 0x040001B5 RID: 437
		private string _characterName;

		// Token: 0x040001B6 RID: 438
		private int _relationType;
	}
}
