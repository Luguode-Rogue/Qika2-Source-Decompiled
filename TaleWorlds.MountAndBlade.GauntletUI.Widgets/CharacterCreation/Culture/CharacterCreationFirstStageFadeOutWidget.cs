using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.TwoDimension;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.CharacterCreation.Culture
{
	// Token: 0x0200018A RID: 394
	public class CharacterCreationFirstStageFadeOutWidget : Widget
	{
		// Token: 0x17000741 RID: 1857
		// (get) Token: 0x0600147E RID: 5246 RVA: 0x00037DAF File Offset: 0x00035FAF
		// (set) Token: 0x0600147F RID: 5247 RVA: 0x00037DB7 File Offset: 0x00035FB7
		public float StayTime { get; set; } = 1.5f;

		// Token: 0x17000742 RID: 1858
		// (get) Token: 0x06001480 RID: 5248 RVA: 0x00037DC0 File Offset: 0x00035FC0
		// (set) Token: 0x06001481 RID: 5249 RVA: 0x00037DC8 File Offset: 0x00035FC8
		public float FadeOutTime { get; set; } = 1.5f;

		// Token: 0x06001482 RID: 5250 RVA: 0x00037DD1 File Offset: 0x00035FD1
		public CharacterCreationFirstStageFadeOutWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06001483 RID: 5251 RVA: 0x00037DF0 File Offset: 0x00035FF0
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (this._totalTime < this.StayTime)
			{
				this.SetGlobalAlphaRecursively(1f);
				base.IsEnabled = true;
			}
			else if (this._totalTime > this.StayTime && this._totalTime < this.StayTime + this.FadeOutTime)
			{
				float num = Mathf.Lerp(1f, 0f, (this._totalTime - this.StayTime) / this.FadeOutTime);
				this.SetGlobalAlphaRecursively(num);
				base.IsEnabled = (num > 0.2f);
			}
			else
			{
				this.SetGlobalAlphaRecursively(0f);
				base.IsEnabled = false;
			}
			this._totalTime += dt;
		}

		// Token: 0x0400094E RID: 2382
		private float _totalTime;
	}
}
