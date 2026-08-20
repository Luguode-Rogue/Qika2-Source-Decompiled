using System;
using SandBox.GauntletUI;
using TaleWorlds.CampaignSystem.GameState;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.MountAndBlade.View.Screens;
using TaleWorlds.TwoDimension;

namespace NavalDLC.GauntletUI.CharacterDeveloper
{
	// Token: 0x02000025 RID: 37
	[GameStateScreen(typeof(CharacterDeveloperState))]
	public class GauntletNavalCharacterDeveloperScreen : GauntletCharacterDeveloperScreen
	{
		// Token: 0x06000109 RID: 265 RVA: 0x0000A4B0 File Offset: 0x000086B0
		public GauntletNavalCharacterDeveloperScreen(CharacterDeveloperState clanState) : base(clanState)
		{
			this._navalSpriteCategory = UIResourceManager.GetSpriteCategory("ui_naval_character_developer");
		}

		// Token: 0x0600010A RID: 266 RVA: 0x0000A4C9 File Offset: 0x000086C9
		protected override void OnActivate()
		{
			base.OnActivate();
			this._navalSpriteCategory.Load();
		}

		// Token: 0x0600010B RID: 267 RVA: 0x0000A4DC File Offset: 0x000086DC
		protected override void OnDeactivate()
		{
			base.OnDeactivate();
			this._navalSpriteCategory.Unload();
		}

		// Token: 0x04000094 RID: 148
		private SpriteCategory _navalSpriteCategory;
	}
}
