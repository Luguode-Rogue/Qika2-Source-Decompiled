using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.SaveLoad
{
	// Token: 0x0200005C RID: 92
	public class SaveLoadMainHeroVisualWidget : Widget
	{
		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x06000502 RID: 1282 RVA: 0x0000F87C File Offset: 0x0000DA7C
		// (set) Token: 0x06000503 RID: 1283 RVA: 0x0000F884 File Offset: 0x0000DA84
		public Widget DefaultVisualWidget { get; set; }

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x06000504 RID: 1284 RVA: 0x0000F88D File Offset: 0x0000DA8D
		// (set) Token: 0x06000505 RID: 1285 RVA: 0x0000F895 File Offset: 0x0000DA95
		public SaveLoadHeroTableauWidget SaveLoadHeroTableau { get; set; }

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x06000506 RID: 1286 RVA: 0x0000F89E File Offset: 0x0000DA9E
		// (set) Token: 0x06000507 RID: 1287 RVA: 0x0000F8A6 File Offset: 0x0000DAA6
		public bool IsVisualDisabledForMemoryPurposes { get; set; }

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x06000508 RID: 1288 RVA: 0x0000F8AF File Offset: 0x0000DAAF
		// (set) Token: 0x06000509 RID: 1289 RVA: 0x0000F8B7 File Offset: 0x0000DAB7
		public bool IsLoadingSaves { get; set; }

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x0600050A RID: 1290 RVA: 0x0000F8C0 File Offset: 0x0000DAC0
		// (set) Token: 0x0600050B RID: 1291 RVA: 0x0000F8C8 File Offset: 0x0000DAC8
		public bool IsRefreshingSaves { get; set; }

		// Token: 0x0600050C RID: 1292 RVA: 0x0000F8D1 File Offset: 0x0000DAD1
		public SaveLoadMainHeroVisualWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x0600050D RID: 1293 RVA: 0x0000F8DC File Offset: 0x0000DADC
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (this.DefaultVisualWidget != null && !this.IsLoadingSaves && !this.IsRefreshingSaves)
			{
				if (this.IsVisualDisabledForMemoryPurposes)
				{
					this.DefaultVisualWidget.IsVisible = true;
					this.SaveLoadHeroTableau.IsVisible = false;
					return;
				}
				this.DefaultVisualWidget.IsVisible = (string.IsNullOrEmpty(this.SaveLoadHeroTableau.HeroVisualCode) || !this.SaveLoadHeroTableau.IsVersionCompatible);
				this.SaveLoadHeroTableau.IsVisible = !this.DefaultVisualWidget.IsVisible;
			}
		}
	}
}
