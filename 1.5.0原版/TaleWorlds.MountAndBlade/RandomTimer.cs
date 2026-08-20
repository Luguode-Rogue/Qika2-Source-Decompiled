using System;
using TaleWorlds.Core;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000389 RID: 905
	public class RandomTimer : Timer
	{
		// Token: 0x06003447 RID: 13383 RVA: 0x000D84BB File Offset: 0x000D66BB
		public RandomTimer(float gameTime, float durationMin, float durationMax) : base(gameTime, MBRandom.RandomFloatRanged(durationMin, durationMax), true)
		{
			this.durationMin = durationMin;
			this.durationMax = durationMax;
		}

		// Token: 0x06003448 RID: 13384 RVA: 0x000D84DC File Offset: 0x000D66DC
		public override bool Check(float gameTime)
		{
			bool result = false;
			bool flag;
			do
			{
				flag = base.Check(gameTime);
				if (flag)
				{
					this.RecomputeDuration();
					result = true;
				}
			}
			while (flag);
			return result;
		}

		// Token: 0x06003449 RID: 13385 RVA: 0x000D8502 File Offset: 0x000D6702
		public void ChangeDuration(float min, float max)
		{
			this.durationMin = min;
			this.durationMax = max;
			this.RecomputeDuration();
		}

		// Token: 0x0600344A RID: 13386 RVA: 0x000D8518 File Offset: 0x000D6718
		public void RecomputeDuration()
		{
			base.Duration = MBRandom.RandomFloatRanged(this.durationMin, this.durationMax);
		}

		// Token: 0x0400161A RID: 5658
		private float durationMin;

		// Token: 0x0400161B RID: 5659
		private float durationMax;
	}
}
