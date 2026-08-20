using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.GameMenu
{
	// Token: 0x02000154 RID: 340
	public class SettlementMenuPartyCharacterListsButtonWidget : ButtonWidget
	{
		// Token: 0x17000670 RID: 1648
		// (get) Token: 0x0600122E RID: 4654 RVA: 0x0003264D File Offset: 0x0003084D
		// (set) Token: 0x0600122F RID: 4655 RVA: 0x00032655 File Offset: 0x00030855
		public Brush PartyListButtonBrush { get; set; }

		// Token: 0x17000671 RID: 1649
		// (get) Token: 0x06001230 RID: 4656 RVA: 0x0003265E File Offset: 0x0003085E
		// (set) Token: 0x06001231 RID: 4657 RVA: 0x00032666 File Offset: 0x00030866
		public Brush CharacterListButtonBrush { get; set; }

		// Token: 0x17000672 RID: 1650
		// (get) Token: 0x06001232 RID: 4658 RVA: 0x0003266F File Offset: 0x0003086F
		// (set) Token: 0x06001233 RID: 4659 RVA: 0x00032677 File Offset: 0x00030877
		public ContainerPageControlWidget CharactersList { get; set; }

		// Token: 0x17000673 RID: 1651
		// (get) Token: 0x06001234 RID: 4660 RVA: 0x00032680 File Offset: 0x00030880
		// (set) Token: 0x06001235 RID: 4661 RVA: 0x00032688 File Offset: 0x00030888
		public ContainerPageControlWidget PartiesList { get; set; }

		// Token: 0x17000674 RID: 1652
		// (get) Token: 0x06001236 RID: 4662 RVA: 0x00032691 File Offset: 0x00030891
		// (set) Token: 0x06001237 RID: 4663 RVA: 0x00032699 File Offset: 0x00030899
		public int MaxNumOfVisuals { get; set; } = 5;

		// Token: 0x06001238 RID: 4664 RVA: 0x000326A2 File Offset: 0x000308A2
		public SettlementMenuPartyCharacterListsButtonWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06001239 RID: 4665 RVA: 0x000326B4 File Offset: 0x000308B4
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			base.Brush = (this.ChildPartiesList.IsVisible ? this.PartyListButtonBrush : (this.ChildCharactersList.IsVisible ? this.CharacterListButtonBrush : null));
			if (!this._initialized)
			{
				if (this.CharactersList.IsVisible)
				{
					this.SetCharacterListVisible();
				}
				else if (this.PartiesList.IsVisible)
				{
					this.SetPartyListVisible();
				}
				this._initialized = true;
			}
		}

		// Token: 0x0600123A RID: 4666 RVA: 0x00032730 File Offset: 0x00030930
		protected override void HandleClick()
		{
			base.HandleClick();
			if (!this.PartiesList.IsVisible && this.CharactersList.IsVisible)
			{
				this.SetPartyListVisible();
				return;
			}
			if (this.PartiesList.IsVisible && !this.CharactersList.IsVisible)
			{
				this.SetCharacterListVisible();
			}
		}

		// Token: 0x0600123B RID: 4667 RVA: 0x00032784 File Offset: 0x00030984
		private void SetCharacterListVisible()
		{
			this.CharactersList.IsVisible = true;
			this.PartiesList.IsVisible = false;
			this.ChildPartiesList.IsVisible = true;
			this.ChildCharactersList.IsVisible = false;
		}

		// Token: 0x0600123C RID: 4668 RVA: 0x000327B6 File Offset: 0x000309B6
		private void SetPartyListVisible()
		{
			this.CharactersList.IsVisible = false;
			this.PartiesList.IsVisible = true;
			this.ChildPartiesList.IsVisible = false;
			this.ChildCharactersList.IsVisible = true;
		}

		// Token: 0x17000675 RID: 1653
		// (get) Token: 0x0600123D RID: 4669 RVA: 0x000327E8 File Offset: 0x000309E8
		// (set) Token: 0x0600123E RID: 4670 RVA: 0x000327F0 File Offset: 0x000309F0
		public ListPanel ChildCharactersList
		{
			get
			{
				return this._childCharactersList;
			}
			set
			{
				if (value != this._childCharactersList)
				{
					this._childCharactersList = value;
					this._childCharactersList.ItemAddEventHandlers.Add(new Action<Widget, Widget>(this.OnListItemAdded));
				}
			}
		}

		// Token: 0x17000676 RID: 1654
		// (get) Token: 0x0600123F RID: 4671 RVA: 0x0003281E File Offset: 0x00030A1E
		// (set) Token: 0x06001240 RID: 4672 RVA: 0x00032826 File Offset: 0x00030A26
		public ListPanel ChildPartiesList
		{
			get
			{
				return this._childPartiesList;
			}
			set
			{
				if (value != this._childPartiesList)
				{
					this._childPartiesList = value;
					this._childPartiesList.ItemAddEventHandlers.Add(new Action<Widget, Widget>(this.OnListItemAdded));
				}
			}
		}

		// Token: 0x06001241 RID: 4673 RVA: 0x00032854 File Offset: 0x00030A54
		private void OnListItemAdded(Widget parent, Widget child)
		{
			if (parent.ChildCount > this.MaxNumOfVisuals)
			{
				child.IsVisible = false;
			}
		}

		// Token: 0x0400084D RID: 2125
		private bool _initialized;

		// Token: 0x0400084E RID: 2126
		private ListPanel _childCharactersList;

		// Token: 0x0400084F RID: 2127
		private ListPanel _childPartiesList;
	}
}
