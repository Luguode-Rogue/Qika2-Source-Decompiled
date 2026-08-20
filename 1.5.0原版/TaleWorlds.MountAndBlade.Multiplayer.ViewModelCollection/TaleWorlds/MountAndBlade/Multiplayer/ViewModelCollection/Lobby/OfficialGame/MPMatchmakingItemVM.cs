using System;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.Lobby.OfficialGame
{
	// Token: 0x02000042 RID: 66
	public class MPMatchmakingItemVM : ViewModel
	{
		// Token: 0x14000002 RID: 2
		// (add) Token: 0x06000647 RID: 1607 RVA: 0x00014728 File Offset: 0x00012928
		// (remove) Token: 0x06000648 RID: 1608 RVA: 0x00014760 File Offset: 0x00012960
		public event Action<MPMatchmakingItemVM, bool> OnSelectionChanged;

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x06000649 RID: 1609 RVA: 0x00014798 File Offset: 0x00012998
		// (remove) Token: 0x0600064A RID: 1610 RVA: 0x000147D0 File Offset: 0x000129D0
		public event Action<MPMatchmakingItemVM> OnSetFocusItem;

		// Token: 0x14000004 RID: 4
		// (add) Token: 0x0600064B RID: 1611 RVA: 0x00014808 File Offset: 0x00012A08
		// (remove) Token: 0x0600064C RID: 1612 RVA: 0x00014840 File Offset: 0x00012A40
		public event Action OnRemoveFocus;

		// Token: 0x0600064D RID: 1613 RVA: 0x00014875 File Offset: 0x00012A75
		public MPMatchmakingItemVM(MultiplayerGameType type)
		{
			this.Type = type.ToString();
			this.IsAvailable = true;
			this.IsSelected = this.IsAvailable;
			this.RefreshValues();
		}

		// Token: 0x0600064E RID: 1614 RVA: 0x000148A9 File Offset: 0x00012AA9
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.Name = GameTexts.FindText("str_multiplayer_official_game_type_name", this.Type).ToString();
		}

		// Token: 0x0600064F RID: 1615 RVA: 0x000148CC File Offset: 0x00012ACC
		private void ExecuteSetFocusItem()
		{
			Action<MPMatchmakingItemVM> onSetFocusItem = this.OnSetFocusItem;
			if (onSetFocusItem == null)
			{
				return;
			}
			onSetFocusItem(this);
		}

		// Token: 0x06000650 RID: 1616 RVA: 0x000148DF File Offset: 0x00012ADF
		private void ExecuteRemoveFocus()
		{
			Action onRemoveFocus = this.OnRemoveFocus;
			if (onRemoveFocus == null)
			{
				return;
			}
			onRemoveFocus();
		}

		// Token: 0x17000210 RID: 528
		// (get) Token: 0x06000651 RID: 1617 RVA: 0x000148F1 File Offset: 0x00012AF1
		// (set) Token: 0x06000652 RID: 1618 RVA: 0x000148F9 File Offset: 0x00012AF9
		[DataSourceProperty]
		public string Name
		{
			get
			{
				return this._name;
			}
			set
			{
				if (value != this._name)
				{
					this._name = value;
					base.OnPropertyChangedWithValue<string>(value, "Name");
				}
			}
		}

		// Token: 0x17000211 RID: 529
		// (get) Token: 0x06000653 RID: 1619 RVA: 0x0001491C File Offset: 0x00012B1C
		// (set) Token: 0x06000654 RID: 1620 RVA: 0x00014924 File Offset: 0x00012B24
		[DataSourceProperty]
		public string Type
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
					base.OnPropertyChangedWithValue<string>(value, "Type");
				}
			}
		}

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x06000655 RID: 1621 RVA: 0x00014947 File Offset: 0x00012B47
		// (set) Token: 0x06000656 RID: 1622 RVA: 0x0001494F File Offset: 0x00012B4F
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
					Action<MPMatchmakingItemVM, bool> onSelectionChanged = this.OnSelectionChanged;
					if (onSelectionChanged == null)
					{
						return;
					}
					onSelectionChanged(this, this._isSelected);
				}
			}
		}

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x06000657 RID: 1623 RVA: 0x00014984 File Offset: 0x00012B84
		// (set) Token: 0x06000658 RID: 1624 RVA: 0x0001498C File Offset: 0x00012B8C
		[DataSourceProperty]
		public bool IsAvailable
		{
			get
			{
				return this._isAvailable;
			}
			set
			{
				if (value != this._isAvailable)
				{
					this._isAvailable = value;
					base.OnPropertyChangedWithValue(value, "IsAvailable");
				}
			}
		}

		// Token: 0x040002F9 RID: 761
		private string _name;

		// Token: 0x040002FA RID: 762
		private string _type;

		// Token: 0x040002FB RID: 763
		private bool _isSelected;

		// Token: 0x040002FC RID: 764
		private bool _isAvailable;
	}
}
