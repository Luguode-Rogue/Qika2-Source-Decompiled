using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Map.MapBar
{
	// Token: 0x0200012C RID: 300
	public class MapCurrentTimeVisualWidget : Widget
	{
		// Token: 0x06000FB6 RID: 4022 RVA: 0x0002B798 File Offset: 0x00029998
		public MapCurrentTimeVisualWidget(UIContext context) : base(context)
		{
			base.AddState("Disabled");
		}

		// Token: 0x06000FB7 RID: 4023 RVA: 0x0002B7AC File Offset: 0x000299AC
		protected override void OnUpdate(float dt)
		{
			base.OnUpdate(dt);
			if (base.IsDisabled)
			{
				this.SetState("Disabled");
				return;
			}
			this.SetState("Default");
			bool isSelected = false;
			bool isSelected2 = false;
			bool isSelected3 = false;
			switch (this.CurrentTimeState)
			{
			case 0:
			case 6:
				isSelected3 = true;
				break;
			case 1:
			case 3:
				isSelected = true;
				break;
			case 2:
			case 4:
			case 5:
				isSelected2 = true;
				break;
			}
			this.PlayButton.IsSelected = isSelected;
			this.FastForwardButton.IsSelected = isSelected2;
			this.PauseButton.IsSelected = isSelected3;
		}

		// Token: 0x17000591 RID: 1425
		// (get) Token: 0x06000FB8 RID: 4024 RVA: 0x0002B83E File Offset: 0x00029A3E
		// (set) Token: 0x06000FB9 RID: 4025 RVA: 0x0002B846 File Offset: 0x00029A46
		[Editor(false)]
		public int CurrentTimeState
		{
			get
			{
				return this._currenTimeState;
			}
			set
			{
				if (this._currenTimeState != value)
				{
					this._currenTimeState = value;
					base.OnPropertyChanged(value, "CurrentTimeState");
				}
			}
		}

		// Token: 0x17000592 RID: 1426
		// (get) Token: 0x06000FBA RID: 4026 RVA: 0x0002B864 File Offset: 0x00029A64
		// (set) Token: 0x06000FBB RID: 4027 RVA: 0x0002B86C File Offset: 0x00029A6C
		[Editor(false)]
		public ButtonWidget FastForwardButton
		{
			get
			{
				return this._fastForwardButton;
			}
			set
			{
				if (this._fastForwardButton != value)
				{
					this._fastForwardButton = value;
					base.OnPropertyChanged<ButtonWidget>(value, "FastForwardButton");
				}
			}
		}

		// Token: 0x17000593 RID: 1427
		// (get) Token: 0x06000FBC RID: 4028 RVA: 0x0002B88A File Offset: 0x00029A8A
		// (set) Token: 0x06000FBD RID: 4029 RVA: 0x0002B892 File Offset: 0x00029A92
		[Editor(false)]
		public ButtonWidget PlayButton
		{
			get
			{
				return this._playButton;
			}
			set
			{
				if (this._playButton != value)
				{
					this._playButton = value;
					base.OnPropertyChanged<ButtonWidget>(value, "PlayButton");
				}
			}
		}

		// Token: 0x17000594 RID: 1428
		// (get) Token: 0x06000FBE RID: 4030 RVA: 0x0002B8B0 File Offset: 0x00029AB0
		// (set) Token: 0x06000FBF RID: 4031 RVA: 0x0002B8B8 File Offset: 0x00029AB8
		[Editor(false)]
		public ButtonWidget PauseButton
		{
			get
			{
				return this._pauseButton;
			}
			set
			{
				if (this._pauseButton != value)
				{
					this._pauseButton = value;
					base.OnPropertyChanged<ButtonWidget>(value, "PauseButton");
				}
			}
		}

		// Token: 0x04000722 RID: 1826
		private int _currenTimeState;

		// Token: 0x04000723 RID: 1827
		private ButtonWidget _fastForwardButton;

		// Token: 0x04000724 RID: 1828
		private ButtonWidget _playButton;

		// Token: 0x04000725 RID: 1829
		private ButtonWidget _pauseButton;
	}
}
