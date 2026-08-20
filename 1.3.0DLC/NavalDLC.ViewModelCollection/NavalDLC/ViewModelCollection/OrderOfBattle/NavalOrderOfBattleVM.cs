using System;
using System.Collections.Generic;
using System.Linq;
using NavalDLC.CampaignBehaviors;
using NavalDLC.Missions.Deployment;
using NavalDLC.Missions.MissionLogics;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.ViewModelCollection.Input;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.ViewModelCollection.Order;
using TaleWorlds.MountAndBlade.ViewModelCollection.OrderOfBattle;

namespace NavalDLC.ViewModelCollection.OrderOfBattle
{
	// Token: 0x0200002A RID: 42
	public class NavalOrderOfBattleVM : ViewModel
	{
		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x06000391 RID: 913 RVA: 0x00011765 File Offset: 0x0000F965
		public MBReadOnlyList<NavalOrderOfBattleFormationItemVM> AllFormations
		{
			get
			{
				return this._allFormations;
			}
		}

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x06000392 RID: 914 RVA: 0x0001176D File Offset: 0x0000F96D
		// (set) Token: 0x06000393 RID: 915 RVA: 0x00011775 File Offset: 0x0000F975
		public List<MissionOrderVM.FormationConfiguration> CurrentFilterConfiguration { get; private set; }

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x06000394 RID: 916 RVA: 0x0001177E File Offset: 0x0000F97E
		// (set) Token: 0x06000395 RID: 917 RVA: 0x00011786 File Offset: 0x0000F986
		public List<MissionOrderVM.ClassConfiguration> CurrentClassConfiguration { get; private set; }

		// Token: 0x06000396 RID: 918 RVA: 0x00011790 File Offset: 0x0000F990
		public NavalOrderOfBattleVM(Mission mission, Action<NavalOrderOfBattleFormationItemVM> onFormationSelected, Action clearFormationSelection, Action onAutoDeploy, Action onBeginMission)
		{
			this._mission = mission;
			this._onFormationSelected = onFormationSelected;
			this._clearFormationSelection = clearFormationSelection;
			this._onAutoDeploy = onAutoDeploy;
			this._onBeginMission = onBeginMission;
			this._allFormations = new MBList<NavalOrderOfBattleFormationItemVM>();
			this.LeftFormations = new MBBindingList<NavalOrderOfBattleFormationItemVM>();
			this.RightFormations = new MBBindingList<NavalOrderOfBattleFormationItemVM>();
			this._allHeroes = new List<NavalOrderOfBattleHeroItemVM>();
			this._allShips = new List<NavalOrderOfBattleShipItemVM>();
			this.UnassignedHeroes = new MBBindingList<NavalOrderOfBattleHeroItemVM>();
			this.UnassignedShips = new MBBindingList<NavalOrderOfBattleShipItemVM>();
			this.RefreshValues();
		}

		// Token: 0x06000397 RID: 919 RVA: 0x00011860 File Offset: 0x0000FA60
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.BeginMissionText = new TextObject("{=SYYOSOoa}Ready", null).ToString();
			this.AutoDeployText = GameTexts.FindText("str_auto_deploy", null).ToString();
			this._allHeroes.ForEach(delegate(NavalOrderOfBattleHeroItemVM h)
			{
				h.RefreshValues();
			});
			this._allShips.ForEach(delegate(NavalOrderOfBattleShipItemVM s)
			{
				s.RefreshValues();
			});
			this.LeftFormations.ApplyActionOnAllItems(delegate(NavalOrderOfBattleFormationItemVM f)
			{
				f.RefreshValues();
			});
			this.RightFormations.ApplyActionOnAllItems(delegate(NavalOrderOfBattleFormationItemVM f)
			{
				f.RefreshValues();
			});
		}

		// Token: 0x06000398 RID: 920 RVA: 0x00011948 File Offset: 0x0000FB48
		public override void OnFinalize()
		{
			base.OnFinalize();
			if (this.IsEnabled)
			{
				this.SaveConfiguration();
			}
			if (this._navalDeploymentController != null)
			{
				this._navalDeploymentController.PlayerShipsUpdated -= this.OnPlayerShipsUpdated;
				this._navalDeploymentController = null;
			}
			if (this._orderController != null)
			{
				this._orderController.OnSelectedFormationsChanged -= this.OnSelectedFormationsChanged;
				this._orderController = null;
			}
			NavalOrderOfBattleFormationItemVM.OnAcceptCaptain = (Action<NavalOrderOfBattleFormationItemVM>)Delegate.Remove(NavalOrderOfBattleFormationItemVM.OnAcceptCaptain, new Action<NavalOrderOfBattleFormationItemVM>(this.OnFormationAcceptCaptain));
			NavalOrderOfBattleFormationItemVM.OnAcceptShip = (Action<NavalOrderOfBattleFormationItemVM>)Delegate.Remove(NavalOrderOfBattleFormationItemVM.OnAcceptShip, new Action<NavalOrderOfBattleFormationItemVM>(this.OnFormationAcceptShip));
			NavalOrderOfBattleFormationItemVM.GetTotalTroopCountWithFilter = (Func<DeploymentFormationClass, FormationFilterType, int>)Delegate.Remove(NavalOrderOfBattleFormationItemVM.GetTotalTroopCountWithFilter, new Func<DeploymentFormationClass, FormationFilterType, int>(this.GetTroopCountWithFilter));
			this.IsEnabled = false;
			InputKeyItemVM doneInputKey = this.DoneInputKey;
			if (doneInputKey != null)
			{
				doneInputKey.OnFinalize();
			}
			this.DoneInputKey = null;
			InputKeyItemVM resetInputKey = this.ResetInputKey;
			if (resetInputKey != null)
			{
				resetInputKey.OnFinalize();
			}
			this.ResetInputKey = null;
			this.LeftFormations.ApplyActionOnAllItems(delegate(NavalOrderOfBattleFormationItemVM f)
			{
				f.OnFinalize();
			});
			this.LeftFormations.Clear();
			this.RightFormations.ApplyActionOnAllItems(delegate(NavalOrderOfBattleFormationItemVM f)
			{
				f.OnFinalize();
			});
			this.RightFormations.Clear();
			this._allFormations.Clear();
			this._allHeroes.ForEach(delegate(NavalOrderOfBattleHeroItemVM h)
			{
				h.OnFinalize();
			});
			this._allShips.ForEach(delegate(NavalOrderOfBattleShipItemVM s)
			{
				s.OnFinalize();
			});
			this._allHeroes.Clear();
			this._allShips.Clear();
			this.UnassignedHeroes.Clear();
			this.UnassignedShips.Clear();
		}

		// Token: 0x06000399 RID: 921 RVA: 0x00011B44 File Offset: 0x0000FD44
		public void Initialize()
		{
			this._navalShipsLogic = this._mission.GetMissionBehavior<NavalShipsLogic>();
			this._navalDeploymentController = this._mission.GetMissionBehavior<NavalDeploymentMissionController>();
			this._assignPlayerRoleInTeamMissioncontroller = this._mission.GetMissionBehavior<AssignPlayerRoleInTeamMissionController>();
			this._navalDeploymentController.PlayerShipsUpdated += this.OnPlayerShipsUpdated;
			this._orderController = this._mission.PlayerTeam.PlayerOrderController;
			this._orderController.OnSelectedFormationsChanged += this.OnSelectedFormationsChanged;
			NavalOrderOfBattleFormationItemVM.OnAcceptCaptain = (Action<NavalOrderOfBattleFormationItemVM>)Delegate.Combine(NavalOrderOfBattleFormationItemVM.OnAcceptCaptain, new Action<NavalOrderOfBattleFormationItemVM>(this.OnFormationAcceptCaptain));
			NavalOrderOfBattleFormationItemVM.OnAcceptShip = (Action<NavalOrderOfBattleFormationItemVM>)Delegate.Combine(NavalOrderOfBattleFormationItemVM.OnAcceptShip, new Action<NavalOrderOfBattleFormationItemVM>(this.OnFormationAcceptShip));
			NavalOrderOfBattleFormationItemVM.GetTotalTroopCountWithFilter = (Func<DeploymentFormationClass, FormationFilterType, int>)Delegate.Combine(NavalOrderOfBattleFormationItemVM.GetTotalTroopCountWithFilter, new Func<DeploymentFormationClass, FormationFilterType, int>(this.GetTroopCountWithFilter));
			this.IsPlayerGeneral = this._mission.PlayerTeam.IsPlayerGeneral;
			this.CurrentFilterConfiguration = new List<MissionOrderVM.FormationConfiguration>();
			this.CurrentClassConfiguration = new List<MissionOrderVM.ClassConfiguration>();
			this.RefreshAll();
			Campaign campaign = Campaign.Current;
			this._navalOrderOfBattleCampaignBehavior = ((campaign != null) ? campaign.GetCampaignBehavior<NavalOrderOfBattleCampaignBehavior>() : null);
			this.LoadConfigurationShips();
			if (this.IsAssignmentDirty)
			{
				this._finalizeInitializationOnNextUpdate = true;
			}
			else
			{
				this.FinalizeInitialization();
			}
			this.IsEnabled = true;
		}

