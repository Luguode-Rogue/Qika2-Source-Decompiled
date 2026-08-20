using System;
using Helpers;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.GameState
{
	// Token: 0x020003B2 RID: 946
	public class PartyState : PlayerGameState
	{
		// Token: 0x17000CD6 RID: 3286
		// (get) Token: 0x0600373A RID: 14138 RVA: 0x000DF7A3 File Offset: 0x000DD9A3
		public override bool IsMenuState
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000CD7 RID: 3287
		// (get) Token: 0x0600373B RID: 14139 RVA: 0x000DF7A6 File Offset: 0x000DD9A6
		// (set) Token: 0x0600373C RID: 14140 RVA: 0x000DF7AE File Offset: 0x000DD9AE
		public PartyScreenLogic PartyScreenLogic { get; set; }

		// Token: 0x17000CD8 RID: 3288
		// (get) Token: 0x0600373D RID: 14141 RVA: 0x000DF7B7 File Offset: 0x000DD9B7
		// (set) Token: 0x0600373E RID: 14142 RVA: 0x000DF7BF File Offset: 0x000DD9BF
		public PartyScreenHelper.PartyScreenMode PartyScreenMode { get; set; }

		// Token: 0x17000CD9 RID: 3289
		// (get) Token: 0x0600373F RID: 14143 RVA: 0x000DF7C8 File Offset: 0x000DD9C8
		// (set) Token: 0x06003740 RID: 14144 RVA: 0x000DF7D0 File Offset: 0x000DD9D0
		public bool IsDonating { get; set; }

		// Token: 0x17000CDA RID: 3290
		// (get) Token: 0x06003741 RID: 14145 RVA: 0x000DF7D9 File Offset: 0x000DD9D9
		// (set) Token: 0x06003742 RID: 14146 RVA: 0x000DF7E1 File Offset: 0x000DD9E1
		public IPartyScreenLogicHandler Handler { get; set; }

		// Token: 0x06003743 RID: 14147 RVA: 0x000DF7EA File Offset: 0x000DD9EA
		public void RequestUserInput(string text, Action accept, Action cancel)
		{
			if (this.Handler != null)
			{
				this.Handler.RequestUserInput(text, accept, cancel);
			}
		}
	}
}
