using System;
using TaleWorlds.GauntletUI;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Mission.Radial
{
	// Token: 0x020000E7 RID: 231
	public class MissionRadialCircleActionSelectorWidget : CircleActionSelectorWidget
	{
		// Token: 0x06000BE8 RID: 3048 RVA: 0x0002102A File Offset: 0x0001F22A
		public MissionRadialCircleActionSelectorWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000BE9 RID: 3049 RVA: 0x00021034 File Offset: 0x0001F234
		protected override void OnSelectedIndexChanged(int selectedIndex)
		{
			base.OnSelectedIndexChanged(selectedIndex);
			for (int i = 0; i < base.Children.Count; i++)
			{
				MissionRadialButtonWidget missionRadialButtonWidget;
				if ((missionRadialButtonWidget = (base.Children[i] as MissionRadialButtonWidget)) != null)
				{
					if (i == selectedIndex)
					{
						missionRadialButtonWidget.ExecuteFocused();
					}
					else
					{
						missionRadialButtonWidget.ExecuteUnfocused();
					}
				}
			}
		}
	}
}