		// Token: 0x0600039A RID: 922 RVA: 0x00011C95 File Offset: 0x0000FE95
		public void ExecuteAutoDeploy()
		{
			if (this.IsAssignmentDirty)
			{
				return;
			}
			this.IsAssignmentDirty = true;
			Action onAutoDeploy = this._onAutoDeploy;
			if (onAutoDeploy == null)
			{
				return;
			}
			onAutoDeploy();
		}

		// Token: 0x0600039B RID: 923 RVA: 0x00011CB8 File Offset: 0x0000FEB8
		public void ExecuteBeginMission()
		{
			if (this.IsAssignmentDirty || !this.CanStartMission)
			{
				return;
			}
			List<MissionOrderVM.FormationConfiguration> currentFilterConfiguration = this.CurrentFilterConfiguration;
			if (currentFilterConfiguration != null)
			{
				currentFilterConfiguration.Clear();
			}
			List<MissionOrderVM.ClassConfiguration> currentClassConfiguration = this.CurrentClassConfiguration;
			if (currentClassConfiguration != null)
			{
				currentClassConfiguration.Clear();
			}
			foreach (NavalOrderOfBattleFormationItemVM navalOrderOfBattleFormationItemVM in this.AllFormations)
			{
				if (navalOrderOfBattleFormationItemVM.Formation.CountOfUnits > 0)
				{
					List<MissionOrderVM.FormationConfiguration> currentFilterConfiguration2 = this.CurrentFilterConfiguration;
					if (currentFilterConfiguration2 != null)
					{
						currentFilterConfiguration2.Add(new MissionOrderVM.FormationConfiguration(navalOrderOfBattleFormationItemVM.Formation.Index, (from f in navalOrderOfBattleFormationItemVM.FilterItems
						where f.IsActive
						select f.FilterType).ToList<FormationFilterType>()));
					}
					List<MissionOrderVM.ClassConfiguration> currentClassConfiguration2 = this.CurrentClassConfiguration;
					if (currentClassConfiguration2 != null)
					{
						currentClassConfiguration2.Add(new MissionOrderVM.ClassConfiguration(navalOrderOfBattleFormationItemVM.Formation.Index, navalOrderOfBattleFormationItemVM.SelectedClass));
					}
				}
				else
				{
					List<MissionOrderVM.FormationConfiguration> currentFilterConfiguration3 = this.CurrentFilterConfiguration;
					if (currentFilterConfiguration3 != null)
					{
						currentFilterConfiguration3.Add(new MissionOrderVM.FormationConfiguration(navalOrderOfBattleFormationItemVM.Formation.Index, new List<FormationFilterType>()));
					}
					List<MissionOrderVM.ClassConfiguration> currentClassConfiguration3 = this.CurrentClassConfiguration;
					if (currentClassConfiguration3 != null)
					{
						currentClassConfiguration3.Add(new MissionOrderVM.ClassConfiguration(navalOrderOfBattleFormationItemVM.Formation.Index, DeploymentFormationClass.Infantry));
					}
				}
			}
			Action onBeginMission = this._onBeginMission;
			if (onBeginMission != null)
			{
				onBeginMission();
			}
			MBInformationManager.HideInformations();
		}

		// Token: 0x0600039C RID: 924 RVA: 0x00011E58 File Offset: 0x00010058
		public void ExecuteClearHeroAndShipSelection()
		{
			this.SelectedHero = null;
			this.SelectedShip = null;
		}

		// Token: 0x0600039D RID: 925 RVA: 0x00011E68 File Offset: 0x00010068
		public bool OnEscape()
		{
			bool result = false;
			if (this.AllFormations.Any((NavalOrderOfBattleFormationItemVM x) => x.IsSelected))
			{
				Action clearFormationSelection = this._clearFormationSelection;
				if (clearFormationSelection != null)
				{
					clearFormationSelection();
				}
				result = true;
			}
			return result;
		}

		// Token: 0x0600039E RID: 926 RVA: 0x00011EB8 File Offset: 0x000100B8
		private void RefreshFormations()
		{
			if (this.AllFormations.Count == 0)
			{
				MBReadOnlyList<Formation> usableFormations = this._navalDeploymentController.GetUsableFormations();
				for (int i = 0; i < usableFormations.Count; i++)
				{
					NavalOrderOfBattleFormationItemVM item = new NavalOrderOfBattleFormationItemVM(usableFormations[i], new Action<NavalOrderOfBattleFormationItemVM>(this.OnFormationSelected), new Action<NavalOrderOfBattleFormationItemVM>(this.OnClassChanged), new Action<NavalOrderOfBattleFormationItemVM>(this.OnFilterUseToggled));
					if (i < usableFormations.Count / 2)
					{
						this.LeftFormations.Add(item);
					}
					else
					{
						this.RightFormations.Add(item);
					}
					this._allFormations.Add(item);
				}
			}
		}

		// Token: 0x0600039F RID: 927 RVA: 0x00011F54 File Offset: 0x00010154
		private void RefreshShips()
		{
			if (this._allShips.Count == 0)
			{
				foreach (IShipOrigin shipOrigin in this._navalDeploymentController.GetAllPlayerShips())
				{
					this._allShips.Add(new NavalOrderOfBattleShipItemVM(shipOrigin, new Action<NavalOrderOfBattleShipItemVM, bool>(this.OnShipSelected), new Func<NavalOrderOfBattleShipItemVM, NavalOrderOfBattleFormationItemVM>(this.FindFormationOfShip)));
				}
			}
			for (int i = 0; i < this._allShips.Count; i++)
			{
				NavalOrderOfBattleShipItemVM navalOrderOfBattleShipItemVM = this._allShips[i];
				ShipAssignment shipAssignment;
				bool flag = this._navalShipsLogic.FindAssignmentOfShipOrigin(navalOrderOfBattleShipItemVM.ShipOrigin, out shipAssignment);
				NavalOrderOfBattleShipItemVM navalOrderOfBattleShipItemVM2 = navalOrderOfBattleShipItemVM;
				bool isDisabled;
				if (!this.IsPlayerGeneral)
				{
					if (PartyBase.MainParty.Ships.Contains(navalOrderOfBattleShipItemVM.ShipOrigin))
					{
						if (flag)
						{
							Agent captain = shipAssignment.Formation.Captain;
							isDisabled = (captain == null || !captain.IsMainAgent);
						}
						else
						{
							isDisabled = false;
						}
					}
					else
					{
						isDisabled = true;
					}
				}
				else
				{
					isDisabled = false;
				}
				navalOrderOfBattleShipItemVM2.IsDisabled = isDisabled;
				if (flag)
				{
					navalOrderOfBattleShipItemVM.MissionShip = shipAssignment.MissionShip;
					if (this.UnassignedShips.Contains(navalOrderOfBattleShipItemVM))
					{
						this.UnassignedShips.Remove(navalOrderOfBattleShipItemVM);
					}
					for (int j = 0; j < this.AllFormations.Count; j++)
					{
						if (this.AllFormations[j].Formation == shipAssignment.Formation && this.AllFormations[j].Ship != navalOrderOfBattleShipItemVM)
						{
							this.AllFormations[j].Ship = navalOrderOfBattleShipItemVM;
						}
						else if (this.AllFormations[j].Formation != shipAssignment.Formation && this.AllFormations[j].Ship == navalOrderOfBattleShipItemVM)
						{
							this.AllFormations[j].Ship = null;
						}
					}
				}
				else
				{
					navalOrderOfBattleShipItemVM.MissionShip = null;
					for (int k = 0; k < this.AllFormations.Count; k++)
					{
						if (this.AllFormations[k].Ship == navalOrderOfBattleShipItemVM)
						{
							this.AllFormations[k].Ship = null;
						}
					}
					if (!navalOrderOfBattleShipItemVM.IsDisabled && !this.UnassignedShips.Contains(navalOrderOfBattleShipItemVM))
					{
						this.UnassignedShips.Add(navalOrderOfBattleShipItemVM);
					}
					else if (navalOrderOfBattleShipItemVM.IsDisabled && this.UnassignedShips.Contains(navalOrderOfBattleShipItemVM))
					{
						this.UnassignedShips.Remove(navalOrderOfBattleShipItemVM);
					}
				}
			}
		}

