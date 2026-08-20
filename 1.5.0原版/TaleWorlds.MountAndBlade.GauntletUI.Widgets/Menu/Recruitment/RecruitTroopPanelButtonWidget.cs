using System;
using System.Numerics;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Menu.Recruitment
{
	// Token: 0x0200010E RID: 270
	public class RecruitTroopPanelButtonWidget : ButtonWidget
	{
		// Token: 0x06000E5C RID: 3676 RVA: 0x00027B76 File Offset: 0x00025D76
		public RecruitTroopPanelButtonWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000E5D RID: 3677 RVA: 0x00027B80 File Offset: 0x00025D80
		protected override void OnUpdate(float dt)
		{
			base.OnUpdate(dt);
			if (this.IsTroopEmpty)
			{
				if (this.PlayerHasEnoughRelation)
				{
					this.SetState("EmptyEnoughRelation");
				}
				else
				{
					this.SetState("EmptyNoRelation");
				}
			}
			else if (this.CanBeRecruited)
			{
				this.SetState("Available");
			}
			else
			{
				this.SetState("Unavailable");
			}
			if (!this.PlayerHasEnoughRelation && !this.IsTroopEmpty && this.CharacterImageWidget != null)
			{
				this.CharacterImageWidget.Brush.ValueFactor = -50f;
				this.CharacterImageWidget.Brush.SaturationFactor = -100f;
			}
			if (this.CharacterImageWidget != null)
			{
				this.CharacterImageWidget.IsHidden = this.IsTroopEmpty;
			}
			this.RemoveFromCartButton.SetState(((base.IsHovered || base.IsPressed || base.IsSelected) && ((!this.IsTroopEmpty && this.PlayerHasEnoughRelation) || this.IsInCart)) ? "Hovered" : "Default");
		}

		// Token: 0x06000E5E RID: 3678 RVA: 0x00027C80 File Offset: 0x00025E80
		private bool IsMouseOverWidget()
		{
			Vector2 globalPosition = base.GlobalPosition;
			return this.IsBetween(base.EventManager.MousePosition.X, globalPosition.X, globalPosition.X + base.Size.X) && this.IsBetween(base.EventManager.MousePosition.Y, globalPosition.Y, globalPosition.Y + base.Size.Y);
		}

		// Token: 0x06000E5F RID: 3679 RVA: 0x00027CF4 File Offset: 0x00025EF4
		private bool IsBetween(float number, float min, float max)
		{
			return number >= min && number <= max;
		}

		// Token: 0x1700051D RID: 1309
		// (get) Token: 0x06000E60 RID: 3680 RVA: 0x00027D03 File Offset: 0x00025F03
		// (set) Token: 0x06000E61 RID: 3681 RVA: 0x00027D0B File Offset: 0x00025F0B
		[Editor(false)]
		public bool CanBeRecruited
		{
			get
			{
				return this._canBeRecruited;
			}
			set
			{
				if (this._canBeRecruited != value)
				{
					this._canBeRecruited = value;
					base.OnPropertyChanged(value, "CanBeRecruited");
				}
			}
		}

		// Token: 0x1700051E RID: 1310
		// (get) Token: 0x06000E62 RID: 3682 RVA: 0x00027D29 File Offset: 0x00025F29
		// (set) Token: 0x06000E63 RID: 3683 RVA: 0x00027D31 File Offset: 0x00025F31
		[Editor(false)]
		public bool IsInCart
		{
			get
			{
				return this._isInCart;
			}
			set
			{
				if (this._isInCart != value)
				{
					this._isInCart = value;
					base.OnPropertyChanged(value, "IsInCart");
				}
			}
		}

		// Token: 0x1700051F RID: 1311
		// (get) Token: 0x06000E64 RID: 3684 RVA: 0x00027D4F File Offset: 0x00025F4F
		// (set) Token: 0x06000E65 RID: 3685 RVA: 0x00027D57 File Offset: 0x00025F57
		[Editor(false)]
		public ButtonWidget RemoveFromCartButton
		{
			get
			{
				return this._removeFromCartButton;
			}
			set
			{
				if (this._removeFromCartButton != value)
				{
					this._removeFromCartButton = value;
					base.OnPropertyChanged<ButtonWidget>(value, "RemoveFromCartButton");
				}
			}
		}

		// Token: 0x17000520 RID: 1312
		// (get) Token: 0x06000E66 RID: 3686 RVA: 0x00027D75 File Offset: 0x00025F75
		// (set) Token: 0x06000E67 RID: 3687 RVA: 0x00027D7D File Offset: 0x00025F7D
		[Editor(false)]
		public ImageIdentifierWidget CharacterImageWidget
		{
			get
			{
				return this._characterImageWidget;
			}
			set
			{
				if (this._characterImageWidget != value)
				{
					this._characterImageWidget = value;
					base.OnPropertyChanged<ImageIdentifierWidget>(value, "CharacterImageWidget");
				}
			}
		}

		// Token: 0x17000521 RID: 1313
		// (get) Token: 0x06000E68 RID: 3688 RVA: 0x00027D9B File Offset: 0x00025F9B
		// (set) Token: 0x06000E69 RID: 3689 RVA: 0x00027DA3 File Offset: 0x00025FA3
		[Editor(false)]
		public bool IsTroopEmpty
		{
			get
			{
				return this._isTroopEmpty;
			}
			set
			{
				if (this._isTroopEmpty != value)
				{
					this._isTroopEmpty = value;
					base.OnPropertyChanged(value, "IsTroopEmpty");
				}
			}
		}

		// Token: 0x17000522 RID: 1314
		// (get) Token: 0x06000E6A RID: 3690 RVA: 0x00027DC1 File Offset: 0x00025FC1
		// (set) Token: 0x06000E6B RID: 3691 RVA: 0x00027DC9 File Offset: 0x00025FC9
		[Editor(false)]
		public bool PlayerHasEnoughRelation
		{
			get
			{
				return this._playerHasEnoughRelation;
			}
			set
			{
				if (this._playerHasEnoughRelation != value)
				{
					this._playerHasEnoughRelation = value;
					base.OnPropertyChanged(value, "PlayerHasEnoughRelation");
				}
			}
		}

		// Token: 0x04000682 RID: 1666
		private bool _canBeRecruited;

		// Token: 0x04000683 RID: 1667
		private bool _isInCart;

		// Token: 0x04000684 RID: 1668
		private bool _playerHasEnoughRelation;

		// Token: 0x04000685 RID: 1669
		private bool _isTroopEmpty;

		// Token: 0x04000686 RID: 1670
		private ButtonWidget _removeFromCartButton;

		// Token: 0x04000687 RID: 1671
		private ImageIdentifierWidget _characterImageWidget;
	}
}
