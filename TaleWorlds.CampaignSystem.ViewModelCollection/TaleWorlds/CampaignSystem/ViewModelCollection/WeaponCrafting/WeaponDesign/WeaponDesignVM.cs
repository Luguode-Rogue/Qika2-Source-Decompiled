using System;
using System.Collections.Generic;
using System.Linq;
using Helpers;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.CraftingSystem;
using TaleWorlds.CampaignSystem.GameState;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.ViewModelCollection.Inventory;
using TaleWorlds.CampaignSystem.ViewModelCollection.WeaponCrafting.WeaponDesign.Order;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Core.ViewModelCollection.Selector;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;

namespace TaleWorlds.CampaignSystem.ViewModelCollection.WeaponCrafting.WeaponDesign
{
	// Token: 0x02000114 RID: 276
	public class WeaponDesignVM : ViewModel
	{
		// Token: 0x0600184A RID: 6218 RVA: 0x0005CA50 File Offset: 0x0005AC50
		public WeaponDesignVM(Crafting crafting, ICraftingCampaignBehavior craftingBehavior, Action onRefresh, Action onWeaponCrafted, Func<CraftingAvailableHeroItemVM> getCurrentCraftingHero, Action<CraftingOrder> refreshHeroAvailabilities, Func<WeaponComponentData, ItemObject.ItemUsageSetFlags> getItemUsageSetFlags)
		{
			this._crafting = crafting;
			this._craftingBehavior = craftingBehavior;
			this._onRefresh = onRefresh;
			this._onWeaponCrafted = onWeaponCrafted;
			this._getCurrentCraftingHero = getCurrentCraftingHero;
			this._getItemUsageSetFlags = getItemUsageSetFlags;
			this._refreshHeroAvailabilities = refreshHeroAvailabilities;
			this.MaxDifficulty = 300;
			this._currentCraftingSkillText = new TextObject("{=LEiZWuZm}{SKILL_NAME}: {SKILL_VALUE}", null);
			this.PrimaryPropertyList = new MBBindingList<CraftingListPropertyItem>();
			this.DesignResultPropertyList = new MBBindingList<WeaponDesignResultPropertyItemVM>();
			this._pieceTierComparer = new WeaponDesignVM.PieceTierComparer();
			this.BladePieceList = new CraftingPieceListVM(new MBBindingList<CraftingPieceVM>(), CraftingPiece.PieceTypes.Blade, new Action<CraftingPiece.PieceTypes, bool>(this.OnSelectPieceType));
			this.GuardPieceList = new CraftingPieceListVM(new MBBindingList<CraftingPieceVM>(), CraftingPiece.PieceTypes.Guard, new Action<CraftingPiece.PieceTypes, bool>(this.OnSelectPieceType));
			this.HandlePieceList = new CraftingPieceListVM(new MBBindingList<CraftingPieceVM>(), CraftingPiece.PieceTypes.Handle, new Action<CraftingPiece.PieceTypes, bool>(this.OnSelectPieceType));
			this.PommelPieceList = new CraftingPieceListVM(new MBBindingList<CraftingPieceVM>(), CraftingPiece.PieceTypes.Pommel, new Action<CraftingPiece.PieceTypes, bool>(this.OnSelectPieceType));
			this.PieceLists = new MBBindingList<CraftingPieceListVM>
			{
				this.BladePieceList,
				this.GuardPieceList,
				this.HandlePieceList,
				this.PommelPieceList
			};
			this._pieceListsDictionary = new Dictionary<CraftingPiece.PieceTypes, CraftingPieceListVM>
			{
				{
					CraftingPiece.PieceTypes.Blade,
					this.BladePieceList
				},
				{
					CraftingPiece.PieceTypes.Guard,
					this.GuardPieceList
				},
				{
					CraftingPiece.PieceTypes.Handle,
					this.HandlePieceList
				},
				{
					CraftingPiece.PieceTypes.Pommel,
					this.PommelPieceList
				}
			};
			this._pieceVMs = new Dictionary<CraftingPiece, CraftingPieceVM>();
			this.TierFilters = new MBBindingList<TierFilterTypeVM>
			{
				new TierFilterTypeVM(WeaponDesignVM.CraftingPieceTierFilter.All, new Action<WeaponDesignVM.CraftingPieceTierFilter>(this.OnSelectPieceTierFilter), GameTexts.FindText("str_crafting_tier_filter_all", null).ToString()),
				new TierFilterTypeVM(WeaponDesignVM.CraftingPieceTierFilter.Tier1, new Action<WeaponDesignVM.CraftingPieceTierFilter>(this.OnSelectPieceTierFilter), GameTexts.FindText("str_tier_one", null).ToString()),
				new TierFilterTypeVM(WeaponDesignVM.CraftingPieceTierFilter.Tier2, new Action<WeaponDesignVM.CraftingPieceTierFilter>(this.OnSelectPieceTierFilter), GameTexts.FindText("str_tier_two", null).ToString()),
				new TierFilterTypeVM(WeaponDesignVM.CraftingPieceTierFilter.Tier3, new Action<WeaponDesignVM.CraftingPieceTierFilter>(this.OnSelectPieceTierFilter), GameTexts.FindText("str_tier_three", null).ToString()),
				new TierFilterTypeVM(WeaponDesignVM.CraftingPieceTierFilter.Tier4, new Action<WeaponDesignVM.CraftingPieceTierFilter>(this.OnSelectPieceTierFilter), GameTexts.FindText("str_tier_four", null).ToString()),
				new TierFilterTypeVM(WeaponDesignVM.CraftingPieceTierFilter.Tier5, new Action<WeaponDesignVM.CraftingPieceTierFilter>(this.OnSelectPieceTierFilter), GameTexts.FindText("str_tier_five", null).ToString())
			};
			this._templateComparer = new WeaponDesignVM.TemplateComparer();
			this._primaryUsages = CraftingTemplate.All.ToList<CraftingTemplate>();
			this._primaryUsages.Sort(this._templateComparer);
			this.SecondaryUsageSelector = new SelectorVM<CraftingSecondaryUsageItemVM>(new List<string>(), 0, null);
			this.CraftingOrderPopup = new CraftingOrderPopupVM(new Action<CraftingOrderItemVM>(this.OnCraftingOrderSelected), this._getCurrentCraftingHero, new Func<CraftingOrder, IEnumerable<CraftingStatData>>(this.GetOrderStatDatas));
			this.WeaponClassSelectionPopup = new WeaponClassSelectionPopupVM(this._primaryUsages, delegate(int x)
			{
				this.RefreshWeaponDesignMode(null, x, false);
			}, new Func<CraftingTemplate, int>(this.GetUnlockedPartsCount), new Func<CraftingTemplate, int>(this.GetUninspectedPartsCount));
			this.WeaponFlagIconsList = new MBBindingList<ItemFlagVM>();
			this.CraftedItemVisual = new ItemCollectionElementViewModel();
			CampaignEvents.CraftingPartUnlockedEvent.AddNonSerializedListener(this, new Action<CraftingPiece>(this.OnNewPieceUnlocked));
			this.CraftingHistory = new CraftingHistoryVM(this._crafting, this._craftingBehavior, delegate()
			{
				CraftingOrderItemVM activeCraftingOrder = this.ActiveCraftingOrder;
				if (activeCraftingOrder == null)
				{
					return null;
				}
				return activeCraftingOrder.CraftingOrder;
			}, new Action<WeaponDesignSelectorVM>(this.OnSelectItemFromHistory));
			this.RefreshWeaponDesignMode(null, -1, false);
			this._selectedWeaponClassIndex = this._primaryUsages.IndexOf(this._crafting.CurrentCraftingTemplate);
		}

		// Token: 0x0600184B RID: 6219 RVA: 0x0005CE2C File Offset: 0x0005B02C
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.ShowOnlyUnlockedPiecesHint = new HintViewModel(new TextObject("{=dOa7frHR}Show only unlocked pieces", null), null);
			this.ComponentSizeLbl = new TextObject("{=OkWLI5C8}Size:", null).ToString();
			this.AlternativeUsageText = new TextObject("{=13wo3QQB}Secondary", null).ToString();
			this.DefaultUsageText = new TextObject("{=ta4R2RR7}Primary", null).ToString();
			this.DifficultyText = GameTexts.FindText("str_difficulty", null).ToString();
			this.ScabbardHint = new HintViewModel(GameTexts.FindText("str_toggle_scabbard", null), null);
			this.RandomizeHint = new HintViewModel(GameTexts.FindText("str_randomize", null), null);
			this.UndoHint = new HintViewModel(GameTexts.FindText("str_undo", null), null);
			this.RedoHint = new HintViewModel(GameTexts.FindText("str_redo", null), null);
			this.DifficultyExplanationHint = new BasicTooltipViewModel(() => CampaignUIHelper.GetSmithingDifficultyTooltip());
			this.OrderDisabledReasonHint = new BasicTooltipViewModel(() => CampaignUIHelper.GetOrdersDisabledReasonTooltip(this.CraftingOrderPopup.CraftingOrders, this._getCurrentCraftingHero().Hero));
			this._primaryPropertyList.ApplyActionOnAllItems(delegate(CraftingListPropertyItem x)
			{
				x.RefreshValues();
			});
			CraftingPieceVM selectedBladePiece = this._selectedBladePiece;
			if (selectedBladePiece != null)
			{
				selectedBladePiece.RefreshValues();
			}
			CraftingPieceVM selectedGuardPiece = this._selectedGuardPiece;
			if (selectedGuardPiece != null)
			{
				selectedGuardPiece.RefreshValues();
			}
			CraftingPieceVM selectedHandlePiece = this._selectedHandlePiece;
			if (selectedHandlePiece != null)
			{
				selectedHandlePiece.RefreshValues();
			}
			CraftingPieceVM selectedPommelPiece = this._selectedPommelPiece;
			if (selectedPommelPiece != null)
			{
				selectedPommelPiece.RefreshValues();
			}
			this._secondaryUsageSelector.RefreshValues();
			this._craftingOrderPopup.RefreshValues();
			this.ChooseOrderText = this.CraftingOrderPopup.OrderCountText;
			this.ChooseWeaponTypeText = new TextObject("{=Gd6zuUwh}Free Build", null).ToString();
			this.CurrentCraftedWeaponTypeText = this._crafting.CurrentCraftingTemplate.TemplateName.ToString();
			this.CurrentCraftedWeaponTemplateId = this._crafting.CurrentCraftingTemplate.StringId;
		}

		// Token: 0x0600184C RID: 6220 RVA: 0x0005D028 File Offset: 0x0005B228
		public override void OnFinalize()
		{
			base.OnFinalize();
			CampaignEvents.CraftingPartUnlockedEvent.ClearListeners(this);
			CraftingHistoryVM craftingHistory = this.CraftingHistory;
			if (craftingHistory != null)
			{
				craftingHistory.OnFinalize();
			}
			ItemCollectionElementViewModel craftedItemVisual = this.CraftedItemVisual;
			if (craftedItemVisual != null)
			{
				craftedItemVisual.OnFinalize();
			}
			WeaponDesignResultPopupVM craftingResultPopup = this.CraftingResultPopup;
			if (craftingResultPopup != null)
			{
				craftingResultPopup.OnFinalize();
			}
			this.CraftedItemVisual = null;
		}

		// Token: 0x0600184D RID: 6221 RVA: 0x0005D080 File Offset: 0x0005B280
		internal void OnCraftingLogicRefreshed(Crafting newCraftingLogic)
		{
			this._crafting = newCraftingLogic;
			this.InitializeDefaultFromLogic();
		}