		// Token: 0x060003A0 RID: 928 RVA: 0x000121D4 File Offset: 0x000103D4
		private void RefreshHeroes()
		{
			if (this._allHeroes.Count == 0)
			{
				foreach (IAgentOriginBase agentOrigin in this._navalDeploymentController.GetAllPlayerTeamHeroes())
				{
					this._allHeroes.Add(new NavalOrderOfBattleHeroItemVM(agentOrigin, new Action<NavalOrderOfBattleHeroItemVM, bool>(this.OnHeroSelected)));
				}
			}
			for (int i = 0; i < this._allHeroes.Count; i++)
			{
				NavalOrderOfBattleHeroItemVM heroVM = this._allHeroes[i];
				NavalOrderOfBattleFormationItemVM navalOrderOfBattleFormationItemVM = this.AllFormations.FirstOrDefault(delegate(NavalOrderOfBattleFormationItemVM x)
				{
					Agent captain = x.Formation.Captain;
					return ((captain != null) ? captain.Origin : null) == heroVM.AgentOrigin;
				});
				heroVM.IsDisabled = (!this.IsPlayerGeneral && !heroVM.IsMainHero);
				if (navalOrderOfBattleFormationItemVM != null)
				{
					if (this.UnassignedHeroes.Contains(heroVM))
					{
						this.UnassignedHeroes.Remove(heroVM);
					}
					for (int j = 0; j < this.AllFormations.Count; j++)
					{
						NavalOrderOfBattleFormationItemVM navalOrderOfBattleFormationItemVM2 = this.AllFormations[j];
						if (navalOrderOfBattleFormationItemVM2 == navalOrderOfBattleFormationItemVM && navalOrderOfBattleFormationItemVM2.Captain != heroVM)
						{
							navalOrderOfBattleFormationItemVM2.Captain = heroVM;
						}
						else if (navalOrderOfBattleFormationItemVM2 != navalOrderOfBattleFormationItemVM && navalOrderOfBattleFormationItemVM2.Captain == heroVM)
						{
							navalOrderOfBattleFormationItemVM2.Captain = null;
						}
					}
				}
				else
				{
					for (int k = 0; k < this.AllFormations.Count; k++)
					{
						if (this.AllFormations[k].Captain == heroVM)
						{
							this.AllFormations[k].Captain = null;
						}
					}
					if (!heroVM.IsDisabled && !this.UnassignedHeroes.Contains(heroVM))
					{
						this.UnassignedHeroes.Add(heroVM);
					}
					else if (heroVM.IsDisabled && this.UnassignedHeroes.Contains(heroVM))
					{
						this.UnassignedHeroes.Remove(heroVM);
					}
				}
			}
		}

		// Token: 0x060003A1 RID: 929 RVA: 0x00012404 File Offset: 0x00010604
		private void RefreshFormationsDisabledAndReason()
		{
			NavalShipDeploymentLimit navalShipDeploymentLimit;
			this._navalShipsLogic.GetShipDeploymentLimit(TeamSideEnum.PlayerTeam, out navalShipDeploymentLimit);
			NavalShipDeploymentLimit navalShipDeploymentLimit2;
			int shipDeploymentLimit = this._navalShipsLogic.GetShipDeploymentLimit(TeamSideEnum.PlayerAllyTeam, out navalShipDeploymentLimit2);
			int num = this._allShips.Count((NavalOrderOfBattleShipItemVM x) => !x.IsDisabled);
			for (int i = 0; i < this.AllFormations.Count; i++)
			{
				NavalOrderOfBattleFormationItemVM navalOrderOfBattleFormationItemVM = this.AllFormations[i];
				int num2 = i + 1;
				if (navalOrderOfBattleFormationItemVM.Formation.PlayerOwner != this._mission.InitialPlayerAgent)
				{
					navalOrderOfBattleFormationItemVM.IsEnabled = false;
					navalOrderOfBattleFormationItemVM.DisabledHint = new HintViewModel(this._formationsDisabledHintGeneral, null);
				}
				else if (num2 > 8 - shipDeploymentLimit)
				{
					navalOrderOfBattleFormationItemVM.IsEnabled = false;
					navalOrderOfBattleFormationItemVM.DisabledHint = new HintViewModel(this._formationsDisabledHintAllies, null);
				}
				else if (num2 > navalShipDeploymentLimit.PartiesLimit)
				{
					navalOrderOfBattleFormationItemVM.IsEnabled = false;
					navalOrderOfBattleFormationItemVM.DisabledHint = new HintViewModel(this._formationsDisabledHintSkills, null);
				}
				else if (num2 > num)
				{
					navalOrderOfBattleFormationItemVM.IsEnabled = false;
					navalOrderOfBattleFormationItemVM.DisabledHint = new HintViewModel(this._formationsDisabledHintShips, null);
				}
				else
				{
					navalOrderOfBattleFormationItemVM.IsEnabled = true;
					navalOrderOfBattleFormationItemVM.DisabledHint = null;
				}
			}
		}

		// Token: 0x060003A2 RID: 930 RVA: 0x00012544 File Offset: 0x00010744
		private void RefreshCanStartMission()
		{
			if (!this.IsPlayerGeneral)
			{
				this.CanStartMission = true;
				this.CanStartHint = null;
			}
			if (this.AllFormations.Any((NavalOrderOfBattleFormationItemVM x) => x.IsMinimumCrewCountWarningActive))
			{
				if (this.AllFormations.Count((NavalOrderOfBattleFormationItemVM x) => x.HasShip) > 1)
				{
					this.CanStartMission = false;
					this.CanStartHint = new HintViewModel((this.AllFormations.Count((NavalOrderOfBattleFormationItemVM x) => x.IsMinimumCrewCountWarningActive) > 1) ? new TextObject("{=cabaUQjc}There are ships with too few troops!", null) : new TextObject("{=XjtHpi22}There is a ship with too few troops!", null), null);
					return;
				}
			}
			this.CanStartMission = true;
			this.CanStartHint = null;
		}

		// Token: 0x060003A3 RID: 931 RVA: 0x0001262A File Offset: 0x0001082A
		private void FinalizeInitialization()
		{
			this.LoadConfigurationAgents();
			if (!this.IsPlayerGeneral)
			{
				this._assignPlayerRoleInTeamMissioncontroller.OnPlayerChoiceFinalized();
				this.RefreshAll();
			}
		}

		// Token: 0x060003A4 RID: 932 RVA: 0x0001264C File Offset: 0x0001084C
		private void RefreshAll()
		{
			this.ExecuteClearHeroAndShipSelection();
			Action clearFormationSelection = this._clearFormationSelection;
			if (clearFormationSelection != null)
			{
				clearFormationSelection();
			}
			this.RefreshFormations();
			this.RefreshShips();
			this.RefreshHeroes();
			this.RefreshFormationsDisabledAndReason();
			this.RefreshValues();
			this.RefreshCanStartMission();
			this.IsAssignmentDirty = false;
		}

