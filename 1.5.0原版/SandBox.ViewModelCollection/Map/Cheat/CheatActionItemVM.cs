using System;

namespace SandBox.ViewModelCollection.Map.Cheat
{
	// Token: 0x0200004D RID: 77
	public class CheatActionItemVM : CheatItemBaseVM
	{
		// Token: 0x060004DB RID: 1243 RVA: 0x00012CCA File Offset: 0x00010ECA
		public CheatActionItemVM(GameplayCheatItem cheat, Action<CheatActionItemVM> onCheatExecuted)
		{
			this._onCheatExecuted = onCheatExecuted;
			this.Cheat = cheat;
			this.RefreshValues();
		}

		// Token: 0x060004DC RID: 1244 RVA: 0x00012CE6 File Offset: 0x00010EE6
		public override void RefreshValues()
		{
			base.RefreshValues();
			GameplayCheatItem cheat = this.Cheat;
			base.Name = ((cheat != null) ? cheat.GetName().ToString() : null);
		}

		// Token: 0x060004DD RID: 1245 RVA: 0x00012D0B File Offset: 0x00010F0B
		public override void ExecuteAction()
		{
			GameplayCheatItem cheat = this.Cheat;
			if (cheat != null)
			{
				cheat.ExecuteCheat();
			}
			Action<CheatActionItemVM> onCheatExecuted = this._onCheatExecuted;
			if (onCheatExecuted == null)
			{
				return;
			}
			onCheatExecuted(this);
		}

		// Token: 0x04000270 RID: 624
		public readonly GameplayCheatItem Cheat;

		// Token: 0x04000271 RID: 625
		private readonly Action<CheatActionItemVM> _onCheatExecuted;
	}
}
