using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.TwoDimension;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Conversation
{
	// Token: 0x02000172 RID: 370
	public class PersuasionResultChanceContainerListPanel : BrushListPanel
	{
		// Token: 0x170006DC RID: 1756
		// (get) Token: 0x06001362 RID: 4962 RVA: 0x00034CE6 File Offset: 0x00032EE6
		// (set) Token: 0x06001363 RID: 4963 RVA: 0x00034CEE File Offset: 0x00032EEE
		public float StayTime { get; set; } = 1f;

		// Token: 0x170006DD RID: 1757
		// (get) Token: 0x06001364 RID: 4964 RVA: 0x00034CF7 File Offset: 0x00032EF7
		// (set) Token: 0x06001365 RID: 4965 RVA: 0x00034CFF File Offset: 0x00032EFF
		public Widget CritFailWidget { get; set; }

		// Token: 0x170006DE RID: 1758
		// (get) Token: 0x06001366 RID: 4966 RVA: 0x00034D08 File Offset: 0x00032F08
		// (set) Token: 0x06001367 RID: 4967 RVA: 0x00034D10 File Offset: 0x00032F10
		public Widget FailWidget { get; set; }

		// Token: 0x170006DF RID: 1759
		// (get) Token: 0x06001368 RID: 4968 RVA: 0x00034D19 File Offset: 0x00032F19
		// (set) Token: 0x06001369 RID: 4969 RVA: 0x00034D21 File Offset: 0x00032F21
		public Widget SuccessWidget { get; set; }

		// Token: 0x170006E0 RID: 1760
		// (get) Token: 0x0600136A RID: 4970 RVA: 0x00034D2A File Offset: 0x00032F2A
		// (set) Token: 0x0600136B RID: 4971 RVA: 0x00034D32 File Offset: 0x00032F32
		public Widget CritSuccessWidget { get; set; }

		// Token: 0x170006E1 RID: 1761
		// (get) Token: 0x0600136C RID: 4972 RVA: 0x00034D3B File Offset: 0x00032F3B
		// (set) Token: 0x0600136D RID: 4973 RVA: 0x00034D43 File Offset: 0x00032F43
		public bool IsResultReady { get; set; }

		// Token: 0x0600136E RID: 4974 RVA: 0x00034D4C File Offset: 0x00032F4C
		public PersuasionResultChanceContainerListPanel(UIContext context) : base(context)
		{
		}

		// Token: 0x0600136F RID: 4975 RVA: 0x00034D6C File Offset: 0x00032F6C
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (this.IsResultReady)
			{
				if (this._delayStartTime == -1f && base.AlphaFactor <= 0.001f)
				{
					this._delayStartTime = base.EventManager.Time;
				}
				float alphaFactor = Mathf.Lerp(base.AlphaFactor, 0f, 0.35f);
				this.SetGlobalAlphaRecursively(alphaFactor);
				Widget resultVisualWidget = this._resultVisualWidget;
				if (resultVisualWidget != null)
				{
					resultVisualWidget.SetGlobalAlphaRecursively(1f);
				}
				if (this._delayStartTime != -1f && base.EventManager.Time - this._delayStartTime > this.StayTime)
				{
					base.EventFired("OnReadyToContinue", Array.Empty<object>());
				}
			}
		}

		// Token: 0x170006E2 RID: 1762
		// (get) Token: 0x06001370 RID: 4976 RVA: 0x00034E20 File Offset: 0x00033020
		// (set) Token: 0x06001371 RID: 4977 RVA: 0x00034E28 File Offset: 0x00033028
		[Editor(false)]
		public int ResultIndex
		{
			get
			{
				return this._resultIndex;
			}
			set
			{
				if (value != this._resultIndex)
				{
					this._resultIndex = value;
					base.OnPropertyChanged(value, "ResultIndex");
					switch (value)
					{
					case 0:
						this._resultVisualWidget = this.CritFailWidget;
						this.SetState("CriticalFail");
						return;
					case 1:
						this._resultVisualWidget = this.FailWidget;
						this.SetState("Fail");
						return;
					case 2:
						this._resultVisualWidget = this.SuccessWidget;
						this.SetState("Success");
						return;
					case 3:
						this._resultVisualWidget = this.CritSuccessWidget;
						this.SetState("CriticalSuccess");
						break;
					default:
						return;
					}
				}
			}
		}

		// Token: 0x040008CC RID: 2252
		private Widget _resultVisualWidget;

		// Token: 0x040008CE RID: 2254
		private float _delayStartTime = -1f;

		// Token: 0x040008CF RID: 2255
		private int _resultIndex;
	}
}
