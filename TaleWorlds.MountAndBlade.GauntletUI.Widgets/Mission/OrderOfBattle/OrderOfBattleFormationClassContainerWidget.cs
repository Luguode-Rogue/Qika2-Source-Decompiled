using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Mission.OrderOfBattle
{
	// Token: 0x020000EA RID: 234
	public class OrderOfBattleFormationClassContainerWidget : Widget
	{
		// Token: 0x06000C18 RID: 3096 RVA: 0x000215B5 File Offset: 0x0001F7B5
		public OrderOfBattleFormationClassContainerWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x1700043F RID: 1087
		// (get) Token: 0x06000C19 RID: 3097 RVA: 0x000215BE File Offset: 0x0001F7BE
		// (set) Token: 0x06000C1A RID: 3098 RVA: 0x000215C6 File Offset: 0x0001F7C6
		[Editor(false)]
		public SliderWidget WeightSlider
		{
			get
			{
				return this._weightSlider;
			}
			set
			{
				if (value != this._weightSlider)
				{
					this._weightSlider = value;
					base.OnPropertyChanged<SliderWidget>(value, "WeightSlider");
				}
			}
		}

		// Token: 0x04000574 RID: 1396
		private SliderWidget _weightSlider;
	}
}
