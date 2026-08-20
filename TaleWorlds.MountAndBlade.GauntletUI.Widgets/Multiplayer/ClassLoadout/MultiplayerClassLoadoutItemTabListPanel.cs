using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer.ClassLoadout
{
	// Token: 0x020000CC RID: 204
	public class MultiplayerClassLoadoutItemTabListPanel : ListPanel
	{
		// Token: 0x14000004 RID: 4
		// (add) Token: 0x06000AAD RID: 2733 RVA: 0x0001E120 File Offset: 0x0001C320
		// (remove) Token: 0x06000AAE RID: 2734 RVA: 0x0001E158 File Offset: 0x0001C358
		public event Action OnInitialized;

		// Token: 0x06000AAF RID: 2735 RVA: 0x0001E18D File Offset: 0x0001C38D
		public MultiplayerClassLoadoutItemTabListPanel(UIContext context) : base(context)
		{
		}

		// Token: 0x06000AB0 RID: 2736 RVA: 0x0001E196 File Offset: 0x0001C396
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (!this._isInitialized)
			{
				this._isInitialized = true;
				Action onInitialized = this.OnInitialized;
				if (onInitialized == null)
				{
					return;
				}
				onInitialized();
			}
		}

		// Token: 0x040004DD RID: 1245
		private bool _isInitialized;
	}
}
