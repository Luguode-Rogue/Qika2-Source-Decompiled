using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Inventory
{
	// Token: 0x0200013B RID: 315
	public class InventoryEquippedItemSlotWidget : InventoryItemButtonWidget
	{
		// Token: 0x06001067 RID: 4199 RVA: 0x0002CF9E File Offset: 0x0002B19E
		public InventoryEquippedItemSlotWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06001068 RID: 4200 RVA: 0x0002CFA8 File Offset: 0x0002B1A8
		protected override void OnUpdate(float dt)
		{
			base.OnUpdate(dt);
			if (base.ScreenWidget == null || this.Background == null)
			{
				return;
			}
			bool flag = base.ScreenWidget.TargetEquipmentIndex == this.TargetEquipmentIndex;
			bool flag2 = this.TargetEquipmentIndex == 0 && base.ScreenWidget.TargetEquipmentIndex >= 0 && base.ScreenWidget.TargetEquipmentIndex <= 3;
			if (flag || flag2)
			{
				this.Background.SetState("Selected");
				return;
			}
			this.Background.SetState("Default");
		}

		// Token: 0x06001069 RID: 4201 RVA: 0x0002D030 File Offset: 0x0002B230
		private void ImageIdentifierOnPropertyChanged(PropertyOwnerObject owner, string propertyName, object value)
		{
			if (propertyName == "ImageId")
			{
				base.IsHidden = string.IsNullOrEmpty((string)value);
			}
		}

		// Token: 0x170005C9 RID: 1481
		// (get) Token: 0x0600106A RID: 4202 RVA: 0x0002D050 File Offset: 0x0002B250
		// (set) Token: 0x0600106B RID: 4203 RVA: 0x0002D058 File Offset: 0x0002B258
		[Editor(false)]
		public ImageIdentifierWidget ImageIdentifier
		{
			get
			{
				return this._imageIdentifier;
			}
			set
			{
				if (this._imageIdentifier != value)
				{
					if (this._imageIdentifier != null)
					{
						this._imageIdentifier.PropertyChanged -= this.ImageIdentifierOnPropertyChanged;
					}
					this._imageIdentifier = value;
					if (this._imageIdentifier != null)
					{
						this._imageIdentifier.PropertyChanged += this.ImageIdentifierOnPropertyChanged;
					}
					base.OnPropertyChanged<ImageIdentifierWidget>(value, "ImageIdentifier");
				}
			}
		}

		// Token: 0x170005CA RID: 1482
		// (get) Token: 0x0600106C RID: 4204 RVA: 0x0002D0BF File Offset: 0x0002B2BF
		// (set) Token: 0x0600106D RID: 4205 RVA: 0x0002D0C7 File Offset: 0x0002B2C7
		[Editor(false)]
		public Widget Background
		{
			get
			{
				return this._background;
			}
			set
			{
				if (this._background != value)
				{
					this._background = value;
					this._background.AddState("Selected");
					base.OnPropertyChanged<Widget>(value, "Background");
				}
			}
		}

		// Token: 0x170005CB RID: 1483
		// (get) Token: 0x0600106E RID: 4206 RVA: 0x0002D0F5 File Offset: 0x0002B2F5
		// (set) Token: 0x0600106F RID: 4207 RVA: 0x0002D0FD File Offset: 0x0002B2FD
		[Editor(false)]
		public int TargetEquipmentIndex
		{
			get
			{
				return this._targetEquipmentIndex;
			}
			set
			{
				if (this._targetEquipmentIndex != value)
				{
					this._targetEquipmentIndex = value;
					base.OnPropertyChanged(value, "TargetEquipmentIndex");
				}
			}
		}

		// Token: 0x0400076B RID: 1899
		private ImageIdentifierWidget _imageIdentifier;

		// Token: 0x0400076C RID: 1900
		private Widget _background;

		// Token: 0x0400076D RID: 1901
		private int _targetEquipmentIndex;
	}
}
