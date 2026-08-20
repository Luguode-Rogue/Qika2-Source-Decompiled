using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Core.ViewModelCollection.Selector;
using TaleWorlds.Engine;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade.ViewModelCollection.Input;

namespace TaleWorlds.MountAndBlade.ViewModelCollection.FaceGenerator
{
	// Token: 0x0200007E RID: 126
	public class FaceGenVM : ViewModel
	{
		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x060009D2 RID: 2514 RVA: 0x00021CE6 File Offset: 0x0001FEE6
		private bool _isAgeAvailable
		{
			get
			{
				return this._openedFromMultiplayer || this._showDebugValues;
			}
		}

		// Token: 0x170002EA RID: 746
		// (get) Token: 0x060009D3 RID: 2515 RVA: 0x00021CF8 File Offset: 0x0001FEF8
		private bool _isWeightAvailable
		{
			get
			{
				return !this._openedFromMultiplayer || this._showDebugValues;
			}
		}

		// Token: 0x170002EB RID: 747
		// (get) Token: 0x060009D4 RID: 2516 RVA: 0x00021D0A File Offset: 0x0001FF0A
		private bool _isBuildAvailable
		{
			get
			{
				return !this._openedFromMultiplayer || this._showDebugValues;
			}
		}

		// Token: 0x170002EC RID: 748
		// (get) Token: 0x060009D5 RID: 2517 RVA: 0x00021D1C File Offset: 0x0001FF1C
		private bool _isRaceAvailable
		{
			get
			{
				return (FaceGen.GetRaceCount() > 1 && !this._openedFromMultiplayer) || this._showDebugValues;
			}
		}

		// Token: 0x060009D6 RID: 2518 RVA: 0x00021D36 File Offset: 0x0001FF36
		public void SetFaceGenerationParams(FaceGenerationParams faceGenerationParams)
		{
			this._faceGenerationParams = faceGenerationParams;
		}

		// Token: 0x060009D7 RID: 2519 RVA: 0x00021D40 File Offset: 0x0001FF40
		public FaceGenVM(BodyGenerator bodyGenerator, IFaceGeneratorHandler faceGeneratorScreen, Action<float> onHeightChanged, Action onAgeChanged, TextObject affirmitiveText, TextObject negativeText, int currentStageIndex, int totalStagesCount, int furthestIndex, Action<int> goToIndex, bool canChangeGender, bool openedFromMultiplayer, IFaceGeneratorCustomFilter filter)
		{
			this._bodyGenerator = bodyGenerator;
			this._faceGeneratorScreen = faceGeneratorScreen;
			this._showDebugValues = FaceGen.ShowDebugValues;
			this._affirmitiveText = affirmitiveText;
			this._negativeText = negativeText;
			this._openedFromMultiplayer = openedFromMultiplayer;
			this._filter = filter;
			this.CanChangeGender = (canChangeGender || this._showDebugValues);
			this._onHeightChanged = onHeightChanged;
			this._onAgeChanged = onAgeChanged;
			this._goToIndex = goToIndex;
			this.TotalStageCount = totalStagesCount;
			this.CurrentStageIndex = currentStageIndex;
			this.FurthestIndex = furthestIndex;
			this.CameraControlKeys = new MBBindingList<InputKeyItemVM>();
			this.BodyProperties = new MBBindingList<FaceGenPropertyVM>();
			this.FaceProperties = new MBBindingList<FaceGenPropertyVM>();
			this.EyesProperties = new MBBindingList<FaceGenPropertyVM>();
			this.NoseProperties = new MBBindingList<FaceGenPropertyVM>();
			this.MouthProperties = new MBBindingList<FaceGenPropertyVM>();
			this.HairProperties = new MBBindingList<FaceGenPropertyVM>();
			this.TaintProperties = new MBBindingList<FaceGenPropertyVM>();
			this._tabProperties = new Dictionary<FaceGenVM.FaceGenTabs, MBBindingList<FaceGenPropertyVM>>
			{
				{
					FaceGenVM.FaceGenTabs.Body,
					this.BodyProperties
				},
				{
					FaceGenVM.FaceGenTabs.Face,
					this.FaceProperties
				},
				{
					FaceGenVM.FaceGenTabs.Eyes,
					this.EyesProperties
				},
				{
					FaceGenVM.FaceGenTabs.Nose,
					this.NoseProperties
				},
				{
					FaceGenVM.FaceGenTabs.Mouth,
					this.MouthProperties
				},
				{
					FaceGenVM.FaceGenTabs.Hair,
					this.HairProperties
				},
				{
					FaceGenVM.FaceGenTabs.Taint,
					this.TaintProperties
				}
			};
			this.TaintTypes = new MBBindingList<FacegenListItemVM>();
			this.BeardTypes = new MBBindingList<FacegenListItemVM>();
			this.HairTypes = new MBBindingList<FacegenListItemVM>();
			this.IsDressed = false;
			this.genderBasedSelectedValues = new FaceGenVM.GenderBasedSelectedValue[2];
			this.genderBasedSelectedValues[0].Reset();
			this.genderBasedSelectedValues[1].Reset();
			this._undoCommands = new List<UndoRedoKey>(100);
			this._redoCommands = new List<UndoRedoKey>(100);
			this.IsUndoEnabled = false;
			this.IsRedoEnabled = false;
			this._initialValues = new Dictionary<string, float>();
			this.CanChangeRace = this._isRaceAvailable;
			this.RefreshValues();
		}

		// Token: 0x060009D8 RID: 2520 RVA: 0x00021F88 File Offset: 0x00020188
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.BodyHint = new HintViewModel(GameTexts.FindText("str_body", null), null);
			this.FaceHint = new HintViewModel(GameTexts.FindText("str_face", null), null);
			this.EyesHint = new HintViewModel(GameTexts.FindText("str_eyes", null), null);
			this.NoseHint = new HintViewModel(GameTexts.FindText("str_nose", null), null);
			this.HairHint = new HintViewModel(GameTexts.FindText("str_hair", null), null);
			this.TaintHint = new HintViewModel(GameTexts.FindText("str_face_gen_markings", null), null);
			this.MouthHint = new HintViewModel(GameTexts.FindText("str_mouth", null), null);
			this.RedoHint = new HintViewModel(GameTexts.FindText("str_redo", null), null);
			this.UndoHint = new HintViewModel(GameTexts.FindText("str_undo", null), null);
			this.RandomizeHint = new HintViewModel(GameTexts.FindText("str_randomize", null), null);
			this.RandomizeAllHint = new HintViewModel(GameTexts.FindText("str_randomize_all", null), null);
			this.ResetHint = new HintViewModel(GameTexts.FindText("str_reset", null), null);
			this.ResetAllHint = new HintViewModel(GameTexts.FindText("str_reset_all", null), null);
			this.ClothHint = new HintViewModel(GameTexts.FindText("str_face_gen_change_cloth", null), null);
			this.FlipHairLbl = new TextObject("{=74PKmRWJ}Flip Hair", null).ToString();
			this.SkinColorLbl = GameTexts.FindText("sf_facegen_skin_color", null).ToString();
			this.GenderLbl = GameTexts.FindText("sf_facegen_gender", null).ToString();
			this.RaceLbl = GameTexts.FindText("sf_facegen_race", null).ToString();
			this.Title = GameTexts.FindText("sf_facegen_title", null).ToString();
			this.DoneBtnLbl = this._affirmitiveText.ToString();
			this.CancelBtnLbl = this._negativeText.ToString();
			FacegenListItemVM selectedTaintType = this._selectedTaintType;
			if (selectedTaintType != null)
			{
				selectedTaintType.RefreshValues();
			}
			FacegenListItemVM selectedBeardType = this._selectedBeardType;
			if (selectedBeardType != null)
			{
				selectedBeardType.RefreshValues();
			}
			FacegenListItemVM selectedHairType = this._selectedHairType;
			if (selectedHairType != null)
			{
				selectedHairType.RefreshValues();
			}
			this._bodyProperties.ApplyActionOnAllItems(delegate(FaceGenPropertyVM x)
			{
				x.RefreshValues();
			});
			this._faceProperties.ApplyActionOnAllItems(delegate(FaceGenPropertyVM x)
			{
				x.RefreshValues();
			});
			this._eyesProperties.ApplyActionOnAllItems(delegate(FaceGenPropertyVM x)
			{
				x.RefreshValues();
			});
			this._noseProperties.ApplyActionOnAllItems(delegate(FaceGenPropertyVM x)
			{
				x.RefreshValues();
			});
			this._mouthProperties.ApplyActionOnAllItems(delegate(FaceGenPropertyVM x)
			{
				x.RefreshValues();
			});
			this._hairProperties.ApplyActionOnAllItems(delegate(FaceGenPropertyVM x)
			{
				x.RefreshValues();
			});
			this._taintProperties.ApplyActionOnAllItems(delegate(FaceGenPropertyVM x)
			{
				x.RefreshValues();
			});
			this._taintTypes.ApplyActionOnAllItems(delegate(FacegenListItemVM x)
			{
				x.RefreshValues();
			});
			this._beardTypes.ApplyActionOnAllItems(delegate(FacegenListItemVM x)
			{
				x.RefreshValues();
			});
			this._hairTypes.ApplyActionOnAllItems(delegate(FacegenListItemVM x)
			{
				x.RefreshValues();
			});
			FaceGenPropertyVM soundPreset = this._soundPreset;
			if (soundPreset != null)
			{
				soundPreset.RefreshValues();
			}
			FaceGenPropertyVM faceTypes = this._faceTypes;
			if (faceTypes != null)
			{
				faceTypes.RefreshValues();
			}
			FaceGenPropertyVM teethTypes = this._teethTypes;
			if (teethTypes != null)
			{
				teethTypes.RefreshValues();
			}
			FaceGenPropertyVM eyebrowTypes = this._eyebrowTypes;
			if (eyebrowTypes != null)
			{
				eyebrowTypes.RefreshValues();
			}
			SelectorVM<SelectorItemVM> skinColorSelector = this._skinColorSelector;
			if (skinColorSelector != null)
			{
				skinColorSelector.RefreshValues();
			}
			SelectorVM<SelectorItemVM> hairColorSelector = this._hairColorSelector;
			if (hairColorSelector != null)
			{
				hairColorSelector.RefreshValues();
			}
			SelectorVM<SelectorItemVM> tattooColorSelector = this._tattooColorSelector;
			if (tattooColorSelector != null)
			{
				tattooColorSelector.RefreshValues();
			}
			SelectorVM<SelectorItemVM> raceSelector = this._raceSelector;
			if (raceSelector == null)
			{
				return;
			}
			raceSelector.RefreshValues();
		}

		// Token: 0x060009D9 RID: 2521 RVA: 0x000223CC File Offset: 0x000205CC
		public void InitializeHistory(FaceGenHistory faceGenHistory)
		{
			if (faceGenHistory != null)
			{
				if (faceGenHistory.UndoCommands != null)
				{
					this._undoCommands = faceGenHistory.UndoCommands;
				}
				if (faceGenHistory.RedoCommands != null)
				{
					this._redoCommands = faceGenHistory.RedoCommands;
				}
				if (faceGenHistory.InitialValues != null)
				{
					this._initialValues = faceGenHistory.InitialValues;
				}
			}
			this.IsUndoEnabled = (this._undoCommands.Count > 0);
			this.IsRedoEnabled = (this._redoCommands.Count > 0);
		}

		// Token: 0x060009DA RID: 2522 RVA: 0x00022440 File Offset: 0x00020640
		private void FilterCategories()
		{
			FaceGeneratorStage[] availableStages = this._filter.GetAvailableStages();
			this.IsBodyEnabled = availableStages.Contains(FaceGeneratorStage.Body);
			this.IsFaceEnabled = availableStages.Contains(FaceGeneratorStage.Face);
			this.IsEyesEnabled = availableStages.Contains(FaceGeneratorStage.Eyes);
			this.IsNoseEnabled = availableStages.Contains(FaceGeneratorStage.Nose);
			this.IsMouthEnabled = availableStages.Contains(FaceGeneratorStage.Mouth);
			this.IsHairEnabled = availableStages.Contains(FaceGeneratorStage.Hair);
			this.IsTaintEnabled = availableStages.Contains(FaceGeneratorStage.Taint);
			this.Tab = (int)availableStages.FirstOrDefault<FaceGeneratorStage>();
		}

		// Token: 0x060009DB RID: 2523 RVA: 0x000224C0 File Offset: 0x000206C0
		private void SetColorCodes()
		{
			this._skinColors = MBBodyProperties.GetSkinColorGradientPoints(this._selectedRace, this.SelectedGender, (int)this._bodyGenerator.Character.Age);
			this._hairColors = MBBodyProperties.GetHairColorGradientPoints(this._selectedRace, this.SelectedGender, (int)this._bodyGenerator.Character.Age);
			this._tattooColors = MBBodyProperties.GetTatooColorGradientPoints(this._selectedRace, this.SelectedGender, (int)this._bodyGenerator.Character.Age);
			this.SkinColorSelector = new SelectorVM<SelectorItemVM>(this._skinColors.Select(delegate(uint t)
			{
				t %= 4278190080U;
				return "#" + Convert.ToString((long)((ulong)t), 16).PadLeft(6, '0').ToUpper() + "FF";
			}).ToList<string>(), MathF.Round(this._faceGenerationParams.CurrentSkinColorOffset * (float)(this._skinColors.Count - 1)), new Action<SelectorVM<SelectorItemVM>>(this.OnSelectSkinColor));
			this.HairColorSelector = new SelectorVM<SelectorItemVM>(this._hairColors.Select(delegate(uint t)
			{
				t %= 4278190080U;
				return "#" + Convert.ToString((long)((ulong)t), 16).PadLeft(6, '0').ToUpper() + "FF";
			}).ToList<string>(), MathF.Round(this._faceGenerationParams.CurrentHairColorOffset * (float)(this._hairColors.Count - 1)), new Action<SelectorVM<SelectorItemVM>>(this.OnSelectHairColor));
			this.TattooColorSelector = new SelectorVM<SelectorItemVM>(this._tattooColors.Select(delegate(uint t)
			{
				t %= 4278190080U;
				return "#" + Convert.ToString((long)((ulong)t), 16).PadLeft(6, '0').ToUpper() + "FF";
			}).ToList<string>(), MathF.Round(this._faceGenerationParams.CurrentFaceTattooColorOffset1 * (float)(this._tattooColors.Count - 1)), new Action<SelectorVM<SelectorItemVM>>(this.OnSelectTattooColor));
		}

		// Token: 0x060009DC RID: 2524 RVA: 0x00022674 File Offset: 0x00020874
		private void OnSelectSkinColor(SelectorVM<SelectorItemVM> s)
		{
			this.AddCommand();
			this._faceGenerationParams.CurrentSkinColorOffset = (float)s.SelectedIndex / (float)(this._skinColors.Count - 1);
			this.UpdateFace();
		}

		// Token: 0x060009DD RID: 2525 RVA: 0x000226A3 File Offset: 0x000208A3
		private void OnSelectTattooColor(SelectorVM<SelectorItemVM> s)
		{
			this.AddCommand();
			this._faceGenerationParams.CurrentFaceTattooColorOffset1 = (float)s.SelectedIndex / (float)(this._tattooColors.Count - 1);
			this.UpdateFace();
		}

		// Token: 0x060009DE RID: 2526 RVA: 0x000226D2 File Offset: 0x000208D2
		private void OnSelectHairColor(SelectorVM<SelectorItemVM> s)
		{
			this.AddCommand();
			this._faceGenerationParams.CurrentHairColorOffset = (float)s.SelectedIndex / (float)(this._hairColors.Count - 1);
			this.UpdateFace();
		}

