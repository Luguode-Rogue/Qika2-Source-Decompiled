using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.GameOver
{
	// Token: 0x0200014F RID: 335
	public class GameOverCategoryButtonWidget : ButtonWidget
	{
		// Token: 0x1700064C RID: 1612
		// (get) Token: 0x060011D0 RID: 4560 RVA: 0x00031A5D File Offset: 0x0002FC5D
		// (set) Token: 0x060011D1 RID: 4561 RVA: 0x00031A65 File Offset: 0x0002FC65
		public string CategoryID { get; set; }

		// Token: 0x060011D2 RID: 4562 RVA: 0x00031A6E File Offset: 0x0002FC6E
		public GameOverCategoryButtonWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x060011D3 RID: 4563 RVA: 0x00031A77 File Offset: 0x0002FC77
		protected override void HandleClick()
		{
			this.HandleSoundEvent();
			base.HandleClick();
		}

		// Token: 0x060011D4 RID: 4564 RVA: 0x00031A85 File Offset: 0x0002FC85
		private void HandleSoundEvent()
		{
			base.EventFired(this.CategoryID, Array.Empty<object>());
		}
	}
}