		// Token: 0x060003A5 RID: 933 RVA: 0x0001269C File Offset: 0x0001089C
		private void LoadConfigurationShips()
		{
			if (this._navalOrderOfBattleCampaignBehavior == null || !this.IsPlayerGeneral)
			{
				return;
			}
			for (int i = 0; i < this.AllFormations.Count; i++)
			{
				NavalOrderOfBattleFormationItemVM navalOrderOfBattleFormationItemVM = this.AllFormations[i];
				NavalOrderOfBattleCampaignBehavior.NavalOrderOfBattleFormationData formationInfo = this._navalOrderOfBattleCampaignBehavior.GetFormationDataAtIndex(i, MobileParty.MainParty.Army != null);
				if (formationInfo != null && navalOrderOfBattleFormationItemVM.IsEnabled)
				{
					if (formationInfo.Ship != null)
					{
						NavalOrderOfBattleShipItemVM navalOrderOfBattleShipItemVM = this._allShips.FirstOrDefault((NavalOrderOfBattleShipItemVM x) => x.ShipOrigin == formationInfo.Ship);
						if (navalOrderOfBattleShipItemVM != null && navalOrderOfBattleShipItemVM.GetCanBeUnassignedOrMoved() && navalOrderOfBattleFormationItemVM.GetCanAcceptShip())
						{
							this.AssignShipToFormation(navalOrderOfBattleShipItemVM, navalOrderOfBattleFormationItemVM, false);
						}
						else
						{
							NavalOrderOfBattleShipItemVM ship = navalOrderOfBattleFormationItemVM.Ship;
							if (ship == null || ship.GetCanBeUnassignedOrMoved())
							{
								this.AssignShipToFormation(null, navalOrderOfBattleFormationItemVM, false);
							}
						}
					}
					else
					{
						NavalOrderOfBattleShipItemVM ship2 = navalOrderOfBattleFormationItemVM.Ship;
						if (ship2 == null || ship2.GetCanBeUnassignedOrMoved())
						{
							this.AssignShipToFormation(null, navalOrderOfBattleFormationItemVM, false);
						}
					}
				}
			}
		}

		// Token: 0x060003A6 RID: 934 RVA: 0x000127A0 File Offset: 0x000109A0
		private void LoadConfigurationAgents()
		{
			if (this._navalOrderOfBattleCampaignBehavior == null || !this.IsPlayerGeneral)
			{
				return;
			}
			this._isLoadingConfigurationAgents = true;
			for (int i = 0; i < this.AllFormations.Count; i++)
			{
				NavalOrderOfBattleFormationItemVM navalOrderOfBattleFormationItemVM = this.AllFormations[i];
				NavalOrderOfBattleCampaignBehavior.NavalOrderOfBattleFormationData formationInfo = this._navalOrderOfBattleCampaignBehavior.GetFormationDataAtIndex(i, MobileParty.MainParty.Army != null);
				if (formationInfo != null && navalOrderOfBattleFormationItemVM.IsEnabled)
				{
					if (formationInfo.Captain != null)
					{
						NavalOrderOfBattleHeroItemVM navalOrderOfBattleHeroItemVM = this._allHeroes.FirstOrDefault((NavalOrderOfBattleHeroItemVM x) => x.AgentOrigin.Troop == formationInfo.Captain.CharacterObject);
						if (navalOrderOfBattleHeroItemVM != null && navalOrderOfBattleHeroItemVM.GetCanBeUnassignedOrMoved() && navalOrderOfBattleFormationItemVM.GetCanAcceptCaptain())
						{
							this.AssignCaptainToFormation(navalOrderOfBattleHeroItemVM, navalOrderOfBattleFormationItemVM);
						}
						else
						{
							NavalOrderOfBattleHeroItemVM captain = navalOrderOfBattleFormationItemVM.Captain;
							if (captain == null || captain.GetCanBeUnassignedOrMoved())
							{
								this.AssignCaptainToFormation(null, navalOrderOfBattleFormationItemVM);
							}
						}
					}
					else
					{
						NavalOrderOfBattleHeroItemVM captain2 = navalOrderOfBattleFormationItemVM.Captain;
						if (captain2 == null || captain2.GetCanBeUnassignedOrMoved())
						{
							this.AssignCaptainToFormation(null, navalOrderOfBattleFormationItemVM);
						}
					}
					if (formationInfo.FormationClass != DeploymentFormationClass.Unset && navalOrderOfBattleFormationItemVM.IsSelectable)
					{
						if (formationInfo.FormationClass == DeploymentFormationClass.Infantry)
						{
							navalOrderOfBattleFormationItemVM.ExecuteSelectInfantry();
						}
						else if (formationInfo.FormationClass == DeploymentFormationClass.Ranged)
						{
							navalOrderOfBattleFormationItemVM.ExecuteSelectRanged();
						}
						else if (formationInfo.FormationClass == DeploymentFormationClass.InfantryAndRanged)
						{
							navalOrderOfBattleFormationItemVM.ExecuteSelectInfantryAndRanged();
						}
						bool isActive;
						formationInfo.Filters.TryGetValue(FormationFilterType.Shield, out isActive);
						bool isActive2;
						formationInfo.Filters.TryGetValue(FormationFilterType.Heavy, out isActive2);
						bool isActive3;
						formationInfo.Filters.TryGetValue(FormationFilterType.Thrown, out isActive3);
						bool isActive4;
						formationInfo.Filters.TryGetValue(FormationFilterType.HighTier, out isActive4);
						bool isActive5;
						formationInfo.Filters.TryGetValue(FormationFilterType.LowTier, out isActive5);
						navalOrderOfBattleFormationItemVM.FilterItems.FirstOrDefault((OrderOfBattleFormationFilterSelectorItemVM f) => f.FilterType == FormationFilterType.Shield).IsActive = isActive;
						navalOrderOfBattleFormationItemVM.FilterItems.FirstOrDefault((OrderOfBattleFormationFilterSelectorItemVM f) => f.FilterType == FormationFilterType.Thrown).IsActive = isActive3;
						navalOrderOfBattleFormationItemVM.FilterItems.FirstOrDefault((OrderOfBattleFormationFilterSelectorItemVM f) => f.FilterType == FormationFilterType.Heavy).IsActive = isActive2;
						navalOrderOfBattleFormationItemVM.FilterItems.FirstOrDefault((OrderOfBattleFormationFilterSelectorItemVM f) => f.FilterType == FormationFilterType.HighTier).IsActive = isActive4;
						navalOrderOfBattleFormationItemVM.FilterItems.FirstOrDefault((OrderOfBattleFormationFilterSelectorItemVM f) => f.FilterType == FormationFilterType.LowTier).IsActive = isActive5;
					}
				}
			}
			this._navalDeploymentController.UpdateShips(TeamSideEnum.PlayerTeam);
			this.IsAssignmentDirty = true;
			this._isLoadingConfigurationAgents = false;
		}

