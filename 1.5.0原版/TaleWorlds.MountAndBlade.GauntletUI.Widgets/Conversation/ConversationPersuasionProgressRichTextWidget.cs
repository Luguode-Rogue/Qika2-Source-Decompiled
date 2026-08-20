using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.TwoDimension;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Conversation
{
	// Token: 0x02000170 RID: 368
	public class ConversationPersuasionProgressRichTextWidget : RichTextWidget
	{
		// Token: 0x170006D6 RID: 1750
		// (get) Token: 0x0600134D RID: 4941 RVA: 0x000348C1 File Offset: 0x00032AC1
		// (set) Token: 0x0600134E RID: 4942 RVA: 0x000348C9 File Offset: 0x00032AC9
		public float FadeInTime { get; set; } = 1f;

		// Token: 0x170006D7 RID: 1751
		// (get) Token: 0x0600134F RID: 4943 RVA: 0x000348D2 File Offset: 0x00032AD2
		// (set) Token: 0x06001350 RID: 4944 RVA: 0x000348DA File Offset: 0x00032ADA
		public float FadeOutTime { get; set; } = 1f;

		// Token: 0x170006D8 RID: 1752
		// (get) Token: 0x06001351 RID: 4945 RVA: 0x000348E3 File Offset: 0x00032AE3
		// (set) Token: 0x06001352 RID: 4946 RVA: 0x000348EB File Offset: 0x00032AEB
		public float StayTime { get; set; } = 2.5f;

		// Token: 0x06001353 RID: 4947 RVA: 0x000348F4 File Offset: 0x00032AF4
		public ConversationPersuasionProgressRichTextWidget(UIContext context) : base(context)
		{
			base.PropertyChanged += this.OnSelfPropertyChanged;
		}

		// Token: 0x06001354 RID: 4948 RVA: 0x00034948 File Offset: 0x00032B48
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (this._startTime == -1f)
			{
				this.SetGlobalAlphaRecursively(0f);
				return;
			}
			float alphaFactor;
			if (base.EventManager.Time - this._startTime < this.FadeInTime)
			{
				alphaFactor = Mathf.Lerp(0f, 1f, (base.EventManager.Time - this._startTime) / this.FadeInTime);
			}
			else if (base.EventManager.Time - this._startTime < this.StayTime + this.FadeInTime)
			{
				alphaFactor = 1f;
			}
			else
			{
				alphaFactor = Mathf.Lerp(base.ReadOnlyBrush.GlobalAlphaFactor, 0f, (base.EventManager.Time - (this._startTime + this.StayTime + this.FadeInTime)) / this.FadeOutTime);
				if (base.ReadOnlyBrush.GlobalAlphaFactor <= 0.001f)
				{
					this._startTime = -1f;
				}
			}
			this.SetGlobalAlphaRecursively(alphaFactor);
		}

		// Token: 0x06001355 RID: 4949 RVA: 0x00034A4D File Offset: 0x00032C4D
		private void OnSelfPropertyChanged(PropertyOwnerObject arg1, string propertyName, object newState)
		{
			if (propertyName == "Text" && !string.IsNullOrEmpty(newState as string))
			{
				this._startTime = base.EventManager.Time;
			}
		}

		// Token: 0x040008C2 RID: 2242
		private float _startTime = -1f;
	}
}
