using System;
using TaleWorlds.Localization;

namespace SandBox.ViewModelCollection.Map.Cheat
{
	// Token: 0x0200004E RID: 78
	public class CheatGroupItemVM : CheatItemBaseVM
	{
		// Token: 0x060004DE RID: 1246 RVA: 0x00012D2F File Offset: 0x00010F2F
		public CheatGroupItemVM(GameplayCheatGroup cheatGroup, Action<CheatGroupItemVM> onSelectCheatGroup)
		{
			this.CheatGroup = cheatGroup;
			this._onSelectCheatGroup = onSelectCheatGroup;
			this.RefreshValues();
		}

		// Token: 0x060004DF RID: 1247 RVA: 0x00012D4B File Offset: 0x00010F4B
		public override void RefreshValues()
		{
			base.RefreshValues();
			TextObject name = this.CheatGroup.GetName();
			base.Name = ((name != null) ? name.ToString() : null);
		}

		// Token: 0x060004E0 RID: 1248 RVA: 0x00012D70 File Offset: 0x00010F70
		public override void ExecuteAction()
		{
			Action<CheatGroupItemVM> onSelectCheatGroup = this._onSelectCheatGroup;
			if (onSelectCheatGroup == null)
			{
				return;
			}
			onSelectCheatGroup(this);
		}

		// Token: 0x04000272 RID: 626
		public readonly GameplayCheatGroup CheatGroup;

		// Token: 0x04000273 RID: 627
		private readonly Action<CheatGroupItemVM> _onSelectCheatGroup;
	}
}
