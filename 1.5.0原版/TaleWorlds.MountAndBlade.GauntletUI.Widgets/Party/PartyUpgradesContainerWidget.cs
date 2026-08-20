using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Party
{
	// Token: 0x0200006F RID: 111
	public class PartyUpgradesContainerWidget : Widget
	{
		// Token: 0x0600060D RID: 1549 RVA: 0x00011EEC File Offset: 0x000100EC
		public PartyUpgradesContainerWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x0600060E RID: 1550 RVA: 0x00011EFC File Offset: 0x000100FC
		private void OnAnyUpgradeHasRequirementChanged(bool value)
		{
			base.ScaledPositionYOffset = (value ? 0f : 8f);
		}

		// Token: 0x17000225 RID: 549
		// (get) Token: 0x0600060F RID: 1551 RVA: 0x00011F13 File Offset: 0x00010113
		// (set) Token: 0x06000610 RID: 1552 RVA: 0x00011F1B File Offset: 0x0001011B
		[Editor(false)]
		public bool AnyUpgradeHasRequirement
		{
			get
			{
				return this._anyUpgradeHasRequirement;
			}
			set
			{
				if (this._anyUpgradeHasRequirement != value)
				{
					this._anyUpgradeHasRequirement = value;
					this.OnAnyUpgradeHasRequirementChanged(value);
					base.OnPropertyChanged(value, "AnyUpgradeHasRequirement");
				}
			}
		}

		// Token: 0x04000298 RID: 664
		private const float _noRequirementOffset = 8f;

		// Token: 0x04000299 RID: 665
		private bool _anyUpgradeHasRequirement = true;
	}
}
