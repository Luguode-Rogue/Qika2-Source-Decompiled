using System;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.GameState
{
	// Token: 0x0200039E RID: 926
	public class BannerEditorState : GameState
	{
		// Token: 0x17000CAB RID: 3243
		// (get) Token: 0x0600368A RID: 13962 RVA: 0x000DEE3E File Offset: 0x000DD03E
		public override bool IsMenuState
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000CAC RID: 3244
		// (get) Token: 0x0600368B RID: 13963 RVA: 0x000DEE41 File Offset: 0x000DD041
		// (set) Token: 0x0600368C RID: 13964 RVA: 0x000DEE49 File Offset: 0x000DD049
		public IBannerEditorStateHandler Handler
		{
			get
			{
				return this._handler;
			}
			set
			{
				this._handler = value;
			}
		}

		// Token: 0x0600368D RID: 13965 RVA: 0x000DEE52 File Offset: 0x000DD052
		public BannerEditorState()
		{
		}

		// Token: 0x0600368E RID: 13966 RVA: 0x000DEE5A File Offset: 0x000DD05A
		public BannerEditorState(Action endAction)
		{
			this._onEndAction = endAction;
		}

		// Token: 0x0600368F RID: 13967 RVA: 0x000DEE69 File Offset: 0x000DD069
		public Clan GetClan()
		{
			return Clan.PlayerClan;
		}

		// Token: 0x06003690 RID: 13968 RVA: 0x000DEE70 File Offset: 0x000DD070
		public CharacterObject GetCharacter()
		{
			return CharacterObject.PlayerCharacter;
		}

		// Token: 0x06003691 RID: 13969 RVA: 0x000DEE77 File Offset: 0x000DD077
		protected override void OnFinalize()
		{
			base.OnFinalize();
			Action onEndAction = this._onEndAction;
			if (onEndAction == null)
			{
				return;
			}
			onEndAction();
		}

		// Token: 0x04000F4C RID: 3916
		private IBannerEditorStateHandler _handler;

		// Token: 0x04000F4D RID: 3917
		private Action _onEndAction;
	}
}
