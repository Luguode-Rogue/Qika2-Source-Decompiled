using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Barter
{
	// Token: 0x0200018E RID: 398
	public class BarterItemCountTextWidget : TextWidget
	{
		// Token: 0x0600149A RID: 5274 RVA: 0x000381AF File Offset: 0x000363AF
		public BarterItemCountTextWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x17000749 RID: 1865
		// (get) Token: 0x0600149B RID: 5275 RVA: 0x000381B8 File Offset: 0x000363B8
		// (set) Token: 0x0600149C RID: 5276 RVA: 0x000381C0 File Offset: 0x000363C0
		[Editor(false)]
		public int Count
		{
			get
			{
				return this._count;
			}
			set
			{
				if (this._count != value)
				{
					this._count = value;
					base.OnPropertyChanged(value, "Count");
					base.IntText = value;
					base.IsVisible = (value > 1);
				}
			}
		}

		// Token: 0x04000959 RID: 2393
		private int _count;
	}
}
