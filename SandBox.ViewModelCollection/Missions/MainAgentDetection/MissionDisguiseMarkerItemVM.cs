using System;
using SandBox.Missions.AgentBehaviors;
using SandBox.Missions.MissionLogics;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SandBox.ViewModelCollection.Missions.MainAgentDetection
{
	// Token: 0x02000042 RID: 66
	public class MissionDisguiseMarkerItemVM : ViewModel
	{
		// Token: 0x1700014B RID: 331
		// (get) Token: 0x06000450 RID: 1104 RVA: 0x00011AB8 File Offset: 0x0000FCB8
		public DisguiseMissionLogic.ShadowingAgentOffenseInfo OffenseInfo { get; }

		// Token: 0x06000451 RID: 1105 RVA: 0x00011AC0 File Offset: 0x0000FCC0
		public MissionDisguiseMarkerItemVM(Camera missionCamera, DisguiseMissionLogic.ShadowingAgentOffenseInfo offenseInfo)
		{
			this._missionCamera = missionCamera;
			this.OffenseInfo = offenseInfo;
		}

		// Token: 0x06000452 RID: 1106 RVA: 0x00011AD6 File Offset: 0x0000FCD6
		public void RefreshVisuals()
		{
			DisguiseMissionLogic.ShadowingAgentOffenseInfo offenseInfo = this.OffenseInfo;
			this.OffenseTypeIdentifier = this.GetOffenseTypeIdentifier((offenseInfo != null) ? offenseInfo.OffenseType : StealthOffenseTypes.None);
			this.UpdateAlarmState();
		}

		// Token: 0x06000453 RID: 1107 RVA: 0x00011AFC File Offset: 0x0000FCFC
		public void UpdatePosition()
		{
			float num = 0f;
			float num2 = 0f;
			float num3 = 0f;
			Vec3 position = this.OffenseInfo.Agent.Position;
			position.z += this.OffenseInfo.Agent.GetEyeGlobalHeight() + 0.35f;
			if (position.IsValid)
			{
				MBWindowManager.WorldToScreenInsideUsableArea(this._missionCamera, position, ref num, ref num2, ref num3);
			}
			if (!position.IsValid || num3 < 0f || !MathF.IsValidValue(num) || !MathF.IsValidValue(num2))
			{
				num = -10000f;
				num2 = -10000f;
				num3 = 0f;
			}
			this.ScreenPosition = new Vec2(num, num2);
		}

		// Token: 0x06000454 RID: 1108 RVA: 0x00011BAC File Offset: 0x0000FDAC
		private void UpdateAlarmState()
		{
			Agent agent = this.OffenseInfo.Agent;
			AgentNavigator agentNavigator = agent.GetComponent<CampaignAgentComponent>().AgentNavigator;
			AlarmedBehaviorGroup alarmedBehaviorGroup = (agentNavigator != null) ? agentNavigator.GetBehaviorGroup<AlarmedBehaviorGroup>() : null;
			Agent.AIStateFlag aistateFlags = agent.AIStateFlags;
			if (aistateFlags.HasAnyFlag(Agent.AIStateFlag.Alarmed))
			{
				this._activeAlarmState = MissionDisguiseMarkerItemVM.AgentAlarmStateEnum.Alarmed;
			}
			else if (aistateFlags.HasAnyFlag(Agent.AIStateFlag.Cautious))
			{
				this._activeAlarmState = MissionDisguiseMarkerItemVM.AgentAlarmStateEnum.Cautious;
			}
			else if (aistateFlags.HasAnyFlag(Agent.AIStateFlag.PatrollingCautious))
			{
				this._activeAlarmState = MissionDisguiseMarkerItemVM.AgentAlarmStateEnum.PatrollingCautious;
			}
			else
			{
				this._activeAlarmState = MissionDisguiseMarkerItemVM.AgentAlarmStateEnum.None;
			}
			float num;
			if (aistateFlags.HasAnyFlag(Agent.AIStateFlag.Alarmed))
			{
				num = 1f;
			}
			else
			{
				num = MathF.Clamp(alarmedBehaviorGroup.AlarmFactor / 2f, 0f, 1f);
			}
			this.AlarmState = this._activeAlarmState.ToString();
			this.AlarmProgress = (int)(num * 100f);
		}

		// Token: 0x06000455 RID: 1109 RVA: 0x00011C74 File Offset: 0x0000FE74
		private string GetOffenseTypeIdentifier(StealthOffenseTypes offenseType)
		{
			if (this.IsStealthModeEnabled || !this.IsInVision || !this.IsInVisibilityRange)
			{
				this._offenseType = MissionDisguiseMarkerItemVM.AgentStealthOffenseType.None;
				return this._offenseType.ToString();
			}
			switch (offenseType)
			{
			case StealthOffenseTypes.None:
				this._offenseType = MissionDisguiseMarkerItemVM.AgentStealthOffenseType.Default;
				break;
			case StealthOffenseTypes.IsVisible:
				this._offenseType = (this.IsSuspicious ? MissionDisguiseMarkerItemVM.AgentStealthOffenseType.Suspicious : MissionDisguiseMarkerItemVM.AgentStealthOffenseType.Visible);
				break;
			case StealthOffenseTypes.IsInPersonalZone:
				this._offenseType = MissionDisguiseMarkerItemVM.AgentStealthOffenseType.Suspicious;
				break;
			}
			return this._offenseType.ToString();
		}

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x06000456 RID: 1110 RVA: 0x00011CFB File Offset: 0x0000FEFB
		// (set) Token: 0x06000457 RID: 1111 RVA: 0x00011D03 File Offset: 0x0000FF03
		[DataSourceProperty]
		public Vec2 ScreenPosition
		{
			get
			{
				return this._screenPosition;
			}
			set
			{
				if (value != this._screenPosition)
				{
					this._screenPosition = value;
					base.OnPropertyChangedWithValue(value, "ScreenPosition");
				}
			}
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x06000458 RID: 1112 RVA: 0x00011D26 File Offset: 0x0000FF26
		// (set) Token: 0x06000459 RID: 1113 RVA: 0x00011D2E File Offset: 0x0000FF2E
		[DataSourceProperty]
		public int AlarmProgress
		{
			get
			{
				return this._alarmProgress;
			}
			set
			{
				if (value != this._alarmProgress)
				{
					this._alarmProgress = value;
					base.OnPropertyChangedWithValue(value, "AlarmProgress");
				}
			}
		}

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x0600045A RID: 1114 RVA: 0x00011D4C File Offset: 0x0000FF4C
		// (set) Token: 0x0600045B RID: 1115 RVA: 0x00011D54 File Offset: 0x0000FF54
		[DataSourceProperty]
		public string AlarmState
		{
			get
			{
				return this._alarmState;
			}
			set
			{
				if (value != this._alarmState)
				{
					this._alarmState = value;
					base.OnPropertyChangedWithValue<string>(value, "AlarmState");
				}
			}
		}

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x0600045C RID: 1116 RVA: 0x00011D77 File Offset: 0x0000FF77
		// (set) Token: 0x0600045D RID: 1117 RVA: 0x00011D7F File Offset: 0x0000FF7F
		[DataSourceProperty]
		public string OffenseTypeIdentifier
		{
			get
			{
				return this._offenseTypeIdentifier;
			}
			set
			{
				if (value != this._offenseTypeIdentifier)
				{
					this._offenseTypeIdentifier = value;
					base.OnPropertyChangedWithValue<string>(value, "OffenseTypeIdentifier");
				}
			}
		}

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x0600045E RID: 1118 RVA: 0x00011DA2 File Offset: 0x0000FFA2
		// (set) Token: 0x0600045F RID: 1119 RVA: 0x00011DAA File Offset: 0x0000FFAA
		[DataSourceProperty]
		public bool IsStealthModeEnabled
		{
			get
			{
				return this._isStealthModeEnabled;
			}
			set
			{
				if (value != this._isStealthModeEnabled)
				{
					this._isStealthModeEnabled = value;
					base.OnPropertyChangedWithValue(value, "IsStealthModeEnabled");
				}
			}
		}

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x06000460 RID: 1120 RVA: 0x00011DC8 File Offset: 0x0000FFC8
		// (set) Token: 0x06000461 RID: 1121 RVA: 0x00011DD0 File Offset: 0x0000FFD0
		[DataSourceProperty]
		public bool IsSuspicious
		{
			get
			{
				return this._isSuspicious;
			}
			set
			{
				if (value != this._isSuspicious)
				{
					this._isSuspicious = value;
					base.OnPropertyChangedWithValue(value, "IsSuspicious");
				}
			}
		}

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x06000462 RID: 1122 RVA: 0x00011DEE File Offset: 0x0000FFEE
		// (set) Token: 0x06000463 RID: 1123 RVA: 0x00011DF6 File Offset: 0x0000FFF6
		[DataSourceProperty]
		public bool IsTarget
		{
			get
			{
				return this._isTarget;
			}
			set
			{
				if (value != this._isTarget)
				{
					this._isTarget = value;
					base.OnPropertyChangedWithValue(value, "IsTarget");
				}
			}
		}

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x06000464 RID: 1124 RVA: 0x00011E14 File Offset: 0x00010014
		// (set) Token: 0x06000465 RID: 1125 RVA: 0x00011E1C File Offset: 0x0001001C
		[DataSourceProperty]
		public bool IsInVision
		{
			get
			{
				return this._isInVision;
			}
			set
			{
				if (value != this._isInVision)
				{
					this._isInVision = value;
					base.OnPropertyChangedWithValue(value, "IsInVision");
				}
			}
		}

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x06000466 RID: 1126 RVA: 0x00011E3A File Offset: 0x0001003A
		// (set) Token: 0x06000467 RID: 1127 RVA: 0x00011E42 File Offset: 0x00010042
		[DataSourceProperty]
		public bool IsInVisibilityRange
		{
			get
			{
				return this._isInVisibilityRange;
			}
			set
			{
				if (value != this._isInVisibilityRange)
				{
					this._isInVisibilityRange = value;
					base.OnPropertyChangedWithValue(value, "IsInVisibilityRange");
				}
			}
		}

		// Token: 0x04000234 RID: 564
		private Camera _missionCamera;

		// Token: 0x04000236 RID: 566
		private MissionDisguiseMarkerItemVM.AgentAlarmStateEnum _activeAlarmState;

		// Token: 0x04000237 RID: 567
		private MissionDisguiseMarkerItemVM.AgentStealthOffenseType _offenseType;

		// Token: 0x04000238 RID: 568
		private Vec2 _screenPosition;

		// Token: 0x04000239 RID: 569
		private int _alarmProgress;

		// Token: 0x0400023A RID: 570
		private string _alarmState;

		// Token: 0x0400023B RID: 571
		private string _offenseTypeIdentifier;

		// Token: 0x0400023C RID: 572
		private bool _isStealthModeEnabled;

		// Token: 0x0400023D RID: 573
		private bool _isSuspicious;

		// Token: 0x0400023E RID: 574
		private bool _isTarget;

		// Token: 0x0400023F RID: 575
		private bool _isInVision;

		// Token: 0x04000240 RID: 576
		private bool _isInVisibilityRange;

		// Token: 0x020000A6 RID: 166
		public enum AgentAlarmStateEnum
		{
			// Token: 0x040003EF RID: 1007
			None = -1,
			// Token: 0x040003F0 RID: 1008
			Alarmed,
			// Token: 0x040003F1 RID: 1009
			Cautious,
			// Token: 0x040003F2 RID: 1010
			PatrollingCautious,
			// Token: 0x040003F3 RID: 1011
			Suspicious,
			// Token: 0x040003F4 RID: 1012
			Visible
		}

		// Token: 0x020000A7 RID: 167
		public enum AgentStealthOffenseType
		{
			// Token: 0x040003F6 RID: 1014
			None = -1,
			// Token: 0x040003F7 RID: 1015
			Default,
			// Token: 0x040003F8 RID: 1016
			Visible,
			// Token: 0x040003F9 RID: 1017
			Suspicious
		}
	}
}
