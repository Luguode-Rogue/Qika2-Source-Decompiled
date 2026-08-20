using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Map.Siege
{
	// Token: 0x0200011D RID: 285
	public class MapSiegeQueueIndexTextWidget : TextWidget
	{
		// Token: 0x06000F23 RID: 3875 RVA: 0x00029C92 File Offset: 0x00027E92
		public MapSiegeQueueIndexTextWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000F24 RID: 3876 RVA: 0x00029C9B File Offset: 0x00027E9B
		protected override void OnUpdate(float dt)
		{
			base.OnUpdate(dt);
			base.IsVisible = (base.IntText > 0);
		}
	}
}