		// Token: 0x0600184E RID: 6222 RVA: 0x0005D090 File Offset: 0x0005B290
		private void FilterPieces(WeaponDesignVM.CraftingPieceTierFilter filter)
		{
			List<int> list = new List<int>();
			switch (filter)
			{
			case WeaponDesignVM.CraftingPieceTierFilter.None:
				goto IL_9B;
			case WeaponDesignVM.CraftingPieceTierFilter.Tier1:
				list.Add(1);
				goto IL_9B;
			case WeaponDesignVM.CraftingPieceTierFilter.Tier2:
				list.Add(2);
				goto IL_9B;
			case WeaponDesignVM.CraftingPieceTierFilter.Tier1 | WeaponDesignVM.CraftingPieceTierFilter.Tier2:
			case WeaponDesignVM.CraftingPieceTierFilter.Tier1 | WeaponDesignVM.CraftingPieceTierFilter.Tier3:
			case WeaponDesignVM.CraftingPieceTierFilter.Tier2 | WeaponDesignVM.CraftingPieceTierFilter.Tier3:
			case WeaponDesignVM.CraftingPieceTierFilter.Tier1 | WeaponDesignVM.CraftingPieceTierFilter.Tier2 | WeaponDesignVM.CraftingPieceTierFilter.Tier3:
				break;
			case WeaponDesignVM.CraftingPieceTierFilter.Tier3:
				list.Add(3);
				goto IL_9B;
			case WeaponDesignVM.CraftingPieceTierFilter.Tier4:
				list.Add(4);
				goto IL_9B;
			default:
				if (filter == WeaponDesignVM.CraftingPieceTierFilter.Tier5)
				{
					list.Add(5);
					goto IL_9B;
				}
				if (filter == WeaponDesignVM.CraftingPieceTierFilter.All)
				{
					list.AddRange(new int[]
					{
						1,
						2,
						3,
						4,
						5
					});
					goto IL_9B;
				}
				break;
			}
			Debug.FailedAssert("Invalid tier filter", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.CampaignSystem.ViewModelCollection\\Crafting\\WeaponDesign\\WeaponDesignVM.cs", "FilterPieces", 216);
			IL_9B:
			foreach (TierFilterTypeVM tierFilterTypeVM in this.TierFilters)
			{
				tierFilterTypeVM.IsSelected = filter.HasAllFlags(tierFilterTypeVM.FilterType);
			}
			foreach (CraftingPieceListVM craftingPieceListVM in this.PieceLists)
			{
				foreach (CraftingPieceVM craftingPieceVM in craftingPieceListVM.Pieces)
				{
					bool flag = list.Contains(craftingPieceVM.CraftingPiece.CraftingPiece.PieceTier);
					bool flag2 = this.ShowOnlyUnlockedPieces && !craftingPieceVM.PlayerHasPiece;
					craftingPieceVM.IsFilteredOut = (!flag || flag2);
				}
			}
			this._currentTierFilter = filter;
		}

		// Token: 0x0600184F RID: 6223 RVA: 0x0005D238 File Offset: 0x0005B438
		private void OnNewPieceUnlocked(CraftingPiece piece)
		{
			CraftingPieceVM craftingPieceVM;
			if (piece.IsValid && !piece.IsHiddenOnDesigner && this._pieceVMs.TryGetValue(piece, out craftingPieceVM))
			{
				craftingPieceVM.PlayerHasPiece = true;
				craftingPieceVM.IsNewlyUnlocked = true;
			}
		}

		// Token: 0x06001850 RID: 6224 RVA: 0x0005D274 File Offset: 0x0005B474
		private void InspectCraftingPiece(CraftingPiece craftingPiece)
		{
			CraftingPieceVM craftingPieceVM;
			if (this._pieceVMs.TryGetValue(craftingPiece, out craftingPieceVM) && craftingPieceVM.IsNewlyUnlocked)
			{
				this._viewDataTracker.RemoveCraftingPieceNewlyUnlockedList(craftingPiece);
				craftingPieceVM.IsNewlyUnlocked = false;
				this.PieceLists.ApplyActionOnAllItems(delegate(CraftingPieceListVM x)
				{
					x.Refresh();
				});
			}
		}

		// Token: 0x06001851 RID: 6225 RVA: 0x0005D2D8 File Offset: 0x0005B4D8
		private int GetUnlockedPartsCount(CraftingTemplate template)
		{
			return template.Pieces.Count((CraftingPiece piece) => this.IsPieceUnlocked(piece, template));
		}

		// Token: 0x06001852 RID: 6226 RVA: 0x0005D318 File Offset: 0x0005B518
		private int GetUninspectedPartsCount(CraftingTemplate template)
		{
			return template.Pieces.Count((CraftingPiece piece) => this._viewDataTracker.IsCraftingPieceNewlyUnlocked(piece) && this.IsPieceUnlocked(piece, template));
		}

		// Token: 0x06001853 RID: 6227 RVA: 0x0005D355 File Offset: 0x0005B555
		private bool IsPieceUnlocked(CraftingPiece piece, CraftingTemplate template)
		{
			return this._craftingBehavior.IsOpened(piece, template) && !string.IsNullOrEmpty(piece.MeshName);
		}

		// Token: 0x06001854 RID: 6228 RVA: 0x0005D376 File Offset: 0x0005B576
		private WeaponClassVM GetCurrentWeaponClass()
		{
			if (this._selectedWeaponClassIndex >= 0 && this._selectedWeaponClassIndex < this.WeaponClassSelectionPopup.WeaponClasses.Count)
			{
				return this.WeaponClassSelectionPopup.WeaponClasses[this._selectedWeaponClassIndex];
			}
			return null;
		}

		// Token: 0x06001855 RID: 6229 RVA: 0x0005D3B4 File Offset: 0x0005B5B4
		private void OnSelectItemFromHistory(WeaponDesignSelectorVM selector)
		{
			WeaponDesign design = selector.Design;
			if (design == null)
			{
				Debug.FailedAssert("History design returned null", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.CampaignSystem.ViewModelCollection\\Crafting\\WeaponDesign\\WeaponDesignVM.cs", "OnSelectItemFromHistory", 301);
				return;
			}
			ValueTuple<CraftingPiece, int>[] array = new ValueTuple<CraftingPiece, int>[design.UsedPieces.Length];
			for (int i = 0; i < design.UsedPieces.Length; i++)
			{
				array[i] = new ValueTuple<CraftingPiece, int>(design.UsedPieces[i].CraftingPiece, design.UsedPieces[i].ScalePercentage);
			}
			this.SetDesignManually(design.Template, array, true);
		}

		// Token: 0x06001856 RID: 6230 RVA: 0x0005D440 File Offset: 0x0005B640
		private void OnSelectPieceTierFilter(WeaponDesignVM.CraftingPieceTierFilter filter)
		{
			if (this._currentTierFilter != filter)
			{
				this.FilterPieces(filter);
			}
		}

		// Token: 0x06001857 RID: 6231 RVA: 0x0005D454 File Offset: 0x0005B654
		private void OnSelectPieceType(CraftingPiece.PieceTypes pieceType, bool fromClick = false)
		{
			foreach (CraftingPieceListVM craftingPieceListVM in this.PieceLists)
			{
				craftingPieceListVM.Refresh();
				if (craftingPieceListVM.PieceType == pieceType)
				{
					craftingPieceListVM.IsSelected = true;
					this.ActivePieceList = craftingPieceListVM;
				}
				else
				{
					craftingPieceListVM.IsSelected = false;
				}
			}
			this.SelectedPieceTypeIndex = (int)pieceType;
			base.OnPropertyChanged("ActivePieceSize");
		}

		// Token: 0x06001858 RID: 6232 RVA: 0x0005D4D4 File Offset: 0x0005B6D4
		private void SelectDefaultPiecesForCurrentTemplate()
		{
			CraftingOrderItemVM activeCraftingOrder = this.ActiveCraftingOrder;
			string text = (activeCraftingOrder != null) ? activeCraftingOrder.CraftingOrder.GetStatWeapon().WeaponDescriptionId : null;
			WeaponDescription statWeaponUsage = (text != null) ? MBObjectManager.Instance.GetObject<WeaponDescription>(text) : null;
			WeaponClassVM currentWeaponClass = this.GetCurrentWeaponClass();
			this._shouldRecordHistory = false;
			this._isAutoSelectingPieces = true;
			Func<CraftingPieceVM, bool> <>9__3;
			foreach (CraftingPieceListVM craftingPieceListVM in this.PieceLists)
			{
				if (this._crafting.CurrentCraftingTemplate.IsPieceTypeUsable(craftingPieceListVM.PieceType))
				{
					CraftingPieceVM craftingPieceVM = null;
					if (this.IsInFreeMode && currentWeaponClass != null)
					{
						string selectedPieceID = currentWeaponClass.GetSelectedPieceData(craftingPieceListVM.PieceType);
						craftingPieceVM = craftingPieceListVM.Pieces.FirstOrDefault((CraftingPieceVM p) => p.CraftingPiece.CraftingPiece.StringId == selectedPieceID);
					}
					if (craftingPieceVM == null)
					{
						IOrderedEnumerable<CraftingPieceVM> source = from p in craftingPieceListVM.Pieces
						orderby p.PlayerHasPiece descending, !p.IsNewlyUnlocked descending
						select p;
						Func<CraftingPieceVM, bool> keySelector;
						if ((keySelector = <>9__3) == null)
						{
							keySelector = (<>9__3 = ((CraftingPieceVM p) => statWeaponUsage == null || statWeaponUsage.AvailablePieces.Any((CraftingPiece x) => x.StringId == p.CraftingPiece.CraftingPiece.StringId)));
						}
						craftingPieceVM = source.ThenByDescending(keySelector).FirstOrDefault<CraftingPieceVM>();
					}
					if (craftingPieceVM != null)
					{
						craftingPieceVM.ExecuteSelect();
					}
				}
			}
			this._shouldRecordHistory = true;
			this._isAutoSelectingPieces = false;
		}

		// Token: 0x06001859 RID: 6233 RVA: 0x0005D678 File Offset: 0x0005B878
		private void InitializeDefaultFromLogic()
		{
			this.PrimaryPropertyList.Clear();
			this.BladePieceList.Pieces.Clear();
			this.GuardPieceList.Pieces.Clear();
			this.HandlePieceList.Pieces.Clear();
			this.PommelPieceList.Pieces.Clear();
			this.SelectedBladePiece = new CraftingPieceVM();
			this.SelectedGuardPiece = new CraftingPieceVM();
			this.SelectedHandlePiece = new CraftingPieceVM();
			this.SelectedPommelPiece = new CraftingPieceVM();
			this._pieceVMs.Clear();
			bool flag = Campaign.Current.GameMode == CampaignGameMode.Tutorial;
			foreach (CraftingPieceListVM craftingPieceListVM in this.PieceLists)
			{
				if (this._crafting.CurrentCraftingTemplate.IsPieceTypeUsable(craftingPieceListVM.PieceType))
				{
					int pieceType = (int)craftingPieceListVM.PieceType;
					for (int i = 0; i < this._crafting.UsablePiecesList[pieceType].Count; i++)
					{
						WeaponDesignElement weaponDesignElement = this._crafting.UsablePiecesList[pieceType][i];
						if (flag || !weaponDesignElement.CraftingPiece.IsHiddenOnDesigner)
						{
							bool flag2 = this._craftingBehavior.IsOpened(weaponDesignElement.CraftingPiece, this._crafting.CurrentCraftingTemplate);
							CraftingPieceVM craftingPieceVM = new CraftingPieceVM(new Action<CraftingPieceVM>(this.OnSetItemPieceManually), new Action<CraftingPiece>(this.InspectCraftingPiece), this._crafting.CurrentCraftingTemplate.StringId, this._crafting.UsablePiecesList[pieceType][i], pieceType, i, flag2);
							craftingPieceListVM.Pieces.Add(craftingPieceVM);
							craftingPieceVM.IsNewlyUnlocked = (flag2 && this._viewDataTracker.IsCraftingPieceNewlyUnlocked(weaponDesignElement.CraftingPiece));
							if (this._crafting.SelectedPieces[pieceType].CraftingPiece == craftingPieceVM.CraftingPiece.CraftingPiece)
							{
								craftingPieceListVM.SelectedPiece = craftingPieceVM;
								craftingPieceVM.IsSelected = true;
							}
							this._pieceVMs.Add(this._crafting.UsablePiecesList[pieceType][i].CraftingPiece, craftingPieceVM);
						}
					}
					craftingPieceListVM.Pieces.Sort(this._pieceTierComparer);
				}
			}
			CraftingPieceListVM craftingPieceListVM2 = this.PieceLists.FirstOrDefault((CraftingPieceListVM x) => x.PieceType == CraftingPiece.PieceTypes.Blade);
			this.SelectedBladePiece = ((craftingPieceListVM2 != null) ? craftingPieceListVM2.SelectedPiece : null);
			CraftingPieceListVM craftingPieceListVM3 = this.PieceLists.FirstOrDefault((CraftingPieceListVM x) => x.PieceType == CraftingPiece.PieceTypes.Guard);
			this.SelectedGuardPiece = ((craftingPieceListVM3 != null) ? craftingPieceListVM3.SelectedPiece : null);
			CraftingPieceListVM craftingPieceListVM4 = this.PieceLists.FirstOrDefault((CraftingPieceListVM x) => x.PieceType == CraftingPiece.PieceTypes.Handle);
			this.SelectedHandlePiece = ((craftingPieceListVM4 != null) ? craftingPieceListVM4.SelectedPiece : null);
			CraftingPieceListVM craftingPieceListVM5 = this.PieceLists.FirstOrDefault((CraftingPieceListVM x) => x.PieceType == CraftingPiece.PieceTypes.Pommel);
			this.SelectedPommelPiece = ((craftingPieceListVM5 != null) ? craftingPieceListVM5.SelectedPiece : null);
			this.ItemName = this._crafting.CraftedWeaponName.ToString();
			this.PommelSize = 0;
			this.GuardSize = 0;
			this.HandleSize = 0;
			this.BladeSize = 0;
			this.RefreshPieceFlags();
			this.RefreshItem();
			this.RefreshAlternativeUsageList();
		}

		// Token: 0x0600185A RID: 6234 RVA: 0x0005DA04 File Offset: 0x0005BC04
		private void RefreshPieceFlags()
		{
			foreach (CraftingPieceListVM craftingPieceListVM in this.PieceLists)
			{
				craftingPieceListVM.IsEnabled = this._crafting.CurrentCraftingTemplate.IsPieceTypeUsable(craftingPieceListVM.PieceType);
				foreach (CraftingPieceVM craftingPieceVM in craftingPieceListVM.Pieces)
				{
					craftingPieceVM.RefreshFlagIcons();
					if (craftingPieceListVM.PieceType == CraftingPiece.PieceTypes.Blade)
					{
						this.AddClassFlagsToPiece(craftingPieceVM);
					}
				}
			}
			this.RefreshWeaponFlags();
		}

		// Token: 0x0600185B RID: 6235 RVA: 0x0005DAB8 File Offset: 0x0005BCB8
		private void AddClassFlagsToPiece(CraftingPieceVM piece)
		{
			WeaponComponentData weaponWithUsageIndex = this._crafting.GetCurrentCraftedItemObject(false, null).GetWeaponWithUsageIndex(this.SecondaryUsageSelector.SelectedIndex);
			int indexOfUsageDataWithId = this._crafting.CurrentCraftingTemplate.GetIndexOfUsageDataWithId(weaponWithUsageIndex.WeaponDescriptionId);
			WeaponDescription weaponDescription = this._crafting.CurrentCraftingTemplate.WeaponDescriptions.ElementAtOrDefault(indexOfUsageDataWithId);
			if (weaponDescription != null)
			{
				using (List<ValueTuple<string, TextObject>>.Enumerator enumerator = CampaignUIHelper.GetWeaponFlagDetails(weaponDescription.WeaponFlags, null).GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						ValueTuple<string, TextObject> flagPath = enumerator.Current;
						if (!piece.ItemAttributeIcons.Any((CraftingItemFlagVM x) => x.Icon.Contains(flagPath.Item1)))
						{
							piece.ItemAttributeIcons.Add(new CraftingItemFlagVM(flagPath.Item1, flagPath.Item2, false));
						}
					}
				}
			}
			using (List<ValueTuple<string, TextObject>>.Enumerator enumerator = CampaignUIHelper.GetFlagDetailsForWeapon(weaponWithUsageIndex, this._getItemUsageSetFlags(weaponWithUsageIndex), null).GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					ValueTuple<string, TextObject> usageFlag = enumerator.Current;
					if (!piece.ItemAttributeIcons.Any((CraftingItemFlagVM x) => x.Icon.Contains(usageFlag.Item1)))
					{
						piece.ItemAttributeIcons.Add(new CraftingItemFlagVM(usageFlag.Item1, usageFlag.Item2, false));
					}
				}
			}
		}

		// Token: 0x0600185C RID: 6236 RVA: 0x0005DC44 File Offset: 0x0005BE44
		private void UpdateSecondaryUsageIndex(SelectorVM<CraftingSecondaryUsageItemVM> selector)
		{
			if (selector.SelectedIndex != -1)
			{
				this.RefreshStats();
				this.RefreshPieceFlags();
			}
		}

