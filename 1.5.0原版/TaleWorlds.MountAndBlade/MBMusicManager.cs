using System;
using System.Collections.Generic;
using System.Threading;
using psai.net;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.ModuleManager;
using TaleWorlds.ObjectSystem;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020001D7 RID: 471
	public class MBMusicManager
	{
		// Token: 0x170005C0 RID: 1472
		// (get) Token: 0x06001C29 RID: 7209 RVA: 0x000615C4 File Offset: 0x0005F7C4
		// (set) Token: 0x06001C2A RID: 7210 RVA: 0x000615CB File Offset: 0x0005F7CB
		public static MBMusicManager Current { get; private set; }

		// Token: 0x170005C1 RID: 1473
		// (get) Token: 0x06001C2B RID: 7211 RVA: 0x000615D3 File Offset: 0x0005F7D3
		// (set) Token: 0x06001C2C RID: 7212 RVA: 0x000615DB File Offset: 0x0005F7DB
		public MusicMode CurrentMode { get; private set; }

		// Token: 0x06001C2D RID: 7213 RVA: 0x000615E4 File Offset: 0x0005F7E4
		private MBMusicManager()
		{
			if (!NativeConfig.DisableSound)
			{
				List<string> list = new List<string>();
				foreach (MbObjectXmlInformation mbObjectXmlInformation in XmlResource.MbprojXmls)
				{
					if (mbObjectXmlInformation.Id == "soln_soundtrack")
					{
						string moduleName = mbObjectXmlInformation.ModuleName;
						list.Add(moduleName);
					}
				}
				this._soundtrackLoadResult = PsaiCore.Instance.LoadSoundtrackFromProjectFile(list);
			}
		}

		// Token: 0x06001C2E RID: 7214 RVA: 0x00061684 File Offset: 0x0005F884
		public static bool IsCreationCompleted()
		{
			return MBMusicManager._creationCompleted;
		}

		// Token: 0x06001C2F RID: 7215 RVA: 0x0006168B File Offset: 0x0005F88B
		private static void ProcessCreation(object callback)
		{
			MBMusicManager.Current = new MBMusicManager();
			MusicParameters.LoadFromXml();
			MBMusicManager._creationCompleted = true;
		}

		// Token: 0x06001C30 RID: 7216 RVA: 0x000616A2 File Offset: 0x0005F8A2
		public static void Create()
		{
			ThreadPool.QueueUserWorkItem(new WaitCallback(MBMusicManager.ProcessCreation));
		}

		// Token: 0x06001C31 RID: 7217 RVA: 0x000616B8 File Offset: 0x0005F8B8
		public static void Initialize()
		{
			if (!MBMusicManager._initialized)
			{
				MBMusicManager.Current._battleMode = new MBMusicManager.BattleMusicMode();
				MBMusicManager.Current._campaignMode = new MBMusicManager.CampaignMusicMode();
				MBMusicManager.Current.CurrentMode = MusicMode.Paused;
				MBMusicManager.Current._menuModeActivationTimer = 0.5f;
				MBMusicManager._initialized = true;
				if (MBMusicManager.Current._soundtrackLoadResult != PsaiResult.OK)
				{
					MBDebug.ShowMessageBox("Music files could not be loaded. The game will run without music. Please verify your game files.", "Warning", 3U);
				}
				Debug.Print("MusicManager Initialize completed.", 0, Debug.DebugColor.Green, 281474976710656UL);
			}
		}

		// Token: 0x06001C32 RID: 7218 RVA: 0x0006173D File Offset: 0x0005F93D
		public void OnCampaignMusicHandlerInit(IMusicHandler campaignMusicHandler)
		{
			this._campaignMusicHandler = campaignMusicHandler;
			this._activeMusicHandler = this._campaignMusicHandler;
		}

		// Token: 0x06001C33 RID: 7219 RVA: 0x00061752 File Offset: 0x0005F952
		public void OnCampaignMusicHandlerFinalize()
		{
			this._campaignMusicHandler = null;
			this.CheckActiveHandler();
		}

		// Token: 0x06001C34 RID: 7220 RVA: 0x00061761 File Offset: 0x0005F961
		public void OnBattleMusicHandlerInit(IMusicHandler battleMusicHandler)
		{
			this._battleMusicHandler = battleMusicHandler;
			this._activeMusicHandler = this._battleMusicHandler;
		}

		// Token: 0x06001C35 RID: 7221 RVA: 0x00061776 File Offset: 0x0005F976
		public void OnBattleMusicHandlerFinalize()
		{
			this._battleMusicHandler = null;
			this.CheckActiveHandler();
		}

		// Token: 0x06001C36 RID: 7222 RVA: 0x00061785 File Offset: 0x0005F985
		public void OnSilencedMusicHandlerInit(IMusicHandler silencedMusicHandler)
		{
			this._silencedMusicHandler = silencedMusicHandler;
			this._activeMusicHandler = this._silencedMusicHandler;
		}

		// Token: 0x06001C37 RID: 7223 RVA: 0x0006179A File Offset: 0x0005F99A
		public void OnSilencedMusicHandlerFinalize()
		{
			this._silencedMusicHandler = null;
			this.CheckActiveHandler();
		}

		// Token: 0x06001C38 RID: 7224 RVA: 0x000617A9 File Offset: 0x0005F9A9
		private void CheckActiveHandler()
		{
			IMusicHandler activeMusicHandler;
			if ((activeMusicHandler = this._battleMusicHandler) == null)
			{
				activeMusicHandler = (this._silencedMusicHandler ?? this._campaignMusicHandler);
			}
			this._activeMusicHandler = activeMusicHandler;
		}

		// Token: 0x06001C39 RID: 7225 RVA: 0x000617CC File Offset: 0x0005F9CC
		private void ActivateMenuMode()
		{
			if (!this._systemPaused)
			{
				this.CurrentMode = MusicMode.Menu;
				MusicTheme menuThemeId = ModuleHelper.IsModuleActive("NavalDLC") ? MusicTheme.NavalMainTheme : MusicTheme.MainTheme;
				PsaiCore.Instance.MenuModeEnter((int)menuThemeId, 0.5f);
			}
		}

		// Token: 0x06001C3A RID: 7226 RVA: 0x0006180E File Offset: 0x0005FA0E
		private void DeactivateMenuMode()
		{
			PsaiCore.Instance.MenuModeLeave();
			this.CurrentMode = MusicMode.Paused;
		}

		// Token: 0x06001C3B RID: 7227 RVA: 0x00061822 File Offset: 0x0005FA22
		public void ActivateBattleMode()
		{
			if (!this._systemPaused)
			{
				this.CurrentMode = MusicMode.Battle;
			}
		}

		// Token: 0x06001C3C RID: 7228 RVA: 0x00061833 File Offset: 0x0005FA33
		public void DeactivateBattleMode()
		{
			PsaiCore.Instance.StopMusic(true, 3f);
			this.CurrentMode = MusicMode.Paused;
		}

		// Token: 0x06001C3D RID: 7229 RVA: 0x0006184D File Offset: 0x0005FA4D
		public void ActivateCampaignMode()
		{
			if (!this._systemPaused)
			{
				this.CurrentMode = MusicMode.Campaign;
			}
		}

		// Token: 0x06001C3E RID: 7230 RVA: 0x0006185E File Offset: 0x0005FA5E
		public void DeactivateCampaignMode()
		{
			PsaiCore.Instance.StopMusic(true, 3f);
			this.CurrentMode = MusicMode.Paused;
		}

		// Token: 0x06001C3F RID: 7231 RVA: 0x00061878 File Offset: 0x0005FA78
		public void DeactivateCurrentMode()
		{
			switch (this.CurrentMode)
			{
			case MusicMode.Menu:
				break;
			case MusicMode.Campaign:
				this.DeactivateCampaignMode();
				return;
			case MusicMode.Battle:
				this.DeactivateBattleMode();
				break;
			default:
				return;
			}
		}

		// Token: 0x06001C40 RID: 7232 RVA: 0x000618AE File Offset: 0x0005FAAE
		private bool CheckMenuModeActivationTimer()
		{
			return this._menuModeActivationTimer <= 0f;
		}

		// Token: 0x06001C41 RID: 7233 RVA: 0x000618C0 File Offset: 0x0005FAC0
		public void UnpauseMusicManagerSystem()
		{
			if (this._systemPaused)
			{
				this._systemPaused = false;
				this._menuModeActivationTimer = 1f;
			}
		}

		// Token: 0x06001C42 RID: 7234 RVA: 0x000618DC File Offset: 0x0005FADC
		public void PauseMusicManagerSystem()
		{
			if (!this._systemPaused)
			{
				if (this.CurrentMode == MusicMode.Menu)
				{
					this.DeactivateMenuMode();
				}
				this._systemPaused = true;
			}
		}

		// Token: 0x06001C43 RID: 7235 RVA: 0x000618FC File Offset: 0x0005FAFC
		public void StartTheme(MusicTheme theme, float startIntensity, bool queueEndSegment = false)
		{
			PsaiCore.Instance.TriggerMusicTheme((int)theme, startIntensity);
			if (queueEndSegment)
			{
				PsaiCore.Instance.StopMusic(false, 3f);
			}
		}

		// Token: 0x06001C44 RID: 7236 RVA: 0x0006191F File Offset: 0x0005FB1F
		public void StartThemeWithConstantIntensity(MusicTheme theme, bool queueEndSegment = false)
		{
			PsaiCore.Instance.HoldCurrentIntensity(true);
			this.StartTheme(theme, 0f, queueEndSegment);
		}

		// Token: 0x06001C45 RID: 7237 RVA: 0x0006193A File Offset: 0x0005FB3A
		public void ForceStopThemeWithFadeOut()
		{
			PsaiCore.Instance.StopMusic(true, 3f);
		}

		// Token: 0x06001C46 RID: 7238 RVA: 0x0006194D File Offset: 0x0005FB4D
		public void ChangeCurrentThemeIntensity(float deltaIntensity)
		{
			PsaiCore.Instance.AddToCurrentIntensity(deltaIntensity);
		}

		// Token: 0x06001C47 RID: 7239 RVA: 0x0006195C File Offset: 0x0005FB5C
		public void Update(float dt)
		{
			if (Utilities.EngineFrameNo == this._latestFrameUpdatedNo)
			{
				return;
			}
			this._latestFrameUpdatedNo = Utilities.EngineFrameNo;
			if (this._menuModeActivationTimer > 0f)
			{
				this._menuModeActivationTimer -= dt;
			}
			if (!this._systemPaused)
			{
				if (GameStateManager.Current != null && GameStateManager.Current.ActiveState != null)
				{
					GameState activeState = GameStateManager.Current.ActiveState;
					MusicMode currentMode = this.CurrentMode;
					if (currentMode != MusicMode.Paused)
					{
						if (currentMode == MusicMode.Menu)
						{
							if (!activeState.IsMusicMenuState)
							{
								this.DeactivateMenuMode();
							}
						}
					}
					else if (activeState.IsMusicMenuState && this.CheckMenuModeActivationTimer())
					{
						this.ActivateMenuMode();
					}
				}
				if (this._activeMusicHandler != null)
				{
					this._activeMusicHandler.OnUpdated(dt);
				}
			}
			PsaiCore.Instance.Update();
		}

		// Token: 0x06001C48 RID: 7240 RVA: 0x00061A18 File Offset: 0x0005FC18
		public MusicTheme GetSiegeTheme(BasicCultureObject culture)
		{
			return this._battleMode.GetSiegeTheme(culture);
		}

		// Token: 0x06001C49 RID: 7241 RVA: 0x00061A26 File Offset: 0x0005FC26
		public MusicTheme GetBattleTheme(BasicCultureObject culture, int battleSize, out bool isPaganBattle)
		{
			return this._battleMode.GetBattleTheme(culture, battleSize, out isPaganBattle);
		}

		// Token: 0x06001C4A RID: 7242 RVA: 0x00061A36 File Offset: 0x0005FC36
		public MusicTheme GetBattleEndTheme(BasicCultureObject culture, bool isVictory)
		{
			return this._battleMode.GetBattleEndTheme(culture, isVictory);
		}

		// Token: 0x06001C4B RID: 7243 RVA: 0x00061A45 File Offset: 0x0005FC45
		public MusicTheme GetBattleTurnsOneSideTheme(BasicCultureObject culture, bool isPositive, bool isPaganBattle)
		{
			if (isPaganBattle)
			{
				if (!isPositive)
				{
					return MusicTheme.PaganTurnsNegative;
				}
				return MusicTheme.PaganTurnsPositive;
			}
			else
			{
				if (!isPositive)
				{
					return MusicTheme.BattleTurnsNegative;
				}
				return MusicTheme.BattleTurnsPositive;
			}
		}

		// Token: 0x06001C4C RID: 7244 RVA: 0x00061A5C File Offset: 0x0005FC5C
		public MusicTheme GetCampaignMusicTheme(BasicCultureObject culture, bool isDark, bool isWarMode, bool isAtSea)
		{
			MusicTheme musicTheme = MusicTheme.None;
			if (!isDark && isWarMode)
			{
				musicTheme = this._campaignMode.GetCampaignDramaticThemeWithCulture(culture);
			}
			if (isAtSea)
			{
				musicTheme = this._campaignMode.GetSeaCampignMusic(culture);
			}
			if (musicTheme != MusicTheme.None)
			{
				return musicTheme;
			}
			return this._campaignMode.GetCampaignTheme(culture, isDark);
		}

		// Token: 0x04000971 RID: 2417
		private const string CultureEmpire = "empire";

		// Token: 0x04000972 RID: 2418
		private const string CultureSturgia = "sturgia";

		// Token: 0x04000973 RID: 2419
		private const string CultureAserai = "aserai";

		// Token: 0x04000974 RID: 2420
		private const string CultureVlandia = "vlandia";

		// Token: 0x04000975 RID: 2421
		private const string CultureBattania = "battania";

		// Token: 0x04000976 RID: 2422
		private const string CultureKhuzait = "khuzait";

		// Token: 0x04000977 RID: 2423
		private const string CultureNord = "nord";

		// Token: 0x04000978 RID: 2424
		private const float DefaultFadeOutDurationInSeconds = 3f;

		// Token: 0x04000979 RID: 2425
		private const float MenuModeActivationTimerInSeconds = 0.5f;

		// Token: 0x0400097C RID: 2428
		private MBMusicManager.BattleMusicMode _battleMode;

		// Token: 0x0400097D RID: 2429
		private MBMusicManager.CampaignMusicMode _campaignMode;

		// Token: 0x0400097E RID: 2430
		private IMusicHandler _campaignMusicHandler;

		// Token: 0x0400097F RID: 2431
		private IMusicHandler _battleMusicHandler;

		// Token: 0x04000980 RID: 2432
		private IMusicHandler _silencedMusicHandler;

		// Token: 0x04000981 RID: 2433
		private IMusicHandler _activeMusicHandler;

		// Token: 0x04000982 RID: 2434
		private static bool _initialized;

		// Token: 0x04000983 RID: 2435
		private static bool _creationCompleted;

		// Token: 0x04000984 RID: 2436
		private float _menuModeActivationTimer;

		// Token: 0x04000985 RID: 2437
		private bool _systemPaused;

		// Token: 0x04000986 RID: 2438
		private int _latestFrameUpdatedNo = -1;

		// Token: 0x04000987 RID: 2439
		private PsaiResult _soundtrackLoadResult = PsaiResult.OK;

		// Token: 0x02000510 RID: 1296
		private class CampaignMusicMode
		{
			// Token: 0x06003C3C RID: 15420 RVA: 0x000F1962 File Offset: 0x000EFB62
			public CampaignMusicMode()
			{
				this._factionSpecificCampaignThemeSelectionFactor = 0.35f;
				this._factionSpecificCampaignDramaticThemeSelectionFactor = 0.35f;
			}

			// Token: 0x06003C3D RID: 15421 RVA: 0x000F1980 File Offset: 0x000EFB80
			public MusicTheme GetCampaignTheme(BasicCultureObject culture, bool isDark)
			{
				if (isDark)
				{
					return MusicTheme.CampaignDark;
				}
				MusicTheme campaignThemeWithCulture = this.GetCampaignThemeWithCulture(culture);
				MusicTheme result;
				if (campaignThemeWithCulture == MusicTheme.None)
				{
					result = MusicTheme.CampaignStandard;
					this._factionSpecificCampaignThemeSelectionFactor += 0.1f;
					MBMath.ClampUnit(ref this._factionSpecificCampaignThemeSelectionFactor);
				}
				else
				{
					result = campaignThemeWithCulture;
					this._factionSpecificCampaignThemeSelectionFactor -= 0.1f;
					MBMath.ClampUnit(ref this._factionSpecificCampaignThemeSelectionFactor);
				}
				return result;
			}

			// Token: 0x06003C3E RID: 15422 RVA: 0x000F19E0 File Offset: 0x000EFBE0
			private MusicTheme GetCampaignThemeWithCulture(BasicCultureObject culture)
			{
				if (MBRandom.NondeterministicRandomFloat <= this._factionSpecificCampaignThemeSelectionFactor)
				{
					this._factionSpecificCampaignThemeSelectionFactor -= 0.1f;
					MBMath.ClampUnit(ref this._factionSpecificCampaignThemeSelectionFactor);
					if (culture.StringId == "empire")
					{
						if (MBRandom.NondeterministicRandomFloat >= 0.5f)
						{
							return MusicTheme.EmpireCampaignB;
						}
						return MusicTheme.EmpireCampaignA;
					}
					else
					{
						if (culture.StringId == "sturgia")
						{
							return MusicTheme.SturgiaCampaignA;
						}
						if (culture.StringId == "aserai")
						{
							return MusicTheme.AseraiCampaignA;
						}
						if (culture.StringId == "vlandia")
						{
							return MusicTheme.VlandiaCampaignA;
						}
						if (culture.StringId == "khuzait")
						{
							return MusicTheme.KhuzaitCampaignA;
						}
						if (culture.StringId == "battania")
						{
							return MusicTheme.BattaniaCampaignA;
						}
						if (culture.StringId == "nord")
						{
							return MusicTheme.NordCampaign;
						}
					}
				}
				return MusicTheme.None;
			}

			// Token: 0x06003C3F RID: 15423 RVA: 0x000F1AC0 File Offset: 0x000EFCC0
			public MusicTheme GetCampaignDramaticThemeWithCulture(BasicCultureObject culture)
			{
				if (MBRandom.NondeterministicRandomFloat <= this._factionSpecificCampaignDramaticThemeSelectionFactor)
				{
					this._factionSpecificCampaignDramaticThemeSelectionFactor -= 0.1f;
					MBMath.ClampUnit(ref this._factionSpecificCampaignDramaticThemeSelectionFactor);
					if (culture.StringId == "empire")
					{
						return MusicTheme.EmpireCampaignDramatic;
					}
					if (culture.StringId == "sturgia")
					{
						return MusicTheme.SturgiaCampaignDramatic;
					}
					if (culture.StringId == "aserai")
					{
						return MusicTheme.AseraiCampaignDramatic;
					}
					if (culture.StringId == "vlandia")
					{
						return MusicTheme.VlandiaCampaignDramatic;
					}
					if (culture.StringId == "khuzait")
					{
						return MusicTheme.KhuzaitCampaignDramatic;
					}
					if (culture.StringId == "battania")
					{
						return MusicTheme.BattaniaCampaignDramatic;
					}
					if (culture.StringId == "nord")
					{
						return MusicTheme.NordCampaign;
					}
				}
				this._factionSpecificCampaignDramaticThemeSelectionFactor += 0.1f;
				MBMath.ClampUnit(ref this._factionSpecificCampaignDramaticThemeSelectionFactor);
				return MusicTheme.None;
			}

			// Token: 0x06003C40 RID: 15424 RVA: 0x000F1BB0 File Offset: 0x000EFDB0
			public MusicTheme GetSeaCampignMusic(BasicCultureObject culture)
			{
				if (culture.StringId == "sturgia" || culture.StringId == "battania" || culture.StringId == "nord")
				{
					return MusicTheme.SeaCampaignNorthern;
				}
				if (culture.StringId == "aserai" || culture.StringId == "vlandia" || culture.StringId == "khuzait" || culture.StringId == "empire")
				{
					return MusicTheme.SeaCampaignSouthern;
				}
				return MusicTheme.None;
			}

			// Token: 0x04001D17 RID: 7447
			private const float DefaultSelectionFactorForFactionSpecificCampaignTheme = 0.35f;

			// Token: 0x04001D18 RID: 7448
			private const float SelectionFactorDecayAmountForFactionSpecificCampaignTheme = 0.1f;

			// Token: 0x04001D19 RID: 7449
			private const float SelectionFactorGrowthAmountForFactionSpecificCampaignTheme = 0.1f;

			// Token: 0x04001D1A RID: 7450
			private float _factionSpecificCampaignThemeSelectionFactor;

			// Token: 0x04001D1B RID: 7451
			private float _factionSpecificCampaignDramaticThemeSelectionFactor;
		}

		// Token: 0x02000511 RID: 1297
		private class BattleMusicMode
		{
			// Token: 0x06003C41 RID: 15425 RVA: 0x000F1C48 File Offset: 0x000EFE48
			public BattleMusicMode()
			{
				this._factionSpecificBattleThemeSelectionFactor = 0.35f;
				this._factionSpecificSiegeThemeSelectionFactor = 0.35f;
			}

			// Token: 0x06003C42 RID: 15426 RVA: 0x000F1C68 File Offset: 0x000EFE68
			private MusicTheme GetBattleThemeWithCulture(BasicCultureObject culture, out bool isPaganBattle)
			{
				isPaganBattle = false;
				MusicTheme result = MusicTheme.None;
				if (MBRandom.NondeterministicRandomFloat <= this._factionSpecificBattleThemeSelectionFactor)
				{
					this._factionSpecificBattleThemeSelectionFactor -= 0.1f;
					MBMath.ClampUnit(ref this._factionSpecificBattleThemeSelectionFactor);
					if (culture.StringId == "sturgia" || culture.StringId == "aserai" || culture.StringId == "khuzait" || culture.StringId == "battania")
					{
						isPaganBattle = true;
						result = ((MBRandom.NondeterministicRandomFloat < 0.5f) ? MusicTheme.BattlePaganA : MusicTheme.BattlePaganB);
					}
					else if (culture.StringId == "nord")
					{
						result = MusicTheme.BattleNord;
					}
					else
					{
						result = ((MBRandom.NondeterministicRandomFloat < 0.5f) ? MusicTheme.CombatA : MusicTheme.CombatB);
					}
				}
				return result;
			}

			// Token: 0x06003C43 RID: 15427 RVA: 0x000F1D34 File Offset: 0x000EFF34
			private MusicTheme GetSiegeThemeWithCulture(BasicCultureObject culture)
			{
				MusicTheme result = MusicTheme.None;
				if (MBRandom.NondeterministicRandomFloat <= this._factionSpecificSiegeThemeSelectionFactor)
				{
					this._factionSpecificSiegeThemeSelectionFactor -= 0.1f;
					MBMath.ClampUnit(ref this._factionSpecificSiegeThemeSelectionFactor);
					if (culture.StringId == "sturgia" || culture.StringId == "aserai" || culture.StringId == "khuzait" || culture.StringId == "battania")
					{
						result = MusicTheme.PaganSiege;
					}
				}
				return result;
			}

			// Token: 0x06003C44 RID: 15428 RVA: 0x000F1DBC File Offset: 0x000EFFBC
			private MusicTheme GetVictoryThemeForCulture(BasicCultureObject culture)
			{
				if (MBRandom.NondeterministicRandomFloat <= 0.65f)
				{
					if (culture.StringId == "empire")
					{
						return MusicTheme.EmpireVictory;
					}
					if (culture.StringId == "sturgia")
					{
						return MusicTheme.SturgiaVictory;
					}
					if (culture.StringId == "nord")
					{
						return MusicTheme.NordVictory;
					}
					if (culture.StringId == "aserai")
					{
						return MusicTheme.AseraiVictory;
					}
					if (culture.StringId == "vlandia")
					{
						return MusicTheme.VlandiaVictory;
					}
					if (culture.StringId == "khuzait")
					{
						return MusicTheme.KhuzaitVictory;
					}
					if (culture.StringId == "battania")
					{
						return MusicTheme.BattaniaVictory;
					}
				}
				return MusicTheme.None;
			}

			// Token: 0x06003C45 RID: 15429 RVA: 0x000F1E70 File Offset: 0x000F0070
			public MusicTheme GetBattleTheme(BasicCultureObject culture, int battleSize, out bool isPaganBattle)
			{
				MusicTheme battleThemeWithCulture = this.GetBattleThemeWithCulture(culture, out isPaganBattle);
				MusicTheme result;
				if (battleThemeWithCulture == MusicTheme.None)
				{
					result = (((float)battleSize < (float)MusicParameters.SmallBattleTreshold - (float)MusicParameters.SmallBattleTreshold * 0.2f * MBRandom.NondeterministicRandomFloat) ? MusicTheme.BattleSmall : MusicTheme.BattleMedium);
					this._factionSpecificBattleThemeSelectionFactor += 0.1f;
					MBMath.ClampUnit(ref this._factionSpecificBattleThemeSelectionFactor);
				}
				else
				{
					result = battleThemeWithCulture;
					this._factionSpecificBattleThemeSelectionFactor -= 0.1f;
					MBMath.ClampUnit(ref this._factionSpecificBattleThemeSelectionFactor);
				}
				return result;
			}

			// Token: 0x06003C46 RID: 15430 RVA: 0x000F1EF0 File Offset: 0x000F00F0
			public MusicTheme GetSiegeTheme(BasicCultureObject culture)
			{
				MusicTheme siegeThemeWithCulture = this.GetSiegeThemeWithCulture(culture);
				MusicTheme result;
				if (siegeThemeWithCulture == MusicTheme.None)
				{
					result = MusicTheme.BattleSiege;
					this._factionSpecificSiegeThemeSelectionFactor += 0.1f;
					MBMath.ClampUnit(ref this._factionSpecificSiegeThemeSelectionFactor);
				}
				else
				{
					result = siegeThemeWithCulture;
					this._factionSpecificSiegeThemeSelectionFactor -= 0.1f;
					MBMath.ClampUnit(ref this._factionSpecificSiegeThemeSelectionFactor);
				}
				return result;
			}

			// Token: 0x06003C47 RID: 15431 RVA: 0x000F1F4C File Offset: 0x000F014C
			public MusicTheme GetBattleEndTheme(BasicCultureObject culture, bool isVictorious)
			{
				MusicTheme result;
				if (isVictorious)
				{
					MusicTheme victoryThemeForCulture = this.GetVictoryThemeForCulture(culture);
					if (victoryThemeForCulture == MusicTheme.None)
					{
						result = MusicTheme.BattleVictory;
					}
					else
					{
						result = victoryThemeForCulture;
					}
				}
				else
				{
					result = MusicTheme.BattleDefeat;
				}
				return result;
			}

			// Token: 0x04001D1C RID: 7452
			private const float DefaultSelectionFactorForFactionSpecificBattleTheme = 0.35f;

			// Token: 0x04001D1D RID: 7453
			private const float SelectionFactorDecayAmountForFactionSpecificBattleTheme = 0.1f;

			// Token: 0x04001D1E RID: 7454
			private const float SelectionFactorGrowthAmountForFactionSpecificBattleTheme = 0.1f;

			// Token: 0x04001D1F RID: 7455
			private const float DefaultSelectionFactorForFactionSpecificVictoryTheme = 0.65f;

			// Token: 0x04001D20 RID: 7456
			private float _factionSpecificBattleThemeSelectionFactor;

			// Token: 0x04001D21 RID: 7457
			private float _factionSpecificSiegeThemeSelectionFactor;
		}
	}
}