		// Token: 0x060009DF RID: 2527 RVA: 0x00022704 File Offset: 0x00020904
		private void OnSelectRace(SelectorVM<SelectorItemVM> s)
		{
			this.AddCommand();
			this._selectedRace = s.SelectedIndex;
			if (this._initialRace == -1 && !this.TryGetInitialValue("SelectedRace", ref this._initialRace))
			{
				this.SetOrAddInitialValue("SelectedRace", (float)this._selectedRace);
			}
			this.UpdateRaceAndGenderBasedResources();
			this.Refresh(true);
		}

		// Token: 0x060009E0 RID: 2528 RVA: 0x0002275E File Offset: 0x0002095E
		private void OnHeightChanged()
		{
			Action<float> onHeightChanged = this._onHeightChanged;
			if (onHeightChanged == null)
			{
				return;
			}
			FaceGenPropertyVM heightSlider = this._heightSlider;
			onHeightChanged((heightSlider != null) ? heightSlider.Value : 0f);
		}

		// Token: 0x060009E1 RID: 2529 RVA: 0x00022786 File Offset: 0x00020986
		private void OnAgeChanged()
		{
			Action onAgeChanged = this._onAgeChanged;
			if (onAgeChanged == null)
			{
				return;
			}
			onAgeChanged();
		}

		// Token: 0x060009E2 RID: 2530 RVA: 0x00022798 File Offset: 0x00020998
		private void SetTabAvailabilities()
		{
			this._tabAvailabilities = new MBList<bool>
			{
				this.IsBodyEnabled,
				this.IsFaceEnabled,
				this.IsEyesEnabled,
				this.IsNoseEnabled,
				this.IsMouthEnabled,
				this.IsHairEnabled,
				this.IsTaintEnabled
			};
		}

		// Token: 0x060009E3 RID: 2531 RVA: 0x00022804 File Offset: 0x00020A04
		public void OnTabClicked(int index)
		{
			this.Tab = index;
		}

		// Token: 0x060009E4 RID: 2532 RVA: 0x00022810 File Offset: 0x00020A10
		public void SelectPreviousTab()
		{
			int num = (this.Tab <= 0) ? 6 : (this.Tab - 1);
			while (!this._tabAvailabilities[num] && num != this.Tab)
			{
				num = ((num <= 0) ? 6 : (num - 1));
			}
			this.Tab = num;
		}

		// Token: 0x060009E5 RID: 2533 RVA: 0x00022860 File Offset: 0x00020A60
		public void SelectNextTab()
		{
			int num = (this.Tab + 1) % 7;
			while (!this._tabAvailabilities[num] && num != this.Tab)
			{
				num = (num + 1) % 7;
			}
			this.Tab = num;
		}

