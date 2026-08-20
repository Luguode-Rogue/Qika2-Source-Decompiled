using System;
using System.Collections.Generic;
using SandBox.ViewModelCollection.Input;
using TaleWorlds.Core;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace SandBox.ViewModelCollection.Map.Cheat
{
	// Token: 0x02000050 RID: 80
	public class GameplayCheatsVM : ViewModel
	{
		// Token: 0x060004E5 RID: 1253 RVA: 0x00012DB8 File Offset: 0x00010FB8
		public GameplayCheatsVM(Action onClose, IEnumerable<GameplayCheatBase> cheats)
		{
			this._onClose = onClose;
			this._initialCheatList = cheats;
			this.Cheats = new MBBindingList<CheatItemBaseVM>();
			this._activeCheatGroups = new List<CheatGroupItemVM>();
			this._mainTitleText = new TextObject("{=OYtysXzk}Cheats", null);
			this.FillWithCheats(cheats);
			this.RefreshValues();
		}

		// Token: 0x060004E6 RID: 1254 RVA: 0x00012E10 File Offset: 0x00011010
		public override void RefreshValues()
		{
			base.RefreshValues();
			for (int i = 0; i < this.Cheats.Count; i++)
			{
				this.Cheats[i].RefreshValues();
			}
			if (this._activeCheatGroups.Count > 0)
			{
				TextObject textObject = new TextObject("{=1tiF5JhE}{TITLE} > {SUBTITLE}", null);
				for (int j = 0; j < this._activeCheatGroups.Count; j++)
				{
					if (j == 0)
					{
						textObject.SetTextVariable("TITLE", this._mainTitleText.ToString());
					}
					else
					{
						textObject.SetTextVariable("TITLE", textObject.ToString());
					}
					textObject.SetTextVariable("SUBTITLE", this._activeCheatGroups[j].Name.ToString());
				}
				this.Title = textObject.ToString();
				this.ButtonCloseLabel = GameTexts.FindText("str_back", null).ToString();
				return;
			}
			this.Title = this._mainTitleText.ToString();
			this.ButtonCloseLabel = GameTexts.FindText("str_close", null).ToString();
		}

		// Token: 0x060004E7 RID: 1255 RVA: 0x00012F17 File Offset: 0x00011117
		public override void OnFinalize()
		{
			base.OnFinalize();
			InputKeyItemVM closeInputKey = this.CloseInputKey;
			if (closeInputKey == null)
			{
				return;
			}
			closeInputKey.OnFinalize();
		}

		// Token: 0x060004E8 RID: 1256 RVA: 0x00012F30 File Offset: 0x00011130
		private void FillWithCheats(IEnumerable<GameplayCheatBase> cheats)
		{
			this.Cheats.Clear();
			foreach (GameplayCheatBase gameplayCheatBase in cheats)
			{
				GameplayCheatItem cheat;
				GameplayCheatGroup cheatGroup;
				if ((cheat = (gameplayCheatBase as GameplayCheatItem)) != null)
				{
					this.Cheats.Add(new CheatActionItemVM(cheat, new Action<CheatActionItemVM>(this.OnCheatActionExecuted)));
				}
				else if ((cheatGroup = (gameplayCheatBase as GameplayCheatGroup)) != null)
				{
					this.Cheats.Add(new CheatGroupItemVM(cheatGroup, new Action<CheatGroupItemVM>(this.OnCheatGroupSelected)));
				}
			}
			this.RefreshValues();
		}

		// Token: 0x060004E9 RID: 1257 RVA: 0x00012FD4 File Offset: 0x000111D4
		private void OnCheatActionExecuted(CheatActionItemVM cheatItem)
		{
			this._activeCheatGroups.Clear();
			this.FillWithCheats(this._initialCheatList);
			TextObject textObject = new TextObject("{=1QAEyN2V}Cheat Used: {CHEAT}", null);
			textObject.SetTextVariable("CHEAT", cheatItem.Name.ToString());
			InformationManager.DisplayMessage(new InformationMessage(textObject.ToString()));
		}

		// Token: 0x060004EA RID: 1258 RVA: 0x00013029 File Offset: 0x00011229
		private void OnCheatGroupSelected(CheatGroupItemVM cheatGroup)
		{
			this._activeCheatGroups.Add(cheatGroup);
			IEnumerable<GameplayCheatBase> enumerable;
			if (cheatGroup == null)
			{
				enumerable = null;
			}
			else
			{
				GameplayCheatGroup cheatGroup2 = cheatGroup.CheatGroup;
				enumerable = ((cheatGroup2 != null) ? cheatGroup2.GetCheats() : null);
			}
			this.FillWithCheats(enumerable ?? this._initialCheatList);
		}

		// Token: 0x060004EB RID: 1259 RVA: 0x00013060 File Offset: 0x00011260
		public void ExecuteClose()
		{
			if (this._activeCheatGroups.Count > 0)
			{
				this._activeCheatGroups.RemoveAt(this._activeCheatGroups.Count - 1);
				if (this._activeCheatGroups.Count > 0)
				{
					this.FillWithCheats(this._activeCheatGroups[this._activeCheatGroups.Count - 1].CheatGroup.GetCheats());
					return;
				}
				this.FillWithCheats(this._initialCheatList);
				return;
			}
			else
			{
				Action onClose = this._onClose;
				if (onClose == null)
				{
					return;
				}
				onClose();
				return;
			}
		}

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x060004EC RID: 1260 RVA: 0x000130E7 File Offset: 0x000112E7
		// (set) Token: 0x060004ED RID: 1261 RVA: 0x000130EF File Offset: 0x000112EF
		[DataSourceProperty]
		public string Title
		{
			get
			{
				return this._title;
			}
			set
			{
				if (value != this._title)
				{
					this._title = value;
					base.OnPropertyChangedWithValue<string>(value, "Title");
				}
			}
		}

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x060004EE RID: 1262 RVA: 0x00013112 File Offset: 0x00011312
		// (set) Token: 0x060004EF RID: 1263 RVA: 0x0001311A File Offset: 0x0001131A
		[DataSourceProperty]
		public string ButtonCloseLabel
		{
			get
			{
				return this._buttonCloseLabel;
			}
			set
			{
				if (value != this._buttonCloseLabel)
				{
					this._buttonCloseLabel = value;
					base.OnPropertyChangedWithValue<string>(value, "ButtonCloseLabel");
				}
			}
		}

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x060004F0 RID: 1264 RVA: 0x0001313D File Offset: 0x0001133D
		// (set) Token: 0x060004F1 RID: 1265 RVA: 0x00013145 File Offset: 0x00011345
		[DataSourceProperty]
		public MBBindingList<CheatItemBaseVM> Cheats
		{
			get
			{
				return this._cheats;
			}
			set
			{
				if (value != this._cheats)
				{
					this._cheats = value;
					base.OnPropertyChangedWithValue<MBBindingList<CheatItemBaseVM>>(value, "Cheats");
				}
			}
		}

		// Token: 0x060004F2 RID: 1266 RVA: 0x00013163 File Offset: 0x00011363
		public void SetCloseInputKey(HotKey hotKey)
		{
			this.CloseInputKey = InputKeyItemVM.CreateFromHotKey(hotKey, true);
		}

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x060004F3 RID: 1267 RVA: 0x00013172 File Offset: 0x00011372
		// (set) Token: 0x060004F4 RID: 1268 RVA: 0x0001317A File Offset: 0x0001137A
		[DataSourceProperty]
		public InputKeyItemVM CloseInputKey
		{
			get
			{
				return this._closeInputKey;
			}
			set
			{
				if (value != this._closeInputKey)
				{
					this._closeInputKey = value;
					base.OnPropertyChangedWithValue<InputKeyItemVM>(value, "CloseInputKey");
				}
			}
		}

		// Token: 0x04000275 RID: 629
		private readonly Action _onClose;

		// Token: 0x04000276 RID: 630
		private readonly IEnumerable<GameplayCheatBase> _initialCheatList;

		// Token: 0x04000277 RID: 631
		private readonly TextObject _mainTitleText;

		// Token: 0x04000278 RID: 632
		private List<CheatGroupItemVM> _activeCheatGroups;

		// Token: 0x04000279 RID: 633
		private string _title;

		// Token: 0x0400027A RID: 634
		private string _buttonCloseLabel;

		// Token: 0x0400027B RID: 635
		private MBBindingList<CheatItemBaseVM> _cheats;

		// Token: 0x0400027C RID: 636
		private InputKeyItemVM _closeInputKey;
	}
}
