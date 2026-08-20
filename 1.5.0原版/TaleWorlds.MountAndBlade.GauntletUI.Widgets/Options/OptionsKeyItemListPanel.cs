using System;
using System.Collections.Generic;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Options
{
	// Token: 0x02000078 RID: 120
	public class OptionsKeyItemListPanel : ListPanel
	{
		// Token: 0x06000692 RID: 1682 RVA: 0x000136A8 File Offset: 0x000118A8
		public OptionsKeyItemListPanel(UIContext context) : base(context)
		{
		}

		// Token: 0x06000693 RID: 1683 RVA: 0x000136B1 File Offset: 0x000118B1
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (!this._initialized)
			{
				this._screenWidget = this.FindScreenWidget(base.ParentWidget);
				this._initialized = true;
			}
			if (!this._eventsRegistered)
			{
				this.RegisterHoverEvents();
				this._eventsRegistered = true;
			}
		}

		// Token: 0x06000694 RID: 1684 RVA: 0x000136F0 File Offset: 0x000118F0
		protected override void OnHoverBegin()
		{
			base.OnHoverBegin();
			this.SetCurrentOption(false, false, -1);
		}

		// Token: 0x06000695 RID: 1685 RVA: 0x00013701 File Offset: 0x00011901
		protected override void OnHoverEnd()
		{
			base.OnHoverEnd();
			this.ResetCurrentOption();
		}

		// Token: 0x06000696 RID: 1686 RVA: 0x00013710 File Offset: 0x00011910
		private OptionsScreenWidget FindScreenWidget(Widget parent)
		{
			OptionsScreenWidget result;
			if ((result = (parent as OptionsScreenWidget)) != null)
			{
				return result;
			}
			if (parent == null)
			{
				return null;
			}
			return this.FindScreenWidget(parent.ParentWidget);
		}

		// Token: 0x06000697 RID: 1687 RVA: 0x0001373A File Offset: 0x0001193A
		private void SetCurrentOption(bool fromHoverOverDropdown, bool fromBooleanSelection, int hoverDropdownItemIndex = -1)
		{
			OptionsScreenWidget screenWidget = this._screenWidget;
			if (screenWidget == null)
			{
				return;
			}
			screenWidget.SetCurrentOption(this, null);
		}

		// Token: 0x06000698 RID: 1688 RVA: 0x0001374E File Offset: 0x0001194E
		private void ResetCurrentOption()
		{
			OptionsScreenWidget screenWidget = this._screenWidget;
			if (screenWidget == null)
			{
				return;
			}
			screenWidget.SetCurrentOption(null, null);
		}

		// Token: 0x06000699 RID: 1689 RVA: 0x00013764 File Offset: 0x00011964
		private void RegisterHoverEvents()
		{
			List<Widget> allChildrenRecursive = base.GetAllChildrenRecursive(null);
			for (int i = 0; i < allChildrenRecursive.Count; i++)
			{
				allChildrenRecursive[i].boolPropertyChanged += this.Child_PropertyChanged;
			}
		}

		// Token: 0x0600069A RID: 1690 RVA: 0x000137A2 File Offset: 0x000119A2
		private void Child_PropertyChanged(PropertyOwnerObject childWidget, string propertyName, bool propertyValue)
		{
			if (propertyName == "IsHovered")
			{
				if (propertyValue)
				{
					this.SetCurrentOption(false, false, -1);
					return;
				}
				this.ResetCurrentOption();
			}
		}

		// Token: 0x1700024E RID: 590
		// (get) Token: 0x0600069B RID: 1691 RVA: 0x000137C4 File Offset: 0x000119C4
		// (set) Token: 0x0600069C RID: 1692 RVA: 0x000137CC File Offset: 0x000119CC
		public string OptionTitle
		{
			get
			{
				return this._optionTitle;
			}
			set
			{
				if (this._optionTitle != value)
				{
					this._optionTitle = value;
				}
			}
		}

		// Token: 0x1700024F RID: 591
		// (get) Token: 0x0600069D RID: 1693 RVA: 0x000137E3 File Offset: 0x000119E3
		// (set) Token: 0x0600069E RID: 1694 RVA: 0x000137EB File Offset: 0x000119EB
		public string OptionDescription
		{
			get
			{
				return this._optionDescription;
			}
			set
			{
				if (this._optionDescription != value)
				{
					this._optionDescription = value;
				}
			}
		}

		// Token: 0x17000250 RID: 592
		// (get) Token: 0x0600069F RID: 1695 RVA: 0x00013802 File Offset: 0x00011A02
		// (set) Token: 0x060006A0 RID: 1696 RVA: 0x0001380A File Offset: 0x00011A0A
		public string OptionExtraInformation
		{
			get
			{
				return this._optionExtraInformation;
			}
			set
			{
				if (this._optionExtraInformation != value)
				{
					this._optionExtraInformation = value;
				}
			}
		}

		// Token: 0x040002CE RID: 718
		private OptionsScreenWidget _screenWidget;

		// Token: 0x040002CF RID: 719
		private bool _eventsRegistered;

		// Token: 0x040002D0 RID: 720
		private bool _initialized;

		// Token: 0x040002D1 RID: 721
		private string _optionDescription;

		// Token: 0x040002D2 RID: 722
		private string _optionTitle;

		// Token: 0x040002D3 RID: 723
		private string _optionExtraInformation;
	}
}
