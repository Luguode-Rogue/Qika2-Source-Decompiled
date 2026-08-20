using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Kingdom
{
	// Token: 0x02000130 RID: 304
	public class DecisionSupportStrengthListPanel : ListPanel
	{
		// Token: 0x1700059C RID: 1436
		// (get) Token: 0x06000FDC RID: 4060 RVA: 0x0002BD36 File Offset: 0x00029F36
		// (set) Token: 0x06000FDD RID: 4061 RVA: 0x0002BD3E File Offset: 0x00029F3E
		public bool IsAbstain { get; set; }

		// Token: 0x1700059D RID: 1437
		// (get) Token: 0x06000FDE RID: 4062 RVA: 0x0002BD47 File Offset: 0x00029F47
		// (set) Token: 0x06000FDF RID: 4063 RVA: 0x0002BD4F File Offset: 0x00029F4F
		public bool IsPlayerSupporter { get; set; }

		// Token: 0x1700059E RID: 1438
		// (get) Token: 0x06000FE0 RID: 4064 RVA: 0x0002BD58 File Offset: 0x00029F58
		// (set) Token: 0x06000FE1 RID: 4065 RVA: 0x0002BD60 File Offset: 0x00029F60
		public bool IsOptionSelected { get; set; }

		// Token: 0x1700059F RID: 1439
		// (get) Token: 0x06000FE2 RID: 4066 RVA: 0x0002BD69 File Offset: 0x00029F69
		// (set) Token: 0x06000FE3 RID: 4067 RVA: 0x0002BD71 File Offset: 0x00029F71
		public bool IsKingsOutcome { get; set; }

		// Token: 0x06000FE4 RID: 4068 RVA: 0x0002BD7A File Offset: 0x00029F7A
		public DecisionSupportStrengthListPanel(UIContext context) : base(context)
		{
		}

		// Token: 0x06000FE5 RID: 4069 RVA: 0x0002BD84 File Offset: 0x00029F84
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			switch (this.CurrentIndex)
			{
			case 2:
				this.StrengthButton0.IsSelected = true;
				this.StrengthButton1.IsSelected = false;
				this.StrengthButton2.IsSelected = false;
				break;
			case 3:
				this.StrengthButton0.IsSelected = false;
				this.StrengthButton1.IsSelected = true;
				this.StrengthButton2.IsSelected = false;
				break;
			case 4:
				this.StrengthButton0.IsSelected = false;
				this.StrengthButton1.IsSelected = false;
				this.StrengthButton2.IsSelected = true;
				break;
			}
			base.GamepadNavigationIndex = (this.IsOptionSelected ? -1 : 0);
		}

		// Token: 0x06000FE6 RID: 4070 RVA: 0x0002BE37 File Offset: 0x0002A037
		private void SetButtonsEnabled(bool isEnabled)
		{
			this.StrengthButton0.IsEnabled = isEnabled;
			this.StrengthButton1.IsEnabled = isEnabled;
			this.StrengthButton2.IsEnabled = isEnabled;
		}

		// Token: 0x170005A0 RID: 1440
		// (get) Token: 0x06000FE7 RID: 4071 RVA: 0x0002BE5D File Offset: 0x0002A05D
		// (set) Token: 0x06000FE8 RID: 4072 RVA: 0x0002BE65 File Offset: 0x0002A065
		[Editor(false)]
		public int CurrentIndex
		{
			get
			{
				return this._currentIndex;
			}
			set
			{
				if (this._currentIndex != value)
				{
					this._currentIndex = value;
					base.OnPropertyChanged(value, "CurrentIndex");
				}
			}
		}

		// Token: 0x170005A1 RID: 1441
		// (get) Token: 0x06000FE9 RID: 4073 RVA: 0x0002BE83 File Offset: 0x0002A083
		// (set) Token: 0x06000FEA RID: 4074 RVA: 0x0002BE8B File Offset: 0x0002A08B
		[Editor(false)]
		public ButtonWidget StrengthButton0
		{
			get
			{
				return this._strengthButton0;
			}
			set
			{
				if (this._strengthButton0 != value)
				{
					this._strengthButton0 = value;
					base.OnPropertyChanged<ButtonWidget>(value, "StrengthButton0");
				}
			}
		}

		// Token: 0x170005A2 RID: 1442
		// (get) Token: 0x06000FEB RID: 4075 RVA: 0x0002BEA9 File Offset: 0x0002A0A9
		// (set) Token: 0x06000FEC RID: 4076 RVA: 0x0002BEB1 File Offset: 0x0002A0B1
		[Editor(false)]
		public ButtonWidget StrengthButton1
		{
			get
			{
				return this._strengthButton1;
			}
			set
			{
				if (this._strengthButton1 != value)
				{
					this._strengthButton1 = value;
					base.OnPropertyChanged<ButtonWidget>(value, "StrengthButton1");
				}
			}
		}

		// Token: 0x170005A3 RID: 1443
		// (get) Token: 0x06000FED RID: 4077 RVA: 0x0002BECF File Offset: 0x0002A0CF
		// (set) Token: 0x06000FEE RID: 4078 RVA: 0x0002BED7 File Offset: 0x0002A0D7
		[Editor(false)]
		public ButtonWidget StrengthButton2
		{
			get
			{
				return this._strengthButton2;
			}
			set
			{
				if (this._strengthButton2 != value)
				{
					this._strengthButton2 = value;
					base.OnPropertyChanged<ButtonWidget>(value, "StrengthButton2");
				}
			}
		}

		// Token: 0x170005A4 RID: 1444
		// (get) Token: 0x06000FEF RID: 4079 RVA: 0x0002BEF5 File Offset: 0x0002A0F5
		// (set) Token: 0x06000FF0 RID: 4080 RVA: 0x0002BEFD File Offset: 0x0002A0FD
		[Editor(false)]
		public RichTextWidget StrengthButton0Text
		{
			get
			{
				return this._strengthButton0Text;
			}
			set
			{
				if (this._strengthButton0Text != value)
				{
					this._strengthButton0Text = value;
					base.OnPropertyChanged<RichTextWidget>(value, "StrengthButton0Text");
				}
			}
		}

		// Token: 0x170005A5 RID: 1445
		// (get) Token: 0x06000FF1 RID: 4081 RVA: 0x0002BF1B File Offset: 0x0002A11B
		// (set) Token: 0x06000FF2 RID: 4082 RVA: 0x0002BF23 File Offset: 0x0002A123
		[Editor(false)]
		public RichTextWidget StrengthButton1Text
		{
			get
			{
				return this._strengthButton1Text;
			}
			set
			{
				if (this._strengthButton1Text != value)
				{
					this._strengthButton1Text = value;
					base.OnPropertyChanged<RichTextWidget>(value, "StrengthButton1Text");
				}
			}
		}

		// Token: 0x170005A6 RID: 1446
		// (get) Token: 0x06000FF3 RID: 4083 RVA: 0x0002BF41 File Offset: 0x0002A141
		// (set) Token: 0x06000FF4 RID: 4084 RVA: 0x0002BF49 File Offset: 0x0002A149
		[Editor(false)]
		public RichTextWidget StrengthButton2Text
		{
			get
			{
				return this._strengthButton2Text;
			}
			set
			{
				if (this._strengthButton2Text != value)
				{
					this._strengthButton2Text = value;
					base.OnPropertyChanged<RichTextWidget>(value, "StrengthButton2Text");
				}
			}
		}

		// Token: 0x04000735 RID: 1845
		private ButtonWidget _strengthButton0;

		// Token: 0x04000736 RID: 1846
		private RichTextWidget _strengthButton0Text;

		// Token: 0x04000737 RID: 1847
		private ButtonWidget _strengthButton1;

		// Token: 0x04000738 RID: 1848
		private RichTextWidget _strengthButton1Text;

		// Token: 0x04000739 RID: 1849
		private ButtonWidget _strengthButton2;

		// Token: 0x0400073A RID: 1850
		private RichTextWidget _strengthButton2Text;

		// Token: 0x0400073B RID: 1851
		private int _currentIndex;
	}
}
