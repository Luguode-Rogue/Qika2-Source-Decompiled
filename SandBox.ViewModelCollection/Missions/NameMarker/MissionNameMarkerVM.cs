using System;
using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace SandBox.ViewModelCollection.Missions.NameMarker
{
	// Token: 0x02000034 RID: 52
	public class MissionNameMarkerVM : ViewModel
	{
		// Token: 0x1700013C RID: 316
		// (get) Token: 0x06000400 RID: 1024 RVA: 0x00010AD9 File Offset: 0x0000ECD9
		// (set) Token: 0x06000401 RID: 1025 RVA: 0x00010AE1 File Offset: 0x0000ECE1
		public bool IsTargetsAdded { get; private set; }

		// Token: 0x06000402 RID: 1026 RVA: 0x00010AEA File Offset: 0x0000ECEA
		public MissionNameMarkerVM(List<MissionNameMarkerProvider> providers, Camera missionCamera)
		{
			this.Targets = new MBBindingList<MissionNameMarkerTargetBaseVM>();
			this._providers = providers;
			this._distanceComparer = new MissionNameMarkerVM.MarkerDistanceComparer();
			this._missionCamera = missionCamera;
		}

		// Token: 0x06000403 RID: 1027 RVA: 0x00010B16 File Offset: 0x0000ED16
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.Targets.ApplyActionOnAllItems(delegate(MissionNameMarkerTargetBaseVM x)
			{
				x.RefreshValues();
			});
		}

		// Token: 0x06000404 RID: 1028 RVA: 0x00010B48 File Offset: 0x0000ED48
		public override void OnFinalize()
		{
			base.OnFinalize();
			this.Targets.ApplyActionOnAllItems(delegate(MissionNameMarkerTargetBaseVM x)
			{
				x.OnFinalize();
			});
		}

		// Token: 0x06000405 RID: 1029 RVA: 0x00010B7C File Offset: 0x0000ED7C
		public void Tick(float dt)
		{
			if (!this.IsTargetsAdded)
			{
				List<MissionNameMarkerTargetBaseVM> list = new List<MissionNameMarkerTargetBaseVM>();
				for (int i = 0; i < this._providers.Count; i++)
				{
					this._providers[i].CreateMarkers(list);
				}
				MBReadOnlyList<MissionNameMarkerTargetBaseVM> mbreadOnlyList;
				MBReadOnlyList<MissionNameMarkerTargetBaseVM> mbreadOnlyList2;
				MissionNameMarkerVM.GetTargetDifferences(this.Targets, list, out mbreadOnlyList, out mbreadOnlyList2);
				for (int j = 0; j < mbreadOnlyList.Count; j++)
				{
					this.Targets.Remove(mbreadOnlyList[j]);
				}
				for (int k = 0; k < mbreadOnlyList2.Count; k++)
				{
					this.Targets.Add(mbreadOnlyList2[k]);
				}
				this.IsTargetsAdded = true;
			}
			if (this.IsEnabled)
			{
				this.UpdateTargetScreenPositions(false);
				this._fadeOutTimerStarted = false;
				this._fadeOutTimer = 0f;
				this._prevEnabledState = this.IsEnabled;
			}
			else
			{
				if (this._prevEnabledState)
				{
					this._fadeOutTimerStarted = true;
				}
				if (this._fadeOutTimerStarted)
				{
					this._fadeOutTimer += dt;
				}
				if (this._fadeOutTimer >= 2f)
				{
					this._fadeOutTimerStarted = false;
				}
				this.UpdateTargetScreenPositions(this._fadeOutTimer < 2f);
			}
			this._prevEnabledState = this.IsEnabled;
		}

		// Token: 0x06000406 RID: 1030 RVA: 0x00010CB4 File Offset: 0x0000EEB4
		private static void GetTargetDifferences(IList<MissionNameMarkerTargetBaseVM> currentTargets, IList<MissionNameMarkerTargetBaseVM> newTargets, out MBReadOnlyList<MissionNameMarkerTargetBaseVM> removedTargets, out MBReadOnlyList<MissionNameMarkerTargetBaseVM> addedTargets)
		{
			MBList<MissionNameMarkerTargetBaseVM> mblist = new MBList<MissionNameMarkerTargetBaseVM>();
			MBList<MissionNameMarkerTargetBaseVM> mblist2 = new MBList<MissionNameMarkerTargetBaseVM>();
			for (int i = 0; i < currentTargets.Count; i++)
			{
				MissionNameMarkerTargetBaseVM missionNameMarkerTargetBaseVM = currentTargets[i];
				bool flag = true;
				for (int j = 0; j < newTargets.Count; j++)
				{
					MissionNameMarkerTargetBaseVM other = newTargets[j];
					if (missionNameMarkerTargetBaseVM.Equals(other))
					{
						flag = false;
						break;
					}
				}
				if (flag)
				{
					mblist.Add(missionNameMarkerTargetBaseVM);
				}
			}
			for (int k = 0; k < newTargets.Count; k++)
			{
				MissionNameMarkerTargetBaseVM missionNameMarkerTargetBaseVM2 = newTargets[k];
				bool flag2 = true;
				for (int l = 0; l < currentTargets.Count; l++)
				{
					if (currentTargets[l].Equals(missionNameMarkerTargetBaseVM2))
					{
						flag2 = false;
						break;
					}
				}
				if (flag2)
				{
					mblist2.Add(missionNameMarkerTargetBaseVM2);
				}
			}
			removedTargets = mblist;
			addedTargets = mblist2;
		}

		// Token: 0x06000407 RID: 1031 RVA: 0x00010D81 File Offset: 0x0000EF81
		public void SetTargetsDirty()
		{
			this.IsTargetsAdded = false;
		}

		// Token: 0x06000408 RID: 1032 RVA: 0x00010D8C File Offset: 0x0000EF8C
		private void UpdateTargetScreenPositions(bool forceUpdate)
		{
			for (int i = 0; i < this.Targets.Count; i++)
			{
				MissionNameMarkerTargetBaseVM missionNameMarkerTargetBaseVM = this.Targets[i];
				if (missionNameMarkerTargetBaseVM.IsEnabled || forceUpdate)
				{
					missionNameMarkerTargetBaseVM.UpdatePosition(this._missionCamera);
				}
			}
			this.Targets.Sort(this._distanceComparer);
		}

		// Token: 0x06000409 RID: 1033 RVA: 0x00010DE4 File Offset: 0x0000EFE4
		private void UpdateTargetStates(bool state)
		{
			foreach (MissionNameMarkerTargetBaseVM missionNameMarkerTargetBaseVM in this.Targets)
			{
				missionNameMarkerTargetBaseVM.SetEnabledState(state);
			}
		}

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x0600040A RID: 1034 RVA: 0x00010E30 File Offset: 0x0000F030
		// (set) Token: 0x0600040B RID: 1035 RVA: 0x00010E38 File Offset: 0x0000F038
		[DataSourceProperty]
		public MBBindingList<MissionNameMarkerTargetBaseVM> Targets
		{
			get
			{
				return this._targets;
			}
			set
			{
				if (value != this._targets)
				{
					this._targets = value;
					base.OnPropertyChangedWithValue<MBBindingList<MissionNameMarkerTargetBaseVM>>(value, "Targets");
				}
			}
		}

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x0600040C RID: 1036 RVA: 0x00010E56 File Offset: 0x0000F056
		// (set) Token: 0x0600040D RID: 1037 RVA: 0x00010E5E File Offset: 0x0000F05E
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
					this.UpdateTargetStates(value);
					Game.Current.EventManager.TriggerEvent<MissionNameMarkerToggleEvent>(new MissionNameMarkerToggleEvent(value));
				}
			}
		}

		// Token: 0x04000217 RID: 535
		private readonly Camera _missionCamera;

		// Token: 0x04000218 RID: 536
		private bool _prevEnabledState;

		// Token: 0x04000219 RID: 537
		private bool _fadeOutTimerStarted;

		// Token: 0x0400021A RID: 538
		private float _fadeOutTimer;

		// Token: 0x0400021B RID: 539
		private readonly MissionNameMarkerVM.MarkerDistanceComparer _distanceComparer;

		// Token: 0x0400021C RID: 540
		private readonly List<MissionNameMarkerProvider> _providers;

		// Token: 0x0400021D RID: 541
		private MBBindingList<MissionNameMarkerTargetBaseVM> _targets;

		// Token: 0x0400021E RID: 542
		private bool _isEnabled;

		// Token: 0x020000A2 RID: 162
		private class MarkerDistanceComparer : IComparer<MissionNameMarkerTargetBaseVM>
		{
			// Token: 0x06000710 RID: 1808 RVA: 0x00018148 File Offset: 0x00016348
			public int Compare(MissionNameMarkerTargetBaseVM x, MissionNameMarkerTargetBaseVM y)
			{
				return y.Distance.CompareTo(x.Distance);
			}
		}
	}
}