		// Token: 0x0600185D RID: 6237 RVA: 0x0005DC5C File Offset: 0x0005BE5C
		private MBBindingList<WeaponDesignResultPropertyItemVM> GetResultPropertyList(CraftingSecondaryUsageItemVM usageItem)
		{
			MBBindingList<WeaponDesignResultPropertyItemVM> mbbindingList = new MBBindingList<WeaponDesignResultPropertyItemVM>();
			if (usageItem == null)
			{
				return mbbindingList;
			}
			int usageIndex = usageItem.UsageIndex;
			this.TrySetSecondaryUsageIndex(usageIndex);
			this.RefreshStats();
			ItemModifier currentItemModifier = this._craftingBehavior.GetCurrentItemModifier();
			foreach (CraftingListPropertyItem craftingListPropertyItem in this.PrimaryPropertyList)
			{
				float changeAmount = 0f;
				bool showFloatingPoint = craftingListPropertyItem.Type == CraftingTemplate.CraftingStatTypes.Weight;
				if (currentItemModifier != null)
				{
					float num = craftingListPropertyItem.PropertyValue;
					if (craftingListPropertyItem.Type == CraftingTemplate.CraftingStatTypes.SwingDamage)
					{
						num = (float)currentItemModifier.ModifyDamage((int)craftingListPropertyItem.PropertyValue);
					}
					else if (craftingListPropertyItem.Type == CraftingTemplate.CraftingStatTypes.SwingSpeed)
					{
						num = (float)currentItemModifier.ModifySpeed((int)craftingListPropertyItem.PropertyValue);
					}
					else if (craftingListPropertyItem.Type == CraftingTemplate.CraftingStatTypes.ThrustDamage)
					{
						num = (float)currentItemModifier.ModifyDamage((int)craftingListPropertyItem.PropertyValue);
					}
					else if (craftingListPropertyItem.Type == CraftingTemplate.CraftingStatTypes.ThrustSpeed)
					{
						num = (float)currentItemModifier.ModifySpeed((int)craftingListPropertyItem.PropertyValue);
					}
					else if (craftingListPropertyItem.Type == CraftingTemplate.CraftingStatTypes.Handling)
					{
						num = (float)currentItemModifier.ModifySpeed((int)craftingListPropertyItem.PropertyValue);
					}
					if (num != craftingListPropertyItem.PropertyValue)
					{
						changeAmount = num - craftingListPropertyItem.PropertyValue;
					}
				}
				if (this.IsInOrderMode)
				{
					mbbindingList.Add(new WeaponDesignResultPropertyItemVM(craftingListPropertyItem.Description, craftingListPropertyItem.PropertyValue, craftingListPropertyItem.TargetValue, changeAmount, showFloatingPoint, craftingListPropertyItem.IsExceedingBeneficial, true));
				}
				else
				{
					mbbindingList.Add(new WeaponDesignResultPropertyItemVM(craftingListPropertyItem.Description, craftingListPropertyItem.PropertyValue, changeAmount, showFloatingPoint));
				}
			}
			return mbbindingList;
		}

		// Token: 0x0600185E RID: 6238 RVA: 0x0005DDFC File Offset: 0x0005BFFC
		public void SelectPrimaryWeaponClass(CraftingTemplate template)
		{
			int selectedWeaponClassIndex = this._primaryUsages.IndexOf(template);
			this._selectedWeaponClassIndex = selectedWeaponClassIndex;
			if (this._crafting.CurrentCraftingTemplate != template)
			{
				CraftingHelper.ChangeCurrentCraftingTemplate(template);
				return;
			}
			this.AddHistoryKey();
		}

		// Token: 0x0600185F RID: 6239 RVA: 0x0005DE38 File Offset: 0x0005C038
		private void RefreshWeaponDesignMode(CraftingOrderItemVM orderToSelect, int classIndex = -1, bool doNotAutoSelectPieces = false)
		{
			bool flag = false;
			CraftingTemplate selectedCraftingTemplate = null;
			this.SecondaryUsageSelector.SelectedIndex = 0;
			if (orderToSelect != null)
			{
				this.IsInOrderMode = true;
				this.ActiveCraftingOrder = orderToSelect;
				selectedCraftingTemplate = orderToSelect.CraftingOrder.PreCraftedWeaponDesignItem.WeaponDesign.Template;
				this.SelectPrimaryWeaponClass(selectedCraftingTemplate);
				flag = true;
			}
			else
			{
				this.IsInOrderMode = false;
				this.ActiveCraftingOrder = null;
				if (classIndex >= 0)
				{
					selectedCraftingTemplate = this._primaryUsages[classIndex];
					this.SelectPrimaryWeaponClass(selectedCraftingTemplate);
					flag = true;
				}
			}
			this.WeaponClassSelectionPopup.WeaponClasses.FirstOrDefault((WeaponClassVM x) => x.Template == selectedCraftingTemplate);
			this.CraftingOrderPopup.RefreshOrders();
			this.CraftingHistory.RefreshAvailability();
			this.IsOrderButtonActive = this.CraftingOrderPopup.HasEnabledOrders;
			Action onRefresh = this._onRefresh;
			if (onRefresh != null)
			{
				onRefresh();
			}
			Action<CraftingOrder> refreshHeroAvailabilities = this._refreshHeroAvailabilities;
			if (refreshHeroAvailabilities != null)
			{
				CraftingOrderItemVM activeCraftingOrder = this.ActiveCraftingOrder;
				refreshHeroAvailabilities((activeCraftingOrder != null) ? activeCraftingOrder.CraftingOrder : null);
			}
			if (!flag)
			{
				this.InitializeDefaultFromLogic();
			}
			this.RefreshValues();
			this.RefreshItem();
			this.OnSelectPieceType(CraftingPiece.PieceTypes.Blade, false);
			this.FilterPieces(this._currentTierFilter);
			this.RefreshCurrentHeroSkillLevel();
			if (!doNotAutoSelectPieces)
			{
				this.SelectDefaultPiecesForCurrentTemplate();
			}
		}

		// Token: 0x06001860 RID: 6240 RVA: 0x0005DF7E File Offset: 0x0005C17E
		private void OnCraftingOrderSelected(CraftingOrderItemVM selectedOrder)
		{
			this.RefreshWeaponDesignMode(selectedOrder, -1, false);
		}

		// Token: 0x06001861 RID: 6241 RVA: 0x0005DF8C File Offset: 0x0005C18C
		public void ExecuteOpenOrderPopup()
		{
			this.CraftingOrderPopup.ExecuteOpenPopup();
			MBBindingList<CraftingOrderItemVM> craftingOrders = this.CraftingOrderPopup.CraftingOrders;
			CraftingOrderItemVM craftingOrderItemVM = (craftingOrders != null) ? craftingOrders.FirstOrDefault(delegate(CraftingOrderItemVM x)
			{
				CraftingOrder craftingOrder = x.CraftingOrder;
				CraftingOrderItemVM activeCraftingOrder = this.ActiveCraftingOrder;
				return craftingOrder == ((activeCraftingOrder != null) ? activeCraftingOrder.CraftingOrder : null);
			}) : null;
			if (craftingOrderItemVM != null)
			{
				craftingOrderItemVM.IsSelected = true;
			}
		}

		// Token: 0x06001862 RID: 6242 RVA: 0x0005DFD2 File Offset: 0x0005C1D2
		public void ExecuteCloseOrderPopup()
		{
			this.CraftingOrderPopup.IsVisible = false;
		}

		// Token: 0x06001863 RID: 6243 RVA: 0x0005DFE0 File Offset: 0x0005C1E0
		public void ExecuteOpenOrdersTab()
		{
			if (this.IsInFreeMode)
			{
				MBBindingList<CraftingOrderItemVM> craftingOrders = this.CraftingOrderPopup.CraftingOrders;
				CraftingOrderItemVM craftingOrderItemVM;
				if (craftingOrders == null)
				{
					craftingOrderItemVM = null;
				}
				else
				{
					craftingOrderItemVM = craftingOrders.FirstOrDefault((CraftingOrderItemVM x) => x.IsEnabled);
				}
				CraftingOrderItemVM craftingOrderItemVM2 = craftingOrderItemVM;
				if (craftingOrderItemVM2 != null)
				{
					this.CraftingOrderPopup.SelectOrder(craftingOrderItemVM2);
				}
				else
				{
					this.CraftingOrderPopup.ExecuteOpenPopup();
				}
				Game game = Game.Current;
				if (game == null)
				{
					return;
				}
				game.EventManager.TriggerEvent<CraftingOrderTabOpenedEvent>(new CraftingOrderTabOpenedEvent(true));
			}
		}

		// Token: 0x06001864 RID: 6244 RVA: 0x0005E062 File Offset: 0x0005C262
		public void ExecuteOpenWeaponClassSelectionPopup()
		{
			this.WeaponClassSelectionPopup.WeaponClasses.ApplyActionOnAllItems(delegate(WeaponClassVM x)
			{
				x.IsSelected = (x.SelectionIndex == this._selectedWeaponClassIndex);
			});
			this.WeaponClassSelectionPopup.ExecuteOpenPopup();
		}

		// Token: 0x06001865 RID: 6245 RVA: 0x0005E08C File Offset: 0x0005C28C
		public void ExecuteOpenFreeBuildTab()
		{
			if (this.IsInOrderMode)
			{
				this.WeaponClassSelectionPopup.WeaponClasses.ApplyActionOnAllItems(delegate(WeaponClassVM x)
				{
					x.IsSelected = false;
				});
				this.WeaponClassSelectionPopup.ExecuteSelectWeaponClass(0);
				Game game = Game.Current;
				if (game == null)
				{
					return;
				}
				game.EventManager.TriggerEvent<CraftingOrderTabOpenedEvent>(new CraftingOrderTabOpenedEvent(false));
			}
		}

		// Token: 0x06001866 RID: 6246 RVA: 0x0005E0F8 File Offset: 0x0005C2F8
		public void CreateCraftingResultPopup()
		{
			this.CraftedItemVisual.StringId = this.CraftedItemObject.StringId;
			this.IsWeaponCivilian = this.CraftedItemObject.IsCivilian;
			WeaponDesignResultPopupVM craftingResultPopup = this.CraftingResultPopup;
			if (craftingResultPopup != null)
			{
				craftingResultPopup.OnFinalize();
			}
			ItemObject craftedItemObject = this.CraftedItemObject;
			TextObject craftedWeaponName = this._crafting.CraftedWeaponName;
			Action onFinalize = new Action(this.ExecuteFinalizeCrafting);
			Crafting crafting = this._crafting;
			CraftingOrderItemVM activeCraftingOrder = this.ActiveCraftingOrder;
			this.CraftingResultPopup = new WeaponDesignResultPopupVM(craftedItemObject, craftedWeaponName, onFinalize, crafting, (activeCraftingOrder != null) ? activeCraftingOrder.CraftingOrder : null, this._craftedItemVisual, this.WeaponFlagIconsList, new Func<CraftingSecondaryUsageItemVM, MBBindingList<WeaponDesignResultPropertyItemVM>>(this.GetResultPropertyList), new Action<CraftingSecondaryUsageItemVM>(this.OnSecondaryUsageChangedFromPopup));
		}

		// Token: 0x06001867 RID: 6247 RVA: 0x0005E1A4 File Offset: 0x0005C3A4
		private void OnSecondaryUsageChangedFromPopup(CraftingSecondaryUsageItemVM usage)
		{
			for (int i = 0; i < this.SecondaryUsageSelector.ItemList.Count; i++)
			{
				if (this.SecondaryUsageSelector.ItemList[i].UsageIndex == usage.UsageIndex)
				{
					this.SecondaryUsageSelector.SelectedIndex = i;
					return;
				}
			}
		}

		// Token: 0x06001868 RID: 6248 RVA: 0x0005E1F7 File Offset: 0x0005C3F7
		public void ExecuteToggleShowOnlyUnlockedPieces()
		{
			this.ShowOnlyUnlockedPieces = !this.ShowOnlyUnlockedPieces;
			this.FilterPieces(this._currentTierFilter);
		}

		// Token: 0x06001869 RID: 6249 RVA: 0x0005E214 File Offset: 0x0005C414
		public void ExecuteUndo()
		{
			if (this._crafting.Undo())
			{
				Action onRefresh = this._onRefresh;
				if (onRefresh != null)
				{
					onRefresh();
				}
				this._updatePiece = false;
				int i2;
				int i;
				for (i = 0; i < 4; i = i2 + 1)
				{
					CraftingPiece.PieceTypes j = (CraftingPiece.PieceTypes)i;
					if (this._crafting.CurrentCraftingTemplate.IsPieceTypeUsable(j))
					{
						CraftingPieceVM piece2 = this._pieceListsDictionary[j].Pieces.First((CraftingPieceVM piece) => piece.CraftingPiece.CraftingPiece == this._crafting.SelectedPieces[i].CraftingPiece);
						this.OnSetItemPiece(piece2, 0, true, false);
					}
					i2 = i;
				}
				this.RefreshItem();
				this._updatePiece = true;
			}
		}

		// Token: 0x0600186A RID: 6250 RVA: 0x0005E2CC File Offset: 0x0005C4CC
		public void ExecuteRedo()
		{
			if (this._crafting.Redo())
			{
				Action onRefresh = this._onRefresh;
				if (onRefresh != null)
				{
					onRefresh();
				}
				this._updatePiece = false;
				int i2;
				int i;
				for (i = 0; i < 4; i = i2 + 1)
				{
					CraftingPiece.PieceTypes j = (CraftingPiece.PieceTypes)i;
					if (this._crafting.CurrentCraftingTemplate.IsPieceTypeUsable(j))
					{
						CraftingPieceVM piece2 = this._pieceListsDictionary[j].Pieces.First((CraftingPieceVM piece) => piece.CraftingPiece.CraftingPiece == this._crafting.SelectedPieces[i].CraftingPiece);
						this.OnSetItemPiece(piece2, 0, true, false);
					}
					i2 = i;
				}
				this.RefreshItem();
				this._updatePiece = true;
			}
		}

		// Token: 0x0600186B RID: 6251 RVA: 0x0005E384 File Offset: 0x0005C584
		internal void OnCraftingHeroChanged(CraftingAvailableHeroItemVM newHero)
		{
			this.RefreshCurrentHeroSkillLevel();
			this.RefreshDifficulty();
			this.CraftingOrderPopup.RefreshOrders();
			this.IsOrderButtonActive = this.CraftingOrderPopup.HasEnabledOrders;
		}

		// Token: 0x0600186C RID: 6252 RVA: 0x0005E3B0 File Offset: 0x0005C5B0
		public void ChangeModeIfHeroIsUnavailable()
		{
			CraftingAvailableHeroItemVM craftingAvailableHeroItemVM = this._getCurrentCraftingHero();
			if (this.IsInOrderMode && craftingAvailableHeroItemVM.IsDisabled)
			{
				this.RefreshWeaponDesignMode(null, -1, false);
			}
		}

		// Token: 0x0600186D RID: 6253 RVA: 0x0005E3E4 File Offset: 0x0005C5E4
		public void ExecuteBeginHeroHint()
		{
			CraftingOrderItemVM activeCraftingOrder = this._activeCraftingOrder;
			if (((activeCraftingOrder != null) ? activeCraftingOrder.CraftingOrder.OrderOwner : null) != null)
			{
				InformationManager.ShowTooltip(typeof(Hero), new object[]
				{
					this._activeCraftingOrder.CraftingOrder.OrderOwner,
					false
				});
			}
		}

		// Token: 0x0600186E RID: 6254 RVA: 0x0005E43B File Offset: 0x0005C63B
		public void ExecuteEndHeroHint()
		{
			MBInformationManager.HideInformations();
		}

