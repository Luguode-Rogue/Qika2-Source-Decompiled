using System;
using System.Linq;
using TaleWorlds.CampaignSystem.CharacterCreationContent;
using TaleWorlds.CampaignSystem.ViewModelCollection.Input;
using TaleWorlds.Core;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.ViewModelCollection.CharacterCreation
{
	// Token: 0x02000153 RID: 339
	public class CharacterCreationCultureStageVM : CharacterCreationStageBaseVM
	{
		// Token: 0x060020D6 RID: 8406 RVA: 0x00075CB4 File Offset: 0x00073EB4
		public CharacterCreationCultureStageVM(CharacterCreationManager characterCreationManager, Action affirmativeAction, TextObject affirmativeActionText, Action negativeAction, TextObject negativeActionText, Action<CultureObject> onCultureSelected) : base(characterCreationManager, affirmativeAction, affirmativeActionText, negativeAction, negativeActionText)
		{
			this._onCultureSelected = onCultureSelected;
			CharacterCreationContent currentContent = (GameStateManager.Current.ActiveState as CharacterCreationState).CharacterCreationManager.CharacterCreationContent;
			this.Cultures = new MBBindingList<CharacterCreationCultureVM>();
			base.Title = GameTexts.FindText("str_culture", null).ToString();
			base.Description = new TextObject("{=fz2kQjFS}Choose your character's culture:", null).ToString();
			base.SelectionText = new TextObject("{=MaHMOzL2}Character Culture", null).ToString();
			foreach (CultureObject culture in currentContent.GetCultures())
			{
				CharacterCreationCultureVM item = new CharacterCreationCultureVM(culture, new Action<CharacterCreationCultureVM>(this.OnCultureSelection));
				this.Cultures.Add(item);
			}
			this.SortCultureList(this.Cultures);
			if (currentContent.SelectedCulture != null)
			{
				CharacterCreationCultureVM characterCreationCultureVM = this.Cultures.FirstOrDefault((CharacterCreationCultureVM c) => c.Culture == currentContent.SelectedCulture);
				if (characterCreationCultureVM != null)
				{
					this.OnCultureSelection(characterCreationCultureVM);
				}
			}
		}

		// Token: 0x060020D7 RID: 8407 RVA: 0x00075DE0 File Offset: 0x00073FE0
		private void SortCultureList(MBBindingList<CharacterCreationCultureVM> listToWorkOn)
		{
			int swapFromIndex = listToWorkOn.IndexOf(listToWorkOn.Single((CharacterCreationCultureVM i) => i.CultureID.Contains("vlan")));
			this.Swap(listToWorkOn, swapFromIndex, 0);
			int swapFromIndex2 = listToWorkOn.IndexOf(listToWorkOn.Single((CharacterCreationCultureVM i) => i.CultureID.Contains("stur")));
			this.Swap(listToWorkOn, swapFromIndex2, 1);
			int swapFromIndex3 = listToWorkOn.IndexOf(listToWorkOn.Single((CharacterCreationCultureVM i) => i.CultureID.Contains("empi")));
			this.Swap(listToWorkOn, swapFromIndex3, 2);
			int swapFromIndex4 = listToWorkOn.IndexOf(listToWorkOn.Single((CharacterCreationCultureVM i) => i.CultureID.Contains("aser")));
			this.Swap(listToWorkOn, swapFromIndex4, 3);
			int swapFromIndex5 = listToWorkOn.IndexOf(listToWorkOn.Single((CharacterCreationCultureVM i) => i.CultureID.Contains("khuz")));
			this.Swap(listToWorkOn, swapFromIndex5, 4);
		}

		// Token: 0x060020D8 RID: 8408 RVA: 0x00075EF8 File Offset: 0x000740F8
		public void OnCultureSelection(CharacterCreationCultureVM selectedCulture)
		{
			this.InitializePlayersFaceKeyAccordingToCultureSelection(selectedCulture);
			foreach (CharacterCreationCultureVM characterCreationCultureVM in from c in this.Cultures
			where c.IsSelected
			select c)
			{
				characterCreationCultureVM.IsSelected = false;
			}
			selectedCulture.IsSelected = true;
			this.CurrentSelectedCulture = selectedCulture;
			base.AnyItemSelected = true;
			base.CanAdvance = this.CanAdvanceToNextStage();
			Action<CultureObject> onCultureSelected = this._onCultureSelected;
			if (onCultureSelected == null)
			{
				return;
			}
			onCultureSelected(selectedCulture.Culture);
		}

		// Token: 0x060020D9 RID: 8409 RVA: 0x00075FA8 File Offset: 0x000741A8
		private void InitializePlayersFaceKeyAccordingToCultureSelection(CharacterCreationCultureVM selectedCulture)
		{
			if (selectedCulture.Culture.DefaultCharacterCreationBodyProperty != null)
			{
				CharacterObject.PlayerCharacter.UpdatePlayerCharacterBodyProperties(selectedCulture.Culture.DefaultCharacterCreationBodyProperty.BodyPropertyMax, CharacterObject.PlayerCharacter.Race, CharacterObject.PlayerCharacter.IsFemale);
				Hero.MainHero.Culture = selectedCulture.Culture;
			}
		}

		// Token: 0x060020DA RID: 8410 RVA: 0x00076000 File Offset: 0x00074200
		private void Swap(MBBindingList<CharacterCreationCultureVM> listToWorkOn, int swapFromIndex, int swapToIndex)
		{
			if (swapFromIndex != swapToIndex)
			{
				CharacterCreationCultureVM value = listToWorkOn[swapToIndex];
				listToWorkOn[swapToIndex] = listToWorkOn[swapFromIndex];
				listToWorkOn[swapFromIndex] = value;
			}
		}

		// Token: 0x060020DB RID: 8411 RVA: 0x00076030 File Offset: 0x00074230
		public override void OnNextStage()
		{
			if (this.CurrentSelectedCulture == null)
			{
				Debug.FailedAssert("Selected culture can't be null at this stage", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.CampaignSystem.ViewModelCollection\\CharacterCreation\\CharacterCreationCultureStageVM.cs", "OnNextStage", 111);
				return;
			}
			(GameStateManager.Current.ActiveState as CharacterCreationState).CharacterCreationManager.CharacterCreationContent.SetSelectedCulture(this.CurrentSelectedCulture.Culture, this.CharacterCreationManager);
			this._affirmativeAction();
		}

		// Token: 0x060020DC RID: 8412 RVA: 0x00076096 File Offset: 0x00074296
		public override void OnPreviousStage()
		{
			this._negativeAction();
		}

		// Token: 0x060020DD RID: 8413 RVA: 0x000760A3 File Offset: 0x000742A3
		public override bool CanAdvanceToNextStage()
		{
			return this.Cultures.Any((CharacterCreationCultureVM s) => s.IsSelected);
		}

		// Token: 0x060020DE RID: 8414 RVA: 0x000760CF File Offset: 0x000742CF
		public override void OnFinalize()
		{
			base.OnFinalize();
			InputKeyItemVM cancelInputKey = this.CancelInputKey;
			if (cancelInputKey != null)
			{
				cancelInputKey.OnFinalize();
			}
			InputKeyItemVM doneInputKey = this.DoneInputKey;
			if (doneInputKey == null)
			{
				return;
			}
			doneInputKey.OnFinalize();
		}

		// Token: 0x060020DF RID: 8415 RVA: 0x000760F8 File Offset: 0x000742F8
		public void SetCancelInputKey(HotKey hotKey)
		{
			this.CancelInputKey = InputKeyItemVM.CreateFromHotKey(hotKey, true);
		}

		// Token: 0x060020E0 RID: 8416 RVA: 0x00076107 File Offset: 0x00074307
		public void SetDoneInputKey(HotKey hotKey)
		{
			this.DoneInputKey = InputKeyItemVM.CreateFromHotKey(hotKey, true);
		}

		// Token: 0x17000B4B RID: 2891
		// (get) Token: 0x060020E1 RID: 8417 RVA: 0x00076116 File Offset: 0x00074316
		// (set) Token: 0x060020E2 RID: 8418 RVA: 0x0007611E File Offset: 0x0007431E
		[DataSourceProperty]
		public InputKeyItemVM CancelInputKey
		{
			get
			{
				return this._cancelInputKey;
			}
			set
			{
				if (value != this._cancelInputKey)
				{
					this._cancelInputKey = value;
					base.OnPropertyChangedWithValue<InputKeyItemVM>(value, "CancelInputKey");
				}
			}
		}

		// Token: 0x17000B4C RID: 2892
		// (get) Token: 0x060020E3 RID: 8419 RVA: 0x0007613C File Offset: 0x0007433C
		// (set) Token: 0x060020E4 RID: 8420 RVA: 0x00076144 File Offset: 0x00074344
		[DataSourceProperty]
		public InputKeyItemVM DoneInputKey
		{
			get
			{
				return this._doneInputKey;
			}
			set
			{
				if (value != this._doneInputKey)
				{
					this._doneInputKey = value;
					base.OnPropertyChangedWithValue<InputKeyItemVM>(value, "DoneInputKey");
				}
			}
		}

		// Token: 0x17000B4D RID: 2893
		// (get) Token: 0x060020E5 RID: 8421 RVA: 0x00076162 File Offset: 0x00074362
		// (set) Token: 0x060020E6 RID: 8422 RVA: 0x0007616A File Offset: 0x0007436A
		[DataSourceProperty]
		public bool IsActive
		{
			get
			{
				return this._isActive;
			}
			set
			{
				if (value != this._isActive)
				{
					this._isActive = value;
					base.OnPropertyChangedWithValue(value, "IsActive");
				}
			}
		}

		// Token: 0x17000B4E RID: 2894
		// (get) Token: 0x060020E7 RID: 8423 RVA: 0x00076188 File Offset: 0x00074388
		// (set) Token: 0x060020E8 RID: 8424 RVA: 0x00076190 File Offset: 0x00074390
		[DataSourceProperty]
		public MBBindingList<CharacterCreationCultureVM> Cultures
		{
			get
			{
				return this._cultures;
			}
			set
			{
				if (value != this._cultures)
				{
					this._cultures = value;
					base.OnPropertyChangedWithValue<MBBindingList<CharacterCreationCultureVM>>(value, "Cultures");
				}
			}
		}

		// Token: 0x17000B4F RID: 2895
		// (get) Token: 0x060020E9 RID: 8425 RVA: 0x000761AE File Offset: 0x000743AE
		// (set) Token: 0x060020EA RID: 8426 RVA: 0x000761B6 File Offset: 0x000743B6
		[DataSourceProperty]
		public CharacterCreationCultureVM CurrentSelectedCulture
		{
			get
			{
				return this._currentSelectedCulture;
			}
			set
			{
				if (value != this._currentSelectedCulture)
				{
					this._currentSelectedCulture = value;
					base.OnPropertyChangedWithValue<CharacterCreationCultureVM>(value, "CurrentSelectedCulture");
				}
			}
		}

		// Token: 0x04000F08 RID: 3848
		private Action<CultureObject> _onCultureSelected;

		// Token: 0x04000F09 RID: 3849
		private InputKeyItemVM _cancelInputKey;

		// Token: 0x04000F0A RID: 3850
		private InputKeyItemVM _doneInputKey;

		// Token: 0x04000F0B RID: 3851
		private bool _isActive;

		// Token: 0x04000F0C RID: 3852
		private MBBindingList<CharacterCreationCultureVM> _cultures;

		// Token: 0x04000F0D RID: 3853
		private CharacterCreationCultureVM _currentSelectedCulture;
	}
}
