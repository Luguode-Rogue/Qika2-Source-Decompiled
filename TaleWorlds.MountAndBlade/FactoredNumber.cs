using System;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000221 RID: 545
	public struct FactoredNumber
	{
		// Token: 0x17000651 RID: 1617
		// (get) Token: 0x06001FC3 RID: 8131 RVA: 0x0006E5CF File Offset: 0x0006C7CF
		public float ResultNumber
		{
			get
			{
				return MathF.Clamp(this.BaseNumber + this.BaseNumber * this._sumOfFactors, this.LimitMinValue, this.LimitMaxValue);
			}
		}

		// Token: 0x17000652 RID: 1618
		// (get) Token: 0x06001FC4 RID: 8132 RVA: 0x0006E5F6 File Offset: 0x0006C7F6
		// (set) Token: 0x06001FC5 RID: 8133 RVA: 0x0006E5FE File Offset: 0x0006C7FE
		public float BaseNumber { get; private set; }

		// Token: 0x17000653 RID: 1619
		// (get) Token: 0x06001FC6 RID: 8134 RVA: 0x0006E607 File Offset: 0x0006C807
		public float LimitMinValue
		{
			get
			{
				return this._limitMinValue;
			}
		}

		// Token: 0x17000654 RID: 1620
		// (get) Token: 0x06001FC7 RID: 8135 RVA: 0x0006E610 File Offset: 0x0006C810
		public float LimitMaxValue
		{
			get
			{
				return this._limitMaxValue;
			}
		}

		// Token: 0x06001FC8 RID: 8136 RVA: 0x0006E619 File Offset: 0x0006C819
		public FactoredNumber(float baseNumber = 0f)
		{
			this.BaseNumber = baseNumber;
			this._sumOfFactors = 0f;
			this._limitMinValue = float.MinValue;
			this._limitMaxValue = float.MaxValue;
		}

		// Token: 0x06001FC9 RID: 8137 RVA: 0x0006E643 File Offset: 0x0006C843
		public void Add(float value)
		{
			if (value.ApproximatelyEqualsTo(0f, 1E-05f))
			{
				return;
			}
			this.BaseNumber += value;
		}

		// Token: 0x06001FCA RID: 8138 RVA: 0x0006E666 File Offset: 0x0006C866
		public void AddFactor(float value)
		{
			if (value.ApproximatelyEqualsTo(0f, 1E-05f))
			{
				return;
			}
			this._sumOfFactors += value;
		}

		// Token: 0x06001FCB RID: 8139 RVA: 0x0006E689 File Offset: 0x0006C889
		public void LimitMin(float minValue)
		{
			this._limitMinValue = minValue;
		}

		// Token: 0x06001FCC RID: 8140 RVA: 0x0006E692 File Offset: 0x0006C892
		public void LimitMax(float maxValue)
		{
			this._limitMaxValue = maxValue;
		}

		// Token: 0x06001FCD RID: 8141 RVA: 0x0006E69B File Offset: 0x0006C89B
		public void Clamp(float minValue, float maxValue)
		{
			this.LimitMin(minValue);
			this.LimitMax(maxValue);
		}

		// Token: 0x04000AFC RID: 2812
		private float _limitMinValue;

		// Token: 0x04000AFD RID: 2813
		private float _limitMaxValue;

		// Token: 0x04000AFE RID: 2814
		private float _sumOfFactors;
	}
}
