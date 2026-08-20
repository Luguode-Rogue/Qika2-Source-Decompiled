using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer.Lobby.Armory
{
	// Token: 0x020000B9 RID: 185
	public class MultiplayerLobbyArmoryCosmeticObtainPopupWidget : Widget
	{
		// Token: 0x060009C2 RID: 2498 RVA: 0x0001B875 File Offset: 0x00019A75
		public MultiplayerLobbyArmoryCosmeticObtainPopupWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x060009C3 RID: 2499 RVA: 0x0001B888 File Offset: 0x00019A88
		private void OnObtainStateChanged(int newState)
		{
			if (newState == 0)
			{
				this.ItemPreviewListPanel.IsVisible = true;
				this.ActionButtonWidget.IsEnabled = true;
				this.CancelButtonWidget.IsEnabled = true;
				this.ResultSuccessfulIconWidget.IsVisible = false;
				this.ResultFailedIconWidget.IsVisible = false;
				this.ResultTextWidget.IsVisible = false;
				this.LoadingAnimationWidget.IsVisible = false;
				return;
			}
			if (newState == 1)
			{
				this.LoadingAnimationWidget.IsVisible = true;
				this.CancelButtonWidget.IsEnabled = false;
				this.ActionButtonWidget.IsEnabled = false;
				this.ItemPreviewListPanel.IsVisible = false;
				this.ResultSuccessfulIconWidget.IsVisible = false;
				this.ResultFailedIconWidget.IsVisible = false;
				this.ResultTextWidget.IsVisible = false;
				return;
			}
			if (newState == 2 || newState == 3)
			{
				this.CancelButtonWidget.IsEnabled = true;
				this.ActionButtonWidget.IsEnabled = true;
				this.ResultTextWidget.IsVisible = true;
				if (newState == 2)
				{
					this.ResultSuccessfulIconWidget.IsVisible = true;
				}
				else
				{
					this.ResultFailedIconWidget.IsVisible = true;
				}
				this.ItemPreviewListPanel.IsVisible = false;
				this.LoadingAnimationWidget.IsVisible = false;
			}
		}

		// Token: 0x1700036A RID: 874
		// (get) Token: 0x060009C4 RID: 2500 RVA: 0x0001B9A8 File Offset: 0x00019BA8
		// (set) Token: 0x060009C5 RID: 2501 RVA: 0x0001B9B0 File Offset: 0x00019BB0
		[Editor(false)]
		public int ObtainState
		{
			get
			{
				return this._obtainState;
			}
			set
			{
				if (value != this._obtainState)
				{
					this._obtainState = value;
					base.OnPropertyChanged(value, "ObtainState");
					this.OnObtainStateChanged(value);
				}
			}
		}

		// Token: 0x1700036B RID: 875
		// (get) Token: 0x060009C6 RID: 2502 RVA: 0x0001B9D5 File Offset: 0x00019BD5
		// (set) Token: 0x060009C7 RID: 2503 RVA: 0x0001B9DD File Offset: 0x00019BDD
		[Editor(false)]
		public ButtonWidget CancelButtonWidget
		{
			get
			{
				return this._cancelButtonWidget;
			}
			set
			{
				if (value != this._cancelButtonWidget)
				{
					this._cancelButtonWidget = value;
					base.OnPropertyChanged<ButtonWidget>(value, "CancelButtonWidget");
				}
			}
		}

		// Token: 0x1700036C RID: 876
		// (get) Token: 0x060009C8 RID: 2504 RVA: 0x0001B9FB File Offset: 0x00019BFB
		// (set) Token: 0x060009C9 RID: 2505 RVA: 0x0001BA03 File Offset: 0x00019C03
		[Editor(false)]
		public ListPanel ItemPreviewListPanel
		{
			get
			{
				return this._itemPreviewListPanel;
			}
			set
			{
				if (value != this._itemPreviewListPanel)
				{
					this._itemPreviewListPanel = value;
					base.OnPropertyChanged<ListPanel>(value, "ItemPreviewListPanel");
				}
			}
		}

		// Token: 0x1700036D RID: 877
		// (get) Token: 0x060009CA RID: 2506 RVA: 0x0001BA21 File Offset: 0x00019C21
		// (set) Token: 0x060009CB RID: 2507 RVA: 0x0001BA29 File Offset: 0x00019C29
		[Editor(false)]
		public ButtonWidget ActionButtonWidget
		{
			get
			{
				return this._actionButtonWidget;
			}
			set
			{
				if (value != this._actionButtonWidget)
				{
					this._actionButtonWidget = value;
					base.OnPropertyChanged<ButtonWidget>(value, "ActionButtonWidget");
				}
			}
		}

		// Token: 0x1700036E RID: 878
		// (get) Token: 0x060009CC RID: 2508 RVA: 0x0001BA47 File Offset: 0x00019C47
		// (set) Token: 0x060009CD RID: 2509 RVA: 0x0001BA4F File Offset: 0x00019C4F
		[Editor(false)]
		public Widget ResultSuccessfulIconWidget
		{
			get
			{
				return this._resultSuccessfulIconWidget;
			}
			set
			{
				if (value != this._resultSuccessfulIconWidget)
				{
					this._resultSuccessfulIconWidget = value;
					base.OnPropertyChanged<Widget>(value, "ResultSuccessfulIconWidget");
				}
			}
		}

		// Token: 0x1700036F RID: 879
		// (get) Token: 0x060009CE RID: 2510 RVA: 0x0001BA6D File Offset: 0x00019C6D
		// (set) Token: 0x060009CF RID: 2511 RVA: 0x0001BA75 File Offset: 0x00019C75
		[Editor(false)]
		public Widget ResultFailedIconWidget
		{
			get
			{
				return this._resultFailedIconWidget;
			}
			set
			{
				if (value != this._resultFailedIconWidget)
				{
					this._resultFailedIconWidget = value;
					base.OnPropertyChanged<Widget>(value, "ResultFailedIconWidget");
				}
			}
		}

		// Token: 0x17000370 RID: 880
		// (get) Token: 0x060009D0 RID: 2512 RVA: 0x0001BA93 File Offset: 0x00019C93
		// (set) Token: 0x060009D1 RID: 2513 RVA: 0x0001BA9B File Offset: 0x00019C9B
		[Editor(false)]
		public TextWidget ResultTextWidget
		{
			get
			{
				return this._resultTextWidget;
			}
			set
			{
				if (value != this._resultTextWidget)
				{
					this._resultTextWidget = value;
					base.OnPropertyChanged<TextWidget>(value, "ResultTextWidget");
				}
			}
		}

		// Token: 0x17000371 RID: 881
		// (get) Token: 0x060009D2 RID: 2514 RVA: 0x0001BAB9 File Offset: 0x00019CB9
		// (set) Token: 0x060009D3 RID: 2515 RVA: 0x0001BAC1 File Offset: 0x00019CC1
		[Editor(false)]
		public Widget LoadingAnimationWidget
		{
			get
			{
				return this._loadingAnimationWidget;
			}
			set
			{
				if (value != this._loadingAnimationWidget)
				{
					this._loadingAnimationWidget = value;
					base.OnPropertyChanged<Widget>(value, "LoadingAnimationWidget");
				}
			}
		}

		// Token: 0x04000467 RID: 1127
		private int _obtainState = -1;

		// Token: 0x04000468 RID: 1128
		private ButtonWidget _cancelButtonWidget;

		// Token: 0x04000469 RID: 1129
		private ListPanel _itemPreviewListPanel;

		// Token: 0x0400046A RID: 1130
		private ButtonWidget _actionButtonWidget;

		// Token: 0x0400046B RID: 1131
		private Widget _resultSuccessfulIconWidget;

		// Token: 0x0400046C RID: 1132
		private Widget _resultFailedIconWidget;

		// Token: 0x0400046D RID: 1133
		private TextWidget _resultTextWidget;

		// Token: 0x0400046E RID: 1134
		private Widget _loadingAnimationWidget;
	}
}
