using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.GauntletUI.ExtraWidgets;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Tutorial
{
	// Token: 0x0200004C RID: 76
	public class TutorialObjectiveItemWidget : Widget
	{
		// Token: 0x17000174 RID: 372
		// (get) Token: 0x0600042C RID: 1068 RVA: 0x0000D27E File Offset: 0x0000B47E
		// (set) Token: 0x0600042D RID: 1069 RVA: 0x0000D286 File Offset: 0x0000B486
		public InputKeyVisualWidget KeyPressWidget { get; set; }

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x0600042E RID: 1070 RVA: 0x0000D28F File Offset: 0x0000B48F
		// (set) Token: 0x0600042F RID: 1071 RVA: 0x0000D297 File Offset: 0x0000B497
		public TutorialObjectiveMouseParentWidget MouseMoveWidget { get; set; }

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x06000430 RID: 1072 RVA: 0x0000D2A0 File Offset: 0x0000B4A0
		// (set) Token: 0x06000431 RID: 1073 RVA: 0x0000D2A8 File Offset: 0x0000B4A8
		public TutorialObjectiveStickParentWidget StickMoveWidget { get; set; }

		// Token: 0x06000432 RID: 1074 RVA: 0x0000D2B1 File Offset: 0x0000B4B1
		public TutorialObjectiveItemWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000433 RID: 1075 RVA: 0x0000D2BC File Offset: 0x0000B4BC
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			this.KeyPressWidget.IsVisible = (this.InputType == 1);
			this.MouseMoveWidget.IsVisible = (this.InputType == 0);
			this.StickMoveWidget.IsVisible = (this.InputType == 2);
		}

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x06000434 RID: 1076 RVA: 0x0000D30C File Offset: 0x0000B50C
		// (set) Token: 0x06000435 RID: 1077 RVA: 0x0000D314 File Offset: 0x0000B514
		[Editor(false)]
		public int MovementType
		{
			get
			{
				return this._movementType;
			}
			set
			{
				if (value != this._movementType)
				{
					this._movementType = value;
					base.OnPropertyChanged(value, "MovementType");
				}
			}
		}

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x06000436 RID: 1078 RVA: 0x0000D332 File Offset: 0x0000B532
		// (set) Token: 0x06000437 RID: 1079 RVA: 0x0000D33A File Offset: 0x0000B53A
		[Editor(false)]
		public int InputType
		{
			get
			{
				return this._inputType;
			}
			set
			{
				if (value != this._inputType)
				{
					this._inputType = value;
					base.OnPropertyChanged(value, "InputType");
				}
			}
		}

		// Token: 0x040001C1 RID: 449
		private int _movementType;

		// Token: 0x040001C2 RID: 450
		private int _inputType;

		// Token: 0x020001A5 RID: 421
		public enum InputTypes
		{
			// Token: 0x040009C7 RID: 2503
			MouseAndClick,
			// Token: 0x040009C8 RID: 2504
			Key,
			// Token: 0x040009C9 RID: 2505
			ControllerStick
		}
	}
}
