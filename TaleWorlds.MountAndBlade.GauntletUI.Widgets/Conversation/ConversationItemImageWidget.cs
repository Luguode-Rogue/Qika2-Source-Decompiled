using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Conversation
{
	// Token: 0x0200016D RID: 365
	public class ConversationItemImageWidget : ImageWidget
	{
		// Token: 0x170006D0 RID: 1744
		// (get) Token: 0x0600133B RID: 4923 RVA: 0x000347B5 File Offset: 0x000329B5
		// (set) Token: 0x0600133C RID: 4924 RVA: 0x000347BD File Offset: 0x000329BD
		public Brush NormalBrush { get; set; }

		// Token: 0x170006D1 RID: 1745
		// (get) Token: 0x0600133D RID: 4925 RVA: 0x000347C6 File Offset: 0x000329C6
		// (set) Token: 0x0600133E RID: 4926 RVA: 0x000347CE File Offset: 0x000329CE
		public Brush SpecialBrush { get; set; }

		// Token: 0x170006D2 RID: 1746
		// (get) Token: 0x0600133F RID: 4927 RVA: 0x000347D7 File Offset: 0x000329D7
		// (set) Token: 0x06001340 RID: 4928 RVA: 0x000347DF File Offset: 0x000329DF
		public bool IsSpecial { get; set; }

		// Token: 0x06001341 RID: 4929 RVA: 0x000347E8 File Offset: 0x000329E8
		public ConversationItemImageWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06001342 RID: 4930 RVA: 0x000347F1 File Offset: 0x000329F1
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (!this._isInitialized)
			{
				base.Brush = (this.IsSpecial ? this.SpecialBrush : this.NormalBrush);
				this._isInitialized = true;
			}
		}

		// Token: 0x040008BB RID: 2235
		private bool _isInitialized;
	}
}
