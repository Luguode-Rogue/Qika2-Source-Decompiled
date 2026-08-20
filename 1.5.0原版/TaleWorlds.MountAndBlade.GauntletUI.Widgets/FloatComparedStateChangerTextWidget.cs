using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets
{
	// Token: 0x0200001F RID: 31
	public class FloatComparedStateChangerTextWidget : TextWidget
	{
		// Token: 0x06000175 RID: 373 RVA: 0x000061B9 File Offset: 0x000043B9
		public FloatComparedStateChangerTextWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000176 RID: 374 RVA: 0x000061C4 File Offset: 0x000043C4
		private void UpdateState()
		{
			if (string.IsNullOrEmpty(this.TrueState) || string.IsNullOrEmpty(this.FalseState))
			{
				return;
			}
			bool flag = false;
			if (this.ComparisonType == FloatComparedStateChangerTextWidget.ComparisonTypes.Equals)
			{
				flag = (this.FirstValue == this.SecondValue);
			}
			else if (this.ComparisonType == FloatComparedStateChangerTextWidget.ComparisonTypes.NotEquals)
			{
				flag = (this.FirstValue != this.SecondValue);
			}
			else if (this.ComparisonType == FloatComparedStateChangerTextWidget.ComparisonTypes.LessThan)
			{
				flag = (this.FirstValue < this.SecondValue);
			}
			else if (this.ComparisonType == FloatComparedStateChangerTextWidget.ComparisonTypes.GreaterThan)
			{
				flag = (this.FirstValue > this.SecondValue);
			}
			else if (this.ComparisonType == FloatComparedStateChangerTextWidget.ComparisonTypes.GreaterThanOrEqual)
			{
				flag = (this.FirstValue >= this.SecondValue);
			}
			else if (this.ComparisonType == FloatComparedStateChangerTextWidget.ComparisonTypes.LessThanOrEqual)
			{
				flag = (this.FirstValue <= this.SecondValue);
			}
			this.SetState(flag ? this.TrueState : this.FalseState);
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x06000177 RID: 375 RVA: 0x000062AA File Offset: 0x000044AA
		// (set) Token: 0x06000178 RID: 376 RVA: 0x000062B2 File Offset: 0x000044B2
		public FloatComparedStateChangerTextWidget.ComparisonTypes ComparisonType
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

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x06000179 RID: 377 RVA: 0x000062CA File Offset: 0x000044CA
		// (set) Token: 0x0600017A RID: 378 RVA: 0x000062D2 File Offset: 0x000044D2
		public float FirstValue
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

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x0600017B RID: 379 RVA: 0x000062EA File Offset: 0x000044EA
		// (set) Token: 0x0600017C RID: 380 RVA: 0x000062F2 File Offset: 0x000044F2
		public float SecondValue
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

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x0600017D RID: 381 RVA: 0x0000630A File Offset: 0x0000450A
		// (set) Token: 0x0600017E RID: 382 RVA: 0x00006312 File Offset: 0x00004512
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

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x0600017F RID: 383 RVA: 0x0000632F File Offset: 0x0000452F
		// (set) Token: 0x06000180 RID: 384 RVA: 0x00006337 File Offset: 0x00004537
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

		// Token: 0x040000AC RID: 172
		private FloatComparedStateChangerTextWidget.ComparisonTypes _comparisonType;

		// Token: 0x040000AD RID: 173
		private float _firstValue;

		// Token: 0x040000AE RID: 174
		private float _secondValue;

		// Token: 0x040000AF RID: 175
		private string _trueState;

		// Token: 0x040000B0 RID: 176
		private string _falseState;

		// Token: 0x0200019A RID: 410
		public enum ComparisonTypes
		{
			// Token: 0x0400099A RID: 2458
			Equals,
			// Token: 0x0400099B RID: 2459
			NotEquals,
			// Token: 0x0400099C RID: 2460
			GreaterThan,
			// Token: 0x0400099D RID: 2461
			LessThan,
			// Token: 0x0400099E RID: 2462
			GreaterThanOrEqual,
			// Token: 0x0400099F RID: 2463
			LessThanOrEqual
		}
	}
}
