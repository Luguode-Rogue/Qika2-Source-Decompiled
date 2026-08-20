using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets
{
	// Token: 0x0200002A RID: 42
	public class IntComparedStateChangerTextWidget : TextWidget
	{
		// Token: 0x06000224 RID: 548 RVA: 0x00007D5F File Offset: 0x00005F5F
		public IntComparedStateChangerTextWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000225 RID: 549 RVA: 0x00007D68 File Offset: 0x00005F68
		private void UpdateState()
		{
			if (string.IsNullOrEmpty(this.TrueState) || string.IsNullOrEmpty(this.FalseState))
			{
				return;
			}
			bool flag = false;
			if (this.ComparisonType == IntComparedStateChangerTextWidget.ComparisonTypes.Equals)
			{
				flag = (this.FirstValue == this.SecondValue);
			}
			else if (this.ComparisonType == IntComparedStateChangerTextWidget.ComparisonTypes.NotEquals)
			{
				flag = (this.FirstValue != this.SecondValue);
			}
			else if (this.ComparisonType == IntComparedStateChangerTextWidget.ComparisonTypes.LessThan)
			{
				flag = (this.FirstValue < this.SecondValue);
			}
			else if (this.ComparisonType == IntComparedStateChangerTextWidget.ComparisonTypes.GreaterThan)
			{
				flag = (this.FirstValue > this.SecondValue);
			}
			else if (this.ComparisonType == IntComparedStateChangerTextWidget.ComparisonTypes.GreaterThanOrEqual)
			{
				flag = (this.FirstValue >= this.SecondValue);
			}
			else if (this.ComparisonType == IntComparedStateChangerTextWidget.ComparisonTypes.LessThanOrEqual)
			{
				flag = (this.FirstValue <= this.SecondValue);
			}
			this.SetState(flag ? this.TrueState : this.FalseState);
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x06000226 RID: 550 RVA: 0x00007E4E File Offset: 0x0000604E
		// (set) Token: 0x06000227 RID: 551 RVA: 0x00007E56 File Offset: 0x00006056
		public IntComparedStateChangerTextWidget.ComparisonTypes ComparisonType
		{
			get
			{
				return this._comparisonType;
			}
			set
			{
				if (value != this._comparisonType)
				{
					this._comparisonType = value;
					this.UpdateState();
				}
			}
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x06000228 RID: 552 RVA: 0x00007E6E File Offset: 0x0000606E
		// (set) Token: 0x06000229 RID: 553 RVA: 0x00007E76 File Offset: 0x00006076
		public int FirstValue
		{
			get
			{
				return this._firstValue;
			}
			set
			{
				if (value != this._firstValue)
				{
					this._firstValue = value;
					this.UpdateState();
				}
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x0600022A RID: 554 RVA: 0x00007E8E File Offset: 0x0000608E
		// (set) Token: 0x0600022B RID: 555 RVA: 0x00007E96 File Offset: 0x00006096
		public int SecondValue
		{
			get
			{
				return this._secondValue;
			}
			set
			{
				if (value != this._secondValue)
				{
					this._secondValue = value;
					this.UpdateState();
				}
			}
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x0600022C RID: 556 RVA: 0x00007EAE File Offset: 0x000060AE
		// (set) Token: 0x0600022D RID: 557 RVA: 0x00007EB6 File Offset: 0x000060B6
		public string TrueState
		{
			get
			{
				return this._trueState;
			}
			set
			{
				if (value != this._trueState)
				{
					this._trueState = value;
					this.UpdateState();
				}
			}
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x0600022E RID: 558 RVA: 0x00007ED3 File Offset: 0x000060D3
		// (set) Token: 0x0600022F RID: 559 RVA: 0x00007EDB File Offset: 0x000060DB
		public string FalseState
		{
			get
			{
				return this._falseState;
			}
			set
			{
				if (value != this._falseState)
				{
					this._falseState = value;
					this.UpdateState();
				}
			}
		}

		// Token: 0x04000103 RID: 259
		private IntComparedStateChangerTextWidget.ComparisonTypes _comparisonType;

		// Token: 0x04000104 RID: 260
		private int _firstValue;

		// Token: 0x04000105 RID: 261
		private int _secondValue;

		// Token: 0x04000106 RID: 262
		private string _trueState;

		// Token: 0x04000107 RID: 263
		private string _falseState;

		// Token: 0x0200019C RID: 412
		public enum ComparisonTypes
		{
			// Token: 0x040009A3 RID: 2467
			Equals,
			// Token: 0x040009A4 RID: 2468
			NotEquals,
			// Token: 0x040009A5 RID: 2469
			GreaterThan,
			// Token: 0x040009A6 RID: 2470
			LessThan,
			// Token: 0x040009A7 RID: 2471
			GreaterThanOrEqual,
			// Token: 0x040009A8 RID: 2472
			LessThanOrEqual
		}
	}
}