		// Token: 0x060009E6 RID: 2534 RVA: 0x000228A0 File Offset: 0x00020AA0
		public void Refresh(bool clearProperties)
		{
			if (!this._characterRefreshEnabled)
			{
				return;
			}
			this._characterRefreshEnabled = false;
			base.OnPropertyChanged("FlipHairCb");
			this._selectedRace = this._faceGenerationParams.CurrentRace;
			this.SelectedGender = this._faceGenerationParams.CurrentGender;
			this.SetColorCodes();
			int num = 0;
			MBBodyProperties.GetParamsMax(this._selectedRace, this.SelectedGender, (int)this._faceGenerationParams.CurrentAge, ref num, ref this.beardNum, ref this.faceTextureNum, ref this.mouthTextureNum, ref this.faceTattooNum, ref this._newSoundPresetSize, ref this.eyebrowTextureNum, ref this._scale);
			this.HairNum = num;
			MBBodyProperties.GetZeroProbabilities(this._selectedRace, this.SelectedGender, this._faceGenerationParams.CurrentAge, ref this._faceGenerationParams.TattooZeroProbability);
			if (clearProperties)
			{
				foreach (KeyValuePair<FaceGenVM.FaceGenTabs, MBBindingList<FaceGenPropertyVM>> keyValuePair in this._tabProperties)
				{
					keyValuePair.Value.Clear();
				}
			}
			int keyTimePoint = 0;
			int keyTimePoint2 = 0;
			int keyTimePoint3 = 0;
			int keyTimePoint4 = 0;
			if (clearProperties)
			{
				int faceGenInstancesLength = MBBodyProperties.GetFaceGenInstancesLength(this._faceGenerationParams.CurrentRace, this._faceGenerationParams.CurrentGender, (int)this._faceGenerationParams.CurrentAge);
				for (int i = 0; i < faceGenInstancesLength; i++)
				{
					DeformKeyData deformKeyData = MBBodyProperties.GetDeformKeyData(i, this._faceGenerationParams.CurrentRace, this._faceGenerationParams.CurrentGender, (int)this._faceGenerationParams.CurrentAge);
					TextObject textObject = new TextObject("{=bsiRNJtk}{NAME}:", null);
					textObject.SetTextVariable("NAME", GameTexts.FindText("str_facegen_skin", deformKeyData.Id));
					if (GameTexts.FindText("str_facegen_skin", deformKeyData.Id).ToString().Contains("exist"))
					{
						Debug.FailedAssert(deformKeyData.Id + " id name doesn't exist", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade.ViewModelCollection\\FaceGenerator\\FaceGenVM.cs", "Refresh", 455);
					}
					if (deformKeyData.Id == "weight")
					{
						keyTimePoint2 = deformKeyData.KeyTimePoint;
					}
					else if (deformKeyData.Id == "build")
					{
						keyTimePoint4 = deformKeyData.KeyTimePoint;
					}
					else if (deformKeyData.Id == "height")
					{
						keyTimePoint = deformKeyData.KeyTimePoint;
					}
					else if (deformKeyData.Id == "age")
					{
						keyTimePoint3 = deformKeyData.KeyTimePoint;
					}
					else
					{
						float num2 = this._faceGenerationParams.KeyWeights[i];
						float initialValue = num2;
						if (!this.TryGetInitialValue(textObject.ToString(), ref initialValue))
						{
							this.SetOrAddInitialValue(textObject.ToString(), initialValue);
						}
						FaceGenPropertyVM item = new FaceGenPropertyVM(i, 0.0, 1.0, textObject, deformKeyData.KeyTimePoint, deformKeyData.GroupId, (double)num2, initialValue, new Action<int, float, bool, bool>(this.UpdateFace), new Action(this.AddCommand), new Action(this.ResetSliderPrevValues), true, false, false);
						if (deformKeyData.GroupId > -1 && deformKeyData.GroupId < 7)
						{
							this._tabProperties[(FaceGenVM.FaceGenTabs)deformKeyData.GroupId].Add(item);
						}
					}
				}
			}
			if (this._filter != null)
			{
				this.FilterCategories();
			}
			else if (this._tab == -1)
			{
				this.IsBodyEnabled = true;
				this.IsFaceEnabled = true;
				this.IsEyesEnabled = true;
				this.IsNoseEnabled = true;
				this.IsMouthEnabled = true;
				this.IsHairEnabled = true;
				this.IsTaintEnabled = true;
				this.Tab = 0;
			}
			this.SetTabAvailabilities();
			if (clearProperties)
			{
				TextObject textObject2 = new TextObject("{=G6hYIR5k}Voice Pitch:", null);
				float voicePitch = this._faceGenerationParams.VoicePitch;
				float initialValue2 = voicePitch;
				if (!this.TryGetInitialValue(textObject2.ToString(), ref initialValue2))
				{
					this.SetOrAddInitialValue(textObject2.ToString(), initialValue2);
				}
				FaceGenPropertyVM item = new FaceGenPropertyVM(-19, 0.0, 1.0, textObject2, -19, 0, (double)voicePitch, initialValue2, new Action<int, float, bool, bool>(this.UpdateFace), new Action(this.AddCommand), new Action(this.ResetSliderPrevValues), true, false, false);
				this._tabProperties[FaceGenVM.FaceGenTabs.Body].Add(item);
				TextObject textObject3 = new TextObject("{=cLJdeUWz}Height:", null);
				float num3 = (this._heightSlider == null) ? this._faceGenerationParams.HeightMultiplier : this._heightSlider.Value;
				float initialValue3 = num3;
				if (!this.TryGetInitialValue(textObject3.ToString(), ref initialValue3))
				{
					this.SetOrAddInitialValue(textObject3.ToString(), initialValue3);
				}
				this._heightSlider = new FaceGenPropertyVM(-16, (double)(this._openedFromMultiplayer ? 0.25f : 0f), (double)(this._openedFromMultiplayer ? 0.75f : 1f), textObject3, keyTimePoint, 0, (double)num3, initialValue3, new Action<int, float, bool, bool>(this.UpdateFace), new Action(this.AddCommand), new Action(this.ResetSliderPrevValues), true, false, false);
				this._tabProperties[FaceGenVM.FaceGenTabs.Body].Add(this._heightSlider);
				this.UpdateVoiceIndiciesFromCurrentParameters();
				if (this._isAgeAvailable)
				{
					double min = (double)(this._openedFromMultiplayer ? 25 : 3);
					TextObject textObject4 = new TextObject("{=H1emUb6k}Age:", null);
					float currentAge = this._faceGenerationParams.CurrentAge;
					float initialValue4 = currentAge;
					if (!this.TryGetInitialValue(textObject4.ToString(), ref initialValue4))
					{
						this.SetOrAddInitialValue(textObject4.ToString(), initialValue4);
					}
					item = new FaceGenPropertyVM(-11, min, 128.0, textObject4, keyTimePoint3, 0, (double)currentAge, initialValue4, new Action<int, float, bool, bool>(this.UpdateFace), new Action(this.AddCommand), new Action(this.ResetSliderPrevValues), true, false, false);
					this._tabProperties[FaceGenVM.FaceGenTabs.Body].Add(item);
				}
				if (this._isWeightAvailable)
				{
					TextObject textObject5 = new TextObject("{=zBld61ck}Weight:", null);
					float currentWeight = this._faceGenerationParams.CurrentWeight;
					float initialValue5 = currentWeight;
					if (!this.TryGetInitialValue(textObject5.ToString(), ref initialValue5))
					{
						this.SetOrAddInitialValue(textObject5.ToString(), initialValue5);
					}
					item = new FaceGenPropertyVM(-17, 0.0, 1.0, textObject5, keyTimePoint2, 0, (double)currentWeight, initialValue5, new Action<int, float, bool, bool>(this.UpdateFace), new Action(this.AddCommand), new Action(this.ResetSliderPrevValues), true, false, false);
					this._tabProperties[FaceGenVM.FaceGenTabs.Body].Add(item);
				}
				if (this._isBuildAvailable)
				{
					TextObject textObject6 = new TextObject("{=EUAKPHek}Build:", null);
					float currentBuild = this._faceGenerationParams.CurrentBuild;
					float initialValue6 = currentBuild;
					if (!this.TryGetInitialValue(textObject6.ToString(), ref initialValue6))
					{
						this.SetOrAddInitialValue(textObject6.ToString(), initialValue6);
					}
					item = new FaceGenPropertyVM(-18, 0.0, 1.0, textObject6, keyTimePoint4, 0, (double)currentBuild, initialValue6, new Action<int, float, bool, bool>(this.UpdateFace), new Action(this.AddCommand), new Action(this.ResetSliderPrevValues), true, false, false);
					this._tabProperties[FaceGenVM.FaceGenTabs.Body].Add(item);
				}
				TextObject textObject7 = new TextObject("{=qXxpITdc}Eye Color:", null);
				float currentEyeColorOffset = this._faceGenerationParams.CurrentEyeColorOffset;
				float initialValue7 = currentEyeColorOffset;
				if (!this.TryGetInitialValue(textObject7.ToString(), ref initialValue7))
				{
					this.SetOrAddInitialValue(textObject7.ToString(), initialValue7);
				}
				item = new FaceGenPropertyVM(-12, 0.0, 1.0, textObject7, -12, 2, (double)currentEyeColorOffset, initialValue7, new Action<int, float, bool, bool>(this.UpdateFace), new Action(this.AddCommand), new Action(this.ResetSliderPrevValues), true, false, false);
				this._tabProperties[FaceGenVM.FaceGenTabs.Eyes].Add(item);
				this.RaceSelector = new SelectorVM<SelectorItemVM>(FaceGen.GetRaceNames(), this._selectedRace, new Action<SelectorVM<SelectorItemVM>>(this.OnSelectRace));
			}
			this.UpdateRaceAndGenderBasedResources();
			if (!this._initialValuesSet)
			{
				this._initialSelectedTaintType = this._faceGenerationParams.CurrentFaceTattoo;
				if (!this.TryGetInitialValue("SelectedTaintType", ref this._initialSelectedTaintType))
				{
					this.SetOrAddInitialValue("SelectedTaintType", (float)this._initialSelectedTaintType);
				}
				this._initialSelectedBeardType = this._faceGenerationParams.CurrentBeard;
				if (!this.TryGetInitialValue("SelectedBeardType", ref this._initialSelectedBeardType))
				{
					this.SetOrAddInitialValue("SelectedBeardType", (float)this._initialSelectedBeardType);
				}
				this._initialSelectedHairType = this._faceGenerationParams.CurrentHair;
				if (!this.TryGetInitialValue("SelectedHairType", ref this._initialSelectedHairType))
				{
					this.SetOrAddInitialValue("SelectedHairType", (float)this._initialSelectedHairType);
				}
				this._initialSelectedHairColor = this._faceGenerationParams.CurrentHairColorOffset;
				if (!this.TryGetInitialValue("SelectedHairColor", ref this._initialSelectedHairColor))
				{
					this.SetOrAddInitialValue("SelectedHairColor", this._initialSelectedHairColor);
				}
				this._initialSelectedSkinColor = this._faceGenerationParams.CurrentSkinColorOffset;
				if (!this.TryGetInitialValue("SelectedSkinColor", ref this._initialSelectedSkinColor))
				{
					this.SetOrAddInitialValue("SelectedSkinColor", this._initialSelectedSkinColor);
				}
				this._initialSelectedTaintColor = this._faceGenerationParams.CurrentFaceTattooColorOffset1;
				if (!this.TryGetInitialValue("SelectedTaintColor", ref this._initialSelectedTaintColor))
				{
					this.SetOrAddInitialValue("SelectedTaintColor", this._initialSelectedTaintColor);
				}
				this._initialRace = this._selectedRace;
				if (!this.TryGetInitialValue("SelectedRace", ref this._initialRace))
				{
					this.SetOrAddInitialValue("SelectedRace", (float)this._initialRace);
				}
				this._initialGender = this.SelectedGender;
				if (!this.TryGetInitialValue("SelectedGender", ref this._initialGender))
				{
					this.SetOrAddInitialValue("SelectedGender", (float)this._initialGender);
				}
				this._initialValuesSet = true;
			}
			this._characterRefreshEnabled = true;
			this.UpdateFace();
		}

		// Token: 0x060009E7 RID: 2535 RVA: 0x0002322C File Offset: 0x0002142C
		private bool TryGetInitialValue(string propertyName, ref float initialValue)
		{
			float num;
			if (this._initialValues.TryGetValue(propertyName, out num))
			{
				initialValue = num;
				return true;
			}
			return false;
		}

		// Token: 0x060009E8 RID: 2536 RVA: 0x00023250 File Offset: 0x00021450
		private bool TryGetInitialValue(string propertyName, ref int initialValue)
		{
			float num;
			if (this._initialValues.TryGetValue(propertyName, out num))
			{
				initialValue = (int)num;
				return true;
			}
			return false;
		}

		// Token: 0x060009E9 RID: 2537 RVA: 0x00023274 File Offset: 0x00021474
		private void SetOrAddInitialValue(string propertyName, float initialValue)
		{
			if (this._initialValues.ContainsKey(propertyName))
			{
				this._initialValues[propertyName] = initialValue;
				return;
			}
			this._initialValues.Add(propertyName, initialValue);
		}

		// Token: 0x060009EA RID: 2538 RVA: 0x000232A0 File Offset: 0x000214A0
		private void UpdateRaceAndGenderBasedResources()
		{
			int num = 0;
			MBBodyProperties.GetParamsMax(this._selectedRace, this.SelectedGender, (int)this._faceGenerationParams.CurrentAge, ref num, ref this.beardNum, ref this.faceTextureNum, ref this.mouthTextureNum, ref this.faceTattooNum, ref this._newSoundPresetSize, ref this.eyebrowTextureNum, ref this._scale);
			this.HairNum = num;
			int[] source = Enumerable.Range(0, num).ToArray<int>();
			int[] source2 = Enumerable.Range(0, this.beardNum).ToArray<int>();
			if (this._filter != null)
			{
				source = this._filter.GetHaircutIndices(this._bodyGenerator.Character);
				source2 = this._filter.GetFacialHairIndices(this._bodyGenerator.Character);
			}
			this.BeardTypes.Clear();
			for (int i = 0; i < this.beardNum; i++)
			{
				if (source2.Contains(i) || i == this._faceGenerationParams.CurrentBeard)
				{
					FacegenListItemVM item = new FacegenListItemVM("FaceGen\\Beard\\img" + i, i, new Action<FacegenListItemVM, bool>(this.SetSelectedBeardType));
					this.BeardTypes.Add(item);
				}
			}
			string text = (this._selectedGender == 1) ? "Female" : "Male";
			this.HairTypes.Clear();
			for (int j = 0; j < num; j++)
			{
				if (source.Contains(j) || j == this._faceGenerationParams.CurrentHair)
				{
					FacegenListItemVM item2 = new FacegenListItemVM(string.Concat(new object[]
					{
						"FaceGen\\Hair\\",
						text,
						"\\img",
						j
					}), j, new Action<FacegenListItemVM, bool>(this.SetSelectedHairType));
					this.HairTypes.Add(item2);
				}
			}
			this.TaintTypes.Clear();
			for (int k = 0; k < this.faceTattooNum; k++)
			{
				FacegenListItemVM item3 = new FacegenListItemVM(string.Concat(new object[]
				{
					"FaceGen\\Tattoo\\",
					text,
					"\\img",
					k
				}), k, new Action<FacegenListItemVM, bool>(this.SetSelectedTattooType));
				this.TaintTypes.Add(item3);
			}
			this.UpdateFace(-20, (float)this._selectedRace, true, true);
			this.UpdateFace(-1, (float)this._selectedGender, true, true);
			if (this.BeardTypes.Count > 0)
			{
				this.SetSelectedBeardType(this._faceGenerationParams.CurrentBeard, false);
			}
			this.SetSelectedHairType(this._faceGenerationParams.CurrentHair, false);
			if (this.TaintTypes.Count > 0)
			{
				this.SetSelectedTattooType(this._faceGenerationParams.CurrentFaceTattoo, false);
			}
			this.UpdateVoiceIndiciesFromCurrentParameters();
			this._faceGenerationParams.CurrentFaceTexture = MBMath.ClampInt(this._faceGenerationParams.CurrentFaceTexture, 0, this.faceTextureNum - 1);
			TextObject textObject = new TextObject("{=DmaP2qaR}Skin Type", null);
			int currentFaceTexture = this._faceGenerationParams.CurrentFaceTexture;
			int num2 = currentFaceTexture;
			if (!this.TryGetInitialValue(textObject.ToString(), ref num2))
			{
				this.SetOrAddInitialValue(textObject.ToString(), (float)num2);
			}
			this.FaceTypes = new FaceGenPropertyVM(-3, 0.0, (double)(this.faceTextureNum - 1), textObject, -3, 1, (double)currentFaceTexture, (float)num2, new Action<int, float, bool, bool>(this.UpdateFace), new Action(this.AddCommand), new Action(this.ResetSliderPrevValues), true, false, true);
			this._faceGenerationParams.CurrentMouthTexture = MBMath.ClampInt(this._faceGenerationParams.CurrentMouthTexture, 0, this.mouthTextureNum - 1);
			TextObject name = new TextObject("{=l2CNxPXG}Teeth Type", null);
			int currentMouthTexture = this._faceGenerationParams.CurrentMouthTexture;
			int num3 = currentMouthTexture;
			this.TeethTypes = new FaceGenPropertyVM(-14, 0.0, (double)(this.mouthTextureNum - 1), name, -14, 4, (double)currentMouthTexture, (float)num3, new Action<int, float, bool, bool>(this.UpdateFace), new Action(this.AddCommand), new Action(this.ResetSliderPrevValues), true, false, true);
			this._faceGenerationParams.CurrentEyebrow = MBMath.ClampInt(this._faceGenerationParams.CurrentEyebrow, 0, this.eyebrowTextureNum - 1);
			TextObject name2 = new TextObject("{=bIcFZT6L}Eyebrow Type", null);
			int currentEyebrow = this._faceGenerationParams.CurrentEyebrow;
			int num4 = currentEyebrow;
			this.EyebrowTypes = new FaceGenPropertyVM(-15, 0.0, (double)(this.eyebrowTextureNum - 1), name2, -15, 4, (double)currentEyebrow, (float)num4, new Action<int, float, bool, bool>(this.UpdateFace), new Action(this.AddCommand), new Action(this.ResetSliderPrevValues), true, false, true);
		}

		// Token: 0x060009EB RID: 2539 RVA: 0x00023714 File Offset: 0x00021914
		private void UpdateVoiceIndiciesFromCurrentParameters()
		{
			this._isVoiceTypeUsableForOnlyNpc = MBBodyProperties.GetVoiceTypeUsableForPlayerData(this._faceGenerationParams.CurrentRace, this.SelectedGender, (float)((int)this._faceGenerationParams.CurrentAge), this._newSoundPresetSize);
			int num = 0;
			for (int i = 0; i < this._isVoiceTypeUsableForOnlyNpc.Count; i++)
			{
				if (!this._isVoiceTypeUsableForOnlyNpc[i])
				{
					num++;
				}
			}
			TextObject name = new TextObject("{=macpKFaG}Voice", null);
			int voiceUIIndex = this.GetVoiceUIIndex();
			int num2 = voiceUIIndex;
			this.SoundPreset = new FaceGenPropertyVM(-9, 0.0, (double)(num - 1), name, -9, 0, (double)voiceUIIndex, (float)num2, new Action<int, float, bool, bool>(this.UpdateFace), new Action(this.AddCommand), new Action(this.ResetSliderPrevValues), true, false, true);
			Debug.Print("Called GetVoiceTypeUsableForPlayerData", 0, Debug.DebugColor.White, 17592186044416UL);
		}

		// Token: 0x060009EC RID: 2540 RVA: 0x000237F3 File Offset: 0x000219F3
		private void UpdateFace()
		{
			if (this._characterRefreshEnabled)
			{
				this._bodyGenerator.RefreshFace(this._faceGenerationParams, this.IsDressed);
				this._faceGeneratorScreen.RefreshCharacterEntity();
			}
			this.SaveGenderBasedSelectedValues();
		}

		// Token: 0x060009ED RID: 2541 RVA: 0x00023828 File Offset: 0x00021A28
		private void UpdateFace(int keyNo, float value, bool calledFromInit, bool isNeedRefresh = true)
		{
			if (this._enforceConstraints)
			{
				return;
			}
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			if (keyNo > -1)
			{
				if (keyNo < this._faceGenerationParams.KeyWeights.Length)
				{
					this._faceGenerationParams.KeyWeights[keyNo] = value;
					this._enforceConstraints = MBBodyProperties.EnforceConstraints(ref this._faceGenerationParams);
					flag3 = (this._enforceConstraints && !calledFromInit);
				}
			}
			else
			{
				switch (keyNo)
				{
				case -20:
					this.RestoreRaceGenderBasedSelectedValues();
					this._faceGenerationParams.SetRaceGenderAndAdjustParams((int)value, this.SelectedGender, (int)this._faceGenerationParams.CurrentAge);
					goto IL_2DE;
				case -19:
					this._faceGenerationParams.VoicePitch = value;
					goto IL_2DE;
				case -18:
					this._faceGenerationParams.CurrentBuild = value;
					this._enforceConstraints = MBBodyProperties.EnforceConstraints(ref this._faceGenerationParams);
					flag3 = (this._enforceConstraints && !calledFromInit);
					goto IL_2DE;
				case -17:
					this._faceGenerationParams.CurrentWeight = value;
					this._enforceConstraints = MBBodyProperties.EnforceConstraints(ref this._faceGenerationParams);
					flag3 = (this._enforceConstraints && !calledFromInit);
					goto IL_2DE;
				case -16:
					this._faceGenerationParams.HeightMultiplier = (this._openedFromMultiplayer ? MathF.Clamp(value, 0.25f, 0.75f) : MathF.Clamp(value, 0f, 1f));
					this._enforceConstraints = MBBodyProperties.EnforceConstraints(ref this._faceGenerationParams);
					flag3 = (this._enforceConstraints && !calledFromInit);
					flag2 = true;
					goto IL_2DE;
				case -15:
					this._faceGenerationParams.CurrentEyebrow = (int)value;
					goto IL_2DE;
				case -14:
					this._faceGenerationParams.CurrentMouthTexture = (int)value;
					goto IL_2DE;
				case -12:
					this._faceGenerationParams.CurrentEyeColorOffset = value;
					goto IL_2DE;
				case -11:
				{
					this._faceGenerationParams.CurrentAge = value;
					this._enforceConstraints = MBBodyProperties.EnforceConstraints(ref this._faceGenerationParams);
					flag3 = (this._enforceConstraints && !calledFromInit);
					flag = true;
					flag2 = true;
					BodyMeshMaturityType maturityTypeWithAge = FaceGen.GetMaturityTypeWithAge(this._faceGenerationParams.CurrentAge);
					if (this._latestMaturityType != maturityTypeWithAge)
					{
						this.UpdateVoiceIndiciesFromCurrentParameters();
						this._latestMaturityType = maturityTypeWithAge;
						goto IL_2DE;
					}
					goto IL_2DE;
				}
				case -10:
					this._faceGenerationParams.CurrentFaceTattoo = (int)value;
					goto IL_2DE;
				case -9:
					this._faceGenerationParams.CurrentVoice = this.GetVoiceRealIndex((int)value);
					goto IL_2DE;
				case -7:
					this._faceGenerationParams.CurrentBeard = (int)value;
					goto IL_2DE;
				case -6:
					this._faceGenerationParams.CurrentHair = (int)value;
					goto IL_2DE;
				case -3:
					this._faceGenerationParams.CurrentFaceTexture = (int)value;
					goto IL_2DE;
				case -1:
					this.RestoreRaceGenderBasedSelectedValues();
					this._faceGenerationParams.SetRaceGenderAndAdjustParams(this._faceGenerationParams.CurrentRace, (int)value, (int)this._faceGenerationParams.CurrentAge);
					goto IL_2DE;
				}
				MBDebug.ShowWarning("Unknown preset!");
			}
			IL_2DE:
			if (flag3)
			{
				this.UpdateFacegen();
			}
			if (isNeedRefresh)
			{
				this.UpdateFace();
			}
			else
			{
				this.SaveGenderBasedSelectedValues();
			}
			if (!calledFromInit && !this._isRandomizing && keyNo < 0)
			{
				if (keyNo != -14)
				{
					if (keyNo == -9)
					{
						this._faceGeneratorScreen.MakeVoiceDelayed();
					}
				}
				else
				{
					this._faceGeneratorScreen.SetFacialAnimation("facegen_teeth", false);
				}
			}
			this._enforceConstraints = false;
			if (flag)
			{
				this.OnAgeChanged();
			}
			if (flag2)
			{
				this.OnHeightChanged();
			}
		}

		// Token: 0x060009EE RID: 2542 RVA: 0x00023B84 File Offset: 0x00021D84
		private void RestoreRaceGenderBasedSelectedValues()
		{
			if (this.genderBasedSelectedValues[this.SelectedGender].FaceTexture > -1)
			{
				this._faceGenerationParams.CurrentFaceTexture = this.genderBasedSelectedValues[this.SelectedGender].FaceTexture;
			}
			if (this.genderBasedSelectedValues[this.SelectedGender].Hair > -1)
			{
				this._faceGenerationParams.CurrentHair = this.genderBasedSelectedValues[this.SelectedGender].Hair;
			}
			if (this.genderBasedSelectedValues[this.SelectedGender].Beard > -1)
			{
				this._faceGenerationParams.CurrentBeard = this.genderBasedSelectedValues[this.SelectedGender].Beard;
			}
			if (this.genderBasedSelectedValues[this.SelectedGender].Tattoo > -1)
			{
				this._faceGenerationParams.CurrentFaceTattoo = this.genderBasedSelectedValues[this.SelectedGender].Tattoo;
			}
			if (this.genderBasedSelectedValues[this.SelectedGender].SoundPreset > -1)
			{
				this._faceGenerationParams.CurrentVoice = this.genderBasedSelectedValues[this.SelectedGender].SoundPreset;
			}
			if (this.genderBasedSelectedValues[this.SelectedGender].MouthTexture > -1)
			{
				this._faceGenerationParams.CurrentMouthTexture = this.genderBasedSelectedValues[this.SelectedGender].MouthTexture;
			}
			if (this.genderBasedSelectedValues[this.SelectedGender].EyebrowTexture > -1)
			{
				this._faceGenerationParams.CurrentEyebrow = this.genderBasedSelectedValues[this.SelectedGender].EyebrowTexture;
			}
		}

		// Token: 0x060009EF RID: 2543 RVA: 0x00023D28 File Offset: 0x00021F28
		private void SaveGenderBasedSelectedValues()
		{
			this.genderBasedSelectedValues[this.SelectedGender].FaceTexture = this._faceGenerationParams.CurrentFaceTexture;
			this.genderBasedSelectedValues[this.SelectedGender].Hair = this._faceGenerationParams.CurrentHair;
			this.genderBasedSelectedValues[this.SelectedGender].Beard = this._faceGenerationParams.CurrentBeard;
			this.genderBasedSelectedValues[this.SelectedGender].Tattoo = this._faceGenerationParams.CurrentFaceTattoo;
			this.genderBasedSelectedValues[this.SelectedGender].SoundPreset = this._faceGenerationParams.CurrentVoice;
			this.genderBasedSelectedValues[this.SelectedGender].MouthTexture = this._faceGenerationParams.CurrentMouthTexture;
			this.genderBasedSelectedValues[this.SelectedGender].EyebrowTexture = this._faceGenerationParams.CurrentEyebrow;
		}

		// Token: 0x060009F0 RID: 2544 RVA: 0x00023E1C File Offset: 0x0002201C
		private int GetVoiceUIIndex()
		{
			int num = 0;
			for (int i = 0; i < this._faceGenerationParams.CurrentVoice; i++)
			{
				if (!this._isVoiceTypeUsableForOnlyNpc[i])
				{
					num++;
				}
			}
			return num;
		}

		// Token: 0x060009F1 RID: 2545 RVA: 0x00023E54 File Offset: 0x00022054
		private int GetVoiceRealIndex(int UIValue)
		{
			int num = 0;
			for (int i = 0; i < this._newSoundPresetSize; i++)
			{
				if (!this._isVoiceTypeUsableForOnlyNpc[i])
				{
					if (num == UIValue)
					{
						return i;
					}
					num++;
				}
			}
			Debug.FailedAssert("Cannot calculate voice index", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade.ViewModelCollection\\FaceGenerator\\FaceGenVM.cs", "GetVoiceRealIndex", 1081);
			return -1;
		}

		// Token: 0x060009F2 RID: 2546 RVA: 0x00023EA6 File Offset: 0x000220A6
		public void ExecuteHearCurrentVoiceSample()
		{
			this._faceGeneratorScreen.MakeVoice();
		}

		// Token: 0x060009F3 RID: 2547 RVA: 0x00023EB4 File Offset: 0x000220B4
		public void ExecuteReset()
		{
			string titleText = GameTexts.FindText("str_reset", null).ToString();
			string text = new TextObject("{=hiKTvBgF}Are you sure want to reset changes done in this tab? Your changes will be lost.", null).ToString();
			InformationManager.ShowInquiry(new InquiryData(titleText, text, true, true, GameTexts.FindText("str_yes", null).ToString(), GameTexts.FindText("str_no", null).ToString(), new Action(this.Reset), null, "", 0f, null, null, null), false, false);
		}

		// Token: 0x060009F4 RID: 2548 RVA: 0x00023F2C File Offset: 0x0002212C
		private void Reset()
		{
			this.TryValidateCurrentTab();
			this.AddCommand();
			this._characterRefreshEnabled = false;
			bool flag = this._initialRace != this.RaceSelector.SelectedIndex;
			switch (this.Tab)
			{
			case 0:
				this.SelectedGender = this._initialGender;
				this.RaceSelector.SelectedIndex = this._initialRace;
				this.SoundPreset.Reset();
				this.SkinColorSelector.SelectedIndex = MathF.Round(this._initialSelectedSkinColor * (float)(this._skinColors.Count - 1));
				break;
			case 1:
				this.FaceTypes.Reset();
				break;
			case 2:
				this.EyebrowTypes.Reset();
				break;
			case 4:
				this.TeethTypes.Reset();
				break;
			case 5:
				this.SetSelectedBeardType(this._initialSelectedBeardType, false);
				this.SetSelectedHairType(this._initialSelectedHairType, false);
				this.HairColorSelector.SelectedIndex = MathF.Round(this._initialSelectedHairColor * (float)(this._hairColors.Count - 1));
				break;
			case 6:
				this.SetSelectedTattooType(this._initialSelectedTaintType, false);
				this.TattooColorSelector.SelectedIndex = MathF.Round(this._initialSelectedTaintColor * (float)(this._tattooColors.Count - 1));
				break;
			}
			if (this.Tab < 0 || this.Tab >= 7)
			{
				Debug.FailedAssert("Calling Reset on invalid tab!", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade.ViewModelCollection\\FaceGenerator\\FaceGenVM.cs", "Reset", 1141);
			}
			else
			{
				foreach (FaceGenPropertyVM faceGenPropertyVM in this._tabProperties[(FaceGenVM.FaceGenTabs)this.Tab])
				{
					if (faceGenPropertyVM.TabID == this.Tab)
					{
						faceGenPropertyVM.Reset();
					}
				}
			}
			this._characterRefreshEnabled = true;
			if (flag)
			{
				this.Refresh(true);
			}
			this.UpdateFace();
		}

		// Token: 0x060009F5 RID: 2549 RVA: 0x00024120 File Offset: 0x00022320
		private void ResetAll()
		{
			this.AddCommand();
			this._characterRefreshEnabled = false;
			bool flag = this._initialRace != this.RaceSelector.SelectedIndex;
			this.SelectedGender = this._initialGender;
			this.RaceSelector.SelectedIndex = this._initialRace;
			this.SkinColorSelector.SelectedIndex = MathF.Round(this._initialSelectedSkinColor * (float)(this._skinColors.Count - 1));
			this.HairColorSelector.SelectedIndex = MathF.Round(this._initialSelectedHairColor * (float)(this._hairColors.Count - 1));
			this.TattooColorSelector.SelectedIndex = MathF.Round(this._initialSelectedTaintColor * (float)(this._tattooColors.Count - 1));
			this.SetSelectedBeardType(this._initialSelectedBeardType, false);
			this.SetSelectedHairType(this._initialSelectedHairType, false);
			this.SetSelectedTattooType(this._initialSelectedTaintType, false);
			this.FaceTypes.Reset();
			this.SoundPreset.Reset();
			this.TeethTypes.Reset();
			this.EyebrowTypes.Reset();
			foreach (KeyValuePair<FaceGenVM.FaceGenTabs, MBBindingList<FaceGenPropertyVM>> keyValuePair in this._tabProperties)
			{
				foreach (FaceGenPropertyVM faceGenPropertyVM in keyValuePair.Value)
				{
					faceGenPropertyVM.Reset();
				}
			}
			this._characterRefreshEnabled = true;
			if (flag)
			{
				this.Refresh(FaceGen.UpdateDeformKeys);
			}
			this.UpdateFace();
		}

		// Token: 0x060009F6 RID: 2550 RVA: 0x000242C4 File Offset: 0x000224C4
		public void ExecuteResetAll()
		{
			string titleText = GameTexts.FindText("str_reset_all", null).ToString();
			string text = new TextObject("{=1hnq3Kb1}Are you sure want to reset all properties? Your changes will be lost.", null).ToString();
			InformationManager.ShowInquiry(new InquiryData(titleText, text, true, true, GameTexts.FindText("str_yes", null).ToString(), GameTexts.FindText("str_no", null).ToString(), new Action(this.ResetAll), null, "", 0f, null, null, null), false, false);
		}

		// Token: 0x060009F7 RID: 2551 RVA: 0x0002433C File Offset: 0x0002253C
		public void ExecuteRandomize()
		{
			this.TryValidateCurrentTab();
			this.AddCommand();
			this._characterRefreshEnabled = false;
			this._isRandomizing = true;
			if (this.Tab < 0 || this.Tab >= 7)
			{
				Debug.FailedAssert("Calling ExecuteRandomize on invalid tab!", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade.ViewModelCollection\\FaceGenerator\\FaceGenVM.cs", "ExecuteRandomize", 1219);
			}
			else
			{
				foreach (FaceGenPropertyVM faceGenPropertyVM in this._tabProperties[(FaceGenVM.FaceGenTabs)this.Tab])
				{
					faceGenPropertyVM.Randomize();
				}
			}
			switch (this.Tab)
			{
			case 0:
				this.SkinColorSelector.SelectedIndex = MBRandom.RandomInt(this._skinColors.Count);
				break;
			case 1:
				this.FaceTypes.Value = (float)MBRandom.RandomInt((int)this.FaceTypes.Max + 1);
				break;
			case 2:
				this.EyebrowTypes.Value = (float)MBRandom.RandomInt((int)this.EyebrowTypes.Max + 1);
				break;
			case 4:
				this.TeethTypes.Value = (float)MBRandom.RandomInt((int)this.TeethTypes.Max + 1);
				break;
			case 5:
				this.SetSelectedBeardType(this.BeardTypes[MBRandom.RandomInt(this.BeardTypes.Count)], false);
				this.SetSelectedHairType(this.HairTypes[MBRandom.RandomInt(this.HairTypes.Count)], false);
				this.HairColorSelector.SelectedIndex = MBRandom.RandomInt(this._hairColors.Count);
				break;
			case 6:
				this.SetSelectedTattooType(this.TaintTypes[MBRandom.RandomInt(this.TaintTypes.Count)], false);
				this.TattooColorSelector.SelectedIndex = MBRandom.RandomInt(this._tattooColors.Count);
				break;
			}
			this._characterRefreshEnabled = true;
			this._isRandomizing = false;
			this.UpdateFace();
		}

		// Token: 0x060009F8 RID: 2552 RVA: 0x00024544 File Offset: 0x00022744
		public void ExecuteRandomizeAll()
		{
			this.AddCommand();
			this._characterRefreshEnabled = false;
			this._isRandomizing = true;
			foreach (KeyValuePair<FaceGenVM.FaceGenTabs, MBBindingList<FaceGenPropertyVM>> keyValuePair in this._tabProperties)
			{
				foreach (FaceGenPropertyVM faceGenPropertyVM in keyValuePair.Value)
				{
					faceGenPropertyVM.Randomize();
				}
			}
			this.FaceTypes.Value = (float)MBRandom.RandomInt((int)this.FaceTypes.Max + 1);
			if (this.BeardTypes.Count > 0)
			{
				this.SetSelectedBeardType(this.BeardTypes[MBRandom.RandomInt(this.BeardTypes.Count)], false);
			}
			if (this.HairTypes.Count > 0)
			{
				this.SetSelectedHairType(this.HairTypes[MBRandom.RandomInt(this.HairTypes.Count)], false);
			}
			this.EyebrowTypes.Value = (float)MBRandom.RandomInt((int)this.EyebrowTypes.Max + 1);
			this.TeethTypes.Value = (float)MBRandom.RandomInt((int)this.TeethTypes.Max + 1);
			if (this.TaintTypes.Count > 0)
			{
				if (MBRandom.RandomFloat < this._faceGenerationParams.TattooZeroProbability)
				{
					this.SetSelectedTattooType(this.TaintTypes[0], false);
				}
				else
				{
					this.SetSelectedTattooType(this.TaintTypes[MBRandom.RandomInt(1, this.TaintTypes.Count)], false);
				}
			}
			this.TattooColorSelector.SelectedIndex = MBRandom.RandomInt(this._tattooColors.Count);
			this.HairColorSelector.SelectedIndex = MBRandom.RandomInt(this._hairColors.Count);
			this.SkinColorSelector.SelectedIndex = MBRandom.RandomInt(this._skinColors.Count);
			this._characterRefreshEnabled = true;
			this.UpdateFace();
			this._isRandomizing = false;
		}

		// Token: 0x060009F9 RID: 2553 RVA: 0x00024758 File Offset: 0x00022958
		public void ExecuteCancel()
		{
			this._faceGeneratorScreen.Cancel();
		}

		// Token: 0x060009FA RID: 2554 RVA: 0x00024765 File Offset: 0x00022965
		public void ExecuteDone()
		{
			this._faceGeneratorScreen.Done();
		}

		// Token: 0x060009FB RID: 2555 RVA: 0x00024774 File Offset: 0x00022974
		public void ExecuteRedo()
		{
			if (this._redoCommands.Count > 0)
			{
				int index = this._redoCommands.Count - 1;
				BodyProperties bodyProperties = this._redoCommands[index].BodyProperties;
				int gender = this._redoCommands[index].Gender;
				int race = this._redoCommands[index].Race;
				this._redoCommands.RemoveAt(index);
				this._undoCommands.Add(new UndoRedoKey(this._faceGenerationParams.CurrentGender, this._faceGenerationParams.CurrentRace, this._bodyGenerator.CurrentBodyProperties));
				this.IsRedoEnabled = (this._redoCommands.Count > 0);
				this.IsUndoEnabled = (this._undoCommands.Count > 0);
				this._characterRefreshEnabled = false;
				this.SetBodyProperties(bodyProperties, false, race, gender, false);
				this._characterRefreshEnabled = true;
			}
		}

		// Token: 0x060009FC RID: 2556 RVA: 0x00024854 File Offset: 0x00022A54
		public void ExecuteUndo()
		{
			if (this._undoCommands.Count > 0)
			{
				int index = this._undoCommands.Count - 1;
				BodyProperties bodyProperties = this._undoCommands[index].BodyProperties;
				int gender = this._undoCommands[index].Gender;
				int race = this._undoCommands[index].Race;
				this._undoCommands.RemoveAt(index);
				this._redoCommands.Add(new UndoRedoKey(this._faceGenerationParams.CurrentGender, this._faceGenerationParams.CurrentRace, this._bodyGenerator.CurrentBodyProperties));
				this.IsRedoEnabled = (this._redoCommands.Count > 0);
				this.IsUndoEnabled = (this._undoCommands.Count > 0);
				this._characterRefreshEnabled = false;
				this.SetBodyProperties(bodyProperties, false, race, gender, false);
				this._characterRefreshEnabled = true;
			}
		}

		// Token: 0x060009FD RID: 2557 RVA: 0x00024934 File Offset: 0x00022B34
		public void ExecuteChangeClothing()
		{
			if (this.IsDressed)
			{
				this._faceGeneratorScreen.UndressCharacterEntity();
				this.IsDressed = false;
				return;
			}
			this._faceGeneratorScreen.DressCharacterEntity();
			this.IsDressed = true;
		}

		// Token: 0x060009FE RID: 2558 RVA: 0x00024964 File Offset: 0x00022B64
		public void AddCommand()
		{
			if (this._characterRefreshEnabled)
			{
				UndoRedoKey undoRedoKey = new UndoRedoKey(this._faceGenerationParams.CurrentGender, this._faceGenerationParams.CurrentRace, this._bodyGenerator.CurrentBodyProperties);
				if (this._undoCommands.Count > 0)
				{
					UndoRedoKey undoRedoKey2 = this._undoCommands[this._undoCommands.Count - 1];
					if (undoRedoKey2.Gender == undoRedoKey.Gender && undoRedoKey2.Race == undoRedoKey.Race && undoRedoKey2.BodyProperties.Equals(undoRedoKey.BodyProperties))
					{
						return;
					}
				}
				if (this._undoCommands.Count + 1 == this._undoCommands.Capacity)
				{
					this._undoCommands.RemoveAt(0);
				}
				this._undoCommands.Add(undoRedoKey);
				this._redoCommands.Clear();
				this.IsRedoEnabled = (this._redoCommands.Count > 0);
				this.IsUndoEnabled = (this._undoCommands.Count > 0);
			}
		}

		// Token: 0x060009FF RID: 2559 RVA: 0x00024A6E File Offset: 0x00022C6E
		private void UpdateTitle()
		{
		}

		// Token: 0x06000A00 RID: 2560 RVA: 0x00024A70 File Offset: 0x00022C70
		private void ExecuteGoToIndex(int index)
		{
			this._goToIndex(index);
		}

		// Token: 0x06000A01 RID: 2561 RVA: 0x00024A80 File Offset: 0x00022C80
		public void SetBodyProperties(BodyProperties bodyProperties, bool ignoreDebugValues, int race = 0, int gender = -1, bool recordChange = false)
		{
			this._characterRefreshEnabled = false;
			bool flag = false;
			if (gender == -1)
			{
				this._faceGenerationParams.CurrentGender = this._selectedGender;
			}
			else
			{
				this._faceGenerationParams.CurrentGender = gender;
			}
			if (this._isRaceAvailable)
			{
				flag = (this._faceGenerationParams.CurrentRace != race);
				this._faceGenerationParams.CurrentRace = race;
			}
			if (this._openedFromMultiplayer)
			{
				bodyProperties = bodyProperties.ClampForMultiplayer();
			}
			float age = this._isAgeAvailable ? bodyProperties.Age : this._bodyGenerator.CurrentBodyProperties.Age;
			float weight = this._isWeightAvailable ? bodyProperties.Weight : this._bodyGenerator.CurrentBodyProperties.Weight;
			float build = this._isWeightAvailable ? bodyProperties.Build : this._bodyGenerator.CurrentBodyProperties.Build;
			bodyProperties = new BodyProperties(new DynamicBodyProperties(age, weight, build), bodyProperties.StaticProperties);
			this._bodyGenerator.CurrentBodyProperties = bodyProperties;
			MBBodyProperties.GetParamsFromKey(ref this._faceGenerationParams, bodyProperties, this.IsDressed && this._bodyGenerator.Character.Equipment.EarsAreHidden, this.IsDressed && this._bodyGenerator.Character.Equipment.MouthIsHidden);
			if (flag)
			{
				this._characterRefreshEnabled = true;
				this.Refresh(true);
			}
			else
			{
				this.UpdateFacegen();
				this._characterRefreshEnabled = true;
				this.UpdateFace();
			}
			if (recordChange)
			{
				this._characterRefreshEnabled = true;
				this.AddCommand();
			}
		}

		// Token: 0x06000A02 RID: 2562 RVA: 0x00024C00 File Offset: 0x00022E00
		private void ResetSliderPrevValues()
		{
			foreach (MBBindingList<FaceGenPropertyVM> mbbindingList in this._tabProperties.Values)
			{
				foreach (FaceGenPropertyVM faceGenPropertyVM in mbbindingList)
				{
					faceGenPropertyVM.PrevValue = -1.0;
				}
			}
		}

		// Token: 0x06000A03 RID: 2563 RVA: 0x00024C8C File Offset: 0x00022E8C
		public void UpdateFacegen()
		{
			foreach (MBBindingList<FaceGenPropertyVM> mbbindingList in this._tabProperties.Values)
			{
				foreach (FaceGenPropertyVM faceGenPropertyVM in mbbindingList)
				{
					if (faceGenPropertyVM.KeyNo < 0)
					{
						switch (faceGenPropertyVM.KeyNo)
						{
						case -19:
							faceGenPropertyVM.Value = this._faceGenerationParams.VoicePitch;
							break;
						case -18:
							faceGenPropertyVM.Value = this._faceGenerationParams.CurrentBuild;
							break;
						case -17:
							faceGenPropertyVM.Value = this._faceGenerationParams.CurrentWeight;
							break;
						case -16:
							faceGenPropertyVM.Value = (this._openedFromMultiplayer ? MathF.Clamp(this._faceGenerationParams.HeightMultiplier, 0.25f, 0.75f) : MathF.Clamp(this._faceGenerationParams.HeightMultiplier, 0f, 1f));
							break;
						case -12:
							faceGenPropertyVM.Value = this._faceGenerationParams.CurrentEyeColorOffset;
							break;
						case -11:
							faceGenPropertyVM.Value = this._faceGenerationParams.CurrentAge;
							break;
						}
					}
					else
					{
						faceGenPropertyVM.Value = this._faceGenerationParams.KeyWeights[faceGenPropertyVM.KeyNo];
					}
					faceGenPropertyVM.PrevValue = -1.0;
				}
			}
			this.SelectedGender = this._faceGenerationParams.CurrentGender;
			this.SoundPreset.Value = (float)this.GetVoiceUIIndex();
			this.FaceTypes.Value = (float)this._faceGenerationParams.CurrentFaceTexture;
			this.EyebrowTypes.Value = (float)this._faceGenerationParams.CurrentEyebrow;
			this.TeethTypes.Value = (float)this._faceGenerationParams.CurrentMouthTexture;
			this.SetSelectedTattooType(this._faceGenerationParams.CurrentFaceTattoo, false);
			this.SetSelectedBeardType(this._faceGenerationParams.CurrentBeard, false);
			this.SetSelectedHairType(this._faceGenerationParams.CurrentHair, false);
			this.SkinColorSelector.SelectedIndex = MathF.Round(this._faceGenerationParams.CurrentSkinColorOffset * (float)(this._skinColors.Count - 1));
			this.HairColorSelector.SelectedIndex = MathF.Round(this._faceGenerationParams.CurrentHairColorOffset * (float)(this._hairColors.Count - 1));
			this.TattooColorSelector.SelectedIndex = MathF.Round(this._faceGenerationParams.CurrentFaceTattooColorOffset1 * (float)(this._tattooColors.Count - 1));
		}

		// Token: 0x06000A04 RID: 2564 RVA: 0x00024F64 File Offset: 0x00023164
		private void SetSelectedHairType(FacegenListItemVM item, bool addCommand)
		{
			if (this._selectedHairType != null)
			{
				this._selectedHairType.IsSelected = false;
			}
			this._selectedHairType = item;
			this._selectedHairType.IsSelected = true;
			this._faceGenerationParams.CurrentHair = item.Index;
			if (!addCommand)
			{
				return;
			}
			this.AddCommand();
			this.UpdateFace(-6, (float)item.Index, false, true);
		}

		// Token: 0x06000A05 RID: 2565 RVA: 0x00024FC4 File Offset: 0x000231C4
		private void SetSelectedHairType(int index, bool addCommand)
		{
			foreach (FacegenListItemVM facegenListItemVM in this.HairTypes)
			{
				if (facegenListItemVM.Index == index)
				{
					this.SetSelectedHairType(facegenListItemVM, addCommand);
					break;
				}
			}
		}

		// Token: 0x06000A06 RID: 2566 RVA: 0x00025020 File Offset: 0x00023220
		private void SetSelectedTattooType(FacegenListItemVM item, bool addCommand)
		{
			if (this._selectedTaintType != null)
			{
				this._selectedTaintType.IsSelected = false;
			}
			this._selectedTaintType = item;
			this._selectedTaintType.IsSelected = true;
			this._faceGenerationParams.CurrentFaceTattoo = item.Index;
			if (!addCommand)
			{
				return;
			}
			this.AddCommand();
			this.UpdateFace(-10, (float)item.Index, false, true);
		}

		// Token: 0x06000A07 RID: 2567 RVA: 0x00025080 File Offset: 0x00023280
		private void SetSelectedTattooType(int index, bool addCommand)
		{
			foreach (FacegenListItemVM facegenListItemVM in this.TaintTypes)
			{
				if (facegenListItemVM.Index == index)
				{
					this.SetSelectedTattooType(facegenListItemVM, addCommand);
					break;
				}
			}
		}

		// Token: 0x06000A08 RID: 2568 RVA: 0x000250DC File Offset: 0x000232DC
		private void SetSelectedBeardType(FacegenListItemVM item, bool addCommand)
		{
			if (this._selectedBeardType != null)
			{
				this._selectedBeardType.IsSelected = false;
			}
			this._selectedBeardType = item;
			this._selectedBeardType.IsSelected = true;
			this._faceGenerationParams.CurrentBeard = item.Index;
			if (!addCommand)
			{
				return;
			}
			this.AddCommand();
			this.UpdateFace(-7, (float)item.Index, false, true);
		}

		// Token: 0x06000A09 RID: 2569 RVA: 0x0002513C File Offset: 0x0002333C
		private void SetSelectedBeardType(int index, bool addCommand)
		{
			if (this.SelectedGender == 1)
			{
				this.SetSelectedBeardType(this.BeardTypes.FirstOrDefault<FacegenListItemVM>(), addCommand);
				return;
			}
			foreach (FacegenListItemVM facegenListItemVM in this.BeardTypes)
			{
				if (facegenListItemVM.Index == index)
				{
					this.SetSelectedBeardType(facegenListItemVM, addCommand);
					break;
				}
			}
		}

		// Token: 0x06000A0A RID: 2570 RVA: 0x000251B4 File Offset: 0x000233B4
		private void TryValidateCurrentTab()
		{
			if (this.Tab <= -1 || this.Tab >= 7)
			{
				Debug.FailedAssert(string.Format("Invalid tab: {0}", this.Tab), "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade.ViewModelCollection\\FaceGenerator\\FaceGenVM.cs", "TryValidateCurrentTab", 1680);
				Debug.Print(string.Format("Invalid tab: {0}", this.Tab), 0, Debug.DebugColor.White, 17592186044416UL);
				this.Tab = this._tabAvailabilities.IndexOf(true);
				if (this.Tab <= -1 || this.Tab >= 7)
				{
					Debug.FailedAssert("No valid tabs are available!", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade.ViewModelCollection\\FaceGenerator\\FaceGenVM.cs", "TryValidateCurrentTab", 1687);
					Debug.Print("No valid tabs are available!", 0, Debug.DebugColor.White, 17592186044416UL);
					return;
				}
			}
		}

		// Token: 0x06000A0B RID: 2571 RVA: 0x0002527C File Offset: 0x0002347C
		public override void OnFinalize()
		{
			base.OnFinalize();
			InputKeyItemVM cancelInputKey = this.CancelInputKey;
			if (cancelInputKey != null)
			{
				cancelInputKey.OnFinalize();
			}
			InputKeyItemVM doneInputKey = this.DoneInputKey;
			if (doneInputKey != null)
			{
				doneInputKey.OnFinalize();
			}
			InputKeyItemVM previousTabInputKey = this.PreviousTabInputKey;
			if (previousTabInputKey != null)
			{
				previousTabInputKey.OnFinalize();
			}
			InputKeyItemVM nextTabInputKey = this.NextTabInputKey;
			if (nextTabInputKey != null)
			{
				nextTabInputKey.OnFinalize();
			}
			for (int i = 0; i < this.CameraControlKeys.Count; i++)
			{
				this.CameraControlKeys[i].OnFinalize();
			}
		}

		// Token: 0x06000A0C RID: 2572 RVA: 0x000252FA File Offset: 0x000234FA
		public void SetCancelInputKey(HotKey hotKey)
		{
			this.CancelInputKey = InputKeyItemVM.CreateFromHotKey(hotKey, true);
		}

		// Token: 0x06000A0D RID: 2573 RVA: 0x00025309 File Offset: 0x00023509
		public void SetDoneInputKey(HotKey hotKey)
		{
			this.DoneInputKey = InputKeyItemVM.CreateFromHotKey(hotKey, true);
		}

		// Token: 0x06000A0E RID: 2574 RVA: 0x00025318 File Offset: 0x00023518
		public void SetPreviousTabInputKey(HotKey hotKey)
		{
			this.PreviousTabInputKey = InputKeyItemVM.CreateFromHotKey(hotKey, true);
		}

		// Token: 0x06000A0F RID: 2575 RVA: 0x00025327 File Offset: 0x00023527
		public void SetNextTabInputKey(HotKey hotKey)
		{
			this.NextTabInputKey = InputKeyItemVM.CreateFromHotKey(hotKey, true);
		}

		// Token: 0x06000A10 RID: 2576 RVA: 0x00025338 File Offset: 0x00023538
		public void AddCameraControlInputKey(HotKey hotKey)
		{
			InputKeyItemVM item = InputKeyItemVM.CreateFromHotKey(hotKey, true);
			this.CameraControlKeys.Add(item);
		}

		// Token: 0x06000A11 RID: 2577 RVA: 0x0002535C File Offset: 0x0002355C
		public void AddCameraControlInputKey(GameKey gameKey)
		{
			InputKeyItemVM item = InputKeyItemVM.CreateFromGameKey(gameKey, true);
			this.CameraControlKeys.Add(item);
		}

		// Token: 0x06000A12 RID: 2578 RVA: 0x00025380 File Offset: 0x00023580
		public void AddCameraControlInputKey(GameAxisKey gameAxisKey)
		{
			TextObject forcedName = Module.CurrentModule.GlobalTextManager.FindText("str_key_name", typeof(FaceGenHotkeyCategory).Name + "_" + gameAxisKey.Id);
			InputKeyItemVM item = InputKeyItemVM.CreateFromForcedID(gameAxisKey.AxisKey.ToString(), forcedName, true);
			this.CameraControlKeys.Add(item);
		}

		// Token: 0x170002ED RID: 749
		// (get) Token: 0x06000A13 RID: 2579 RVA: 0x000253E0 File Offset: 0x000235E0
		// (set) Token: 0x06000A14 RID: 2580 RVA: 0x000253E8 File Offset: 0x000235E8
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

		// Token: 0x170002EE RID: 750
		// (get) Token: 0x06000A15 RID: 2581 RVA: 0x00025406 File Offset: 0x00023606
		// (set) Token: 0x06000A16 RID: 2582 RVA: 0x0002540E File Offset: 0x0002360E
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

		// Token: 0x170002EF RID: 751
		// (get) Token: 0x06000A17 RID: 2583 RVA: 0x0002542C File Offset: 0x0002362C
		// (set) Token: 0x06000A18 RID: 2584 RVA: 0x00025434 File Offset: 0x00023634
		[DataSourceProperty]
		public InputKeyItemVM PreviousTabInputKey
		{
			get
			{
				return this._previousTabInputKey;
			}
			set
			{
				if (value != this._previousTabInputKey)
				{
					this._previousTabInputKey = value;
					base.OnPropertyChangedWithValue<InputKeyItemVM>(value, "PreviousTabInputKey");
				}
			}
		}

		// Token: 0x170002F0 RID: 752
		// (get) Token: 0x06000A19 RID: 2585 RVA: 0x00025452 File Offset: 0x00023652
		// (set) Token: 0x06000A1A RID: 2586 RVA: 0x0002545A File Offset: 0x0002365A
		[DataSourceProperty]
		public InputKeyItemVM NextTabInputKey
		{
			get
			{
				return this._nextTabInputKey;
			}
			set
			{
				if (value != this._nextTabInputKey)
				{
					this._nextTabInputKey = value;
					base.OnPropertyChangedWithValue<InputKeyItemVM>(value, "NextTabInputKey");
				}
			}
		}

		// Token: 0x170002F1 RID: 753
		// (get) Token: 0x06000A1B RID: 2587 RVA: 0x00025478 File Offset: 0x00023678
		// (set) Token: 0x06000A1C RID: 2588 RVA: 0x00025480 File Offset: 0x00023680
		[DataSourceProperty]
		public MBBindingList<InputKeyItemVM> CameraControlKeys
		{
			get
			{
				return this._cameraControlKeys;
			}
			set
			{
				if (value != this._cameraControlKeys)
				{
					this._cameraControlKeys = value;
					base.OnPropertyChangedWithValue<MBBindingList<InputKeyItemVM>>(value, "CameraControlKeys");
				}
			}
		}

		// Token: 0x170002F2 RID: 754
		// (get) Token: 0x06000A1D RID: 2589 RVA: 0x0002549E File Offset: 0x0002369E
		[DataSourceProperty]
		public bool AreAllTabsEnabled
		{
			get
			{
				return this.IsBodyEnabled && this.IsFaceEnabled && this.IsEyesEnabled && this.IsNoseEnabled && this.IsMouthEnabled && this.IsHairEnabled && this.IsTaintEnabled;
			}
		}

		// Token: 0x170002F3 RID: 755
		// (get) Token: 0x06000A1E RID: 2590 RVA: 0x000254D8 File Offset: 0x000236D8
		// (set) Token: 0x06000A1F RID: 2591 RVA: 0x000254E0 File Offset: 0x000236E0
		[DataSourceProperty]
		public bool IsBodyEnabled
		{
			get
			{
				return this._isBodyEnabled;
			}
			set
			{
				if (value != this._isBodyEnabled)
				{
					this._isBodyEnabled = value;
					base.OnPropertyChangedWithValue(value, "IsBodyEnabled");
				}
			}
		}

		// Token: 0x170002F4 RID: 756
		// (get) Token: 0x06000A20 RID: 2592 RVA: 0x000254FE File Offset: 0x000236FE
		// (set) Token: 0x06000A21 RID: 2593 RVA: 0x00025506 File Offset: 0x00023706
		[DataSourceProperty]
		public bool IsFaceEnabled
		{
			get
			{
				return this._isFaceEnabled;
			}
			set
			{
				if (value != this._isFaceEnabled)
				{
					this._isFaceEnabled = value;
					base.OnPropertyChangedWithValue(value, "IsFaceEnabled");
				}
			}
		}

		// Token: 0x170002F5 RID: 757
		// (get) Token: 0x06000A22 RID: 2594 RVA: 0x00025524 File Offset: 0x00023724
		// (set) Token: 0x06000A23 RID: 2595 RVA: 0x0002552C File Offset: 0x0002372C
		[DataSourceProperty]
		public bool IsEyesEnabled
		{
			get
			{
				return this._isEyesEnabled;
			}
			set
			{
				if (value != this._isEyesEnabled)
				{
					this._isEyesEnabled = value;
					base.OnPropertyChangedWithValue(value, "IsEyesEnabled");
				}
			}
		}

		// Token: 0x170002F6 RID: 758
		// (get) Token: 0x06000A24 RID: 2596 RVA: 0x0002554A File Offset: 0x0002374A
		// (set) Token: 0x06000A25 RID: 2597 RVA: 0x00025552 File Offset: 0x00023752
		[DataSourceProperty]
		public bool IsNoseEnabled
		{
			get
			{
				return this._isNoseEnabled;
			}
			set
			{
				if (value != this._isNoseEnabled)
				{
					this._isNoseEnabled = value;
					base.OnPropertyChangedWithValue(value, "IsNoseEnabled");
				}
			}
		}

		// Token: 0x170002F7 RID: 759
		// (get) Token: 0x06000A26 RID: 2598 RVA: 0x00025570 File Offset: 0x00023770
		// (set) Token: 0x06000A27 RID: 2599 RVA: 0x00025578 File Offset: 0x00023778
		[DataSourceProperty]
		public bool IsMouthEnabled
		{
			get
			{
				return this._isMouthEnabled;
			}
			set
			{
				if (value != this._isMouthEnabled)
				{
					this._isMouthEnabled = value;
					base.OnPropertyChangedWithValue(value, "IsMouthEnabled");
				}
			}
		}

		// Token: 0x170002F8 RID: 760
		// (get) Token: 0x06000A28 RID: 2600 RVA: 0x00025596 File Offset: 0x00023796
		// (set) Token: 0x06000A29 RID: 2601 RVA: 0x0002559E File Offset: 0x0002379E
		[DataSourceProperty]
		public bool IsHairEnabled
		{
			get
			{
				return this._isHairEnabled;
			}
			set
			{
				if (value != this._isHairEnabled)
				{
					this._isHairEnabled = value;
					base.OnPropertyChangedWithValue(value, "IsHairEnabled");
				}
			}
		}

		// Token: 0x170002F9 RID: 761
		// (get) Token: 0x06000A2A RID: 2602 RVA: 0x000255BC File Offset: 0x000237BC
		// (set) Token: 0x06000A2B RID: 2603 RVA: 0x000255C4 File Offset: 0x000237C4
		[DataSourceProperty]
		public bool IsTaintEnabled
		{
			get
			{
				return this._isTaintEnabled;
			}
			set
			{
				if (value != this._isTaintEnabled)
				{
					this._isTaintEnabled = value;
					base.OnPropertyChangedWithValue(value, "IsTaintEnabled");
				}
			}
		}

		// Token: 0x170002FA RID: 762
		// (get) Token: 0x06000A2C RID: 2604 RVA: 0x000255E2 File Offset: 0x000237E2
		// (set) Token: 0x06000A2D RID: 2605 RVA: 0x000255EA File Offset: 0x000237EA
		[DataSourceProperty]
		public string FlipHairLbl
		{
			get
			{
				return this._flipHairLbl;
			}
			set
			{
				if (value != this._flipHairLbl)
				{
					this._flipHairLbl = value;
					base.OnPropertyChangedWithValue<string>(value, "FlipHairLbl");
				}
			}
		}

		// Token: 0x170002FB RID: 763
		// (get) Token: 0x06000A2E RID: 2606 RVA: 0x0002560D File Offset: 0x0002380D
		// (set) Token: 0x06000A2F RID: 2607 RVA: 0x00025615 File Offset: 0x00023815
		[DataSourceProperty]
		public string SkinColorLbl
		{
			get
			{
				return this._skinColorLbl;
			}
			set
			{
				if (value != this._skinColorLbl)
				{
					this._skinColorLbl = value;
					base.OnPropertyChangedWithValue<string>(value, "SkinColorLbl");
				}
			}
		}

		// Token: 0x170002FC RID: 764
		// (get) Token: 0x06000A30 RID: 2608 RVA: 0x00025638 File Offset: 0x00023838
		// (set) Token: 0x06000A31 RID: 2609 RVA: 0x00025640 File Offset: 0x00023840
		[DataSourceProperty]
		public string RaceLbl
		{
			get
			{
				return this._raceLbl;
			}
			set
			{
				if (value != this._raceLbl)
				{
					this._raceLbl = value;
					base.OnPropertyChangedWithValue<string>(value, "RaceLbl");
				}
			}
		}

		// Token: 0x170002FD RID: 765
		// (get) Token: 0x06000A32 RID: 2610 RVA: 0x00025663 File Offset: 0x00023863
		// (set) Token: 0x06000A33 RID: 2611 RVA: 0x0002566B File Offset: 0x0002386B
		[DataSourceProperty]
		public string GenderLbl
		{
			get
			{
				return this._genderLbl;
			}
			set
			{
				if (value != this._genderLbl)
				{
					this._genderLbl = value;
					base.OnPropertyChangedWithValue<string>(value, "GenderLbl");
				}
			}
		}

		// Token: 0x170002FE RID: 766
		// (get) Token: 0x06000A34 RID: 2612 RVA: 0x0002568E File Offset: 0x0002388E
		// (set) Token: 0x06000A35 RID: 2613 RVA: 0x00025696 File Offset: 0x00023896
		[DataSourceProperty]
		public string CancelBtnLbl
		{
			get
			{
				return this._cancelBtnLbl;
			}
			set
			{
				if (value != this._cancelBtnLbl)
				{
					this._cancelBtnLbl = value;
					base.OnPropertyChangedWithValue<string>(value, "CancelBtnLbl");
				}
			}
		}

		// Token: 0x170002FF RID: 767
		// (get) Token: 0x06000A36 RID: 2614 RVA: 0x000256B9 File Offset: 0x000238B9
		// (set) Token: 0x06000A37 RID: 2615 RVA: 0x000256C1 File Offset: 0x000238C1
		[DataSourceProperty]
		public string DoneBtnLbl
		{
			get
			{
				return this._doneBtnLbl;
			}
			set
			{
				if (value != this._doneBtnLbl)
				{
					this._doneBtnLbl = value;
					base.OnPropertyChangedWithValue<string>(value, "DoneBtnLbl");
				}
			}
		}

		// Token: 0x17000300 RID: 768
		// (get) Token: 0x06000A38 RID: 2616 RVA: 0x000256E4 File Offset: 0x000238E4
		// (set) Token: 0x06000A39 RID: 2617 RVA: 0x000256EC File Offset: 0x000238EC
		[DataSourceProperty]
		public HintViewModel BodyHint
		{
			get
			{
				return this._bodyHint;
			}
			set
			{
				if (value != this._bodyHint)
				{
					this._bodyHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "BodyHint");
				}
			}
		}

		// Token: 0x17000301 RID: 769
		// (get) Token: 0x06000A3A RID: 2618 RVA: 0x0002570A File Offset: 0x0002390A
		// (set) Token: 0x06000A3B RID: 2619 RVA: 0x00025712 File Offset: 0x00023912
		[DataSourceProperty]
		public HintViewModel FaceHint
		{
			get
			{
				return this._faceHint;
			}
			set
			{
				if (value != this._faceHint)
				{
					this._faceHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "FaceHint");
				}
			}
		}

		// Token: 0x17000302 RID: 770
		// (get) Token: 0x06000A3C RID: 2620 RVA: 0x00025730 File Offset: 0x00023930
		// (set) Token: 0x06000A3D RID: 2621 RVA: 0x00025738 File Offset: 0x00023938
		[DataSourceProperty]
		public HintViewModel EyesHint
		{
			get
			{
				return this._eyesHint;
			}
			set
			{
				if (value != this._eyesHint)
				{
					this._eyesHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "EyesHint");
				}
			}
		}

		// Token: 0x17000303 RID: 771
		// (get) Token: 0x06000A3E RID: 2622 RVA: 0x00025756 File Offset: 0x00023956
		// (set) Token: 0x06000A3F RID: 2623 RVA: 0x0002575E File Offset: 0x0002395E
		[DataSourceProperty]
		public HintViewModel NoseHint
		{
			get
			{
				return this._noseHint;
			}
			set
			{
				if (value != this._noseHint)
				{
					this._noseHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "NoseHint");
				}
			}
		}

		// Token: 0x17000304 RID: 772
		// (get) Token: 0x06000A40 RID: 2624 RVA: 0x0002577C File Offset: 0x0002397C
		// (set) Token: 0x06000A41 RID: 2625 RVA: 0x00025784 File Offset: 0x00023984
		[DataSourceProperty]
		public HintViewModel HairHint
		{
			get
			{
				return this._hairHint;
			}
			set
			{
				if (value != this._hairHint)
				{
					this._hairHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "HairHint");
				}
			}
		}

