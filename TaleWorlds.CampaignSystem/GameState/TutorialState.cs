using System;
using TaleWorlds.Core;
using TaleWorlds.ObjectSystem;

namespace TaleWorlds.CampaignSystem.GameState
{
	// Token: 0x020003BA RID: 954
	public class TutorialState : GameState
	{
		// Token: 0x17000CE1 RID: 3297
		// (get) Token: 0x06003762 RID: 14178 RVA: 0x000DFA2C File Offset: 0x000DDC2C
		public override bool IsMenuState
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06003764 RID: 14180 RVA: 0x000DFA52 File Offset: 0x000DDC52
		protected override void OnActivate()
		{
			base.OnActivate();
			this.MenuContext.Refresh();
		}

		// Token: 0x06003765 RID: 14181 RVA: 0x000DFA65 File Offset: 0x000DDC65
		protected override void OnFinalize()
		{
			this.MenuContext.Destroy();
			this._objectManager.UnregisterObject(this.MenuContext);
			this.MenuContext = null;
			base.OnFinalize();
		}

		// Token: 0x06003766 RID: 14182 RVA: 0x000DFA90 File Offset: 0x000DDC90
		protected override void OnTick(float dt)
		{
			base.OnTick(dt);
			this.MenuContext.OnTick(dt);
		}

		// Token: 0x04000F84 RID: 3972
		private MBObjectManager _objectManager = MBObjectManager.Instance;

		// Token: 0x04000F85 RID: 3973
		public MenuContext MenuContext = MBObjectManager.Instance.CreateObject<MenuContext>();
	}
}
