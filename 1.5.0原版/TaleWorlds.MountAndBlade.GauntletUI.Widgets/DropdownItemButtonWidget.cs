using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets
{
	// Token: 0x0200001A RID: 26
	public class DropdownItemButtonWidget : ButtonWidget
	{
		// Token: 0x0600015C RID: 348 RVA: 0x00005D14 File Offset: 0x00003F14
		public DropdownItemButtonWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x0600015D RID: 349 RVA: 0x00005D24 File Offset: 0x00003F24
		protected override void RefreshState()
		{
			if (!this.CanBeSelected && !base.OverrideDefaultStateSwitchingEnabled)
			{
				this.SetState("Disabled");
				if (base.UpdateChildrenStates)
				{
					for (int i = 0; i < base.ChildCount; i++)
					{
						base.GetChild(i).SetState("Disabled");
					}
				}
				return;
			}
			base.RefreshState();
		}

		// Token: 0x0600015E RID: 350 RVA: 0x00005D7D File Offset: 0x00003F7D
		protected override void HandleClick()
		{
			if (!this.CanBeSelected)
			{
				return;
			}
			base.HandleClick();
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x0600015F RID: 351 RVA: 0x00005D8E File Offset: 0x00003F8E
		// (set) Token: 0x06000160 RID: 352 RVA: 0x00005D96 File Offset: 0x00003F96
		[Editor(false)]
		public bool CanBeSelected
		{
			get
			{
				return this._canBeSelected;
			}
			set
			{
				if (this._canBeSelected != value)
				{
					this._canBeSelected = value;
					base.OnPropertyChanged(value, "CanBeSelected");
					this.RefreshState();
				}
			}
		}

		// Token: 0x040000A3 RID: 163
		private bool _canBeSelected = true;
	}
}
