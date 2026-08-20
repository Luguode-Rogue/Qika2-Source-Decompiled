using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer.AdminMessage
{
	// Token: 0x020000D2 RID: 210
	public class MultiplayerAdminMessageWidget : Widget
	{
		// Token: 0x170003C3 RID: 963
		// (get) Token: 0x06000AD5 RID: 2773 RVA: 0x0001E627 File Offset: 0x0001C827
		// (set) Token: 0x06000AD6 RID: 2774 RVA: 0x0001E62F File Offset: 0x0001C82F
		public TextWidget MessageTextWidget { get; set; }

		// Token: 0x170003C4 RID: 964
		// (get) Token: 0x06000AD7 RID: 2775 RVA: 0x0001E638 File Offset: 0x0001C838
		public float MessageOnScreenStayTime
		{
			get
			{
				return 5f;
			}
		}

		// Token: 0x170003C5 RID: 965
		// (get) Token: 0x06000AD8 RID: 2776 RVA: 0x0001E63F File Offset: 0x0001C83F
		public float MessageFadeInTime
		{
			get
			{
				return 0.4f;
			}
		}

		// Token: 0x170003C6 RID: 966
		// (get) Token: 0x06000AD9 RID: 2777 RVA: 0x0001E646 File Offset: 0x0001C846
		public float MessageFadeOutTime
		{
			get
			{
				return 0.2f;
			}
		}

		// Token: 0x06000ADA RID: 2778 RVA: 0x0001E64D File Offset: 0x0001C84D
		public MultiplayerAdminMessageWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000ADB RID: 2779 RVA: 0x0001E658 File Offset: 0x0001C858
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (base.ChildCount <= 0)
			{
				this._currentTextOnScreenTime = 0f;
				return;
			}
			this._currentTextOnScreenTime += dt;
			if (this._currentTextOnScreenTime < this.MessageFadeInTime)
			{
				float alphaFactor = MathF.Lerp(0f, 1f, this._currentTextOnScreenTime / this.MessageFadeInTime, 1E-05f);
				base.Children[0].SetGlobalAlphaRecursively(alphaFactor);
				base.Children[0].IsVisible = true;
				return;
			}
			if (this._currentTextOnScreenTime > this.MessageFadeInTime && this._currentTextOnScreenTime < this.MessageOnScreenStayTime + this.MessageFadeInTime)
			{
				base.Children[0].SetGlobalAlphaRecursively(1f);
				return;
			}
			if (this._currentTextOnScreenTime < this.MessageFadeInTime + this.MessageOnScreenStayTime + this.MessageFadeOutTime)
			{
				float alphaFactor2 = MathF.Lerp(1f, 0f, (this._currentTextOnScreenTime - (this.MessageFadeInTime + this.MessageOnScreenStayTime)) / this.MessageFadeOutTime, 1E-05f);
				base.Children[0].SetGlobalAlphaRecursively(alphaFactor2);
				return;
			}
			MultiplayerAdminMessageItemWidget multiplayerAdminMessageItemWidget = base.Children[0] as MultiplayerAdminMessageItemWidget;
			if (multiplayerAdminMessageItemWidget != null)
			{
				multiplayerAdminMessageItemWidget.Remove();
			}
			this._currentTextOnScreenTime = 0f;
		}

		// Token: 0x06000ADC RID: 2780 RVA: 0x0001E7A7 File Offset: 0x0001C9A7
		protected override void OnChildAdded(Widget child)
		{
			base.OnChildAdded(child);
		}

		// Token: 0x040004EC RID: 1260
		private float _currentTextOnScreenTime;
	}
}