		// Token: 0x060003A7 RID: 935 RVA: 0x00012A74 File Offset: 0x00010C74
		private void SaveConfiguration()
		{
			if (this._navalOrderOfBattleCampaignBehavior == null || !this.IsPlayerGeneral || !MissionGameModels.Current.BattleInitializationModel.CanPlayerSideDeployWithOrderOfBattle())
			{
				return;
			}
			List<NavalOrderOfBattleCampaignBehavior.NavalOrderOfBattleFormationData> list = new List<NavalOrderOfBattleCampaignBehavior.NavalOrderOfBattleFormationData>();
			for (int i = 0; i < this.AllFormations.Count; i++)
			{
				NavalOrderOfBattleFormationItemVM formationItemVM = this.AllFormations[i];
				IShipOrigin shipOrigin = null;
				Hero captain = null;
				bool isSelectable = formationItemVM.IsSelectable;
				if (isSelectable)
				{
					NavalOrderOfBattleShipItemVM ship = formationItemVM.Ship;
					if (((ship != null) ? ship.ShipOrigin : null) != null && !formationItemVM.Ship.IsDisabled)
					{
						shipOrigin = formationItemVM.Ship.ShipOrigin;
					}
					NavalOrderOfBattleHeroItemVM captain2 = formationItemVM.Captain;
					if (((captain2 != null) ? captain2.AgentOrigin : null) != null && !formationItemVM.Captain.IsDisabled)
					{
						captain = Hero.FindFirst((Hero h) => h.CharacterObject == formationItemVM.Captain.AgentOrigin.Troop);
					}
				}
				DeploymentFormationClass formationClass = (DeploymentFormationClass)(isSelectable ? formationItemVM.FormationClassInt : 0);
				Dictionary<FormationFilterType, bool> dictionary = new Dictionary<FormationFilterType, bool>();
				dictionary[FormationFilterType.Shield] = (isSelectable && formationItemVM.HasFilter(FormationFilterType.Shield));
				dictionary[FormationFilterType.Thrown] = (isSelectable && formationItemVM.HasFilter(FormationFilterType.Thrown));
				dictionary[FormationFilterType.Heavy] = (isSelectable && formationItemVM.HasFilter(FormationFilterType.Heavy));
				dictionary[FormationFilterType.HighTier] = (isSelectable && formationItemVM.HasFilter(FormationFilterType.HighTier));
				dictionary[FormationFilterType.LowTier] = (isSelectable && formationItemVM.HasFilter(FormationFilterType.LowTier));
				Dictionary<FormationFilterType, bool> filters = dictionary;
				list.Add(new NavalOrderOfBattleCampaignBehavior.NavalOrderOfBattleFormationData(captain, shipOrigin as Ship, formationClass, filters));
			}
			this._navalOrderOfBattleCampaignBehavior.SetFormationInfos(list, MobileParty.MainParty.Army != null);
		}

		// Token: 0x060003A8 RID: 936 RVA: 0x00012C3C File Offset: 0x00010E3C
		private void OnClassChanged(NavalOrderOfBattleFormationItemVM formationItem)
		{
			if (this.IsAssignmentDirty)
			{
				return;
			}
			TroopTraitsMask filter = TroopFilteringUtilities.GetFilter(formationItem.SelectedClass.GetFormationClasses().ToArray());
			if (this._navalDeploymentController.SetTroopClassFilter(filter, formationItem.Formation, !this._isLoadingConfigurationAgents))
			{
				this.IsAssignmentDirty = true;
			}
		}

		// Token: 0x060003A9 RID: 937 RVA: 0x00012C8C File Offset: 0x00010E8C
		private void OnFilterUseToggled(NavalOrderOfBattleFormationItemVM formationItem)
		{
			if (this.IsAssignmentDirty)
			{
				return;
			}
			TroopTraitsMask filter = TroopFilteringUtilities.GetFilter((from f in formationItem.FilterItems
			where f.IsActive
			select f.FilterType).ToArray<FormationFilterType>());
			if (this._navalDeploymentController.SetTroopTraitsFilter(filter, formationItem.Formation, !this._isLoadingConfigurationAgents))
			{
				this.IsAssignmentDirty = true;
			}
		}

		// Token: 0x060003AA RID: 938 RVA: 0x00012D1F File Offset: 0x00010F1F
		private void OnFormationSelected(NavalOrderOfBattleFormationItemVM formation)
		{
			if (this.IsAssignmentDirty)
			{
				return;
			}
			Action<NavalOrderOfBattleFormationItemVM> onFormationSelected = this._onFormationSelected;
			if (onFormationSelected != null)
			{
				onFormationSelected(formation);
			}
			this.ExecuteClearHeroAndShipSelection();
		}

		// Token: 0x060003AB RID: 939 RVA: 0x00012D44 File Offset: 0x00010F44
		private void OnSelectedFormationsChanged()
		{
			for (int i = 0; i < this.AllFormations.Count; i++)
			{
				NavalOrderOfBattleFormationItemVM navalOrderOfBattleFormationItemVM = this.AllFormations[i];
				navalOrderOfBattleFormationItemVM.IsSelected = this._orderController.IsFormationListening(navalOrderOfBattleFormationItemVM.Formation);
			}
		}

