using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer.Scoreboard
{
	// Token: 0x02000097 RID: 151
	public class MultiplayerScoreboardStripedBackgroundWidget : MultiplayerScoreboardStatsListPanel
	{
		// Token: 0x06000837 RID: 2103 RVA: 0x00017CAF File Offset: 0x00015EAF
		public MultiplayerScoreboardStripedBackgroundWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000838 RID: 2104 RVA: 0x00017CB8 File Offset: 0x00015EB8
		protected override void OnChildAdded(Widget child)
		{
			base.OnChildAdded(child);
			if (base.ChildCount % 2 == 1)
			{
				child.Sprite = base.Context.SpriteData.GetSprite("BlankWhiteSquare_9");
				child.Color = Color.ConvertStringToColor("#000000FF");
				child.AlphaFactor = 0.2f;
			}
		}
	}
}
