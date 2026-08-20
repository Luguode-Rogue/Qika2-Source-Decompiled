using System;

namespace TaleWorlds.Library.Information
{
	// Token: 0x020000AD RID: 173
	public class TooltipTriggerVM : ViewModel
	{
		// Token: 0x0600068E RID: 1678 RVA: 0x00016CB8 File Offset: 0x00014EB8
		public TooltipTriggerVM(Type linkedTooltipType, params object[] args)
		{
			this._linkedTooltipType = linkedTooltipType;
			this._args = args;
		}

		// Token: 0x0600068F RID: 1679 RVA: 0x00016CCE File Offset: 0x00014ECE
		public void ExecuteBeginHint()
		{
			InformationManager.ShowTooltip(this._linkedTooltipType, this._args);
		}

		// Token: 0x06000690 RID: 1680 RVA: 0x00016CE1 File Offset: 0x00014EE1
		public void ExecuteEndHint()
		{
			InformationManager.HideTooltip();
		}

		// Token: 0x040001F8 RID: 504
		private Type _linkedTooltipType;

		// Token: 0x040001F9 RID: 505
		private object[] _args;
	}
}
