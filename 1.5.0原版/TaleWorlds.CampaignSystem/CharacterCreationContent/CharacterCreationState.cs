using System;
using TaleWorlds.CampaignSystem.GameState;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.CharacterCreationContent
{
	// Token: 0x02000218 RID: 536
	public class CharacterCreationState : PlayerGameState
	{
		// Token: 0x170007F4 RID: 2036
		// (get) Token: 0x060020AD RID: 8365 RVA: 0x00093A08 File Offset: 0x00091C08
		// (set) Token: 0x060020AE RID: 8366 RVA: 0x00093A10 File Offset: 0x00091C10
		public CharacterCreationManager CharacterCreationManager
		{
			get
			{
				return this._characterCreationManager;
			}
			private set
			{
				this._characterCreationManager = value;
			}
		}

		// Token: 0x170007F5 RID: 2037
		// (get) Token: 0x060020AF RID: 8367 RVA: 0x00093A19 File Offset: 0x00091C19
		// (set) Token: 0x060020B0 RID: 8368 RVA: 0x00093A21 File Offset: 0x00091C21
		public ICharacterCreationStateHandler Handler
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

		// Token: 0x060020B1 RID: 8369 RVA: 0x00093A2A File Offset: 0x00091C2A
		public CharacterCreationState()
		{
			this.CharacterCreationManager = new CharacterCreationManager(this);
		}

		// Token: 0x060020B2 RID: 8370 RVA: 0x00093A3E File Offset: 0x00091C3E
		protected override void OnInitialize()
		{
			base.OnInitialize();
			Game.Current.GameStateManager.RegisterActiveStateDisableRequest(this);
		}

		// Token: 0x060020B3 RID: 8371 RVA: 0x00093A56 File Offset: 0x00091C56
		protected override void OnActivate()
		{
			base.OnActivate();
			this.CharacterCreationManager.OnStateActivated();
		}

		// Token: 0x060020B4 RID: 8372 RVA: 0x00093A6C File Offset: 0x00091C6C
		public void FinalizeCharacterCreationState()
		{
			Game.Current.GameStateManager.UnregisterActiveStateDisableRequest(this);
			Game.Current.GameStateManager.CleanAndPushState(Game.Current.GameStateManager.CreateState<MapState>(), 0);
			PartyBase.MainParty.SetVisualAsDirty();
			Hero.MainHero.Gold = 1000;
			MobileParty.MainParty.ItemRoster.AddToCounts(DefaultItems.Grain, 1);
			ICharacterCreationStateHandler handler = this._handler;
			if (handler != null)
			{
				handler.OnCharacterCreationFinalized();
			}
			CampaignEventDispatcher.Instance.OnCharacterCreationIsOver();
		}

		// Token: 0x060020B5 RID: 8373 RVA: 0x00093AF2 File Offset: 0x00091CF2
		public void Refresh()
		{
			ICharacterCreationStateHandler handler = this._handler;
			if (handler == null)
			{
				return;
			}
			handler.OnRefresh();
		}

		// Token: 0x060020B6 RID: 8374 RVA: 0x00093B04 File Offset: 0x00091D04
		public void OnStageActivated(CharacterCreationStageBase stage)
		{
			ICharacterCreationStateHandler handler = this._handler;
			if (handler == null)
			{
				return;
			}
			handler.OnStageCreated(stage);
		}

		// Token: 0x04000982 RID: 2434
		private CharacterCreationManager _characterCreationManager;

		// Token: 0x04000983 RID: 2435
		private ICharacterCreationStateHandler _handler;
	}
}
