using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Mission.Conversation
{
	// Token: 0x02000104 RID: 260
	public class PersuasionChanceVisualListPanel : ListPanel
	{
		// Token: 0x170004F8 RID: 1272
		// (get) Token: 0x06000DF0 RID: 3568 RVA: 0x000265C0 File Offset: 0x000247C0
		// (set) Token: 0x06000DF1 RID: 3569 RVA: 0x000265C8 File Offset: 0x000247C8
		public bool IsFailChance { get; set; }

		// Token: 0x06000DF2 RID: 3570 RVA: 0x000265D1 File Offset: 0x000247D1
		public PersuasionChanceVisualListPanel(UIContext context) : base(context)
		{
		}

		// Token: 0x06000DF3 RID: 3571 RVA: 0x000265DA File Offset: 0x000247DA
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			base.IsVisible = (!this.IsFailChance && this.ChanceValue > 0);
		}

		// Token: 0x170004F9 RID: 1273
		// (get) Token: 0x06000DF4 RID: 3572 RVA: 0x000265FD File Offset: 0x000247FD
		// (set) Token: 0x06000DF5 RID: 3573 RVA: 0x00026605 File Offset: 0x00024805
		public int ChanceValue
		{
			get
			{
				return this._chanceValue;
			}
			set
			{
				if (this._chanceValue != value)
				{
					this._chanceValue = value;
					base.OnPropertyChanged(value, "ChanceValue");
				}
			}
		}

		// Token: 0x04000653 RID: 1619
		private int _chanceValue;
	}
}