		// Token: 0x060003AC RID: 940 RVA: 0x00012D8C File Offset: 0x00010F8C
		private void OnShipSelected(NavalOrderOfBattleShipItemVM ship, bool isSelected)
		{
			if (this.IsAssignmentDirty)
			{
				return;
			}
			if (isSelected)
			{
				this.SelectedShip = ship;
				this.SelectedHero = null;
				Action clearFormationSelection = this._clearFormationSelection;
				if (clearFormationSelection == null)
				{
					return;
				}
				clearFormationSelection();
				return;
			}
			else
			{
				if (this.SelectedShip == ship)
				{
					this.SelectedShip = null;
					return;
				}
				Debug.FailedAssert("Trying to deselect ship that isn't SelectedShip!", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC.ViewModelCollection\\OrderOfBattle\\NavalOrderOfBattleVM.cs", "OnShipSelected", 795);
				return;
			}
		}

		// Token: 0x060003AD RID: 941 RVA: 0x00012DF0 File Offset: 0x00010FF0
		private void OnHeroSelected(NavalOrderOfBattleHeroItemVM hero, bool isSelected)
		{
			if (this.IsAssignmentDirty)
			{
				return;
			}
			if (isSelected)
			{
				this.SelectedHero = hero;
				this.SelectedShip = null;
				Action clearFormationSelection = this._clearFormationSelection;
				if (clearFormationSelection == null)
				{
					return;
				}
				clearFormationSelection();
				return;
			}
			else
			{
				if (this.SelectedHero == hero)
				{
					this.SelectedHero = null;
					return;
				}
				Debug.FailedAssert("Trying to deselect hero that isn't SelectedHero!", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC.ViewModelCollection\\OrderOfBattle\\NavalOrderOfBattleVM.cs", "OnHeroSelected", 820);
				return;
			}
		}

		// Token: 0x060003AE RID: 942 RVA: 0x00012E54 File Offset: 0x00011054
		private void OnFormationAcceptCaptain(NavalOrderOfBattleFormationItemVM formation)
		{
			if (this.IsAssignmentDirty)
			{
				return;
			}
			if (this.SelectedHero != null)
			{
				this.AssignCaptainToFormation(this.SelectedHero, formation);
				this.SelectedHero = null;
				return;
			}
			Debug.FailedAssert("OnFormationAcceptCaptain called without a selected hero!", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC.ViewModelCollection\\OrderOfBattle\\NavalOrderOfBattleVM.cs", "OnFormationAcceptCaptain", 838);
		}

		// Token: 0x060003AF RID: 943 RVA: 0x00012EA0 File Offset: 0x000110A0
		private void OnFormationAcceptShip(NavalOrderOfBattleFormationItemVM formation)
		{
			if (this.IsAssignmentDirty)
			{
				return;
			}
			if (this.SelectedShip != null)
			{
				this.AssignShipToFormation(this.SelectedShip, formation, false);
				this.SelectedShip = null;
				return;
			}
			Debug.FailedAssert("OnFormationAcceptShip called without a selected ship!", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC.ViewModelCollection\\OrderOfBattle\\NavalOrderOfBattleVM.cs", "OnFormationAcceptShip", 856);
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x00012EF0 File Offset: 0x000110F0
		public void ExecuteReturnHeroToPool()
		{
			if (this.IsAssignmentDirty)
			{
				return;
			}
			if (this.SelectedHero != null)
			{
				NavalOrderOfBattleFormationItemVM navalOrderOfBattleFormationItemVM = this.FindFormationOfCaptain(this.SelectedHero);
				if (navalOrderOfBattleFormationItemVM != null)
				{
					this.AssignCaptainToFormation(null, navalOrderOfBattleFormationItemVM);
				}
				this.SelectedHero = null;
				return;
			}
			Debug.FailedAssert("ExecuteReturnHeroToPool called without a selected hero!", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC.ViewModelCollection\\OrderOfBattle\\NavalOrderOfBattleVM.cs", "ExecuteReturnHeroToPool", 879);
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x00012F48 File Offset: 0x00011148
		public void ExecuteReturnShipToPool()
		{
			if (this.IsAssignmentDirty)
			{
				return;
			}
			if (this.SelectedShip != null)
			{
				NavalOrderOfBattleFormationItemVM navalOrderOfBattleFormationItemVM = this.FindFormationOfShip(this.SelectedShip);
				if (navalOrderOfBattleFormationItemVM != null)
				{
					this.AssignShipToFormation(null, navalOrderOfBattleFormationItemVM, false);
				}
				this.SelectedShip = null;
				return;
			}
			Debug.FailedAssert("ExecuteReturnShipToPool called without a selected ship!", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC.ViewModelCollection\\OrderOfBattle\\NavalOrderOfBattleVM.cs", "ExecuteReturnShipToPool", 902);
		}

		// Token: 0x060003B2 RID: 946 RVA: 0x00012FA4 File Offset: 0x000111A4
		private void AssignCaptainToFormation(NavalOrderOfBattleHeroItemVM hero, NavalOrderOfBattleFormationItemVM formation)
		{
			if (formation == null)
			{
				Debug.FailedAssert("Trying to assign hero to null formation!", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC.ViewModelCollection\\OrderOfBattle\\NavalOrderOfBattleVM.cs", "AssignCaptainToFormation", 910);
				return;
			}
			bool flag = false;
			if (this._navalDeploymentController.IsShipAssignedToFormation(formation.Formation))
			{
				flag = this._navalDeploymentController.TryAssignCaptainToFormation((hero != null) ? hero.AgentOrigin : null, formation.Formation);
			}
			if (flag)
			{
				this.RefreshAll();
			}
		}

		// Token: 0x060003B3 RID: 947 RVA: 0x0001300C File Offset: 0x0001120C
		private bool AssignShipToFormation(NavalOrderOfBattleShipItemVM ship, NavalOrderOfBattleFormationItemVM formation, bool isBatch = false)
		{
			if (formation == null)
			{
				Debug.FailedAssert("Trying to assign ship to null formation!", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC.ViewModelCollection\\OrderOfBattle\\NavalOrderOfBattleVM.cs", "AssignShipToFormation", 936);
				return false;
			}
			bool flag = this._navalDeploymentController.TryAssignShipToFormation((ship != null) ? ship.ShipOrigin : null, formation.Formation, !isBatch);
			if (flag)
			{
				this.IsAssignmentDirty = true;
			}
			return flag;
		}

		// Token: 0x060003B4 RID: 948 RVA: 0x00013064 File Offset: 0x00011264
		private void OnSelectionUpdated()
		{
			for (int i = 0; i < this.AllFormations.Count; i++)
			{
				NavalOrderOfBattleFormationItemVM navalOrderOfBattleFormationItemVM = this.AllFormations[i];
				navalOrderOfBattleFormationItemVM.IsAcceptingCaptain = (this.HasSelectedHero && this.SelectedHero != navalOrderOfBattleFormationItemVM.Captain && navalOrderOfBattleFormationItemVM.GetCanAcceptCaptain() && this.SelectedHero.GetCanBeUnassignedOrMoved());
				navalOrderOfBattleFormationItemVM.IsAcceptingShip = (this.HasSelectedShip && this.SelectedShip != navalOrderOfBattleFormationItemVM.Ship && navalOrderOfBattleFormationItemVM.GetCanAcceptShip() && this.SelectedShip.GetCanBeUnassignedOrMoved());
			}
			this.IsPoolAcceptingHero = (this.HasSelectedHero && !this.UnassignedHeroes.Contains(this.SelectedHero) && this.SelectedHero.GetCanBeUnassignedOrMoved());
			this.IsPoolAcceptingShip = (this.HasSelectedShip && !this.UnassignedShips.Contains(this.SelectedShip) && this.SelectedShip.GetCanBeUnassignedOrMoved());
		}

		// Token: 0x060003B5 RID: 949 RVA: 0x00013159 File Offset: 0x00011359
		private void OnPlayerShipsUpdated()
		{
			this.RefreshAll();
			if (this._finalizeInitializationOnNextUpdate)
			{
				this.FinalizeInitialization();
				this._finalizeInitializationOnNextUpdate = false;
			}
		}

		// Token: 0x060003B6 RID: 950 RVA: 0x00013178 File Offset: 0x00011378
		private NavalOrderOfBattleFormationItemVM FindFormationOfCaptain(NavalOrderOfBattleHeroItemVM hero)
		{
			for (int i = 0; i < this.AllFormations.Count; i++)
			{
				if (this.AllFormations[i].Captain == hero)
				{
					return this.AllFormations[i];
				}
			}
			return null;
		}

		// Token: 0x060003B7 RID: 951 RVA: 0x000131C0 File Offset: 0x000113C0
		private NavalOrderOfBattleFormationItemVM FindFormationOfShip(NavalOrderOfBattleShipItemVM ship)
		{
			for (int i = 0; i < this.AllFormations.Count; i++)
			{
				if (this.AllFormations[i].Ship == ship)
				{
					return this.AllFormations[i];
				}
			}
			return null;
		}

		// Token: 0x060003B8 RID: 952 RVA: 0x00013208 File Offset: 0x00011408
		private int GetTroopCountWithFilter(DeploymentFormationClass orderOfBattleFormationClass, FormationFilterType filterType)
		{
			int num = 0;
			List<FormationClass> formationClasses = orderOfBattleFormationClass.GetFormationClasses();
			foreach (NavalOrderOfBattleFormationItemVM navalOrderOfBattleFormationItemVM in this.AllFormations)
			{
				List<FormationClass> formationClasses2 = navalOrderOfBattleFormationItemVM.SelectedClass.GetFormationClasses();
				if (formationClasses.Intersect(formationClasses2).Any<FormationClass>())
				{
					switch (filterType)
					{
					case FormationFilterType.Shield:
						num += navalOrderOfBattleFormationItemVM.Formation.GetCountOfUnitsWithCondition((Agent a) => a.HasShieldCached);
						break;
					case FormationFilterType.Thrown:
						num += navalOrderOfBattleFormationItemVM.Formation.GetCountOfUnitsWithCondition((Agent a) => a.HasThrownCached);
						break;
					case FormationFilterType.Heavy:
						num += navalOrderOfBattleFormationItemVM.Formation.GetCountOfUnitsWithCondition((Agent a) => MissionGameModels.Current.AgentStatCalculateModel.HasHeavyArmor(a));
						break;
					case FormationFilterType.HighTier:
						num += navalOrderOfBattleFormationItemVM.Formation.GetCountOfUnitsWithCondition((Agent a) => a.Character.GetBattleTier() >= 4);
						break;
					case FormationFilterType.LowTier:
						num += navalOrderOfBattleFormationItemVM.Formation.GetCountOfUnitsWithCondition((Agent a) => a.Character.GetBattleTier() <= 3);
						break;
					}
				}
			}
			return num;
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x060003B9 RID: 953 RVA: 0x000133A4 File Offset: 0x000115A4
		// (set) Token: 0x060003BA RID: 954 RVA: 0x000133AC File Offset: 0x000115AC
		[DataSourceProperty]
		public bool IsEnabled
		{
			get
			{
				return this._isEnabled;
			}
			set
			{
				if (value != this._isEnabled)
				{
					this._isEnabled = value;
					base.OnPropertyChangedWithValue(value, "IsEnabled");
				}
			}
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x060003BB RID: 955 RVA: 0x000133CA File Offset: 0x000115CA
		// (set) Token: 0x060003BC RID: 956 RVA: 0x000133D2 File Offset: 0x000115D2
		[DataSourceProperty]
		public bool IsAssignmentDirty
		{
			get
			{
				return this._isAssignmentDirty;
			}
			set
			{
				if (value != this._isAssignmentDirty)
				{
					this._isAssignmentDirty = value;
					base.OnPropertyChangedWithValue(value, "IsAssignmentDirty");
				}
			}
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x060003BD RID: 957 RVA: 0x000133F0 File Offset: 0x000115F0
		// (set) Token: 0x060003BE RID: 958 RVA: 0x000133F8 File Offset: 0x000115F8
		[DataSourceProperty]
		public bool CanStartMission
		{
			get
			{
				return this._canStartMission;
			}
			set
			{
				if (value != this._canStartMission)
				{
					this._canStartMission = value;
					base.OnPropertyChangedWithValue(value, "CanStartMission");
				}
			}
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x060003BF RID: 959 RVA: 0x00013416 File Offset: 0x00011616
		// (set) Token: 0x060003C0 RID: 960 RVA: 0x0001341E File Offset: 0x0001161E
		[DataSourceProperty]
		public bool IsPlayerGeneral
		{
			get
			{
				return this._isPlayerGeneral;
			}
			set
			{
				if (value != this._isPlayerGeneral)
				{
					this._isPlayerGeneral = value;
					base.OnPropertyChangedWithValue(value, "IsPlayerGeneral");
				}
			}
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x060003C1 RID: 961 RVA: 0x0001343C File Offset: 0x0001163C
		// (set) Token: 0x060003C2 RID: 962 RVA: 0x00013444 File Offset: 0x00011644
		[DataSourceProperty]
		public bool AreCameraControlsEnabled
		{
			get
			{
				return this._areCameraControlsEnabled;
			}
			set
			{
				if (value != this._areCameraControlsEnabled)
				{
					this._areCameraControlsEnabled = value;
					base.OnPropertyChangedWithValue(value, "AreCameraControlsEnabled");
				}
			}
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x060003C3 RID: 963 RVA: 0x00013462 File Offset: 0x00011662
		// (set) Token: 0x060003C4 RID: 964 RVA: 0x0001346A File Offset: 0x0001166A
		[DataSourceProperty]
		public bool HasSelectedHero
		{
			get
			{
				return this._hasSelectedHero;
			}
			set
			{
				if (value != this._hasSelectedHero)
				{
					this._hasSelectedHero = value;
					base.OnPropertyChangedWithValue(value, "HasSelectedHero");
				}
			}
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x060003C5 RID: 965 RVA: 0x00013488 File Offset: 0x00011688
		// (set) Token: 0x060003C6 RID: 966 RVA: 0x00013490 File Offset: 0x00011690
		[DataSourceProperty]
		public bool HasSelectedShip
		{
			get
			{
				return this._hasSelectedShip;
			}
			set
			{
				if (value != this._hasSelectedShip)
				{
					this._hasSelectedShip = value;
					base.OnPropertyChangedWithValue(value, "HasSelectedShip");
				}
			}
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x060003C7 RID: 967 RVA: 0x000134AE File Offset: 0x000116AE
		// (set) Token: 0x060003C8 RID: 968 RVA: 0x000134B6 File Offset: 0x000116B6
		[DataSourceProperty]
		public string BeginMissionText
		{
			get
			{
				return this._beginMissionText;
			}
			set
			{
				if (value != this._beginMissionText)
				{
					this._beginMissionText = value;
					base.OnPropertyChangedWithValue<string>(value, "BeginMissionText");
				}
			}
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x060003C9 RID: 969 RVA: 0x000134D9 File Offset: 0x000116D9
		// (set) Token: 0x060003CA RID: 970 RVA: 0x000134E1 File Offset: 0x000116E1
		[DataSourceProperty]
		public string AutoDeployText
		{
			get
			{
				return this._autoDeployText;
			}
			set
			{
				if (value != this._autoDeployText)
				{
					this._autoDeployText = value;
					base.OnPropertyChangedWithValue<string>(value, "AutoDeployText");
				}
			}
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x060003CB RID: 971 RVA: 0x00013504 File Offset: 0x00011704
		// (set) Token: 0x060003CC RID: 972 RVA: 0x0001350C File Offset: 0x0001170C
		[DataSourceProperty]
		public NavalOrderOfBattleShipItemVM SelectedShip
		{
			get
			{
				return this._selectedShip;
			}
			set
			{
				if (value != this._selectedShip)
				{
					if (this._selectedShip != null)
					{
						this._selectedShip.IsSelected = false;
					}
					this._selectedShip = value;
					base.OnPropertyChangedWithValue<NavalOrderOfBattleShipItemVM>(value, "SelectedShip");
					this.HasSelectedShip = (this._selectedShip != null);
					if (this._selectedShip != null)
					{
						this._selectedShip.IsSelected = true;
					}
					this.OnSelectionUpdated();
				}
			}
		}

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x060003CD RID: 973 RVA: 0x00013572 File Offset: 0x00011772
		// (set) Token: 0x060003CE RID: 974 RVA: 0x0001357C File Offset: 0x0001177C
		[DataSourceProperty]
		public NavalOrderOfBattleHeroItemVM SelectedHero
		{
			get
			{
				return this._selectedHero;
			}
			set
			{
				if (value != this._selectedHero)
				{
					if (this._selectedHero != null)
					{
						this._selectedHero.IsSelected = false;
					}
					this._selectedHero = value;
					base.OnPropertyChangedWithValue<NavalOrderOfBattleHeroItemVM>(value, "SelectedHero");
					this.HasSelectedHero = (this._selectedHero != null);
					if (this._selectedHero != null)
					{
						this._selectedHero.IsSelected = true;
					}
					this.OnSelectionUpdated();
				}
			}
		}

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x060003CF RID: 975 RVA: 0x000135E2 File Offset: 0x000117E2
		// (set) Token: 0x060003D0 RID: 976 RVA: 0x000135EA File Offset: 0x000117EA
		[DataSourceProperty]
		public MBBindingList<NavalOrderOfBattleFormationItemVM> LeftFormations
		{
			get
			{
				return this._leftFormations;
			}
			set
			{
				if (value != this._leftFormations)
				{
					this._leftFormations = value;
					base.OnPropertyChangedWithValue<MBBindingList<NavalOrderOfBattleFormationItemVM>>(value, "LeftFormations");
				}
			}
		}

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x060003D1 RID: 977 RVA: 0x00013608 File Offset: 0x00011808
		// (set) Token: 0x060003D2 RID: 978 RVA: 0x00013610 File Offset: 0x00011810
		[DataSourceProperty]
		public MBBindingList<NavalOrderOfBattleFormationItemVM> RightFormations
		{
			get
			{
				return this._rightFormations;
			}
			set
			{
				if (value != this._rightFormations)
				{
					this._rightFormations = value;
					base.OnPropertyChangedWithValue<MBBindingList<NavalOrderOfBattleFormationItemVM>>(value, "RightFormations");
				}
			}
		}

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x060003D3 RID: 979 RVA: 0x0001362E File Offset: 0x0001182E
		// (set) Token: 0x060003D4 RID: 980 RVA: 0x00013636 File Offset: 0x00011836
		[DataSourceProperty]
		public MBBindingList<NavalOrderOfBattleHeroItemVM> UnassignedHeroes
		{
			get
			{
				return this._unassignedHeroes;
			}
			set
			{
				if (value != this._unassignedHeroes)
				{
					this._unassignedHeroes = value;
					base.OnPropertyChangedWithValue<MBBindingList<NavalOrderOfBattleHeroItemVM>>(value, "UnassignedHeroes");
				}
			}
		}

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x060003D5 RID: 981 RVA: 0x00013654 File Offset: 0x00011854
		// (set) Token: 0x060003D6 RID: 982 RVA: 0x0001365C File Offset: 0x0001185C
		[DataSourceProperty]
		public MBBindingList<NavalOrderOfBattleShipItemVM> UnassignedShips
		{
			get
			{
				return this._unassignedShips;
			}
			set
			{
				if (value != this._unassignedShips)
				{
					this._unassignedShips = value;
					base.OnPropertyChangedWithValue<MBBindingList<NavalOrderOfBattleShipItemVM>>(value, "UnassignedShips");
				}
			}
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x060003D7 RID: 983 RVA: 0x0001367A File Offset: 0x0001187A
		// (set) Token: 0x060003D8 RID: 984 RVA: 0x00013682 File Offset: 0x00011882
		[DataSourceProperty]
		public bool AreHotkeysEnabled
		{
			get
			{
				return this._areHotkeysEnabled;
			}
			set
			{
				if (value != this._areHotkeysEnabled)
				{
					this._areHotkeysEnabled = value;
					base.OnPropertyChangedWithValue(value, "AreHotkeysEnabled");
				}
			}
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x060003D9 RID: 985 RVA: 0x000136A0 File Offset: 0x000118A0
		// (set) Token: 0x060003DA RID: 986 RVA: 0x000136A8 File Offset: 0x000118A8
		[DataSourceProperty]
		public bool IsPoolAcceptingHero
		{
			get
			{
				return this._isPoolAcceptingHero;
			}
			set
			{
				if (value != this._isPoolAcceptingHero)
				{
					this._isPoolAcceptingHero = value;
					base.OnPropertyChangedWithValue(value, "IsPoolAcceptingHero");
				}
			}
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x060003DB RID: 987 RVA: 0x000136C6 File Offset: 0x000118C6
		// (set) Token: 0x060003DC RID: 988 RVA: 0x000136CE File Offset: 0x000118CE
		[DataSourceProperty]
		public bool IsPoolAcceptingShip
		{
			get
			{
				return this._isPoolAcceptingShip;
			}
			set
			{
				if (value != this._isPoolAcceptingShip)
				{
					this._isPoolAcceptingShip = value;
					base.OnPropertyChangedWithValue(value, "IsPoolAcceptingShip");
				}
			}
		}

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x060003DD RID: 989 RVA: 0x000136EC File Offset: 0x000118EC
		// (set) Token: 0x060003DE RID: 990 RVA: 0x000136F4 File Offset: 0x000118F4
		[DataSourceProperty]
		public HintViewModel CanStartHint
		{
			get
			{
				return this._canStartHint;
			}
			set
			{
				if (value != this._canStartHint)
				{
					this._canStartHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "CanStartHint");
				}
			}
		}

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x060003DF RID: 991 RVA: 0x00013712 File Offset: 0x00011912
		// (set) Token: 0x060003E0 RID: 992 RVA: 0x0001371A File Offset: 0x0001191A
		[DataSourceProperty]
		public bool CanToggleHeroOrShipSelection
		{
			get
			{
				return this._canToggleHeroOrShipSelection;
			}
			set
			{
				if (value != this._canToggleHeroOrShipSelection)
				{
					this._canToggleHeroOrShipSelection = value;
					base.OnPropertyChangedWithValue(value, "CanToggleHeroOrShipSelection");
				}
			}
		}

		// Token: 0x060003E1 RID: 993 RVA: 0x00013738 File Offset: 0x00011938
		public void SetDoneInputKey(HotKey hotkey)
		{
			this.DoneInputKey = InputKeyItemVM.CreateFromHotKey(hotkey, true);
		}

		// Token: 0x060003E2 RID: 994 RVA: 0x00013747 File Offset: 0x00011947
		public void SetResetInputKey(HotKey hotkey)
		{
			this.ResetInputKey = InputKeyItemVM.CreateFromHotKey(hotkey, true);
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x060003E3 RID: 995 RVA: 0x00013756 File Offset: 0x00011956
		// (set) Token: 0x060003E4 RID: 996 RVA: 0x0001375E File Offset: 0x0001195E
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

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x060003E5 RID: 997 RVA: 0x0001377C File Offset: 0x0001197C
		// (set) Token: 0x060003E6 RID: 998 RVA: 0x00013784 File Offset: 0x00011984
		public InputKeyItemVM ResetInputKey
		{
			get
			{
				return this._resetInputKey;
			}
			set
			{
				if (value != this._resetInputKey)
				{
					this._resetInputKey = value;
					base.OnPropertyChangedWithValue<InputKeyItemVM>(value, "ResetInputKey");
				}
			}
		}

		// Token: 0x04000158 RID: 344
		private readonly MBList<NavalOrderOfBattleFormationItemVM> _allFormations;

		// Token: 0x04000159 RID: 345
		private readonly List<NavalOrderOfBattleHeroItemVM> _allHeroes;

		// Token: 0x0400015A RID: 346
		private readonly List<NavalOrderOfBattleShipItemVM> _allShips;

		// Token: 0x0400015D RID: 349
		private NavalShipsLogic _navalShipsLogic;

		// Token: 0x0400015E RID: 350
		private NavalDeploymentMissionController _navalDeploymentController;

		// Token: 0x0400015F RID: 351
		private OrderController _orderController;

		// Token: 0x04000160 RID: 352
		private NavalOrderOfBattleCampaignBehavior _navalOrderOfBattleCampaignBehavior;

		// Token: 0x04000161 RID: 353
		private AssignPlayerRoleInTeamMissionController _assignPlayerRoleInTeamMissioncontroller;

		// Token: 0x04000162 RID: 354
		private readonly Action<NavalOrderOfBattleFormationItemVM> _onFormationSelected;

		// Token: 0x04000163 RID: 355
		private readonly Action _clearFormationSelection;

		// Token: 0x04000164 RID: 356
		private readonly Action _onAutoDeploy;

		// Token: 0x04000165 RID: 357
		private readonly Action _onBeginMission;

		// Token: 0x04000166 RID: 358
		private readonly Mission _mission;

		// Token: 0x04000167 RID: 359
		private readonly TextObject _formationsDisabledHintGeneral = new TextObject("{=ZixS1b4u}You're not leading this battle.", null);

		// Token: 0x04000168 RID: 360
		private readonly TextObject _formationsDisabledHintAllies = new TextObject("{=O4n4SAqo}Formation is reserved for allied parties.", null);

		// Token: 0x04000169 RID: 361
		private readonly TextObject _formationsDisabledHintSkills = new TextObject("{=Vs5NavCd}You do not have enough skills/perks for this formation.", null);

		// Token: 0x0400016A RID: 362
		private readonly TextObject _formationsDisabledHintShips = new TextObject("{=bID6axoH}You do not have enough ships for this formation.", null);

		// Token: 0x0400016B RID: 363
		private bool _finalizeInitializationOnNextUpdate;

		// Token: 0x0400016C RID: 364
		private bool _isLoadingConfigurationAgents;

		// Token: 0x0400016D RID: 365
		private bool _isEnabled;

		// Token: 0x0400016E RID: 366
		private bool _isAssignmentDirty;

		// Token: 0x0400016F RID: 367
		private bool _canStartMission;

		// Token: 0x04000170 RID: 368
		private bool _isPlayerGeneral;

		// Token: 0x04000171 RID: 369
		private bool _areCameraControlsEnabled;

		// Token: 0x04000172 RID: 370
		private bool _hasSelectedHero;

		// Token: 0x04000173 RID: 371
		private bool _hasSelectedShip;

		// Token: 0x04000174 RID: 372
		private string _beginMissionText;

		// Token: 0x04000175 RID: 373
		private string _autoDeployText;

		// Token: 0x04000176 RID: 374
		private NavalOrderOfBattleShipItemVM _selectedShip;

		// Token: 0x04000177 RID: 375
		private NavalOrderOfBattleHeroItemVM _selectedHero;

		// Token: 0x04000178 RID: 376
		private MBBindingList<NavalOrderOfBattleFormationItemVM> _leftFormations;

		// Token: 0x04000179 RID: 377
		private MBBindingList<NavalOrderOfBattleFormationItemVM> _rightFormations;

		// Token: 0x0400017A RID: 378
		private MBBindingList<NavalOrderOfBattleHeroItemVM> _unassignedHeroes;

		// Token: 0x0400017B RID: 379
		private MBBindingList<NavalOrderOfBattleShipItemVM> _unassignedShips;

		// Token: 0x0400017C RID: 380
		private bool _areHotkeysEnabled;

		// Token: 0x0400017D RID: 381
		private bool _isPoolAcceptingHero;

		// Token: 0x0400017E RID: 382
		private bool _isPoolAcceptingShip;

		// Token: 0x0400017F RID: 383
		private HintViewModel _canStartHint;

		// Token: 0x04000180 RID: 384
		private bool _canToggleHeroOrShipSelection;

		// Token: 0x04000181 RID: 385
		private InputKeyItemVM _doneInputKey;

		// Token: 0x04000182 RID: 386
		private InputKeyItemVM _resetInputKey;
	}
}
