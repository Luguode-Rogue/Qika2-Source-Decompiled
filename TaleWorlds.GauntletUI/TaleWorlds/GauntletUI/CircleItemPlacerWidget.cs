using System;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;

namespace TaleWorlds.GauntletUI
{
	// Token: 0x0200001D RID: 29
	public class CircleItemPlacerWidget : Widget
	{
		// Token: 0x170000AB RID: 171
		// (get) Token: 0x0600023D RID: 573 RVA: 0x0000BD7A File Offset: 0x00009F7A
		// (set) Token: 0x0600023E RID: 574 RVA: 0x0000BD82 File Offset: 0x00009F82
		public float DistanceFromCenterModifier { get; set; } = 300f;

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x0600023F RID: 575 RVA: 0x0000BD8B File Offset: 0x00009F8B
		// (set) Token: 0x06000240 RID: 576 RVA: 0x0000BD93 File Offset: 0x00009F93
		public Widget DirectionWidget { get; set; }

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x06000241 RID: 577 RVA: 0x0000BD9C File Offset: 0x00009F9C
		// (set) Token: 0x06000242 RID: 578 RVA: 0x0000BDA4 File Offset: 0x00009FA4
		public float DirectionWidgetDistanceMultiplier { get; set; } = 0.5f;

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x06000243 RID: 579 RVA: 0x0000BDAD File Offset: 0x00009FAD
		// (set) Token: 0x06000244 RID: 580 RVA: 0x0000BDB5 File Offset: 0x00009FB5
		public bool ActivateOnlyWithController { get; set; }

		// Token: 0x06000245 RID: 581 RVA: 0x0000BDBE File Offset: 0x00009FBE
		public CircleItemPlacerWidget(UIContext context) : base(context)
		{
			this._centerDistanceAnimationTimer = -1f;
			this._centerDistanceAnimationDuration = -1f;
		}

		// Token: 0x06000246 RID: 582 RVA: 0x0000BDF3 File Offset: 0x00009FF3
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (base.IsRecursivelyVisible())
			{
				this.UpdateItemPlacement();
				this.AnimateDistanceFromCenter(dt);
			}
		}

		// Token: 0x06000247 RID: 583 RVA: 0x0000BE14 File Offset: 0x0000A014
		private void AnimateDistanceFromCenter(float dt)
		{
			if (this._centerDistanceAnimationTimer == -1f || this._centerDistanceAnimationDuration == -1f || this._centerDistanceAnimationTarget == -1f)
			{
				return;
			}
			if (this._centerDistanceAnimationTimer < this._centerDistanceAnimationDuration)
			{
				this.DistanceFromCenterModifier = MathF.Lerp(this._centerDistanceAnimationInitialValue, this._centerDistanceAnimationTarget, this._centerDistanceAnimationTimer / this._centerDistanceAnimationDuration, 1E-05f);
				this._centerDistanceAnimationTimer += dt;
				return;
			}
			this.DistanceFromCenterModifier = this._centerDistanceAnimationTarget;
			this._centerDistanceAnimationTimer = -1f;
			this._centerDistanceAnimationDuration = -1f;
			this._centerDistanceAnimationTarget = -1f;
		}

		// Token: 0x06000248 RID: 584 RVA: 0x0000BEBC File Offset: 0x0000A0BC
		public void AnimateDistanceFromCenterTo(float distanceFromCenter, float animationDuration)
		{
			this._centerDistanceAnimationTimer = 0f;
			this._centerDistanceAnimationInitialValue = this.DistanceFromCenterModifier;
			this._centerDistanceAnimationDuration = animationDuration;
			this._centerDistanceAnimationTarget = distanceFromCenter;
		}

		// Token: 0x06000249 RID: 585 RVA: 0x0000BEE4 File Offset: 0x0000A0E4
		private void UpdateItemPlacement()
		{
			if (base.ChildCount > 0)
			{
				int childCount = base.ChildCount;
				float num = 360f / (float)childCount;
				float num2 = -(num / 2f);
				if (num2 < 0f)
				{
					num2 += 360f;
				}
				for (int i = 0; i < base.ChildCount; i++)
				{
					float angle = num * (float)i;
					float num3 = this.AddAngle(num2, angle);
					num3 = this.AddAngle(num3, num / 2f);
					Vec2 vec = this.DirFromAngle(num3 * 0.017453292f);
					Widget child = base.GetChild(i);
					child.PositionXOffset = vec.X * this.DistanceFromCenterModifier;
					child.PositionYOffset = vec.Y * this.DistanceFromCenterModifier * -1f;
				}
			}
		}

		// Token: 0x0600024A RID: 586 RVA: 0x0000BFA0 File Offset: 0x0000A1A0
		private float AddAngle(float angle1, float angle2)
		{
			float num = angle1 + angle2;
			if (num < 0f)
			{
				num += 360f;
			}
			return num % 360f;
		}

		// Token: 0x0600024B RID: 587 RVA: 0x0000BFCC File Offset: 0x0000A1CC
		private bool IsAngleBetweenAngles(float angle, float minAngle, float maxAngle)
		{
			float num = angle - 3.1415927f;
			float num2 = minAngle - 3.1415927f;
			float num3 = maxAngle - 3.1415927f;
			if (num2 == num3)
			{
				return true;
			}
			float num4 = MathF.Abs(MBMath.GetSmallestDifferenceBetweenTwoAngles(num3, num2));
			if (num4.ApproximatelyEqualsTo(3.1415927f, 1E-05f))
			{
				return num < num3;
			}
			float num5 = MathF.Abs(MBMath.GetSmallestDifferenceBetweenTwoAngles(num, num2));
			float num6 = MathF.Abs(MBMath.GetSmallestDifferenceBetweenTwoAngles(num, num3));
			return num5 < num4 && num6 < num4;
		}

		// Token: 0x0600024C RID: 588 RVA: 0x0000C044 File Offset: 0x0000A244
		private float AngleFromDir(Vec2 directionVector)
		{
			if (directionVector.X < 0f)
			{
				return 360f - (float)Math.Atan2((double)directionVector.X, (double)directionVector.Y) * 57.29578f * -1f;
			}
			return (float)Math.Atan2((double)directionVector.X, (double)directionVector.Y) * 57.29578f;
		}

		// Token: 0x0600024D RID: 589 RVA: 0x0000C0A4 File Offset: 0x0000A2A4
		private Vec2 DirFromAngle(float angle)
		{
			return new Vec2(MathF.Sin(angle), MathF.Cos(angle));
		}

		// Token: 0x0400012C RID: 300
		private float _centerDistanceAnimationTimer;

		// Token: 0x0400012D RID: 301
		private float _centerDistanceAnimationDuration;

		// Token: 0x0400012E RID: 302
		private float _centerDistanceAnimationInitialValue;

		// Token: 0x0400012F RID: 303
		private float _centerDistanceAnimationTarget;
	}
}