		// Token: 0x0600186F RID: 6255 RVA: 0x0005E444 File Offset: 0x0005C644
		public void ExecuteRandomize()
		{
			for (int i = 0; i < 4; i++)
			{
				CraftingPiece.PieceTypes pieceTypes = (CraftingPiece.PieceTypes)i;
				if (this._crafting.CurrentCraftingTemplate.IsPieceTypeUsable(pieceTypes))
				{
					CraftingPieceVM randomElementWithPredicate = this._pieceListsDictionary[pieceTypes].Pieces.GetRandomElementWithPredicate((CraftingPieceVM p) => p.PlayerHasPiece);
					if (randomElementWithPredicate != null)
					{
						this.OnSetItemPiece(randomElementWithPredicate, (int)(90f + MBRandom.RandomFloat * 20f), false, true);
					}
				}
			}
			this._updatePiece = false;
			this.RefreshItem();
			this.AddHistoryKey();
			this._updatePiece = true;
		}

		// Token: 0x06001870 RID: 6256 RVA: 0x0005E4E0 File Offset: 0x0005C6E0
		public void ExecuteChangeScabbardVisibility()
		{
			if (!this._crafting.CurrentCraftingTemplate.UseWeaponAsHolsterMesh)
			{
				this.IsScabbardVisible = !this.IsScabbardVisible;
			}
		}

		// Token: 0x06001871 RID: 6257 RVA: 0x0005E504 File Offset: 0x0005C704
		public void SelectWeapon(ItemObject itemObject)
		{
			this._crafting.SwitchToCraftedItem(itemObject);
			Action onRefresh = this._onRefresh;
			if (onRefresh != null)
			{
				onRefresh();
			}
			this._updatePiece = false;
			int i;
			int i2;
			for (i = 0; i < 4; i = i2 + 1)
			{
				CraftingPiece.PieceTypes j = (CraftingPiece.PieceTypes)i;
				if (this._crafting.CurrentCraftingTemplate.IsPieceTypeUsable(j))
				{
					CraftingPieceVM piece2 = this._pieceListsDictionary[j].Pieces.First((CraftingPieceVM piece) => piece.CraftingPiece.CraftingPiece == this._crafting.CurrentWeaponDesign.UsedPieces[i].CraftingPiece);
					this.OnSetItemPiece(piece2, this._crafting.CurrentWeaponDesign.UsedPieces[i].ScalePercentage, true, false);
				}
				i2 = i;
			}
			this.RefreshItem();
			this.AddHistoryKey();
			this._updatePiece = true;
		}

		// Token: 0x06001872 RID: 6258 RVA: 0x0005E5DC File Offset: 0x0005C7DC
		public bool CanCompleteOrder()
		{
			bool result = true;
			if (this.IsInOrderMode)
			{
				ItemObject currentCraftedItemObject = this._crafting.GetCurrentCraftedItemObject(false, null);
				result = this.ActiveCraftingOrder.CraftingOrder.CanHeroCompleteOrder(this._getCurrentCraftingHero().Hero, currentCraftedItemObject);
			}
			return result;
		}

		// Token: 0x06001873 RID: 6259 RVA: 0x0005E624 File Offset: 0x0005C824
		public void ExecuteFinalizeCrafting()
		{
			if (this._craftingBehavior != null && Campaign.Current.GameMode == CampaignGameMode.Campaign)
			{
				if (GameStateManager.Current.ActiveState is CraftingState)
				{
					if (this.IsInOrderMode)
					{
						this._craftingBehavior.CompleteOrder(Settlement.CurrentSettlement.Town, this.ActiveCraftingOrder.CraftingOrder, this.CraftedItemObject, this._getCurrentCraftingHero().Hero);
						this.CraftedItemObject = null;
						this.CraftingOrderPopup.RefreshOrders();
						CraftingOrderItemVM craftingOrderItemVM = this.CraftingOrderPopup.CraftingOrders.FirstOrDefault((CraftingOrderItemVM x) => x.IsEnabled);
						if (craftingOrderItemVM != null)
						{
							this.CraftingOrderPopup.SelectOrder(craftingOrderItemVM);
						}
						else
						{
							this.ExecuteOpenFreeBuildTab();
						}
					}
					else
					{
						int bladeSize = this.BladeSize;
						int guardSize = this.GuardSize;
						int handleSize = this.HandleSize;
						int pommelSize = this.PommelSize;
						this.RefreshWeaponDesignMode(null, this._selectedWeaponClassIndex, false);
						this.BladeSize = bladeSize;
						this.GuardSize = guardSize;
						this.HandleSize = handleSize;
						this.PommelSize = pommelSize;
					}
				}
				this.IsInFinalCraftingStage = false;
			}
			TextObject textObject = new TextObject("{=uZhHh7pm}Crafted {CURR_TEMPLATE_NAME}", null);
			textObject.SetTextVariable("CURR_TEMPLATE_NAME", this._crafting.CurrentCraftingTemplate.TemplateName);
			this._crafting.SetCraftedWeaponName(textObject);
		}

		// Token: 0x06001874 RID: 6260 RVA: 0x0005E781 File Offset: 0x0005C981
		private bool DoesCurrentItemHaveSecondaryUsage(int usageIndex)
		{
			return usageIndex >= 0 && usageIndex < this._crafting.GetCurrentCraftedItemObject(false, null).Weapons.Count;
		}

		// Token: 0x06001875 RID: 6261 RVA: 0x0005E7A4 File Offset: 0x0005C9A4
		private void TrySetSecondaryUsageIndex(int usageIndex)
		{
			int num = 0;
			if (this.DoesCurrentItemHaveSecondaryUsage(usageIndex))
			{
				CraftingSecondaryUsageItemVM craftingSecondaryUsageItemVM = this.SecondaryUsageSelector.ItemList.FirstOrDefault((CraftingSecondaryUsageItemVM x) => x.UsageIndex == usageIndex);
				if (craftingSecondaryUsageItemVM != null)
				{
					num = craftingSecondaryUsageItemVM.SelectorIndex;
				}
			}
			if (num >= 0 && num < this.SecondaryUsageSelector.ItemList.Count)
			{
				this.SecondaryUsageSelector.SelectedIndex = num;
				this.SecondaryUsageSelector.ItemList[num].IsSelected = true;
			}
		}

		// Token: 0x06001876 RID: 6262 RVA: 0x0005E830 File Offset: 0x0005CA30
		private void RefreshAlternativeUsageList()
		{
			int usageIndex = this.SecondaryUsageSelector.SelectedIndex;
			this.SecondaryUsageSelector.Refresh(new List<string>(), 0, new Action<SelectorVM<CraftingSecondaryUsageItemVM>>(this.UpdateSecondaryUsageIndex));
			MBReadOnlyList<WeaponComponentData> weapons = this._crafting.GetCurrentCraftedItemObject(false, null).Weapons;
			int num = 0;
			for (int i = 0; i < weapons.Count; i++)
			{
				if (CampaignUIHelper.IsItemUsageApplicable(weapons[i]))
				{
					TextObject name = GameTexts.FindText("str_weapon_usage", weapons[i].WeaponDescriptionId);
					this.SecondaryUsageSelector.AddItem(new CraftingSecondaryUsageItemVM(name, num, i, this.SecondaryUsageSelector));
					CraftingOrderItemVM activeCraftingOrder = this.ActiveCraftingOrder;
					if (((activeCraftingOrder != null) ? activeCraftingOrder.CraftingOrder.GetStatWeapon().WeaponDescriptionId : null) == weapons[i].WeaponDescriptionId)
					{
						usageIndex = num;
					}
					num++;
				}
			}
			this.TrySetSecondaryUsageIndex(usageIndex);
		}

