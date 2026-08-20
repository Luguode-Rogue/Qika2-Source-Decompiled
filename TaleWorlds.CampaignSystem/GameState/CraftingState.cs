using System;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.GameState
{
	// Token: 0x020003A5 RID: 933
	public class CraftingState : GameState
	{
		// Token: 0x17000CB9 RID: 3257
		// (get) Token: 0x060036B1 RID: 14001 RVA: 0x000DEFB9 File Offset: 0x000DD1B9
		public override bool IsMenuState
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000CBA RID: 3258
		// (get) Token: 0x060036B2 RID: 14002 RVA: 0x000DEFBC File Offset: 0x000DD1BC
		// (set) Token: 0x060036B3 RID: 14003 RVA: 0x000DEFC4 File Offset: 0x000DD1C4
		public Crafting CraftingLogic { get; private set; }

		// Token: 0x17000CBB RID: 3259
		// (get) Token: 0x060036B4 RID: 14004 RVA: 0x000DEFCD File Offset: 0x000DD1CD
		// (set) Token: 0x060036B5 RID: 14005 RVA: 0x000DEFD5 File Offset: 0x000DD1D5
		public ICraftingStateHandler Handler
		{
			get
			{
				return this._handler;
			}
			set
			{
				this._handler = value;
			}
		}

		// Token: 0x060036B6 RID: 14006 RVA: 0x000DEFDE File Offset: 0x000DD1DE
		public void InitializeLogic(Crafting newCraftingLogic, bool isReplacingWeaponClass = false)
		{
			this.CraftingLogic = newCraftingLogic;
			if (this._handler != null)
			{
				if (isReplacingWeaponClass)
				{
					this._handler.OnCraftingLogicRefreshed();
					return;
				}
				this._handler.OnCraftingLogicInitialized();
			}
		}

		// Token: 0x04000F59 RID: 3929
		private ICraftingStateHandler _handler;
	}
}
