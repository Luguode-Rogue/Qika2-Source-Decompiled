using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.InputSystem;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer.Lobby
{
	// Token: 0x0200009E RID: 158
	public class MultiplayerLobbyBadgeButtonWidget : ButtonWidget
	{
		// Token: 0x06000887 RID: 2183 RVA: 0x000189EF File Offset: 0x00016BEF
		public MultiplayerLobbyBadgeButtonWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000888 RID: 2184 RVA: 0x000189F8 File Offset: 0x00016BF8
		protected override void OnUpdate(float dt)
		{
			base.OnUpdate(dt);
			if (base.EventManager.HoveredWidget == this && Input.IsKeyPressed(InputKey.ControllerRUp))
			{
				this.OnMouseAlternatePressed();
				return;
			}
			if (base.EventManager.HoveredWidget == this && Input.IsKeyReleased(InputKey.ControllerRUp))
			{
				this.OnMouseAlternateReleased(true);
			}
		}
	}
}