		// Token: 0x06001877 RID: 6263 RVA: 0x0005E90C File Offset: 0x0005CB0C
		private void RefreshStats()
		{
			if (!this.DoesCurrentItemHaveSecondaryUsage(this.SecondaryUsageSelector.SelectedIndex))
			{
				this.TrySetSecondaryUsageIndex(0);
			}
			List<CraftingStatData> list = this._crafting.GetStatDatas(this.SecondaryUsageSelector.SelectedIndex).ToList<CraftingStatData>();
			WeaponComponentData weaponComponentData = this.IsInOrderMode ? this.ActiveCraftingOrder.CraftingOrder.GetStatWeapon() : null;
			IEnumerable<CraftingStatData> enumerable = this.IsInOrderMode ? this.GetOrderStatDatas(this.ActiveCraftingOrder.CraftingOrder) : null;
			ItemObject currentCraftedItemObject = this._crafting.GetCurrentCraftedItemObject(false, null);
			WeaponComponentData weaponWithUsageIndex = currentCraftedItemObject.GetWeaponWithUsageIndex(this.SecondaryUsageSelector.SelectedIndex);
			bool flag = weaponComponentData == null || weaponComponentData.WeaponDescriptionId == weaponWithUsageIndex.WeaponDescriptionId;
			if (enumerable != null)
			{
				using (IEnumerator<CraftingStatData> enumerator = enumerable.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						CraftingStatData orderStatData = enumerator.Current;
						if (!list.Any((CraftingStatData x) => x.Type == orderStatData.Type && x.DamageType == orderStatData.DamageType))
						{
							if ((orderStatData.Type == CraftingTemplate.CraftingStatTypes.SwingDamage && orderStatData.DamageType != weaponWithUsageIndex.SwingDamageType) || (orderStatData.Type == CraftingTemplate.CraftingStatTypes.ThrustDamage && orderStatData.DamageType != weaponWithUsageIndex.ThrustDamageType))
							{
								list.Add(new CraftingStatData(orderStatData.DescriptionText, 0f, orderStatData.MaxValue, orderStatData.Type, orderStatData.DamageType));
							}
							else
							{
								list.Add(orderStatData);
							}
						}
					}
				}
			}
			this.PrimaryPropertyList.Clear();
			using (List<CraftingStatData>.Enumerator enumerator2 = list.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					CraftingStatData statData = enumerator2.Current;
					if (statData.IsValid)
					{
						float num = 0f;
						if (this.IsInOrderMode && flag)
						{
							WeaponAttributeVM weaponAttributeVM = this.ActiveCraftingOrder.WeaponAttributes.FirstOrDefault((WeaponAttributeVM x) => x.AttributeType == statData.Type && x.DamageType == statData.DamageType);
							num = ((weaponAttributeVM != null) ? weaponAttributeVM.AttributeValue : 0f);
						}
						float maxValue = MathF.Max(statData.MaxValue, num);
						CraftingListPropertyItem craftingListPropertyItem = new CraftingListPropertyItem(statData.DescriptionText, maxValue, statData.CurValue, num, statData.Type, false);
						this.PrimaryPropertyList.Add(craftingListPropertyItem);
						craftingListPropertyItem.IsValidForUsage = true;
					}
				}
			}
			this.PrimaryPropertyList.Sort(new WeaponDesignVM.WeaponPropertyComparer());
			CraftingOrderItemVM activeCraftingOrder = this.ActiveCraftingOrder;
			this.MissingPropertyWarningText = CampaignUIHelper.GetCraftingOrderMissingPropertyWarningText((activeCraftingOrder != null) ? activeCraftingOrder.CraftingOrder : null, currentCraftedItemObject);
		}

		// Token: 0x06001878 RID: 6264 RVA: 0x0005EBF4 File Offset: 0x0005CDF4
		private IEnumerable<CraftingStatData> GetOrderStatDatas(CraftingOrder order)
		{
			if (order == null)
			{
				return null;
			}
			WeaponComponentData weaponComponentData;
			return order.GetStatDataForItem(order.PreCraftedWeaponDesignItem, out weaponComponentData);
		}

		// Token: 0x06001879 RID: 6265 RVA: 0x0005EC14 File Offset: 0x0005CE14
		private void RefreshWeaponFlags()
		{
			this.WeaponFlagIconsList.Clear();
			foreach (CraftingPieceListVM craftingPieceListVM in this.PieceLists)
			{
				if (craftingPieceListVM.SelectedPiece != null)
				{
					using (IEnumerator<CraftingItemFlagVM> enumerator2 = craftingPieceListVM.SelectedPiece.ItemAttributeIcons.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							CraftingItemFlagVM iconData = enumerator2.Current;
							if (!this.WeaponFlagIconsList.Any((ItemFlagVM x) => x.Icon == iconData.Icon))
							{
								this.WeaponFlagIconsList.Add(iconData);
							}
						}
					}
				}
			}
		}

		// Token: 0x0600187A RID: 6266 RVA: 0x0005ECDC File Offset: 0x0005CEDC
		private void OnSetItemPieceManually(CraftingPieceVM piece)
		{
			this.OnSetItemPiece(piece, 0, true, false);
			this.RefreshItem();
			this.AddHistoryKey();
		}

		// Token: 0x0600187B RID: 6267 RVA: 0x0005ECF4 File Offset: 0x0005CEF4
		private void OnSetItemPiece(CraftingPieceVM piece, int scalePercentage = 0, bool shouldUpdateWholeWeapon = true, bool forceUpdatePiece = false)
		{
			CraftingPiece.PieceTypes pieceType = (CraftingPiece.PieceTypes)piece.PieceType;
			this._pieceListsDictionary[pieceType].SelectedPiece.IsSelected = false;
			bool updatePiece = this._updatePiece;
			if (!this._isAutoSelectingPieces)
			{
				this.InspectCraftingPiece(piece.CraftingPiece.CraftingPiece);
			}
			if (updatePiece)
			{
				this._crafting.SwitchToPiece(piece.CraftingPiece);
				if (!forceUpdatePiece)
				{
					this._updatePiece = false;
				}
			}
			piece.IsSelected = true;
			this._pieceListsDictionary[pieceType].SelectedPiece = piece;
			int num = ((scalePercentage != 0) ? scalePercentage : this._crafting.SelectedPieces[(int)pieceType].ScalePercentage) - 100;
			switch (pieceType)
			{
			case CraftingPiece.PieceTypes.Blade:
				this.BladeSize = num;
				this.SelectedBladePiece = piece;
				break;
			case CraftingPiece.PieceTypes.Guard:
				this.GuardSize = num;
				this.SelectedGuardPiece = piece;
				break;
			case CraftingPiece.PieceTypes.Handle:
				this.HandleSize = num;
				this.SelectedHandlePiece = piece;
				break;
			case CraftingPiece.PieceTypes.Pommel:
				this.PommelSize = num;
				this.SelectedPommelPiece = piece;
				break;
			}
			if (this.IsInFreeMode)
			{
				WeaponClassVM currentWeaponClass = this.GetCurrentWeaponClass();
				if (currentWeaponClass != null)
				{
					currentWeaponClass.RegisterSelectedPiece(pieceType, piece.CraftingPiece.CraftingPiece.StringId);
				}
			}
			this._updatePiece = updatePiece;
			this.RefreshAlternativeUsageList();
			if (shouldUpdateWholeWeapon)
			{
				Action onRefresh = this._onRefresh;
				if (onRefresh != null)
				{
					onRefresh();
				}
			}
			this.PieceLists.ApplyActionOnAllItems(delegate(CraftingPieceListVM x)
			{
				x.Refresh();
			});
		}

		// Token: 0x0600187C RID: 6268 RVA: 0x0005EE5D File Offset: 0x0005D05D
		public void RefreshItem()
		{
			this.RefreshStats();
			this.RefreshWeaponFlags();
			this.RefreshDifficulty();
			Action onRefresh = this._onRefresh;
			if (onRefresh == null)
			{
				return;
			}
			onRefresh();
		}

		// Token: 0x0600187D RID: 6269 RVA: 0x0005EE84 File Offset: 0x0005D084
		private void RefreshDifficulty()
		{
			this.CurrentDifficulty = Campaign.Current.Models.SmithingModel.CalculateWeaponDesignDifficulty(this._crafting.CurrentWeaponDesign);
			if (this.IsInOrderMode)
			{
				this.CurrentOrderDifficulty = MathF.Round(this.ActiveCraftingOrder.CraftingOrder.OrderDifficulty);
			}
			this._currentCraftingSkillText.SetTextVariable("SKILL_VALUE", this.CurrentHeroCraftingSkill);
			this._currentCraftingSkillText.SetTextVariable("SKILL_NAME", DefaultSkills.Crafting.Name);
			this.CurrentCraftingSkillValueText = this._currentCraftingSkillText.ToString();
			this.CurrentDifficultyText = this.GetCurrentDifficultyText(this.CurrentHeroCraftingSkill, this.CurrentDifficulty);
			this.CurrentOrderDifficultyText = this.GetCurrentOrderDifficultyText(this.CurrentOrderDifficulty);
		}

		// Token: 0x0600187E RID: 6270 RVA: 0x0005EF46 File Offset: 0x0005D146
		private string GetCurrentDifficultyText(int skillValue, int difficultyValue)
		{
			this._difficultyTextobj.SetTextVariable("DIFFICULTY", difficultyValue);
			return this._difficultyTextobj.ToString();
		}

		// Token: 0x0600187F RID: 6271 RVA: 0x0005EF65 File Offset: 0x0005D165
		private string GetCurrentOrderDifficultyText(int orderDifficulty)
		{
			this._orderDifficultyTextObj.SetTextVariable("DIFFICULTY", orderDifficulty.ToString());
			return this._orderDifficultyTextObj.ToString();
		}

		// Token: 0x06001880 RID: 6272 RVA: 0x0005EF8C File Offset: 0x0005D18C
		private void RefreshCurrentHeroSkillLevel()
		{
			Func<CraftingAvailableHeroItemVM> getCurrentCraftingHero = this._getCurrentCraftingHero;
			int? num;
			if (getCurrentCraftingHero == null)
			{
				num = null;
			}
			else
			{
				CraftingAvailableHeroItemVM craftingAvailableHeroItemVM = getCurrentCraftingHero();
				num = ((craftingAvailableHeroItemVM != null) ? new int?(craftingAvailableHeroItemVM.Hero.CharacterObject.GetSkillValue(DefaultSkills.Crafting)) : null);
			}
			this.CurrentHeroCraftingSkill = (num ?? 0);
			this.IsCurrentHeroAtMaxCraftingSkill = (this.CurrentHeroCraftingSkill >= 300);
			this._currentCraftingSkillText.SetTextVariable("SKILL_VALUE", this.CurrentHeroCraftingSkill);
			this.CurrentCraftingSkillValueText = this._currentCraftingSkillText.ToString();
			this.CurrentDifficultyText = this.GetCurrentDifficultyText(this.CurrentHeroCraftingSkill, this.CurrentDifficulty);
		}

		// Token: 0x06001881 RID: 6273 RVA: 0x0005F04C File Offset: 0x0005D24C
		public bool HaveUnlockedAllSelectedPieces()
		{
			foreach (CraftingPieceListVM craftingPieceListVM in this.PieceLists)
			{
				if (craftingPieceListVM.IsEnabled)
				{
					CraftingPieceVM selectedPiece = craftingPieceListVM.SelectedPiece;
					if (((selectedPiece != null) ? selectedPiece.CraftingPiece : null) != null && !craftingPieceListVM.SelectedPiece.PlayerHasPiece)
					{
						return false;
					}
				}
			}
			return true;
		}

		// Token: 0x06001882 RID: 6274 RVA: 0x0005F0C4 File Offset: 0x0005D2C4
		private void AddHistoryKey()
		{
			if (this._shouldRecordHistory)
			{
				this._crafting.UpdateHistory();
			}
		}

		// Token: 0x06001883 RID: 6275 RVA: 0x0005F0DC File Offset: 0x0005D2DC
		public void SwitchToPiece(WeaponDesignElement usedPiece)
		{
			CraftingPieceVM piece = this._pieceListsDictionary[usedPiece.CraftingPiece.PieceType].Pieces.FirstOrDefault((CraftingPieceVM p) => p.CraftingPiece.CraftingPiece == usedPiece.CraftingPiece);
			this.OnSetItemPiece(piece, usedPiece.ScalePercentage, true, false);
		}

		// Token: 0x06001884 RID: 6276 RVA: 0x0005F13C File Offset: 0x0005D33C
		internal void SetDesignManually(CraftingTemplate craftingTemplate, ValueTuple<CraftingPiece, int>[] pieces, bool forceChangeTemplate = false)
		{
			int num = this._primaryUsages.IndexOf(craftingTemplate);
			if ((this.IsInFreeMode && forceChangeTemplate) || num == this._selectedWeaponClassIndex)
			{
				this.RefreshWeaponDesignMode(this.ActiveCraftingOrder, this._primaryUsages.IndexOf(craftingTemplate), true);
				for (int i = 0; i < pieces.Length; i++)
				{
					ValueTuple<CraftingPiece, int> currentPiece = pieces[i];
					if (currentPiece.Item1 != null)
					{
						CraftingPieceVM craftingPieceVM = this._pieceListsDictionary[currentPiece.Item1.PieceType].Pieces.FirstOrDefault((CraftingPieceVM piece) => piece.CraftingPiece.CraftingPiece == currentPiece.Item1);
						if (craftingPieceVM != null)
						{
							this.OnSetItemPiece(craftingPieceVM, currentPiece.Item2, true, false);
							this._crafting.ScaleThePiece(currentPiece.Item1.PieceType, currentPiece.Item2);
						}
					}
				}
				this.RefreshDifficulty();
				Action onRefresh = this._onRefresh;
				if (onRefresh == null)
				{
					return;
				}
				onRefresh();
			}
		}

		// Token: 0x17000817 RID: 2071
		// (get) Token: 0x06001885 RID: 6277 RVA: 0x0005F23E File Offset: 0x0005D43E
		// (set) Token: 0x06001886 RID: 6278 RVA: 0x0005F246 File Offset: 0x0005D446
		[DataSourceProperty]
		public MBBindingList<TierFilterTypeVM> TierFilters
		{
			get
			{
				return this._tierFilters;
			}
			set
			{
				if (value != this._tierFilters)
				{
					this._tierFilters = value;
					base.OnPropertyChangedWithValue<MBBindingList<TierFilterTypeVM>>(value, "TierFilters");
				}
			}
		}

		// Token: 0x17000818 RID: 2072
		// (get) Token: 0x06001887 RID: 6279 RVA: 0x0005F264 File Offset: 0x0005D464
		// (set) Token: 0x06001888 RID: 6280 RVA: 0x0005F26C File Offset: 0x0005D46C
		[DataSourceProperty]
		public string CurrentCraftedWeaponTemplateId
		{
			get
			{
				return this._currentCraftedWeaponTemplateId;
			}
			set
			{
				if (value != this._currentCraftedWeaponTemplateId)
				{
					this._currentCraftedWeaponTemplateId = value;
					base.OnPropertyChangedWithValue<string>(value, "CurrentCraftedWeaponTemplateId");
				}
			}
		}

		// Token: 0x17000819 RID: 2073
		// (get) Token: 0x06001889 RID: 6281 RVA: 0x0005F28F File Offset: 0x0005D48F
		// (set) Token: 0x0600188A RID: 6282 RVA: 0x0005F297 File Offset: 0x0005D497
		[DataSourceProperty]
		public string ChooseOrderText
		{
			get
			{
				return this._chooseOrderText;
			}
			set
			{
				if (value != this._chooseOrderText)
				{
					this._chooseOrderText = value;
					base.OnPropertyChangedWithValue<string>(value, "ChooseOrderText");
				}
			}
		}

		// Token: 0x1700081A RID: 2074
		// (get) Token: 0x0600188B RID: 6283 RVA: 0x0005F2BA File Offset: 0x0005D4BA
		// (set) Token: 0x0600188C RID: 6284 RVA: 0x0005F2C2 File Offset: 0x0005D4C2
		[DataSourceProperty]
		public string ChooseWeaponTypeText
		{
			get
			{
				return this._chooseWeaponTypeText;
			}
			set
			{
				if (value != this._chooseWeaponTypeText)
				{
					this._chooseWeaponTypeText = value;
					base.OnPropertyChangedWithValue<string>(value, "ChooseWeaponTypeText");
				}
			}
		}

		// Token: 0x1700081B RID: 2075
		// (get) Token: 0x0600188D RID: 6285 RVA: 0x0005F2E5 File Offset: 0x0005D4E5
		// (set) Token: 0x0600188E RID: 6286 RVA: 0x0005F2ED File Offset: 0x0005D4ED
		[DataSourceProperty]
		public string CurrentCraftedWeaponTypeText
		{
			get
			{
				return this._currentCraftedWeaponTypeText;
			}
			set
			{
				if (value != this._currentCraftedWeaponTypeText)
				{
					this._currentCraftedWeaponTypeText = value;
					base.OnPropertyChangedWithValue<string>(value, "CurrentCraftedWeaponTypeText");
				}
			}
		}

		// Token: 0x1700081C RID: 2076
		// (get) Token: 0x0600188F RID: 6287 RVA: 0x0005F310 File Offset: 0x0005D510
		// (set) Token: 0x06001890 RID: 6288 RVA: 0x0005F318 File Offset: 0x0005D518
		[DataSourceProperty]
		public MBBindingList<CraftingPieceListVM> PieceLists
		{
			get
			{
				return this._pieceLists;
			}
			set
			{
				if (value != this._pieceLists)
				{
					this._pieceLists = value;
					base.OnPropertyChangedWithValue<MBBindingList<CraftingPieceListVM>>(value, "PieceLists");
				}
			}
		}

		// Token: 0x1700081D RID: 2077
		// (get) Token: 0x06001891 RID: 6289 RVA: 0x0005F336 File Offset: 0x0005D536
		// (set) Token: 0x06001892 RID: 6290 RVA: 0x0005F33E File Offset: 0x0005D53E
		[DataSourceProperty]
		public int SelectedPieceTypeIndex
		{
			get
			{
				return this._selectedPieceTypeIndex;
			}
			set
			{
				if (value != this._selectedPieceTypeIndex)
				{
					this._selectedPieceTypeIndex = value;
					base.OnPropertyChangedWithValue(value, "SelectedPieceTypeIndex");
				}
			}
		}

		// Token: 0x1700081E RID: 2078
		// (get) Token: 0x06001893 RID: 6291 RVA: 0x0005F35C File Offset: 0x0005D55C
		// (set) Token: 0x06001894 RID: 6292 RVA: 0x0005F364 File Offset: 0x0005D564
		[DataSourceProperty]
		public bool ShowOnlyUnlockedPieces
		{
			get
			{
				return this._showOnlyUnlockedPieces;
			}
			set
			{
				if (value != this._showOnlyUnlockedPieces)
				{
					this._showOnlyUnlockedPieces = value;
					base.OnPropertyChangedWithValue(value, "ShowOnlyUnlockedPieces");
				}
			}
		}

		// Token: 0x1700081F RID: 2079
		// (get) Token: 0x06001895 RID: 6293 RVA: 0x0005F382 File Offset: 0x0005D582
		// (set) Token: 0x06001896 RID: 6294 RVA: 0x0005F38A File Offset: 0x0005D58A
		[DataSourceProperty]
		public string MissingPropertyWarningText
		{
			get
			{
				return this._missingPropertyWarningText;
			}
			set
			{
				if (value != this._missingPropertyWarningText)
				{
					this._missingPropertyWarningText = value;
					base.OnPropertyChangedWithValue<string>(value, "MissingPropertyWarningText");
				}
			}
		}

		// Token: 0x17000820 RID: 2080
		// (get) Token: 0x06001897 RID: 6295 RVA: 0x0005F3AD File Offset: 0x0005D5AD
		// (set) Token: 0x06001898 RID: 6296 RVA: 0x0005F3B5 File Offset: 0x0005D5B5
		[DataSourceProperty]
		public WeaponDesignResultPopupVM CraftingResultPopup
		{
			get
			{
				return this._craftingResultPopup;
			}
			set
			{
				if (value != this._craftingResultPopup)
				{
					this._craftingResultPopup = value;
					base.OnPropertyChangedWithValue<WeaponDesignResultPopupVM>(value, "CraftingResultPopup");
				}
			}
		}

		// Token: 0x17000821 RID: 2081
		// (get) Token: 0x06001899 RID: 6297 RVA: 0x0005F3D3 File Offset: 0x0005D5D3
		// (set) Token: 0x0600189A RID: 6298 RVA: 0x0005F3DB File Offset: 0x0005D5DB
		[DataSourceProperty]
		public bool IsOrderButtonActive
		{
			get
			{
				return this._isOrderButtonActive;
			}
			set
			{
				if (value != this._isOrderButtonActive)
				{
					this._isOrderButtonActive = value;
					base.OnPropertyChangedWithValue(value, "IsOrderButtonActive");
				}
			}
		}

		// Token: 0x17000822 RID: 2082
		// (get) Token: 0x0600189B RID: 6299 RVA: 0x0005F3F9 File Offset: 0x0005D5F9
		// (set) Token: 0x0600189C RID: 6300 RVA: 0x0005F401 File Offset: 0x0005D601
		[DataSourceProperty]
		public bool IsInOrderMode
		{
			get
			{
				return this._isInOrderMode;
			}
			set
			{
				if (value != this._isInOrderMode)
				{
					this._isInOrderMode = value;
					base.OnPropertyChangedWithValue(value, "IsInOrderMode");
					base.OnPropertyChanged("IsInFreeMode");
				}
			}
		}

		// Token: 0x17000823 RID: 2083
		// (get) Token: 0x0600189D RID: 6301 RVA: 0x0005F42A File Offset: 0x0005D62A
		// (set) Token: 0x0600189E RID: 6302 RVA: 0x0005F435 File Offset: 0x0005D635
		[DataSourceProperty]
		public bool IsInFreeMode
		{
			get
			{
				return !this._isInOrderMode;
			}
			set
			{
				if (value != this.IsInFreeMode)
				{
					this._isInOrderMode = !value;
					base.OnPropertyChangedWithValue(value, "IsInFreeMode");
					base.OnPropertyChanged("IsInOrderMode");
				}
			}
		}

		// Token: 0x17000824 RID: 2084
		// (get) Token: 0x0600189F RID: 6303 RVA: 0x0005F461 File Offset: 0x0005D661
		// (set) Token: 0x060018A0 RID: 6304 RVA: 0x0005F469 File Offset: 0x0005D669
		[DataSourceProperty]
		public string FreeModeButtonText
		{
			get
			{
				return this._freeModeButtonText;
			}
			set
			{
				if (value != this._freeModeButtonText)
				{
					this._freeModeButtonText = value;
					base.OnPropertyChangedWithValue<string>(value, "FreeModeButtonText");
				}
			}
		}

		// Token: 0x17000825 RID: 2085
		// (get) Token: 0x060018A1 RID: 6305 RVA: 0x0005F48C File Offset: 0x0005D68C
		// (set) Token: 0x060018A2 RID: 6306 RVA: 0x0005F494 File Offset: 0x0005D694
		[DataSourceProperty]
		public CraftingOrderItemVM ActiveCraftingOrder
		{
			get
			{
				return this._activeCraftingOrder;
			}
			set
			{
				if (value != this._activeCraftingOrder)
				{
					this._activeCraftingOrder = value;
					base.OnPropertyChangedWithValue<CraftingOrderItemVM>(value, "ActiveCraftingOrder");
				}
			}
		}

		// Token: 0x17000826 RID: 2086
		// (get) Token: 0x060018A3 RID: 6307 RVA: 0x0005F4B2 File Offset: 0x0005D6B2
		// (set) Token: 0x060018A4 RID: 6308 RVA: 0x0005F4BA File Offset: 0x0005D6BA
		[DataSourceProperty]
		public CraftingOrderPopupVM CraftingOrderPopup
		{
			get
			{
				return this._craftingOrderPopup;
			}
			set
			{
				if (value != this._craftingOrderPopup)
				{
					this._craftingOrderPopup = value;
					base.OnPropertyChangedWithValue<CraftingOrderPopupVM>(value, "CraftingOrderPopup");
				}
			}
		}

		// Token: 0x17000827 RID: 2087
		// (get) Token: 0x060018A5 RID: 6309 RVA: 0x0005F4D8 File Offset: 0x0005D6D8
		// (set) Token: 0x060018A6 RID: 6310 RVA: 0x0005F4E0 File Offset: 0x0005D6E0
		[DataSourceProperty]
		public WeaponClassSelectionPopupVM WeaponClassSelectionPopup
		{
			get
			{
				return this._weaponClassSelectionPopup;
			}
			set
			{
				if (value != this._weaponClassSelectionPopup)
				{
					this._weaponClassSelectionPopup = value;
					base.OnPropertyChangedWithValue<WeaponClassSelectionPopupVM>(value, "WeaponClassSelectionPopup");
				}
			}
		}

		// Token: 0x17000828 RID: 2088
		// (get) Token: 0x060018A7 RID: 6311 RVA: 0x0005F4FE File Offset: 0x0005D6FE
		// (set) Token: 0x060018A8 RID: 6312 RVA: 0x0005F506 File Offset: 0x0005D706
		[DataSourceProperty]
		public MBBindingList<CraftingListPropertyItem> PrimaryPropertyList
		{
			get
			{
				return this._primaryPropertyList;
			}
			set
			{
				if (value != this._primaryPropertyList)
				{
					this._primaryPropertyList = value;
					base.OnPropertyChangedWithValue<MBBindingList<CraftingListPropertyItem>>(value, "PrimaryPropertyList");
				}
			}
		}

		// Token: 0x17000829 RID: 2089
		// (get) Token: 0x060018A9 RID: 6313 RVA: 0x0005F524 File Offset: 0x0005D724
		// (set) Token: 0x060018AA RID: 6314 RVA: 0x0005F52C File Offset: 0x0005D72C
		[DataSourceProperty]
		public MBBindingList<WeaponDesignResultPropertyItemVM> DesignResultPropertyList
		{
			get
			{
				return this._designResultPropertyList;
			}
			set
			{
				if (value != this._designResultPropertyList)
				{
					this._designResultPropertyList = value;
					base.OnPropertyChangedWithValue<MBBindingList<WeaponDesignResultPropertyItemVM>>(value, "DesignResultPropertyList");
				}
			}
		}

		// Token: 0x1700082A RID: 2090
		// (get) Token: 0x060018AB RID: 6315 RVA: 0x0005F54A File Offset: 0x0005D74A
		// (set) Token: 0x060018AC RID: 6316 RVA: 0x0005F552 File Offset: 0x0005D752
		[DataSourceProperty]
		public SelectorVM<CraftingSecondaryUsageItemVM> SecondaryUsageSelector
		{
			get
			{
				return this._secondaryUsageSelector;
			}
			set
			{
				if (value != this._secondaryUsageSelector)
				{
					this._secondaryUsageSelector = value;
					base.OnPropertyChangedWithValue<SelectorVM<CraftingSecondaryUsageItemVM>>(value, "SecondaryUsageSelector");
				}
			}
		}

		// Token: 0x1700082B RID: 2091
		// (get) Token: 0x060018AD RID: 6317 RVA: 0x0005F570 File Offset: 0x0005D770
		// (set) Token: 0x060018AE RID: 6318 RVA: 0x0005F578 File Offset: 0x0005D778
		[DataSourceProperty]
		public ItemCollectionElementViewModel CraftedItemVisual
		{
			get
			{
				return this._craftedItemVisual;
			}
			set
			{
				if (value != this._craftedItemVisual)
				{
					this._craftedItemVisual = value;
					base.OnPropertyChangedWithValue<ItemCollectionElementViewModel>(value, "CraftedItemVisual");
				}
			}
		}

		// Token: 0x1700082C RID: 2092
		// (get) Token: 0x060018AF RID: 6319 RVA: 0x0005F596 File Offset: 0x0005D796
		// (set) Token: 0x060018B0 RID: 6320 RVA: 0x0005F59E File Offset: 0x0005D79E
		[DataSourceProperty]
		public bool IsInFinalCraftingStage
		{
			get
			{
				return this._isInFinalCraftingStage;
			}
			set
			{
				if (value != this._isInFinalCraftingStage)
				{
					this._isInFinalCraftingStage = value;
					base.OnPropertyChangedWithValue(value, "IsInFinalCraftingStage");
				}
			}
		}

		// Token: 0x1700082D RID: 2093
		// (get) Token: 0x060018B1 RID: 6321 RVA: 0x0005F5BC File Offset: 0x0005D7BC
		// (set) Token: 0x060018B2 RID: 6322 RVA: 0x0005F5C4 File Offset: 0x0005D7C4
		[DataSourceProperty]
		public string ItemName
		{
			get
			{
				return this._itemName;
			}
			set
			{
				if (value != this._itemName)
				{
					this._itemName = value;
					base.OnPropertyChangedWithValue<string>(value, "ItemName");
				}
			}
		}

		// Token: 0x1700082E RID: 2094
		// (get) Token: 0x060018B3 RID: 6323 RVA: 0x0005F5E7 File Offset: 0x0005D7E7
		// (set) Token: 0x060018B4 RID: 6324 RVA: 0x0005F5EF File Offset: 0x0005D7EF
		[DataSourceProperty]
		public bool IsScabbardVisible
		{
			get
			{
				return this._isScabbardVisible;
			}
			set
			{
				if (value != this._isScabbardVisible)
				{
					this._isScabbardVisible = value;
					base.OnPropertyChangedWithValue(value, "IsScabbardVisible");
					this._crafting.ReIndex(false);
					Action onRefresh = this._onRefresh;
					if (onRefresh == null)
					{
						return;
					}
					onRefresh();
				}
			}
		}

		// Token: 0x1700082F RID: 2095
		// (get) Token: 0x060018B5 RID: 6325 RVA: 0x0005F629 File Offset: 0x0005D829
		// (set) Token: 0x060018B6 RID: 6326 RVA: 0x0005F631 File Offset: 0x0005D831
		[DataSourceProperty]
		public bool CurrentWeaponHasScabbard
		{
			get
			{
				return this._currentWeaponHasScabbard;
			}
			set
			{
				if (value != this._currentWeaponHasScabbard)
				{
					this._currentWeaponHasScabbard = value;
					base.OnPropertyChangedWithValue(value, "CurrentWeaponHasScabbard");
				}
			}
		}

		// Token: 0x17000830 RID: 2096
		// (get) Token: 0x060018B7 RID: 6327 RVA: 0x0005F64F File Offset: 0x0005D84F
		// (set) Token: 0x060018B8 RID: 6328 RVA: 0x0005F657 File Offset: 0x0005D857
		[DataSourceProperty]
		public int CurrentDifficulty
		{
			get
			{
				return this._currentDifficulty;
			}
			set
			{
				if (value != this._currentDifficulty)
				{
					this._currentDifficulty = value;
					base.OnPropertyChangedWithValue(value, "CurrentDifficulty");
				}
			}
		}

		// Token: 0x17000831 RID: 2097
		// (get) Token: 0x060018B9 RID: 6329 RVA: 0x0005F675 File Offset: 0x0005D875
		// (set) Token: 0x060018BA RID: 6330 RVA: 0x0005F67D File Offset: 0x0005D87D
		[DataSourceProperty]
		public int CurrentOrderDifficulty
		{
			get
			{
				return this._currentOrderDifficulty;
			}
			set
			{
				if (value != this._currentOrderDifficulty)
				{
					this._currentOrderDifficulty = value;
					base.OnPropertyChangedWithValue(value, "CurrentOrderDifficulty");
				}
			}
		}

		// Token: 0x17000832 RID: 2098
		// (get) Token: 0x060018BB RID: 6331 RVA: 0x0005F69B File Offset: 0x0005D89B
		// (set) Token: 0x060018BC RID: 6332 RVA: 0x0005F6A3 File Offset: 0x0005D8A3
		[DataSourceProperty]
		public int MaxDifficulty
		{
			get
			{
				return this._maxDifficulty;
			}
			set
			{
				if (value != this._maxDifficulty)
				{
					this._maxDifficulty = value;
					base.OnPropertyChangedWithValue(value, "MaxDifficulty");
				}
			}
		}

		// Token: 0x17000833 RID: 2099
		// (get) Token: 0x060018BD RID: 6333 RVA: 0x0005F6C1 File Offset: 0x0005D8C1
		// (set) Token: 0x060018BE RID: 6334 RVA: 0x0005F6C9 File Offset: 0x0005D8C9
		[DataSourceProperty]
		public bool IsCurrentHeroAtMaxCraftingSkill
		{
			get
			{
				return this._isCurrentHeroAtMaxCraftingSkill;
			}
			set
			{
				if (value != this._isCurrentHeroAtMaxCraftingSkill)
				{
					this._isCurrentHeroAtMaxCraftingSkill = value;
					base.OnPropertyChangedWithValue(value, "IsCurrentHeroAtMaxCraftingSkill");
				}
			}
		}

		// Token: 0x17000834 RID: 2100
		// (get) Token: 0x060018BF RID: 6335 RVA: 0x0005F6E7 File Offset: 0x0005D8E7
		// (set) Token: 0x060018C0 RID: 6336 RVA: 0x0005F6EF File Offset: 0x0005D8EF
		[DataSourceProperty]
		public int CurrentHeroCraftingSkill
		{
			get
			{
				return this._currentHeroCraftingSkill;
			}
			set
			{
				if (value != this._currentHeroCraftingSkill)
				{
					this._currentHeroCraftingSkill = value;
					base.OnPropertyChangedWithValue(value, "CurrentHeroCraftingSkill");
				}
			}
		}

		// Token: 0x17000835 RID: 2101
		// (get) Token: 0x060018C1 RID: 6337 RVA: 0x0005F70D File Offset: 0x0005D90D
		// (set) Token: 0x060018C2 RID: 6338 RVA: 0x0005F715 File Offset: 0x0005D915
		[DataSourceProperty]
		public string CurrentDifficultyText
		{
			get
			{
				return this._currentDifficultyText;
			}
			set
			{
				if (value != this._currentDifficultyText)
				{
					this._currentDifficultyText = value;
					base.OnPropertyChangedWithValue<string>(value, "CurrentDifficultyText");
				}
			}
		}

		// Token: 0x17000836 RID: 2102
		// (get) Token: 0x060018C3 RID: 6339 RVA: 0x0005F738 File Offset: 0x0005D938
		// (set) Token: 0x060018C4 RID: 6340 RVA: 0x0005F740 File Offset: 0x0005D940
		[DataSourceProperty]
		public string CurrentOrderDifficultyText
		{
			get
			{
				return this._currentOrderDifficultyText;
			}
			set
			{
				if (value != this._currentOrderDifficultyText)
				{
					this._currentOrderDifficultyText = value;
					base.OnPropertyChangedWithValue<string>(value, "CurrentOrderDifficultyText");
				}
			}
		}

		// Token: 0x17000837 RID: 2103
		// (get) Token: 0x060018C5 RID: 6341 RVA: 0x0005F763 File Offset: 0x0005D963
		// (set) Token: 0x060018C6 RID: 6342 RVA: 0x0005F76B File Offset: 0x0005D96B
		[DataSourceProperty]
		public string CurrentCraftingSkillValueText
		{
			get
			{
				return this._currentCraftingSkillValueText;
			}
			set
			{
				if (value != this._currentCraftingSkillValueText)
				{
					this._currentCraftingSkillValueText = value;
					base.OnPropertyChangedWithValue<string>(value, "CurrentCraftingSkillValueText");
				}
			}
		}

		// Token: 0x17000838 RID: 2104
		// (get) Token: 0x060018C7 RID: 6343 RVA: 0x0005F78E File Offset: 0x0005D98E
		// (set) Token: 0x060018C8 RID: 6344 RVA: 0x0005F796 File Offset: 0x0005D996
		[DataSourceProperty]
		public string DifficultyText
		{
			get
			{
				return this._difficultyText;
			}
			set
			{
				if (value != this._difficultyText)
				{
					this._difficultyText = value;
					base.OnPropertyChangedWithValue<string>(value, "DifficultyText");
				}
			}
		}

		// Token: 0x17000839 RID: 2105
		// (get) Token: 0x060018C9 RID: 6345 RVA: 0x0005F7B9 File Offset: 0x0005D9B9
		// (set) Token: 0x060018CA RID: 6346 RVA: 0x0005F7C1 File Offset: 0x0005D9C1
		[DataSourceProperty]
		public string DefaultUsageText
		{
			get
			{
				return this._defaultUsageText;
			}
			set
			{
				if (value != this._defaultUsageText)
				{
					this._defaultUsageText = value;
					base.OnPropertyChangedWithValue<string>(value, "DefaultUsageText");
				}
			}
		}

		// Token: 0x1700083A RID: 2106
		// (get) Token: 0x060018CB RID: 6347 RVA: 0x0005F7E4 File Offset: 0x0005D9E4
		// (set) Token: 0x060018CC RID: 6348 RVA: 0x0005F7EC File Offset: 0x0005D9EC
		[DataSourceProperty]
		public string AlternativeUsageText
		{
			get
			{
				return this._alternativeUsageText;
			}
			set
			{
				if (value != this._alternativeUsageText)
				{
					this._alternativeUsageText = value;
					base.OnPropertyChangedWithValue<string>(value, "AlternativeUsageText");
				}
			}
		}

		// Token: 0x1700083B RID: 2107
		// (get) Token: 0x060018CD RID: 6349 RVA: 0x0005F80F File Offset: 0x0005DA0F
		// (set) Token: 0x060018CE RID: 6350 RVA: 0x0005F817 File Offset: 0x0005DA17
		[DataSourceProperty]
		public BasicTooltipViewModel OrderDisabledReasonHint
		{
			get
			{
				return this._orderDisabledReasonHint;
			}
			set
			{
				if (value != this._orderDisabledReasonHint)
				{
					this._orderDisabledReasonHint = value;
					base.OnPropertyChangedWithValue<BasicTooltipViewModel>(value, "OrderDisabledReasonHint");
				}
			}
		}

		// Token: 0x1700083C RID: 2108
		// (get) Token: 0x060018CF RID: 6351 RVA: 0x0005F835 File Offset: 0x0005DA35
		// (set) Token: 0x060018D0 RID: 6352 RVA: 0x0005F83D File Offset: 0x0005DA3D
		[DataSourceProperty]
		public HintViewModel ShowOnlyUnlockedPiecesHint
		{
			get
			{
				return this._showOnlyUnlockedPiecesHint;
			}
			set
			{
				if (value != this._showOnlyUnlockedPiecesHint)
				{
					this._showOnlyUnlockedPiecesHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "ShowOnlyUnlockedPiecesHint");
				}
			}
		}

		// Token: 0x1700083D RID: 2109
		// (get) Token: 0x060018D1 RID: 6353 RVA: 0x0005F85B File Offset: 0x0005DA5B
		// (set) Token: 0x060018D2 RID: 6354 RVA: 0x0005F863 File Offset: 0x0005DA63
		[DataSourceProperty]
		public BasicTooltipViewModel DifficultyExplanationHint
		{
			get
			{
				return this._difficultyExplanationHint;
			}
			set
			{
				if (value != this._difficultyExplanationHint)
				{
					this._difficultyExplanationHint = value;
					base.OnPropertyChangedWithValue<BasicTooltipViewModel>(value, "DifficultyExplanationHint");
				}
			}
		}

		// Token: 0x1700083E RID: 2110
		// (get) Token: 0x060018D3 RID: 6355 RVA: 0x0005F881 File Offset: 0x0005DA81
		// (set) Token: 0x060018D4 RID: 6356 RVA: 0x0005F889 File Offset: 0x0005DA89
		[DataSourceProperty]
		public CraftingPieceListVM ActivePieceList
		{
			get
			{
				return this._activePieceList;
			}
			set
			{
				if (value != this._activePieceList)
				{
					this._activePieceList = value;
					base.OnPropertyChangedWithValue<CraftingPieceListVM>(value, "ActivePieceList");
				}
			}
		}

		// Token: 0x1700083F RID: 2111
		// (get) Token: 0x060018D5 RID: 6357 RVA: 0x0005F8A7 File Offset: 0x0005DAA7
		// (set) Token: 0x060018D6 RID: 6358 RVA: 0x0005F8AF File Offset: 0x0005DAAF
		[DataSourceProperty]
		public CraftingPieceListVM BladePieceList
		{
			get
			{
				return this._bladePieceList;
			}
			set
			{
				if (value != this._bladePieceList)
				{
					this._bladePieceList = value;
					base.OnPropertyChangedWithValue<CraftingPieceListVM>(value, "BladePieceList");
				}
			}
		}

		// Token: 0x17000840 RID: 2112
		// (get) Token: 0x060018D7 RID: 6359 RVA: 0x0005F8CD File Offset: 0x0005DACD
		// (set) Token: 0x060018D8 RID: 6360 RVA: 0x0005F8D5 File Offset: 0x0005DAD5
		[DataSourceProperty]
		public CraftingPieceListVM GuardPieceList
		{
			get
			{
				return this._guardPieceList;
			}
			set
			{
				if (value != this._guardPieceList)
				{
					this._guardPieceList = value;
					base.OnPropertyChangedWithValue<CraftingPieceListVM>(value, "GuardPieceList");
				}
			}
		}

		// Token: 0x17000841 RID: 2113
		// (get) Token: 0x060018D9 RID: 6361 RVA: 0x0005F8F3 File Offset: 0x0005DAF3
		// (set) Token: 0x060018DA RID: 6362 RVA: 0x0005F8FB File Offset: 0x0005DAFB
		[DataSourceProperty]
		public CraftingPieceListVM HandlePieceList
		{
			get
			{
				return this._handlePieceList;
			}
			set
			{
				if (value != this._handlePieceList)
				{
					this._handlePieceList = value;
					base.OnPropertyChangedWithValue<CraftingPieceListVM>(value, "HandlePieceList");
				}
			}
		}

		// Token: 0x17000842 RID: 2114
		// (get) Token: 0x060018DB RID: 6363 RVA: 0x0005F919 File Offset: 0x0005DB19
		// (set) Token: 0x060018DC RID: 6364 RVA: 0x0005F921 File Offset: 0x0005DB21
		[DataSourceProperty]
		public CraftingPieceListVM PommelPieceList
		{
			get
			{
				return this._pommelPieceList;
			}
			set
			{
				if (value != this._pommelPieceList)
				{
					this._pommelPieceList = value;
					base.OnPropertyChangedWithValue<CraftingPieceListVM>(value, "PommelPieceList");
				}
			}
		}

		// Token: 0x17000843 RID: 2115
		// (get) Token: 0x060018DD RID: 6365 RVA: 0x0005F93F File Offset: 0x0005DB3F
		// (set) Token: 0x060018DE RID: 6366 RVA: 0x0005F947 File Offset: 0x0005DB47
		[DataSourceProperty]
		public CraftingPieceVM SelectedBladePiece
		{
			get
			{
				return this._selectedBladePiece;
			}
			set
			{
				if (value != this._selectedBladePiece)
				{
					this._selectedBladePiece = value;
					base.OnPropertyChangedWithValue<CraftingPieceVM>(value, "SelectedBladePiece");
				}
			}
		}

		// Token: 0x17000844 RID: 2116
		// (get) Token: 0x060018DF RID: 6367 RVA: 0x0005F965 File Offset: 0x0005DB65
		// (set) Token: 0x060018E0 RID: 6368 RVA: 0x0005F96D File Offset: 0x0005DB6D
		[DataSourceProperty]
		public CraftingPieceVM SelectedGuardPiece
		{
			get
			{
				return this._selectedGuardPiece;
			}
			set
			{
				if (value != this._selectedGuardPiece)
				{
					this._selectedGuardPiece = value;
					base.OnPropertyChangedWithValue<CraftingPieceVM>(value, "SelectedGuardPiece");
				}
			}
		}

		// Token: 0x17000845 RID: 2117
		// (get) Token: 0x060018E1 RID: 6369 RVA: 0x0005F98B File Offset: 0x0005DB8B
		// (set) Token: 0x060018E2 RID: 6370 RVA: 0x0005F993 File Offset: 0x0005DB93
		[DataSourceProperty]
		public CraftingPieceVM SelectedHandlePiece
		{
			get
			{
				return this._selectedHandlePiece;
			}
			set
			{
				if (value != this._selectedHandlePiece)
				{
					this._selectedHandlePiece = value;
					base.OnPropertyChangedWithValue<CraftingPieceVM>(value, "SelectedHandlePiece");
				}
			}
		}

		// Token: 0x17000846 RID: 2118
		// (get) Token: 0x060018E3 RID: 6371 RVA: 0x0005F9B1 File Offset: 0x0005DBB1
		// (set) Token: 0x060018E4 RID: 6372 RVA: 0x0005F9B9 File Offset: 0x0005DBB9
		[DataSourceProperty]
		public CraftingPieceVM SelectedPommelPiece
		{
			get
			{
				return this._selectedPommelPiece;
			}
			set
			{
				if (value != this._selectedPommelPiece)
				{
					this._selectedPommelPiece = value;
					base.OnPropertyChangedWithValue<CraftingPieceVM>(value, "SelectedPommelPiece");
				}
			}
		}

		// Token: 0x17000847 RID: 2119
		// (get) Token: 0x060018E5 RID: 6373 RVA: 0x0005F9D8 File Offset: 0x0005DBD8
		// (set) Token: 0x060018E6 RID: 6374 RVA: 0x0005FA3C File Offset: 0x0005DC3C
		[DataSourceProperty]
		public int ActivePieceSize
		{
			get
			{
				if (this.ActivePieceList == null)
				{
					return 0;
				}
				switch (this.ActivePieceList.PieceType)
				{
				case CraftingPiece.PieceTypes.Blade:
					return this.BladeSize;
				case CraftingPiece.PieceTypes.Guard:
					return this.GuardSize;
				case CraftingPiece.PieceTypes.Handle:
					return this.HandleSize;
				case CraftingPiece.PieceTypes.Pommel:
					return this.PommelSize;
				}
				return 0;
			}
			set
			{
				if (value == this.ActivePieceSize || this.ActivePieceList == null)
				{
					return;
				}
				switch (this.ActivePieceList.PieceType)
				{
				case CraftingPiece.PieceTypes.Invalid:
				case CraftingPiece.PieceTypes.NumberOfPieceTypes:
					break;
				case CraftingPiece.PieceTypes.Blade:
					this.BladeSize = value;
					return;
				case CraftingPiece.PieceTypes.Guard:
					this.GuardSize = value;
					return;
				case CraftingPiece.PieceTypes.Handle:
					this.HandleSize = value;
					return;
				case CraftingPiece.PieceTypes.Pommel:
					this.PommelSize = value;
					break;
				default:
					return;
				}
			}
		}

		// Token: 0x17000848 RID: 2120
		// (get) Token: 0x060018E7 RID: 6375 RVA: 0x0005FAA7 File Offset: 0x0005DCA7
		// (set) Token: 0x060018E8 RID: 6376 RVA: 0x0005FAB0 File Offset: 0x0005DCB0
		[DataSourceProperty]
		public int BladeSize
		{
			get
			{
				return this._bladeSize;
			}
			set
			{
				if (value != this._bladeSize)
				{
					this._bladeSize = value;
					base.OnPropertyChangedWithValue(value, "BladeSize");
					if (this._crafting != null && this._updatePiece && this._crafting.CurrentCraftingTemplate.IsPieceTypeUsable(CraftingPiece.PieceTypes.Blade))
					{
						int percentage = 100 + value;
						this._crafting.ScaleThePiece(CraftingPiece.PieceTypes.Blade, percentage);
						this.RefreshItem();
					}
					base.OnPropertyChanged("ActivePieceSize");
				}
			}
		}

		// Token: 0x17000849 RID: 2121
		// (get) Token: 0x060018E9 RID: 6377 RVA: 0x0005FB1F File Offset: 0x0005DD1F
		// (set) Token: 0x060018EA RID: 6378 RVA: 0x0005FB28 File Offset: 0x0005DD28
		[DataSourceProperty]
		public int GuardSize
		{
			get
			{
				return this._guardSize;
			}
			set
			{
				if (value != this._guardSize)
				{
					this._guardSize = value;
					base.OnPropertyChangedWithValue(value, "GuardSize");
					if (this._crafting != null && this._updatePiece && this._crafting.CurrentCraftingTemplate.IsPieceTypeUsable(CraftingPiece.PieceTypes.Guard))
					{
						int percentage = 100 + value;
						this._crafting.ScaleThePiece(CraftingPiece.PieceTypes.Guard, percentage);
						this.RefreshItem();
					}
					base.OnPropertyChanged("ActivePieceSize");
				}
			}
		}

		// Token: 0x1700084A RID: 2122
		// (get) Token: 0x060018EB RID: 6379 RVA: 0x0005FB97 File Offset: 0x0005DD97
		// (set) Token: 0x060018EC RID: 6380 RVA: 0x0005FBA0 File Offset: 0x0005DDA0
		[DataSourceProperty]
		public int HandleSize
		{
			get
			{
				return this._handleSize;
			}
			set
			{
				if (value != this._handleSize)
				{
					this._handleSize = value;
					base.OnPropertyChangedWithValue(value, "HandleSize");
					if (this._crafting != null && this._updatePiece && this._crafting.CurrentCraftingTemplate.IsPieceTypeUsable(CraftingPiece.PieceTypes.Handle))
					{
						int percentage = 100 + value;
						this._crafting.ScaleThePiece(CraftingPiece.PieceTypes.Handle, percentage);
						this.RefreshItem();
					}
					base.OnPropertyChanged("ActivePieceSize");
				}
			}
		}

		// Token: 0x1700084B RID: 2123
		// (get) Token: 0x060018ED RID: 6381 RVA: 0x0005FC0F File Offset: 0x0005DE0F
		// (set) Token: 0x060018EE RID: 6382 RVA: 0x0005FC18 File Offset: 0x0005DE18
		[DataSourceProperty]
		public int PommelSize
		{
			get
			{
				return this._pommelSize;
			}
			set
			{
				if (value != this._pommelSize)
				{
					this._pommelSize = value;
					base.OnPropertyChangedWithValue(value, "PommelSize");
					if (this._crafting != null && this._updatePiece && this._crafting.CurrentCraftingTemplate.IsPieceTypeUsable(CraftingPiece.PieceTypes.Pommel))
					{
						int percentage = 100 + value;
						this._crafting.ScaleThePiece(CraftingPiece.PieceTypes.Pommel, percentage);
						this.RefreshItem();
					}
					base.OnPropertyChanged("ActivePieceSize");
				}
			}
		}

		// Token: 0x1700084C RID: 2124
		// (get) Token: 0x060018EF RID: 6383 RVA: 0x0005FC87 File Offset: 0x0005DE87
		// (set) Token: 0x060018F0 RID: 6384 RVA: 0x0005FC8F File Offset: 0x0005DE8F
		[DataSourceProperty]
		public string ComponentSizeLbl
		{
			get
			{
				return this._componentSizeLbl;
			}
			set
			{
				if (value != this._componentSizeLbl)
				{
					this._componentSizeLbl = value;
					base.OnPropertyChangedWithValue<string>(value, "ComponentSizeLbl");
				}
			}
		}

		// Token: 0x1700084D RID: 2125
		// (get) Token: 0x060018F1 RID: 6385 RVA: 0x0005FCB2 File Offset: 0x0005DEB2
		// (set) Token: 0x060018F2 RID: 6386 RVA: 0x0005FCBA File Offset: 0x0005DEBA
		[DataSourceProperty]
		public bool IsWeaponCivilian
		{
			get
			{
				return this._isWeaponCivilian;
			}
			set
			{
				if (value != this._isWeaponCivilian)
				{
					this._isWeaponCivilian = value;
					base.OnPropertyChangedWithValue(value, "IsWeaponCivilian");
				}
			}
		}

		// Token: 0x1700084E RID: 2126
		// (get) Token: 0x060018F3 RID: 6387 RVA: 0x0005FCD8 File Offset: 0x0005DED8
		// (set) Token: 0x060018F4 RID: 6388 RVA: 0x0005FCE0 File Offset: 0x0005DEE0
		[DataSourceProperty]
		public HintViewModel ScabbardHint
		{
			get
			{
				return this._scabbardHint;
			}
			set
			{
				if (value != this._scabbardHint)
				{
					this._scabbardHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "ScabbardHint");
				}
			}
		}

		// Token: 0x1700084F RID: 2127
		// (get) Token: 0x060018F5 RID: 6389 RVA: 0x0005FCFE File Offset: 0x0005DEFE
		// (set) Token: 0x060018F6 RID: 6390 RVA: 0x0005FD06 File Offset: 0x0005DF06
		[DataSourceProperty]
		public HintViewModel RandomizeHint
		{
			get
			{
				return this._randomizeHint;
			}
			set
			{
				if (value != this._randomizeHint)
				{
					this._randomizeHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "RandomizeHint");
				}
			}
		}

		// Token: 0x17000850 RID: 2128
		// (get) Token: 0x060018F7 RID: 6391 RVA: 0x0005FD24 File Offset: 0x0005DF24
		// (set) Token: 0x060018F8 RID: 6392 RVA: 0x0005FD2C File Offset: 0x0005DF2C
		[DataSourceProperty]
		public HintViewModel UndoHint
		{
			get
			{
				return this._undoHint;
			}
			set
			{
				if (value != this._undoHint)
				{
					this._undoHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "UndoHint");
				}
			}
		}

		// Token: 0x17000851 RID: 2129
		// (get) Token: 0x060018F9 RID: 6393 RVA: 0x0005FD4A File Offset: 0x0005DF4A
		// (set) Token: 0x060018FA RID: 6394 RVA: 0x0005FD52 File Offset: 0x0005DF52
		[DataSourceProperty]
		public HintViewModel RedoHint
		{
			get
			{
				return this._redoHint;
			}
			set
			{
				if (value != this._redoHint)
				{
					this._redoHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "RedoHint");
				}
			}
		}

		// Token: 0x17000852 RID: 2130
		// (get) Token: 0x060018FB RID: 6395 RVA: 0x0005FD70 File Offset: 0x0005DF70
		// (set) Token: 0x060018FC RID: 6396 RVA: 0x0005FD78 File Offset: 0x0005DF78
		[DataSourceProperty]
		public MBBindingList<ItemFlagVM> WeaponFlagIconsList
		{
			get
			{
				return this._weaponFlagIconsList;
			}
			set
			{
				if (value != this._weaponFlagIconsList)
				{
					this._weaponFlagIconsList = value;
					base.OnPropertyChangedWithValue<MBBindingList<ItemFlagVM>>(value, "WeaponFlagIconsList");
				}
			}
		}

		// Token: 0x17000853 RID: 2131
		// (get) Token: 0x060018FD RID: 6397 RVA: 0x0005FD96 File Offset: 0x0005DF96
		// (set) Token: 0x060018FE RID: 6398 RVA: 0x0005FD9E File Offset: 0x0005DF9E
		[DataSourceProperty]
		public CraftingHistoryVM CraftingHistory
		{
			get
			{
				return this._craftingHistory;
			}
			set
			{
				if (value != this._craftingHistory)
				{
					this._craftingHistory = value;
					base.OnPropertyChangedWithValue<CraftingHistoryVM>(value, "CraftingHistory");
				}
			}
		}

		// Token: 0x04000B1B RID: 2843
		private WeaponDesignVM.CraftingPieceTierFilter _currentTierFilter = WeaponDesignVM.CraftingPieceTierFilter.All;

		// Token: 0x04000B1C RID: 2844
		public const int MAX_SKILL_LEVEL = 300;

		// Token: 0x04000B1D RID: 2845
		public ItemObject CraftedItemObject;

		// Token: 0x04000B1E RID: 2846
		private int _selectedWeaponClassIndex;

		// Token: 0x04000B1F RID: 2847
		private readonly IViewDataTracker _viewDataTracker = Campaign.Current.GetCampaignBehavior<IViewDataTracker>();

		// Token: 0x04000B20 RID: 2848
		private readonly List<CraftingTemplate> _primaryUsages;

		// Token: 0x04000B21 RID: 2849
		private readonly WeaponDesignVM.PieceTierComparer _pieceTierComparer;

		// Token: 0x04000B22 RID: 2850
		private readonly WeaponDesignVM.TemplateComparer _templateComparer;

		// Token: 0x04000B23 RID: 2851
		private readonly ICraftingCampaignBehavior _craftingBehavior;

		// Token: 0x04000B24 RID: 2852
		private readonly Action _onRefresh;

		// Token: 0x04000B25 RID: 2853
		private readonly Action _onWeaponCrafted;

		// Token: 0x04000B26 RID: 2854
		private readonly Func<CraftingAvailableHeroItemVM> _getCurrentCraftingHero;

		// Token: 0x04000B27 RID: 2855
		private readonly Action<CraftingOrder> _refreshHeroAvailabilities;

		// Token: 0x04000B28 RID: 2856
		private Func<WeaponComponentData, ItemObject.ItemUsageSetFlags> _getItemUsageSetFlags;

		// Token: 0x04000B29 RID: 2857
		private Crafting _crafting;

		// Token: 0x04000B2A RID: 2858
		private bool _updatePiece = true;

		// Token: 0x04000B2B RID: 2859
		private Dictionary<CraftingPiece.PieceTypes, CraftingPieceListVM> _pieceListsDictionary;

		// Token: 0x04000B2C RID: 2860
		private Dictionary<CraftingPiece, CraftingPieceVM> _pieceVMs;

		// Token: 0x04000B2D RID: 2861
		private TextObject _difficultyTextobj = new TextObject("{=cbbUzYX3}Difficulty: {DIFFICULTY}", null);

		// Token: 0x04000B2E RID: 2862
		private TextObject _orderDifficultyTextObj = new TextObject("{=8szijlHj}Order Difficulty: {DIFFICULTY}", null);

		// Token: 0x04000B2F RID: 2863
		private bool _isAutoSelectingPieces;

		// Token: 0x04000B30 RID: 2864
		private bool _shouldRecordHistory;

		// Token: 0x04000B31 RID: 2865
		private MBBindingList<TierFilterTypeVM> _tierFilters;

		// Token: 0x04000B32 RID: 2866
		private string _currentCraftedWeaponTemplateId;

		// Token: 0x04000B33 RID: 2867
		private string _chooseOrderText;

		// Token: 0x04000B34 RID: 2868
		private string _chooseWeaponTypeText;

		// Token: 0x04000B35 RID: 2869
		private string _currentCraftedWeaponTypeText;

		// Token: 0x04000B36 RID: 2870
		private MBBindingList<CraftingPieceListVM> _pieceLists;

		// Token: 0x04000B37 RID: 2871
		private int _selectedPieceTypeIndex;

		// Token: 0x04000B38 RID: 2872
		private bool _showOnlyUnlockedPieces;

		// Token: 0x04000B39 RID: 2873
		private string _missingPropertyWarningText;

		// Token: 0x04000B3A RID: 2874
		private bool _isInFinalCraftingStage;

		// Token: 0x04000B3B RID: 2875
		private string _componentSizeLbl;

		// Token: 0x04000B3C RID: 2876
		private string _itemName;

		// Token: 0x04000B3D RID: 2877
		private string _difficultyText;

		// Token: 0x04000B3E RID: 2878
		private int _bladeSize;

		// Token: 0x04000B3F RID: 2879
		private int _pommelSize;

		// Token: 0x04000B40 RID: 2880
		private int _handleSize;

		// Token: 0x04000B41 RID: 2881
		private int _guardSize;

		// Token: 0x04000B42 RID: 2882
		private CraftingPieceVM _selectedBladePiece;

		// Token: 0x04000B43 RID: 2883
		private CraftingPieceVM _selectedGuardPiece;

		// Token: 0x04000B44 RID: 2884
		private CraftingPieceVM _selectedHandlePiece;

		// Token: 0x04000B45 RID: 2885
		private CraftingPieceVM _selectedPommelPiece;

		// Token: 0x04000B46 RID: 2886
		private CraftingPieceListVM _activePieceList;

		// Token: 0x04000B47 RID: 2887
		private CraftingPieceListVM _bladePieceList;

		// Token: 0x04000B48 RID: 2888
		private CraftingPieceListVM _guardPieceList;

		// Token: 0x04000B49 RID: 2889
		private CraftingPieceListVM _handlePieceList;

		// Token: 0x04000B4A RID: 2890
		private CraftingPieceListVM _pommelPieceList;

		// Token: 0x04000B4B RID: 2891
		private string _alternativeUsageText;

		// Token: 0x04000B4C RID: 2892
		private string _defaultUsageText;

		// Token: 0x04000B4D RID: 2893
		private bool _isScabbardVisible;

		// Token: 0x04000B4E RID: 2894
		private bool _currentWeaponHasScabbard;

		// Token: 0x04000B4F RID: 2895
		public SelectorVM<CraftingSecondaryUsageItemVM> _secondaryUsageSelector;

		// Token: 0x04000B50 RID: 2896
		private ItemCollectionElementViewModel _craftedItemVisual;

		// Token: 0x04000B51 RID: 2897
		private MBBindingList<CraftingListPropertyItem> _primaryPropertyList;

		// Token: 0x04000B52 RID: 2898
		private MBBindingList<WeaponDesignResultPropertyItemVM> _designResultPropertyList;

		// Token: 0x04000B53 RID: 2899
		private int _currentDifficulty;

		// Token: 0x04000B54 RID: 2900
		private int _currentOrderDifficulty;

		// Token: 0x04000B55 RID: 2901
		private int _maxDifficulty;

		// Token: 0x04000B56 RID: 2902
		private string _currentDifficultyText;

		// Token: 0x04000B57 RID: 2903
		private string _currentOrderDifficultyText;

		// Token: 0x04000B58 RID: 2904
		private string _currentCraftingSkillValueText;

		// Token: 0x04000B59 RID: 2905
		private bool _isCurrentHeroAtMaxCraftingSkill;

		// Token: 0x04000B5A RID: 2906
		private int _currentHeroCraftingSkill;

		// Token: 0x04000B5B RID: 2907
		private bool _isWeaponCivilian;

		// Token: 0x04000B5C RID: 2908
		private HintViewModel _scabbardHint;

		// Token: 0x04000B5D RID: 2909
		private HintViewModel _randomizeHint;

		// Token: 0x04000B5E RID: 2910
		private HintViewModel _undoHint;

		// Token: 0x04000B5F RID: 2911
		private HintViewModel _redoHint;

		// Token: 0x04000B60 RID: 2912
		private HintViewModel _showOnlyUnlockedPiecesHint;

		// Token: 0x04000B61 RID: 2913
		private BasicTooltipViewModel _difficultyExplanationHint;

		// Token: 0x04000B62 RID: 2914
		private BasicTooltipViewModel _orderDisabledReasonHint;

		// Token: 0x04000B63 RID: 2915
		private CraftingOrderItemVM _activeCraftingOrder;

		// Token: 0x04000B64 RID: 2916
		private CraftingOrderPopupVM _craftingOrderPopup;

		// Token: 0x04000B65 RID: 2917
		private WeaponClassSelectionPopupVM _weaponClassSelectionPopup;

		// Token: 0x04000B66 RID: 2918
		private string _freeModeButtonText;

		// Token: 0x04000B67 RID: 2919
		private bool _isOrderButtonActive;

		// Token: 0x04000B68 RID: 2920
		private bool _isInOrderMode;

		// Token: 0x04000B69 RID: 2921
		private WeaponDesignResultPopupVM _craftingResultPopup;

		// Token: 0x04000B6A RID: 2922
		private MBBindingList<ItemFlagVM> _weaponFlagIconsList;

		// Token: 0x04000B6B RID: 2923
		private CraftingHistoryVM _craftingHistory;

		// Token: 0x04000B6C RID: 2924
		private TextObject _currentCraftingSkillText;

		// Token: 0x02000266 RID: 614
		[Flags]
		public enum CraftingPieceTierFilter
		{
			// Token: 0x040012DF RID: 4831
			None = 0,
			// Token: 0x040012E0 RID: 4832
			Tier1 = 1,
			// Token: 0x040012E1 RID: 4833
			Tier2 = 2,
			// Token: 0x040012E2 RID: 4834
			Tier3 = 4,
			// Token: 0x040012E3 RID: 4835
			Tier4 = 8,
			// Token: 0x040012E4 RID: 4836
			Tier5 = 16,
			// Token: 0x040012E5 RID: 4837
			All = 31
		}

		// Token: 0x02000267 RID: 615
		public class PieceTierComparer : IComparer<CraftingPieceVM>
		{
			// Token: 0x0600268A RID: 9866 RVA: 0x00083478 File Offset: 0x00081678
			public int Compare(CraftingPieceVM x, CraftingPieceVM y)
			{
				if (x.IsEmpty != y.IsEmpty)
				{
					if (!x.IsEmpty)
					{
						return 1;
					}
					return -1;
				}
				else
				{
					if (x.Tier != y.Tier)
					{
						return x.Tier.CompareTo(y.Tier);
					}
					return x.CraftingPiece.CraftingPiece.StringId.CompareTo(y.CraftingPiece.CraftingPiece.StringId);
				}
			}
		}

		// Token: 0x02000268 RID: 616
		public class TemplateComparer : IComparer<CraftingTemplate>
		{
			// Token: 0x0600268C RID: 9868 RVA: 0x000834EF File Offset: 0x000816EF
			public int Compare(CraftingTemplate x, CraftingTemplate y)
			{
				return string.Compare(x.StringId, y.StringId, StringComparison.OrdinalIgnoreCase);
			}
		}

		// Token: 0x02000269 RID: 617
		public class WeaponPropertyComparer : IComparer<CraftingListPropertyItem>
		{
			// Token: 0x0600268E RID: 9870 RVA: 0x0008350C File Offset: 0x0008170C
			public int Compare(CraftingListPropertyItem x, CraftingListPropertyItem y)
			{
				return ((int)x.Type).CompareTo((int)y.Type);
			}
		}
	}
}