		// Token: 0x17000305 RID: 773
		// (get) Token: 0x06000A42 RID: 2626 RVA: 0x000257A2 File Offset: 0x000239A2
		// (set) Token: 0x06000A43 RID: 2627 RVA: 0x000257AA File Offset: 0x000239AA
		[DataSourceProperty]
		public HintViewModel TaintHint
		{
			get
			{
				return this._taintHint;
			}
			set
			{
				if (value != this._taintHint)
				{
					this._taintHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "TaintHint");
				}
			}
		}

		// Token: 0x17000306 RID: 774
		// (get) Token: 0x06000A44 RID: 2628 RVA: 0x000257C8 File Offset: 0x000239C8
		// (set) Token: 0x06000A45 RID: 2629 RVA: 0x000257D0 File Offset: 0x000239D0
		[DataSourceProperty]
		public HintViewModel MouthHint
		{
			get
			{
				return this._mouthHint;
			}
			set
			{
				if (value != this._mouthHint)
				{
					this._mouthHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "MouthHint");
				}
			}
		}

		// Token: 0x17000307 RID: 775
		// (get) Token: 0x06000A46 RID: 2630 RVA: 0x000257EE File Offset: 0x000239EE
		// (set) Token: 0x06000A47 RID: 2631 RVA: 0x000257F6 File Offset: 0x000239F6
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

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x06000A48 RID: 2632 RVA: 0x00025814 File Offset: 0x00023A14
		// (set) Token: 0x06000A49 RID: 2633 RVA: 0x0002581C File Offset: 0x00023A1C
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

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x06000A4A RID: 2634 RVA: 0x0002583A File Offset: 0x00023A3A
		// (set) Token: 0x06000A4B RID: 2635 RVA: 0x00025842 File Offset: 0x00023A42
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

		// Token: 0x1700030A RID: 778
		// (get) Token: 0x06000A4C RID: 2636 RVA: 0x00025860 File Offset: 0x00023A60
		// (set) Token: 0x06000A4D RID: 2637 RVA: 0x00025868 File Offset: 0x00023A68
		[DataSourceProperty]
		public HintViewModel RandomizeAllHint
		{
			get
			{
				return this._randomizeAllHint;
			}
			set
			{
				if (value != this._randomizeAllHint)
				{
					this._randomizeAllHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "RandomizeAllHint");
				}
			}
		}

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x06000A4E RID: 2638 RVA: 0x00025886 File Offset: 0x00023A86
		// (set) Token: 0x06000A4F RID: 2639 RVA: 0x0002588E File Offset: 0x00023A8E
		[DataSourceProperty]
		public HintViewModel ResetHint
		{
			get
			{
				return this._resetHint;
			}
			set
			{
				if (value != this._resetHint)
				{
					this._resetHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "ResetHint");
				}
			}
		}

		// Token: 0x1700030C RID: 780
		// (get) Token: 0x06000A50 RID: 2640 RVA: 0x000258AC File Offset: 0x00023AAC
		// (set) Token: 0x06000A51 RID: 2641 RVA: 0x000258B4 File Offset: 0x00023AB4
		[DataSourceProperty]
		public HintViewModel ResetAllHint
		{
			get
			{
				return this._resetAllHint;
			}
			set
			{
				if (value != this._resetAllHint)
				{
					this._resetAllHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "ResetAllHint");
				}
			}
		}

		// Token: 0x1700030D RID: 781
		// (get) Token: 0x06000A52 RID: 2642 RVA: 0x000258D2 File Offset: 0x00023AD2
		// (set) Token: 0x06000A53 RID: 2643 RVA: 0x000258DA File Offset: 0x00023ADA
		[DataSourceProperty]
		public HintViewModel ClothHint
		{
			get
			{
				return this._clothHint;
			}
			set
			{
				if (value != this._clothHint)
				{
					this._clothHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "ClothHint");
				}
			}
		}

		// Token: 0x1700030E RID: 782
		// (get) Token: 0x06000A54 RID: 2644 RVA: 0x000258F8 File Offset: 0x00023AF8
		// (set) Token: 0x06000A55 RID: 2645 RVA: 0x00025900 File Offset: 0x00023B00
		[DataSourceProperty]
		public int HairNum
		{
			get
			{
				return this.hairNum;
			}
			set
			{
				if (value != this.hairNum)
				{
					this.hairNum = value;
					base.OnPropertyChangedWithValue(value, "HairNum");
				}
			}
		}

		// Token: 0x1700030F RID: 783
		// (get) Token: 0x06000A56 RID: 2646 RVA: 0x0002591E File Offset: 0x00023B1E
		// (set) Token: 0x06000A57 RID: 2647 RVA: 0x00025926 File Offset: 0x00023B26
		[DataSourceProperty]
		public SelectorVM<SelectorItemVM> SkinColorSelector
		{
			get
			{
				return this._skinColorSelector;
			}
			set
			{
				if (value != this._skinColorSelector)
				{
					this._skinColorSelector = value;
					base.OnPropertyChangedWithValue<SelectorVM<SelectorItemVM>>(value, "SkinColorSelector");
				}
			}
		}

		// Token: 0x17000310 RID: 784
		// (get) Token: 0x06000A58 RID: 2648 RVA: 0x00025944 File Offset: 0x00023B44
		// (set) Token: 0x06000A59 RID: 2649 RVA: 0x0002594C File Offset: 0x00023B4C
		[DataSourceProperty]
		public SelectorVM<SelectorItemVM> HairColorSelector
		{
			get
			{
				return this._hairColorSelector;
			}
			set
			{
				if (value != this._hairColorSelector)
				{
					this._hairColorSelector = value;
					base.OnPropertyChangedWithValue<SelectorVM<SelectorItemVM>>(value, "HairColorSelector");
				}
			}
		}

		// Token: 0x17000311 RID: 785
		// (get) Token: 0x06000A5A RID: 2650 RVA: 0x0002596A File Offset: 0x00023B6A
		// (set) Token: 0x06000A5B RID: 2651 RVA: 0x00025972 File Offset: 0x00023B72
		[DataSourceProperty]
		public SelectorVM<SelectorItemVM> TattooColorSelector
		{
			get
			{
				return this._tattooColorSelector;
			}
			set
			{
				if (value != this._tattooColorSelector)
				{
					this._tattooColorSelector = value;
					base.OnPropertyChangedWithValue<SelectorVM<SelectorItemVM>>(value, "TattooColorSelector");
				}
			}
		}

		// Token: 0x17000312 RID: 786
		// (get) Token: 0x06000A5C RID: 2652 RVA: 0x00025990 File Offset: 0x00023B90
		// (set) Token: 0x06000A5D RID: 2653 RVA: 0x00025998 File Offset: 0x00023B98
		[DataSourceProperty]
		public SelectorVM<SelectorItemVM> RaceSelector
		{
			get
			{
				return this._raceSelector;
			}
			set
			{
				if (value != this._raceSelector)
				{
					this._raceSelector = value;
					base.OnPropertyChangedWithValue<SelectorVM<SelectorItemVM>>(value, "RaceSelector");
				}
			}
		}

		// Token: 0x17000313 RID: 787
		// (get) Token: 0x06000A5E RID: 2654 RVA: 0x000259B6 File Offset: 0x00023BB6
		// (set) Token: 0x06000A5F RID: 2655 RVA: 0x000259C0 File Offset: 0x00023BC0
		[DataSourceProperty]
		public int Tab
		{
			get
			{
				return this._tab;
			}
			set
			{
				if (this._tab != value)
				{
					this._tab = value;
					base.OnPropertyChangedWithValue(value, "Tab");
					this.TryValidateCurrentTab();
				}
				switch (value)
				{
				case 0:
					this._faceGeneratorScreen.ChangeToBodyCamera();
					break;
				case 1:
				case 6:
					this._faceGeneratorScreen.ChangeToFaceCamera();
					break;
				case 2:
					this._faceGeneratorScreen.ChangeToEyeCamera();
					break;
				case 3:
					this._faceGeneratorScreen.ChangeToNoseCamera();
					break;
				case 4:
					this._faceGeneratorScreen.ChangeToMouthCamera();
					break;
				case 5:
					this._faceGeneratorScreen.ChangeToHairCamera();
					break;
				}
				this.UpdateTitle();
			}
		}

		// Token: 0x17000314 RID: 788
		// (get) Token: 0x06000A60 RID: 2656 RVA: 0x00025A65 File Offset: 0x00023C65
		// (set) Token: 0x06000A61 RID: 2657 RVA: 0x00025A70 File Offset: 0x00023C70
		[DataSourceProperty]
		public int SelectedGender
		{
			get
			{
				return this._selectedGender;
			}
			set
			{
				if (this._initialGender == -1 && !this.TryGetInitialValue("SelectedGender", ref this._initialGender))
				{
					this.SetOrAddInitialValue("SelectedGender", (float)value);
				}
				if (this._selectedGender != value)
				{
					this.AddCommand();
					this._selectedGender = value;
					this.UpdateRaceAndGenderBasedResources();
					this.Refresh(FaceGen.UpdateDeformKeys);
					base.OnPropertyChangedWithValue(value, "SelectedGender");
					base.OnPropertyChanged("IsFemale");
				}
			}
		}

		// Token: 0x17000315 RID: 789
		// (get) Token: 0x06000A62 RID: 2658 RVA: 0x00025AE4 File Offset: 0x00023CE4
		[DataSourceProperty]
		public bool IsFemale
		{
			get
			{
				return this.SelectedGender != 0;
			}
		}

		// Token: 0x17000316 RID: 790
		// (get) Token: 0x06000A63 RID: 2659 RVA: 0x00025AEF File Offset: 0x00023CEF
		// (set) Token: 0x06000A64 RID: 2660 RVA: 0x00025AF7 File Offset: 0x00023CF7
		[DataSourceProperty]
		public MBBindingList<FaceGenPropertyVM> BodyProperties
		{
			get
			{
				return this._bodyProperties;
			}
			set
			{
				if (value != this._bodyProperties)
				{
					this._bodyProperties = value;
					base.OnPropertyChangedWithValue<MBBindingList<FaceGenPropertyVM>>(value, "BodyProperties");
				}
			}
		}

		// Token: 0x17000317 RID: 791
		// (get) Token: 0x06000A65 RID: 2661 RVA: 0x00025B15 File Offset: 0x00023D15
		// (set) Token: 0x06000A66 RID: 2662 RVA: 0x00025B1D File Offset: 0x00023D1D
		[DataSourceProperty]
		public bool CanChangeGender
		{
			get
			{
				return this._canChangeGender;
			}
			set
			{
				if (value != this._canChangeGender)
				{
					this._canChangeGender = value;
					base.OnPropertyChangedWithValue(value, "CanChangeGender");
				}
			}
		}

		// Token: 0x17000318 RID: 792
		// (get) Token: 0x06000A67 RID: 2663 RVA: 0x00025B3B File Offset: 0x00023D3B
		// (set) Token: 0x06000A68 RID: 2664 RVA: 0x00025B43 File Offset: 0x00023D43
		[DataSourceProperty]
		public bool CanChangeRace
		{
			get
			{
				return this._canChangeRace;
			}
			set
			{
				if (value != this._canChangeRace)
				{
					this._canChangeRace = value;
					base.OnPropertyChangedWithValue(value, "CanChangeRace");
				}
			}
		}

		// Token: 0x17000319 RID: 793
		// (get) Token: 0x06000A69 RID: 2665 RVA: 0x00025B61 File Offset: 0x00023D61
		// (set) Token: 0x06000A6A RID: 2666 RVA: 0x00025B69 File Offset: 0x00023D69
		[DataSourceProperty]
		public bool IsUndoEnabled
		{
			get
			{
				return this._isUndoEnabled;
			}
			set
			{
				if (value != this._isUndoEnabled)
				{
					this._isUndoEnabled = value;
					base.OnPropertyChangedWithValue(value, "IsUndoEnabled");
				}
			}
		}

		// Token: 0x1700031A RID: 794
		// (get) Token: 0x06000A6B RID: 2667 RVA: 0x00025B87 File Offset: 0x00023D87
		// (set) Token: 0x06000A6C RID: 2668 RVA: 0x00025B8F File Offset: 0x00023D8F
		[DataSourceProperty]
		public bool IsRedoEnabled
		{
			get
			{
				return this._isRedoEnabled;
			}
			set
			{
				if (value != this._isRedoEnabled)
				{
					this._isRedoEnabled = value;
					base.OnPropertyChangedWithValue(value, "IsRedoEnabled");
				}
			}
		}

		// Token: 0x1700031B RID: 795
		// (get) Token: 0x06000A6D RID: 2669 RVA: 0x00025BAD File Offset: 0x00023DAD
		// (set) Token: 0x06000A6E RID: 2670 RVA: 0x00025BB5 File Offset: 0x00023DB5
		[DataSourceProperty]
		public MBBindingList<FaceGenPropertyVM> FaceProperties
		{
			get
			{
				return this._faceProperties;
			}
			set
			{
				if (value != this._faceProperties)
				{
					this._faceProperties = value;
					base.OnPropertyChangedWithValue<MBBindingList<FaceGenPropertyVM>>(value, "FaceProperties");
				}
			}
		}

		// Token: 0x1700031C RID: 796
		// (get) Token: 0x06000A6F RID: 2671 RVA: 0x00025BD3 File Offset: 0x00023DD3
		// (set) Token: 0x06000A70 RID: 2672 RVA: 0x00025BDB File Offset: 0x00023DDB
		[DataSourceProperty]
		public MBBindingList<FaceGenPropertyVM> EyesProperties
		{
			get
			{
				return this._eyesProperties;
			}
			set
			{
				if (value != this._eyesProperties)
				{
					this._eyesProperties = value;
					base.OnPropertyChangedWithValue<MBBindingList<FaceGenPropertyVM>>(value, "EyesProperties");
				}
			}
		}

		// Token: 0x1700031D RID: 797
		// (get) Token: 0x06000A71 RID: 2673 RVA: 0x00025BF9 File Offset: 0x00023DF9
		// (set) Token: 0x06000A72 RID: 2674 RVA: 0x00025C01 File Offset: 0x00023E01
		[DataSourceProperty]
		public MBBindingList<FaceGenPropertyVM> NoseProperties
		{
			get
			{
				return this._noseProperties;
			}
			set
			{
				if (value != this._noseProperties)
				{
					this._noseProperties = value;
					base.OnPropertyChangedWithValue<MBBindingList<FaceGenPropertyVM>>(value, "NoseProperties");
				}
			}
		}

		// Token: 0x1700031E RID: 798
		// (get) Token: 0x06000A73 RID: 2675 RVA: 0x00025C1F File Offset: 0x00023E1F
		// (set) Token: 0x06000A74 RID: 2676 RVA: 0x00025C27 File Offset: 0x00023E27
		[DataSourceProperty]
		public MBBindingList<FaceGenPropertyVM> MouthProperties
		{
			get
			{
				return this._mouthProperties;
			}
			set
			{
				if (value != this._mouthProperties)
				{
					this._mouthProperties = value;
					base.OnPropertyChangedWithValue<MBBindingList<FaceGenPropertyVM>>(value, "MouthProperties");
				}
			}
		}

		// Token: 0x1700031F RID: 799
		// (get) Token: 0x06000A75 RID: 2677 RVA: 0x00025C45 File Offset: 0x00023E45
		// (set) Token: 0x06000A76 RID: 2678 RVA: 0x00025C4D File Offset: 0x00023E4D
		[DataSourceProperty]
		public MBBindingList<FaceGenPropertyVM> HairProperties
		{
			get
			{
				return this._hairProperties;
			}
			set
			{
				if (value != this._hairProperties)
				{
					this._hairProperties = value;
					base.OnPropertyChangedWithValue<MBBindingList<FaceGenPropertyVM>>(value, "HairProperties");
				}
			}
		}

		// Token: 0x17000320 RID: 800
		// (get) Token: 0x06000A77 RID: 2679 RVA: 0x00025C6B File Offset: 0x00023E6B
		// (set) Token: 0x06000A78 RID: 2680 RVA: 0x00025C73 File Offset: 0x00023E73
		[DataSourceProperty]
		public MBBindingList<FaceGenPropertyVM> TaintProperties
		{
			get
			{
				return this._taintProperties;
			}
			set
			{
				if (value != this._taintProperties)
				{
					this._taintProperties = value;
					base.OnPropertyChangedWithValue<MBBindingList<FaceGenPropertyVM>>(value, "TaintProperties");
				}
			}
		}

		// Token: 0x17000321 RID: 801
		// (get) Token: 0x06000A79 RID: 2681 RVA: 0x00025C91 File Offset: 0x00023E91
		// (set) Token: 0x06000A7A RID: 2682 RVA: 0x00025C99 File Offset: 0x00023E99
		[DataSourceProperty]
		public MBBindingList<FacegenListItemVM> TaintTypes
		{
			get
			{
				return this._taintTypes;
			}
			set
			{
				if (value != this._taintTypes)
				{
					this._taintTypes = value;
					base.OnPropertyChangedWithValue<MBBindingList<FacegenListItemVM>>(value, "TaintTypes");
				}
			}
		}

		// Token: 0x17000322 RID: 802
		// (get) Token: 0x06000A7B RID: 2683 RVA: 0x00025CB7 File Offset: 0x00023EB7
		// (set) Token: 0x06000A7C RID: 2684 RVA: 0x00025CBF File Offset: 0x00023EBF
		[DataSourceProperty]
		public MBBindingList<FacegenListItemVM> BeardTypes
		{
			get
			{
				return this._beardTypes;
			}
			set
			{
				if (value != this._beardTypes)
				{
					this._beardTypes = value;
					base.OnPropertyChangedWithValue<MBBindingList<FacegenListItemVM>>(value, "BeardTypes");
				}
			}
		}

		// Token: 0x17000323 RID: 803
		// (get) Token: 0x06000A7D RID: 2685 RVA: 0x00025CDD File Offset: 0x00023EDD
		// (set) Token: 0x06000A7E RID: 2686 RVA: 0x00025CE5 File Offset: 0x00023EE5
		[DataSourceProperty]
		public MBBindingList<FacegenListItemVM> HairTypes
		{
			get
			{
				return this._hairTypes;
			}
			set
			{
				if (value != this._hairTypes)
				{
					this._hairTypes = value;
					base.OnPropertyChangedWithValue<MBBindingList<FacegenListItemVM>>(value, "HairTypes");
				}
			}
		}

		// Token: 0x17000324 RID: 804
		// (get) Token: 0x06000A7F RID: 2687 RVA: 0x00025D03 File Offset: 0x00023F03
		// (set) Token: 0x06000A80 RID: 2688 RVA: 0x00025D0B File Offset: 0x00023F0B
		[DataSourceProperty]
		public FaceGenPropertyVM SoundPreset
		{
			get
			{
				return this._soundPreset;
			}
			set
			{
				if (value != this._soundPreset)
				{
					this._soundPreset = value;
					base.OnPropertyChangedWithValue<FaceGenPropertyVM>(value, "SoundPreset");
				}
			}
		}

		// Token: 0x17000325 RID: 805
		// (get) Token: 0x06000A81 RID: 2689 RVA: 0x00025D29 File Offset: 0x00023F29
		// (set) Token: 0x06000A82 RID: 2690 RVA: 0x00025D31 File Offset: 0x00023F31
		[DataSourceProperty]
		public FaceGenPropertyVM EyebrowTypes
		{
			get
			{
				return this._eyebrowTypes;
			}
			set
			{
				if (value != this._eyebrowTypes)
				{
					this._eyebrowTypes = value;
					base.OnPropertyChangedWithValue<FaceGenPropertyVM>(value, "EyebrowTypes");
				}
			}
		}

		// Token: 0x17000326 RID: 806
		// (get) Token: 0x06000A83 RID: 2691 RVA: 0x00025D4F File Offset: 0x00023F4F
		// (set) Token: 0x06000A84 RID: 2692 RVA: 0x00025D57 File Offset: 0x00023F57
		[DataSourceProperty]
		public FaceGenPropertyVM TeethTypes
		{
			get
			{
				return this._teethTypes;
			}
			set
			{
				if (value != this._teethTypes)
				{
					this._teethTypes = value;
					base.OnPropertyChangedWithValue<FaceGenPropertyVM>(value, "TeethTypes");
				}
			}
		}

		// Token: 0x17000327 RID: 807
		// (get) Token: 0x06000A85 RID: 2693 RVA: 0x00025D75 File Offset: 0x00023F75
		// (set) Token: 0x06000A86 RID: 2694 RVA: 0x00025D82 File Offset: 0x00023F82
		[DataSourceProperty]
		public bool FlipHairCb
		{
			get
			{
				return this._faceGenerationParams.IsHairFlipped;
			}
			set
			{
				if (value != this._faceGenerationParams.IsHairFlipped)
				{
					this._faceGenerationParams.IsHairFlipped = value;
					base.OnPropertyChangedWithValue(value, "FlipHairCb");
					this.UpdateFace();
				}
			}
		}

		// Token: 0x17000328 RID: 808
		// (get) Token: 0x06000A87 RID: 2695 RVA: 0x00025DB0 File Offset: 0x00023FB0
		// (set) Token: 0x06000A88 RID: 2696 RVA: 0x00025DB8 File Offset: 0x00023FB8
		[DataSourceProperty]
		public bool IsDressed
		{
			get
			{
				return this._isDressed;
			}
			set
			{
				if (value != this._isDressed)
				{
					this._isDressed = value;
					base.OnPropertyChangedWithValue(value, "IsDressed");
				}
			}
		}

		// Token: 0x17000329 RID: 809
		// (get) Token: 0x06000A89 RID: 2697 RVA: 0x00025DD6 File Offset: 0x00023FD6
		// (set) Token: 0x06000A8A RID: 2698 RVA: 0x00025DDE File Offset: 0x00023FDE
		[DataSourceProperty]
		public bool CharacterGamepadControlsEnabled
		{
			get
			{
				return this._characterGamepadControlsEnabled;
			}
			set
			{
				if (value != this._characterGamepadControlsEnabled)
				{
					this._characterGamepadControlsEnabled = value;
					base.OnPropertyChangedWithValue(value, "CharacterGamepadControlsEnabled");
				}
			}
		}

		// Token: 0x1700032A RID: 810
		// (get) Token: 0x06000A8B RID: 2699 RVA: 0x00025DFC File Offset: 0x00023FFC
		// (set) Token: 0x06000A8C RID: 2700 RVA: 0x00025E04 File Offset: 0x00024004
		[DataSourceProperty]
		public FaceGenPropertyVM FaceTypes
		{
			get
			{
				return this._faceTypes;
			}
			set
			{
				if (value != this._faceTypes)
				{
					this._faceTypes = value;
					base.OnPropertyChangedWithValue<FaceGenPropertyVM>(value, "FaceTypes");
				}
			}
		}

		// Token: 0x1700032B RID: 811
		// (get) Token: 0x06000A8D RID: 2701 RVA: 0x00025E22 File Offset: 0x00024022
		// (set) Token: 0x06000A8E RID: 2702 RVA: 0x00025E2A File Offset: 0x0002402A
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

		// Token: 0x1700032C RID: 812
		// (get) Token: 0x06000A8F RID: 2703 RVA: 0x00025E4D File Offset: 0x0002404D
		// (set) Token: 0x06000A90 RID: 2704 RVA: 0x00025E55 File Offset: 0x00024055
		[DataSourceProperty]
		public int TotalStageCount
		{
			get
			{
				return this._totalStageCount;
			}
			set
			{
				if (value != this._totalStageCount)
				{
					this._totalStageCount = value;
					base.OnPropertyChangedWithValue(value, "TotalStageCount");
				}
			}
		}

		// Token: 0x1700032D RID: 813
		// (get) Token: 0x06000A91 RID: 2705 RVA: 0x00025E73 File Offset: 0x00024073
		// (set) Token: 0x06000A92 RID: 2706 RVA: 0x00025E7B File Offset: 0x0002407B
		[DataSourceProperty]
		public int CurrentStageIndex
		{
			get
			{
				return this._currentStageIndex;
			}
			set
			{
				if (value != this._currentStageIndex)
				{
					this._currentStageIndex = value;
					base.OnPropertyChangedWithValue(value, "CurrentStageIndex");
				}
			}
		}

		// Token: 0x1700032E RID: 814
		// (get) Token: 0x06000A93 RID: 2707 RVA: 0x00025E99 File Offset: 0x00024099
		// (set) Token: 0x06000A94 RID: 2708 RVA: 0x00025EA1 File Offset: 0x000240A1
		[DataSourceProperty]
		public int FurthestIndex
		{
			get
			{
				return this._furthestIndex;
			}
			set
			{
				if (value != this._furthestIndex)
				{
					this._furthestIndex = value;
					base.OnPropertyChangedWithValue(value, "FurthestIndex");
				}
			}
		}

		// Token: 0x0400046C RID: 1132
		private const float MultiplayerHeightSliderMinValue = 0.25f;

		// Token: 0x0400046D RID: 1133
		private const float MultiplayerHeightSliderMaxValue = 0.75f;

		// Token: 0x0400046E RID: 1134
		private readonly IFaceGeneratorHandler _faceGeneratorScreen;

		// Token: 0x0400046F RID: 1135
		private bool _characterRefreshEnabled = true;

		// Token: 0x04000470 RID: 1136
		private bool _initialValuesSet;

		// Token: 0x04000471 RID: 1137
		private readonly BodyGenerator _bodyGenerator;

		// Token: 0x04000472 RID: 1138
		private readonly TextObject _affirmitiveText;

		// Token: 0x04000473 RID: 1139
		private readonly TextObject _negativeText;

		// Token: 0x04000474 RID: 1140
		private FaceGenerationParams _faceGenerationParams = FaceGenerationParams.Create();

		// Token: 0x04000475 RID: 1141
		private List<UndoRedoKey> _undoCommands;

		// Token: 0x04000476 RID: 1142
		private List<UndoRedoKey> _redoCommands;

		// Token: 0x04000477 RID: 1143
		private Dictionary<string, float> _initialValues;

		// Token: 0x04000478 RID: 1144
		private List<bool> _isVoiceTypeUsableForOnlyNpc;

		// Token: 0x04000479 RID: 1145
		private MBReadOnlyList<bool> _tabAvailabilities;

		// Token: 0x0400047A RID: 1146
		private Action<float> _onHeightChanged;

		// Token: 0x0400047B RID: 1147
		private Action _onAgeChanged;

		// Token: 0x0400047C RID: 1148
		private int _initialRace = -1;

		// Token: 0x0400047D RID: 1149
		private int _initialGender = -1;

		// Token: 0x0400047E RID: 1150
		private BodyMeshMaturityType _latestMaturityType;

		// Token: 0x0400047F RID: 1151
		private bool _isRandomizing;

		// Token: 0x04000480 RID: 1152
		private readonly Action<int> _goToIndex;

		// Token: 0x04000481 RID: 1153
		private FaceGenVM.GenderBasedSelectedValue[] genderBasedSelectedValues;

		// Token: 0x04000482 RID: 1154
		private readonly Dictionary<FaceGenVM.FaceGenTabs, MBBindingList<FaceGenPropertyVM>> _tabProperties;

		// Token: 0x04000483 RID: 1155
		private List<uint> _skinColors;

		// Token: 0x04000484 RID: 1156
		private List<uint> _hairColors;

		// Token: 0x04000485 RID: 1157
		private List<uint> _tattooColors;

		// Token: 0x04000486 RID: 1158
		private readonly bool _showDebugValues;

		// Token: 0x04000487 RID: 1159
		private readonly bool _openedFromMultiplayer;

		// Token: 0x04000488 RID: 1160
		private bool _enforceConstraints;

		// Token: 0x04000489 RID: 1161
		private IFaceGeneratorCustomFilter _filter;

		// Token: 0x0400048A RID: 1162
		private InputKeyItemVM _cancelInputKey;

		// Token: 0x0400048B RID: 1163
		private InputKeyItemVM _doneInputKey;

		// Token: 0x0400048C RID: 1164
		private InputKeyItemVM _previousTabInputKey;

		// Token: 0x0400048D RID: 1165
		private InputKeyItemVM _nextTabInputKey;

		// Token: 0x0400048E RID: 1166
		private MBBindingList<InputKeyItemVM> _cameraControlKeys;

		// Token: 0x0400048F RID: 1167
		private bool _isBodyEnabled;

		// Token: 0x04000490 RID: 1168
		private bool _isFaceEnabled;

		// Token: 0x04000491 RID: 1169
		private bool _isEyesEnabled;

		// Token: 0x04000492 RID: 1170
		private bool _isNoseEnabled;

		// Token: 0x04000493 RID: 1171
		private bool _isMouthEnabled;

		// Token: 0x04000494 RID: 1172
		private bool _isHairEnabled;

		// Token: 0x04000495 RID: 1173
		private bool _isTaintEnabled;

		// Token: 0x04000496 RID: 1174
		private string _cancelBtnLbl;

		// Token: 0x04000497 RID: 1175
		private string _doneBtnLbl;

		// Token: 0x04000498 RID: 1176
		private int _initialSelectedTaintType;

		// Token: 0x04000499 RID: 1177
		private int _initialSelectedHairType;

		// Token: 0x0400049A RID: 1178
		private int _initialSelectedBeardType;

		// Token: 0x0400049B RID: 1179
		private float _initialSelectedSkinColor;

		// Token: 0x0400049C RID: 1180
		private float _initialSelectedHairColor;

		// Token: 0x0400049D RID: 1181
		private float _initialSelectedTaintColor;

		// Token: 0x0400049E RID: 1182
		private string _flipHairLbl;

		// Token: 0x0400049F RID: 1183
		private string _skinColorLbl;

		// Token: 0x040004A0 RID: 1184
		private string _raceLbl;

		// Token: 0x040004A1 RID: 1185
		private string _genderLbl;

		// Token: 0x040004A2 RID: 1186
		private FaceGenPropertyVM _heightSlider;

		// Token: 0x040004A3 RID: 1187
		private HintViewModel _bodyHint;

		// Token: 0x040004A4 RID: 1188
		private HintViewModel _faceHint;

		// Token: 0x040004A5 RID: 1189
		private HintViewModel _eyesHint;

		// Token: 0x040004A6 RID: 1190
		private HintViewModel _noseHint;

		// Token: 0x040004A7 RID: 1191
		private HintViewModel _hairHint;

		// Token: 0x040004A8 RID: 1192
		private HintViewModel _taintHint;

		// Token: 0x040004A9 RID: 1193
		private HintViewModel _mouthHint;

		// Token: 0x040004AA RID: 1194
		private HintViewModel _redoHint;

		// Token: 0x040004AB RID: 1195
		private HintViewModel _undoHint;

		// Token: 0x040004AC RID: 1196
		private HintViewModel _randomizeHint;

		// Token: 0x040004AD RID: 1197
		private HintViewModel _randomizeAllHint;

		// Token: 0x040004AE RID: 1198
		private HintViewModel _resetHint;

		// Token: 0x040004AF RID: 1199
		private HintViewModel _resetAllHint;

		// Token: 0x040004B0 RID: 1200
		private HintViewModel _clothHint;

		// Token: 0x040004B1 RID: 1201
		private int hairNum;

		// Token: 0x040004B2 RID: 1202
		private int beardNum;

		// Token: 0x040004B3 RID: 1203
		private int faceTextureNum;

		// Token: 0x040004B4 RID: 1204
		private int mouthTextureNum;

		// Token: 0x040004B5 RID: 1205
		private int eyebrowTextureNum;

		// Token: 0x040004B6 RID: 1206
		private int faceTattooNum;

		// Token: 0x040004B7 RID: 1207
		private int _newSoundPresetSize;

		// Token: 0x040004B8 RID: 1208
		private float _scale = 1f;

		// Token: 0x040004B9 RID: 1209
		private int _tab = -1;

		// Token: 0x040004BA RID: 1210
		private int _selectedRace = -1;

		// Token: 0x040004BB RID: 1211
		private int _selectedGender = -1;

		// Token: 0x040004BC RID: 1212
		private bool _canChangeGender;

		// Token: 0x040004BD RID: 1213
		private bool _canChangeRace;

		// Token: 0x040004BE RID: 1214
		private bool _isDressed;

		// Token: 0x040004BF RID: 1215
		private bool _characterGamepadControlsEnabled;

		// Token: 0x040004C0 RID: 1216
		private bool _isUndoEnabled;

		// Token: 0x040004C1 RID: 1217
		private bool _isRedoEnabled;

		// Token: 0x040004C2 RID: 1218
		private MBBindingList<FaceGenPropertyVM> _bodyProperties;

		// Token: 0x040004C3 RID: 1219
		private MBBindingList<FaceGenPropertyVM> _faceProperties;

		// Token: 0x040004C4 RID: 1220
		private MBBindingList<FaceGenPropertyVM> _eyesProperties;

		// Token: 0x040004C5 RID: 1221
		private MBBindingList<FaceGenPropertyVM> _noseProperties;

		// Token: 0x040004C6 RID: 1222
		private MBBindingList<FaceGenPropertyVM> _mouthProperties;

		// Token: 0x040004C7 RID: 1223
		private MBBindingList<FaceGenPropertyVM> _hairProperties;

		// Token: 0x040004C8 RID: 1224
		private MBBindingList<FaceGenPropertyVM> _taintProperties;

		// Token: 0x040004C9 RID: 1225
		private MBBindingList<FacegenListItemVM> _taintTypes;

		// Token: 0x040004CA RID: 1226
		private MBBindingList<FacegenListItemVM> _beardTypes;

		// Token: 0x040004CB RID: 1227
		private MBBindingList<FacegenListItemVM> _hairTypes;

		// Token: 0x040004CC RID: 1228
		private FaceGenPropertyVM _soundPreset;

		// Token: 0x040004CD RID: 1229
		private FaceGenPropertyVM _faceTypes;

		// Token: 0x040004CE RID: 1230
		private FaceGenPropertyVM _teethTypes;

		// Token: 0x040004CF RID: 1231
		private FaceGenPropertyVM _eyebrowTypes;

		// Token: 0x040004D0 RID: 1232
		private SelectorVM<SelectorItemVM> _skinColorSelector;

		// Token: 0x040004D1 RID: 1233
		private SelectorVM<SelectorItemVM> _hairColorSelector;

		// Token: 0x040004D2 RID: 1234
		private SelectorVM<SelectorItemVM> _tattooColorSelector;

		// Token: 0x040004D3 RID: 1235
		private SelectorVM<SelectorItemVM> _raceSelector;

		// Token: 0x040004D4 RID: 1236
		private FacegenListItemVM _selectedTaintType;

		// Token: 0x040004D5 RID: 1237
		private FacegenListItemVM _selectedBeardType;

		// Token: 0x040004D6 RID: 1238
		private FacegenListItemVM _selectedHairType;

		// Token: 0x040004D7 RID: 1239
		private string _title = "";

		// Token: 0x040004D8 RID: 1240
		private int _totalStageCount = -1;

		// Token: 0x040004D9 RID: 1241
		private int _currentStageIndex = -1;

		// Token: 0x040004DA RID: 1242
		private int _furthestIndex = -1;

		// Token: 0x02000110 RID: 272
		public enum FaceGenTabs
		{
			// Token: 0x040006EB RID: 1771
			None = -1,
			// Token: 0x040006EC RID: 1772
			Body,
			// Token: 0x040006ED RID: 1773
			Face,
			// Token: 0x040006EE RID: 1774
			Eyes,
			// Token: 0x040006EF RID: 1775
			Nose,
			// Token: 0x040006F0 RID: 1776
			Mouth,
			// Token: 0x040006F1 RID: 1777
			Hair,
			// Token: 0x040006F2 RID: 1778
			Taint,
			// Token: 0x040006F3 RID: 1779
			NumOfFaceGenTabs
		}

		// Token: 0x02000111 RID: 273
		public enum Presets
		{
			// Token: 0x040006F5 RID: 1781
			Gender = -1,
			// Token: 0x040006F6 RID: 1782
			FacePresets = -2,
			// Token: 0x040006F7 RID: 1783
			FaceType = -3,
			// Token: 0x040006F8 RID: 1784
			EyePresets = -4,
			// Token: 0x040006F9 RID: 1785
			HairBeardPreset = -5,
			// Token: 0x040006FA RID: 1786
			HairType = -6,
			// Token: 0x040006FB RID: 1787
			BeardType = -7,
			// Token: 0x040006FC RID: 1788
			TaintPresets = -8,
			// Token: 0x040006FD RID: 1789
			SoundPresets = -9,
			// Token: 0x040006FE RID: 1790
			TaintType = -10,
			// Token: 0x040006FF RID: 1791
			Age = -11,
			// Token: 0x04000700 RID: 1792
			EyeColor = -12,
			// Token: 0x04000701 RID: 1793
			HairAndBeardColor = -13,
			// Token: 0x04000702 RID: 1794
			TeethType = -14,
			// Token: 0x04000703 RID: 1795
			EyebrowType = -15,
			// Token: 0x04000704 RID: 1796
			Scale = -16,
			// Token: 0x04000705 RID: 1797
			Weight = -17,
			// Token: 0x04000706 RID: 1798
			Build = -18,
			// Token: 0x04000707 RID: 1799
			Pitch = -19,
			// Token: 0x04000708 RID: 1800
			Race = -20
		}

		// Token: 0x02000112 RID: 274
		public struct GenderBasedSelectedValue
		{
			// Token: 0x06000D83 RID: 3459 RVA: 0x0002A972 File Offset: 0x00028B72
			public void Reset()
			{
				this.Hair = -1;
				this.Beard = -1;
				this.FaceTexture = -1;
				this.MouthTexture = -1;
				this.Tattoo = -1;
				this.SoundPreset = -1;
				this.EyebrowTexture = -1;
			}

			// Token: 0x04000709 RID: 1801
			public int Hair;

			// Token: 0x0400070A RID: 1802
			public int Beard;

			// Token: 0x0400070B RID: 1803
			public int FaceTexture;

			// Token: 0x0400070C RID: 1804
			public int MouthTexture;

			// Token: 0x0400070D RID: 1805
			public int Tattoo;

			// Token: 0x0400070E RID: 1806
			public int SoundPreset;

			// Token: 0x0400070F RID: 1807
			public int EyebrowTexture;
		}
	}
}
