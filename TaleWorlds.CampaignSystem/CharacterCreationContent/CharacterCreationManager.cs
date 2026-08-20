using System;
using System.Collections.Generic;
using System.Linq;
using Helpers;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.GameState;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.CampaignSystem.CharacterCreationContent
{
	// Token: 0x02000213 RID: 531
	public class CharacterCreationManager
	{
		// Token: 0x170007EE RID: 2030
		// (get) Token: 0x06002082 RID: 8322 RVA: 0x00092FC4 File Offset: 0x000911C4
		public MBReadOnlyList<NarrativeMenu> NarrativeMenus
		{
			get
			{
				return this._narrativeMenus;
			}
		}

		// Token: 0x170007EF RID: 2031
		// (get) Token: 0x06002083 RID: 8323 RVA: 0x00092FCC File Offset: 0x000911CC
		// (set) Token: 0x06002084 RID: 8324 RVA: 0x00092FD4 File Offset: 0x000911D4
		public CharacterCreationContent CharacterCreationContent { get; private set; }

		// Token: 0x170007F0 RID: 2032
		// (get) Token: 0x06002085 RID: 8325 RVA: 0x00092FDD File Offset: 0x000911DD
		// (set) Token: 0x06002086 RID: 8326 RVA: 0x00092FE5 File Offset: 0x000911E5
		public NarrativeMenu CurrentMenu { get; private set; }

		// Token: 0x170007F1 RID: 2033
		// (get) Token: 0x06002087 RID: 8327 RVA: 0x00092FEE File Offset: 0x000911EE
		public int CharacterCreationMenuCount
		{
			get
			{
				return this.NarrativeMenus.Count;
			}
		}

		// Token: 0x170007F2 RID: 2034
		// (get) Token: 0x06002088 RID: 8328 RVA: 0x00092FFB File Offset: 0x000911FB
		// (set) Token: 0x06002089 RID: 8329 RVA: 0x00093003 File Offset: 0x00091203
		public CharacterCreationStageBase CurrentStage { get; private set; }

		// Token: 0x0600208A RID: 8330 RVA: 0x0009300C File Offset: 0x0009120C
		public CharacterCreationManager(CharacterCreationState state)
		{
			this._state = state;
			this._stages = new MBList<CharacterCreationStageBase>();
			this.FaceGenHistory = new FaceGenHistory(new List<UndoRedoKey>(100), new List<UndoRedoKey>(100), new Dictionary<string, float>());
			this._narrativeMenus = new MBList<NarrativeMenu>();
			this.SelectedOptions = new Dictionary<NarrativeMenu, NarrativeMenuOption>();
			this.CharacterCreationContent = new CharacterCreationContent();
			CampaignEventDispatcher.Instance.OnCharacterCreationInitialized(this);
			foreach (KeyValuePair<int, ICharacterCreationContentHandler> keyValuePair in this._handlers)
			{
				keyValuePair.Value.InitializeContent(this);
			}
			foreach (KeyValuePair<int, ICharacterCreationContentHandler> keyValuePair2 in this._handlers)
			{
				keyValuePair2.Value.AfterInitializeContent(this);
			}
		}

		// Token: 0x0600208B RID: 8331 RVA: 0x00093118 File Offset: 0x00091318
		public void RegisterCharacterCreationContentHandler(ICharacterCreationContentHandler characterCreationContentHandler, int priority)
		{
			this._handlers.Add(priority, characterCreationContentHandler);
		}

		// Token: 0x0600208C RID: 8332 RVA: 0x00093127 File Offset: 0x00091327
		public void AddStage(CharacterCreationStageBase stage)
		{
			this._stages.Add(stage);
		}

		// Token: 0x0600208D RID: 8333 RVA: 0x00093138 File Offset: 0x00091338
		public bool RemoveStage<T>() where T : CharacterCreationStageBase
		{
			for (int i = 0; i < this._stages.Count; i++)
			{
				if (this._stages[i] is T)
				{
					this._stages.RemoveAt(i);
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600208E RID: 8334 RVA: 0x00093180 File Offset: 0x00091380
		public T GetStage<T>() where T : CharacterCreationStageBase
		{
			for (int i = 0; i < this._stages.Count; i++)
			{
				T result;
				if ((result = (this._stages[i] as T)) != null)
				{
					return result;
				}
			}
			return default(T);
		}

		// Token: 0x0600208F RID: 8335 RVA: 0x000931D0 File Offset: 0x000913D0
		public void NextStage()
		{
			this._stageIndex++;
			if (this.CurrentStage != null)
			{
				CharacterCreationStageBase currentStage = this.CurrentStage;
				if (currentStage != null)
				{
					currentStage.OnFinalize();
				}
				foreach (KeyValuePair<int, ICharacterCreationContentHandler> keyValuePair in this._handlers)
				{
					keyValuePair.Value.OnStageCompleted(this.CurrentStage);
				}
			}
			this._furthestStageIndex = MathF.Max(this._furthestStageIndex, this._stageIndex);
			if (this._stageIndex == this._stages.Count)
			{
				this.ApplyFinalEffects();
				this._state.FinalizeCharacterCreationState();
				return;
			}
			this.ActivateStage(this._stages[this._stageIndex]);
			this._state.Refresh();
		}

		// Token: 0x06002090 RID: 8336 RVA: 0x000932B0 File Offset: 0x000914B0
		public void PreviousStage()
		{
			CharacterCreationStageBase currentStage = this.CurrentStage;
			if (currentStage != null)
			{
				currentStage.OnFinalize();
			}
			this._stageIndex--;
			this.ActivateStage(this._stages[this._stageIndex]);
			this._state.Refresh();
		}

		// Token: 0x06002091 RID: 8337 RVA: 0x00093300 File Offset: 0x00091500
		public void GoToStage(int stageIndex)
		{
			if (stageIndex >= 0 && stageIndex < this._stages.Count && stageIndex != this._stageIndex && stageIndex <= this._furthestStageIndex)
			{
				CharacterCreationStageBase currentStage = this.CurrentStage;
				if (currentStage != null)
				{
					currentStage.OnFinalize();
				}
				this._stageIndex = stageIndex;
				this.ActivateStage(this._stages[this._stageIndex]);
				this._state.Refresh();
			}
		}

		// Token: 0x06002092 RID: 8338 RVA: 0x0009336B File Offset: 0x0009156B
		private void ActivateStage(CharacterCreationStageBase stage)
		{
			this.CurrentStage = stage;
			if (this._stageIndex == 0)
			{
				this.FaceGenHistory.ClearHistory();
			}
			this._state.OnStageActivated(this.CurrentStage);
		}

		// Token: 0x06002093 RID: 8339 RVA: 0x00093398 File Offset: 0x00091598
		internal void OnStateActivated()
		{
			if (this._stageIndex == -1)
			{
				this.NextStage();
			}
		}

		// Token: 0x06002094 RID: 8340 RVA: 0x000933A9 File Offset: 0x000915A9
		public int GetIndexOfCurrentStage()
		{
			return this._stageIndex;
		}

		// Token: 0x06002095 RID: 8341 RVA: 0x000933B1 File Offset: 0x000915B1
		public int GetTotalStagesCount()
		{
			return this._stages.Count;
		}

		// Token: 0x06002096 RID: 8342 RVA: 0x000933BE File Offset: 0x000915BE
		public int GetFurthestIndex()
		{
			return this._furthestStageIndex;
		}

		// Token: 0x06002097 RID: 8343 RVA: 0x000933C6 File Offset: 0x000915C6
		public void AddNewMenu(NarrativeMenu menu)
		{
			this._narrativeMenus.Add(menu);
		}

		// Token: 0x06002098 RID: 8344 RVA: 0x000933D4 File Offset: 0x000915D4
		public NarrativeMenu GetCurrentMenu(int index)
		{
			if (index >= 0 && index < this.NarrativeMenus.Count)
			{
				return this.NarrativeMenus[index];
			}
			return null;
		}

		// Token: 0x06002099 RID: 8345 RVA: 0x000933F6 File Offset: 0x000915F6
		public IEnumerable<NarrativeMenuOption> GetCurrentMenuOptions(int index)
		{
			NarrativeMenu currentMenu = this.GetCurrentMenu(index);
			if (currentMenu == null)
			{
				return null;
			}
			return currentMenu.CharacterCreationMenuOptions;
		}

		// Token: 0x0600209A RID: 8346 RVA: 0x0009340C File Offset: 0x0009160C
		public NarrativeMenu GetNarrativeMenuWithId(string stringId)
		{
			return this.NarrativeMenus.FirstOrDefault((NarrativeMenu m) => m.StringId.Equals(stringId));
		}

		// Token: 0x0600209B RID: 8347 RVA: 0x00093440 File Offset: 0x00091640
		public void DeleteNarrativeMenuWithId(string stringId)
		{
			NarrativeMenu narrativeMenu = null;
			foreach (NarrativeMenu narrativeMenu2 in this.NarrativeMenus)
			{
				if (narrativeMenu2.StringId.Equals(stringId))
				{
					narrativeMenu = narrativeMenu2;
					break;
				}
			}
			if (narrativeMenu != null)
			{
				this._narrativeMenus.Remove(narrativeMenu);
			}
		}

		// Token: 0x0600209C RID: 8348 RVA: 0x000934B0 File Offset: 0x000916B0
		public void ResetNarrativeMenus()
		{
			this._narrativeMenus.Clear();
			this.ResetMenuOptions();
		}

		// Token: 0x0600209D RID: 8349 RVA: 0x000934C3 File Offset: 0x000916C3
		public void ResetMenuOptions()
		{
			this.SelectedOptions.Clear();
		}

		// Token: 0x0600209E RID: 8350 RVA: 0x000934D0 File Offset: 0x000916D0
		public void StartNarrativeStage()
		{
			NarrativeMenu currentMenu = this.NarrativeMenus.FirstOrDefault((NarrativeMenu m) => m.InputMenuId == "start");
			this.CurrentMenu = currentMenu;
			this.ModifyMenuCharacters();
		}

		// Token: 0x0600209F RID: 8351 RVA: 0x00093518 File Offset: 0x00091718
		public bool TrySwitchToNextMenu()
		{
			string stringId = this.CurrentMenu.StringId;
			this.SelectedOptions[this.CurrentMenu].OnConsequence(this);
			foreach (NarrativeMenu narrativeMenu in this.NarrativeMenus)
			{
				if (narrativeMenu.InputMenuId.Equals(stringId))
				{
					this.CurrentMenu = narrativeMenu;
					this.ModifyMenuCharacters();
					return true;
				}
			}
			return false;
		}

		// Token: 0x060020A0 RID: 8352 RVA: 0x000935AC File Offset: 0x000917AC
		private void ModifyMenuCharacters()
		{
			List<NarrativeMenuCharacter> characters = this.CurrentMenu.Characters;
			foreach (NarrativeMenuCharacterArgs narrativeMenuCharacterArgs in this.CurrentMenu.GetNarrativeMenuCharacterArgs(this.CharacterCreationContent.SelectedCulture, this.CharacterCreationContent.SelectedTitleType, this))
			{
				foreach (NarrativeMenuCharacter narrativeMenuCharacter in characters)
				{
					if (narrativeMenuCharacter.StringId == narrativeMenuCharacterArgs.CharacterId)
					{
						if (narrativeMenuCharacterArgs.IsHuman)
						{
							MBEquipmentRoster @object = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(narrativeMenuCharacterArgs.EquipmentId);
							if (@object == null)
							{
								Debug.FailedAssert("character creation menu character equipment should not be null! Equipment id: " + narrativeMenuCharacterArgs.EquipmentId, "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.CampaignSystem\\CharacterCreationContent\\CharacterCreationManager.cs", "ModifyMenuCharacters", 305);
								@object = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>("player_char_creation_default");
							}
							narrativeMenuCharacter.SetEquipment(@object);
							narrativeMenuCharacter.SetLeftHandItem(narrativeMenuCharacterArgs.LeftHandItemId);
							narrativeMenuCharacter.SetRightHandItem(narrativeMenuCharacterArgs.RightHandItemId);
							narrativeMenuCharacter.ChangeAge((float)narrativeMenuCharacterArgs.Age);
							narrativeMenuCharacter.IsFemale = narrativeMenuCharacterArgs.IsFemale;
						}
						else
						{
							narrativeMenuCharacter.SetMountCreationKey(narrativeMenuCharacterArgs.MountCreationKey);
							narrativeMenuCharacter.SetHorseItemId(narrativeMenuCharacterArgs.LeftHandItemId);
							narrativeMenuCharacter.SetHarnessItemId(narrativeMenuCharacterArgs.RightHandItemId);
						}
						narrativeMenuCharacter.SetAnimationId(narrativeMenuCharacterArgs.AnimationId);
						narrativeMenuCharacter.SetSpawnPointEntityId(narrativeMenuCharacterArgs.SpawnPointEntityId);
						break;
					}
				}
			}
		}

		// Token: 0x060020A1 RID: 8353 RVA: 0x0009377C File Offset: 0x0009197C
		public bool TrySwitchToPreviousMenu()
		{
			string inputMenuId = this.CurrentMenu.InputMenuId;
			foreach (NarrativeMenu narrativeMenu in this.NarrativeMenus)
			{
				if (narrativeMenu.StringId.Equals(inputMenuId))
				{
					this.CurrentMenu = narrativeMenu;
					this.ModifyMenuCharacters();
					return true;
				}
			}
			return false;
		}

		// Token: 0x060020A2 RID: 8354 RVA: 0x000937F8 File Offset: 0x000919F8
		public void OnNarrativeMenuOptionSelected(NarrativeMenuOption option)
		{
			this.SelectedOptions[this.CurrentMenu] = option;
			option.OnSelect(this);
		}

		// Token: 0x060020A3 RID: 8355 RVA: 0x00093813 File Offset: 0x00091A13
		public IEnumerable<NarrativeMenuOption> GetSuitableNarrativeMenuOptions()
		{
			return from o in this.CurrentMenu.CharacterCreationMenuOptions
			where o.OnCondition(this)
			select o;
		}

		// Token: 0x060020A4 RID: 8356 RVA: 0x00093834 File Offset: 0x00091A34
		public void ApplyFinalEffects()
		{
			Clan.PlayerClan.Renown = 0f;
			this.CharacterCreationContent.ApplyCulture(this);
			foreach (KeyValuePair<NarrativeMenu, NarrativeMenuOption> keyValuePair in this.SelectedOptions)
			{
				keyValuePair.Value.ApplyFinalEffects(this.CharacterCreationContent);
			}
			TraitLevelingHelper.UpdateTraitXPAccordingToTraitLevels();
			CultureObject culture = CharacterObject.PlayerCharacter.Culture;
			if (culture.StartingPoint.IsNonZero())
			{
				if (NavigationHelper.IsPositionValidForNavigationType(culture.StartingPoint, MobileParty.MainParty.NavigationCapability))
				{
					MobileParty.MainParty.Position = culture.StartingPoint;
				}
				else
				{
					Debug.FailedAssert("Selected culture start pos is invalid!", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.CampaignSystem\\CharacterCreationContent\\CharacterCreationManager.cs", "ApplyFinalEffects", 382);
					CampaignVec2 closestNavMeshFaceCenterPositionForPosition = NavigationHelper.GetClosestNavMeshFaceCenterPositionForPosition(culture.StartingPoint, Campaign.Current.Models.PartyNavigationModel.GetInvalidTerrainTypesForNavigationType(MobileParty.MainParty.NavigationCapability));
					MobileParty.MainParty.Position = closestNavMeshFaceCenterPositionForPosition;
				}
			}
			MapState mapState;
			if ((mapState = (GameStateManager.Current.ActiveState as MapState)) != null)
			{
				mapState.Handler.ResetCamera(true, true);
				mapState.Handler.TeleportCameraToMainParty();
			}
			foreach (KeyValuePair<int, ICharacterCreationContentHandler> keyValuePair2 in this._handlers)
			{
				keyValuePair2.Value.OnCharacterCreationFinalize(this);
			}
		}

		// Token: 0x04000976 RID: 2422
		private readonly MBList<CharacterCreationStageBase> _stages;

		// Token: 0x04000977 RID: 2423
		private readonly MBList<NarrativeMenu> _narrativeMenus;

		// Token: 0x04000978 RID: 2424
		public readonly Dictionary<NarrativeMenu, NarrativeMenuOption> SelectedOptions;

		// Token: 0x0400097B RID: 2427
		private SortedList<int, ICharacterCreationContentHandler> _handlers = new SortedList<int, ICharacterCreationContentHandler>();

		// Token: 0x0400097C RID: 2428
		private readonly CharacterCreationState _state;

		// Token: 0x0400097D RID: 2429
		private int _stageIndex = -1;

		// Token: 0x0400097F RID: 2431
		public readonly FaceGenHistory FaceGenHistory;

		// Token: 0x04000980 RID: 2432
		private int _furthestStageIndex;
	}
}
