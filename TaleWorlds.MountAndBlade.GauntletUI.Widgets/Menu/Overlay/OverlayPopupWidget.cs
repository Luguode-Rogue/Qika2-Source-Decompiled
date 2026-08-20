using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Menu.Overlay
{
	// Token: 0x02000112 RID: 274
	public class OverlayPopupWidget : Widget
	{
		// Token: 0x06000E9D RID: 3741 RVA: 0x0002853B File Offset: 0x0002673B
		public OverlayPopupWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000E9E RID: 3742 RVA: 0x00028544 File Offset: 0x00026744
		public void SetCurrentCharacter(GameMenuPartyItemButtonWidget item)
		{
			this.NameTextWidget.Text = item.Name;
			this.DescriptionTextWidget.Text = item.Description;
			this.LocationTextWidget.Text = item.Location;
			this.PowerTextWidget.Text = item.Power;
			if (item.CurrentCharacterImageWidget != null)
			{
				this.CurrentCharacterImageWidget.ImageId = item.CurrentCharacterImageWidget.ImageId;
				this.CurrentCharacterImageWidget.TextureProviderName = item.CurrentCharacterImageWidget.TextureProviderName;
				this.CurrentCharacterImageWidget.AdditionalArgs = item.CurrentCharacterImageWidget.AdditionalArgs;
			}
			if (!base.ParentWidget.IsVisible)
			{
				this.OpenPopup();
			}
		}

		// Token: 0x06000E9F RID: 3743 RVA: 0x000285F2 File Offset: 0x000267F2
		private void OpenPopup()
		{
			base.ParentWidget.IsVisible = true;
			base.EventFired("OnOpen", Array.Empty<object>());
			this._isOpen = true;
		}

		// Token: 0x06000EA0 RID: 3744 RVA: 0x00028617 File Offset: 0x00026817
		private void ClosePopup()
		{
			base.ParentWidget.IsVisible = false;
			base.EventFired("OnClose", Array.Empty<object>());
			this._isOpen = false;
		}

		// Token: 0x06000EA1 RID: 3745 RVA: 0x0002863C File Offset: 0x0002683C
		public void OnCloseButtonClick(Widget widget)
		{
			this.ClosePopup();
		}

		// Token: 0x06000EA2 RID: 3746 RVA: 0x00028644 File Offset: 0x00026844
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (this._isOpen && !base.IsRecursivelyVisible())
			{
				this.ClosePopup();
			}
			else if (!this._isOpen && base.IsRecursivelyVisible())
			{
				this.OpenPopup();
			}
			if (!(base.EventManager.LatestMouseDownWidget is GameMenuPartyItemButtonWidget) && base.EventManager.LatestMouseDownWidget != this && base.EventManager.LatestMouseDownWidget != this._closeButton && base.ParentWidget.IsVisible && (!base.CheckIsMyChildRecursive(base.EventManager.LatestMouseDownWidget) || this.ActionButtonsList.CheckIsMyChildRecursive(base.EventManager.LatestMouseUpWidget)))
			{
				this.ClosePopup();
			}
		}

		// Token: 0x17000536 RID: 1334
		// (get) Token: 0x06000EA3 RID: 3747 RVA: 0x000286F7 File Offset: 0x000268F7
		// (set) Token: 0x06000EA4 RID: 3748 RVA: 0x000286FF File Offset: 0x000268FF
		[Editor(false)]
		public ImageIdentifierWidget CurrentCharacterImageWidget
		{
			get
			{
				return this._currentCharacterImageWidget;
			}
			set
			{
				if (this._currentCharacterImageWidget != value)
				{
					this._currentCharacterImageWidget = value;
					base.OnPropertyChanged<ImageIdentifierWidget>(value, "CurrentCharacterImageWidget");
				}
			}
		}

		// Token: 0x17000537 RID: 1335
		// (get) Token: 0x06000EA5 RID: 3749 RVA: 0x0002871D File Offset: 0x0002691D
		// (set) Token: 0x06000EA6 RID: 3750 RVA: 0x00028725 File Offset: 0x00026925
		[Editor(false)]
		public TextWidget LocationTextWidget
		{
			get
			{
				return this._locationTextWidget;
			}
			set
			{
				if (this._locationTextWidget != value)
				{
					this._locationTextWidget = value;
					base.OnPropertyChanged<TextWidget>(value, "LocationTextWidget");
				}
			}
		}

		// Token: 0x17000538 RID: 1336
		// (get) Token: 0x06000EA7 RID: 3751 RVA: 0x00028743 File Offset: 0x00026943
		// (set) Token: 0x06000EA8 RID: 3752 RVA: 0x0002874B File Offset: 0x0002694B
		[Editor(false)]
		public TextWidget NameTextWidget
		{
			get
			{
				return this._nameTextWidget;
			}
			set
			{
				if (this._nameTextWidget != value)
				{
					this._nameTextWidget = value;
					base.OnPropertyChanged<TextWidget>(value, "NameTextWidget");
				}
			}
		}

		// Token: 0x17000539 RID: 1337
		// (get) Token: 0x06000EA9 RID: 3753 RVA: 0x00028769 File Offset: 0x00026969
		// (set) Token: 0x06000EAA RID: 3754 RVA: 0x00028771 File Offset: 0x00026971
		[Editor(false)]
		public TextWidget PowerTextWidget
		{
			get
			{
				return this._powerTextWidget;
			}
			set
			{
				if (this._powerTextWidget != value)
				{
					this._powerTextWidget = value;
					base.OnPropertyChanged<TextWidget>(value, "PowerTextWidget");
				}
			}
		}

		// Token: 0x1700053A RID: 1338
		// (get) Token: 0x06000EAB RID: 3755 RVA: 0x0002878F File Offset: 0x0002698F
		// (set) Token: 0x06000EAC RID: 3756 RVA: 0x00028797 File Offset: 0x00026997
		[Editor(false)]
		public TextWidget DescriptionTextWidget
		{
			get
			{
				return this._descriptionTextWidget;
			}
			set
			{
				if (this._descriptionTextWidget != value)
				{
					this._descriptionTextWidget = value;
					base.OnPropertyChanged<TextWidget>(value, "DescriptionTextWidget");
				}
			}
		}

		// Token: 0x1700053B RID: 1339
		// (get) Token: 0x06000EAD RID: 3757 RVA: 0x000287B5 File Offset: 0x000269B5
		// (set) Token: 0x06000EAE RID: 3758 RVA: 0x000287BD File Offset: 0x000269BD
		[Editor(false)]
		public Widget RelationBackgroundWidget
		{
			get
			{
				return this._relationBackgroundWidget;
			}
			set
			{
				if (this._relationBackgroundWidget != value)
				{
					this._relationBackgroundWidget = value;
					base.OnPropertyChanged<Widget>(value, "RelationBackgroundWidget");
				}
			}
		}

		// Token: 0x1700053C RID: 1340
		// (get) Token: 0x06000EAF RID: 3759 RVA: 0x000287DB File Offset: 0x000269DB
		// (set) Token: 0x06000EB0 RID: 3760 RVA: 0x000287E3 File Offset: 0x000269E3
		[Editor(false)]
		public ListPanel ActionButtonsList
		{
			get
			{
				return this._actionButtonsList;
			}
			set
			{
				if (this._actionButtonsList != value)
				{
					this._actionButtonsList = value;
					base.OnPropertyChanged<ListPanel>(value, "ActionButtonsList");
				}
			}
		}

		// Token: 0x1700053D RID: 1341
		// (get) Token: 0x06000EB1 RID: 3761 RVA: 0x00028801 File Offset: 0x00026A01
		// (set) Token: 0x06000EB2 RID: 3762 RVA: 0x0002880C File Offset: 0x00026A0C
		[Editor(false)]
		public ButtonWidget CloseButton
		{
			get
			{
				return this._closeButton;
			}
			set
			{
				if (this._closeButton != value)
				{
					ButtonWidget closeButton = this._closeButton;
					if (closeButton != null)
					{
						closeButton.ClickEventHandlers.Remove(new Action<Widget>(this.OnCloseButtonClick));
					}
					this._closeButton = value;
					base.OnPropertyChanged<ButtonWidget>(value, "CloseButton");
					ButtonWidget closeButton2 = this._closeButton;
					if (closeButton2 == null)
					{
						return;
					}
					closeButton2.ClickEventHandlers.Add(new Action<Widget>(this.OnCloseButtonClick));
				}
			}
		}

		// Token: 0x040006A1 RID: 1697
		private bool _isOpen;

		// Token: 0x040006A2 RID: 1698
		private ImageIdentifierWidget _currentCharacterImageWidget;

		// Token: 0x040006A3 RID: 1699
		private TextWidget _locationTextWidget;

		// Token: 0x040006A4 RID: 1700
		private TextWidget _descriptionTextWidget;

		// Token: 0x040006A5 RID: 1701
		private TextWidget _powerTextWidget;

		// Token: 0x040006A6 RID: 1702
		private TextWidget _nameTextWidget;

		// Token: 0x040006A7 RID: 1703
		private Widget _relationBackgroundWidget;

		// Token: 0x040006A8 RID: 1704
		private ButtonWidget _closeButton;

		// Token: 0x040006A9 RID: 1705
		private ListPanel _actionButtonsList;
	}
}
