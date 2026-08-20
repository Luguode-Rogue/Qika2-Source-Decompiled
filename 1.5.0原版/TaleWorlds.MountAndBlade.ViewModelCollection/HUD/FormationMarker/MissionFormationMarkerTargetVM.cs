using System;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.ViewModelCollection.HUD.FormationMarker
{
	// Token: 0x02000061 RID: 97
	public class MissionFormationMarkerTargetVM : ViewModel
	{
		// Token: 0x1700023B RID: 571
		// (get) Token: 0x0600079B RID: 1947 RVA: 0x0001AB9A File Offset: 0x00018D9A
		// (set) Token: 0x0600079C RID: 1948 RVA: 0x0001ABA2 File Offset: 0x00018DA2
		public Formation Formation { get; private set; }

		// Token: 0x0600079D RID: 1949 RVA: 0x0001ABAC File Offset: 0x00018DAC
		public MissionFormationMarkerTargetVM(Formation formation)
		{
			this.Formation = formation;
			this.FormationType = MissionFormationMarkerTargetVM.GetFormationType(this.Formation.RepresentativeClass);
			if (this.Formation.Team.IsPlayerTeam)
			{
				this.TeamType = 0;
				return;
			}
			if (this.Formation.Team.IsPlayerAlly)
			{
				this.TeamType = 1;
				return;
			}
			this.TeamType = 2;
		}

		// Token: 0x0600079E RID: 1950 RVA: 0x0001AC43 File Offset: 0x00018E43
		public void Refresh()
		{
			this.Size = this.Formation.CountOfUnits;
		}

		// Token: 0x0600079F RID: 1951 RVA: 0x0001AC56 File Offset: 0x00018E56
		public void SetTargetedState(bool isFocused, bool isTargetingAFormation)
		{
			this.IsCenterOfFocus = isFocused;
			this.IsTargetingAFormation = isTargetingAFormation;
		}

		// Token: 0x060007A0 RID: 1952 RVA: 0x0001AC68 File Offset: 0x00018E68
		public static string GetFormationType(FormationClass formationType)
		{
			switch (formationType)
			{
			case FormationClass.Infantry:
				return "Infantry_Light";
			case FormationClass.Ranged:
				return "Archer_Light";
			case FormationClass.Cavalry:
				return "Cavalry_Light";
			case FormationClass.HorseArcher:
				return "HorseArcher_Light";
			case FormationClass.NumberOfDefaultFormations:
			case FormationClass.HeavyInfantry:
			case FormationClass.NumberOfRegularFormations:
			case FormationClass.Bodyguard:
			case FormationClass.NumberOfAllFormations:
				return "Infantry_Heavy";
			case FormationClass.LightCavalry:
				return "Cavalry_Light";
			case FormationClass.HeavyCavalry:
				return "Cavalry_Heavy";
			default:
				return "None";
			}
		}

		// Token: 0x1700023C RID: 572
		// (get) Token: 0x060007A1 RID: 1953 RVA: 0x0001ACD8 File Offset: 0x00018ED8
		// (set) Token: 0x060007A2 RID: 1954 RVA: 0x0001ACE0 File Offset: 0x00018EE0
		[DataSourceProperty]
		public bool IsEnabled
		{
			get
			{
				return this._isEnabled;
			}
			set
			{
				if (this._isEnabled != value)
				{
					this._isEnabled = value;
					base.OnPropertyChangedWithValue(value, "IsEnabled");
				}
			}
		}

		// Token: 0x1700023D RID: 573
		// (get) Token: 0x060007A3 RID: 1955 RVA: 0x0001ACFE File Offset: 0x00018EFE
		// (set) Token: 0x060007A4 RID: 1956 RVA: 0x0001AD06 File Offset: 0x00018F06
		[DataSourceProperty]
		public bool IsCenterOfFocus
		{
			get
			{
				return this._isCenterOfFocus;
			}
			set
			{
				if (this._isCenterOfFocus != value)
				{
					this._isCenterOfFocus = value;
					base.OnPropertyChangedWithValue(value, "IsCenterOfFocus");
				}
			}
		}

		// Token: 0x1700023E RID: 574
		// (get) Token: 0x060007A5 RID: 1957 RVA: 0x0001AD24 File Offset: 0x00018F24
		// (set) Token: 0x060007A6 RID: 1958 RVA: 0x0001AD2C File Offset: 0x00018F2C
		[DataSourceProperty]
		public bool IsFormationTargetRelevant
		{
			get
			{
				return this._isFormationTargetRelevant;
			}
			set
			{
				if (this._isFormationTargetRelevant != value)
				{
					this._isFormationTargetRelevant = value;
					base.OnPropertyChangedWithValue(value, "IsFormationTargetRelevant");
				}
			}
		}

		// Token: 0x1700023F RID: 575
		// (get) Token: 0x060007A7 RID: 1959 RVA: 0x0001AD4A File Offset: 0x00018F4A
		// (set) Token: 0x060007A8 RID: 1960 RVA: 0x0001AD52 File Offset: 0x00018F52
		[DataSourceProperty]
		public bool IsTargetingAFormation
		{
			get
			{
				return this._isTargetingAFormation;
			}
			set
			{
				if (this._isTargetingAFormation != value)
				{
					this._isTargetingAFormation = value;
					base.OnPropertyChangedWithValue(value, "IsTargetingAFormation");
				}
			}
		}

		// Token: 0x17000240 RID: 576
		// (get) Token: 0x060007A9 RID: 1961 RVA: 0x0001AD70 File Offset: 0x00018F70
		// (set) Token: 0x060007AA RID: 1962 RVA: 0x0001AD78 File Offset: 0x00018F78
		[DataSourceProperty]
		public bool ShowDistanceTexts
		{
			get
			{
				return this._showDistanceTexts;
			}
			set
			{
				if (this._showDistanceTexts != value)
				{
					this._showDistanceTexts = value;
					base.OnPropertyChangedWithValue(value, "ShowDistanceTexts");
				}
			}
		}

		// Token: 0x17000241 RID: 577
		// (get) Token: 0x060007AB RID: 1963 RVA: 0x0001AD96 File Offset: 0x00018F96
		// (set) Token: 0x060007AC RID: 1964 RVA: 0x0001AD9E File Offset: 0x00018F9E
		[DataSourceProperty]
		public string FormationType
		{
			get
			{
				return this._formationType;
			}
			set
			{
				if (this._formationType != value)
				{
					this._formationType = value;
					base.OnPropertyChangedWithValue<string>(value, "FormationType");
				}
			}
		}

		// Token: 0x17000242 RID: 578
		// (get) Token: 0x060007AD RID: 1965 RVA: 0x0001ADC1 File Offset: 0x00018FC1
		// (set) Token: 0x060007AE RID: 1966 RVA: 0x0001ADC9 File Offset: 0x00018FC9
		[DataSourceProperty]
		public int TeamType
		{
			get
			{
				return this._teamType;
			}
			set
			{
				if (this._teamType != value)
				{
					this._teamType = value;
					base.OnPropertyChangedWithValue(value, "TeamType");
				}
			}
		}

		// Token: 0x17000243 RID: 579
		// (get) Token: 0x060007AF RID: 1967 RVA: 0x0001ADE7 File Offset: 0x00018FE7
		// (set) Token: 0x060007B0 RID: 1968 RVA: 0x0001ADEF File Offset: 0x00018FEF
		[DataSourceProperty]
		public Vec2 ScreenPosition
		{
			get
			{
				return this._screenPosition;
			}
			set
			{
				if (value.x != this._screenPosition.x || value.y != this._screenPosition.y)
				{
					this._screenPosition = value;
					base.OnPropertyChangedWithValue(value, "ScreenPosition");
				}
			}
		}

		// Token: 0x17000244 RID: 580
		// (get) Token: 0x060007B1 RID: 1969 RVA: 0x0001AE2A File Offset: 0x0001902A
		// (set) Token: 0x060007B2 RID: 1970 RVA: 0x0001AE32 File Offset: 0x00019032
		[DataSourceProperty]
		public float Distance
		{
			get
			{
				return this._distance;
			}
			set
			{
				if (this._distance != value && !float.IsNaN(value))
				{
					this._distance = value;
					base.OnPropertyChangedWithValue(value, "Distance");
				}
			}
		}

		// Token: 0x17000245 RID: 581
		// (get) Token: 0x060007B3 RID: 1971 RVA: 0x0001AE58 File Offset: 0x00019058
		// (set) Token: 0x060007B4 RID: 1972 RVA: 0x0001AE60 File Offset: 0x00019060
		[DataSourceProperty]
		public string DistanceText
		{
			get
			{
				return this._distanceText;
			}
			set
			{
				if (this._distanceText != value)
				{
					this._distanceText = value;
					base.OnPropertyChangedWithValue<string>(value, "DistanceText");
				}
			}
		}

		// Token: 0x17000246 RID: 582
		// (get) Token: 0x060007B5 RID: 1973 RVA: 0x0001AE83 File Offset: 0x00019083
		// (set) Token: 0x060007B6 RID: 1974 RVA: 0x0001AE8B File Offset: 0x0001908B
		[DataSourceProperty]
		public int Size
		{
			get
			{
				return this._size;
			}
			set
			{
				if (this._size != value)
				{
					this._size = value;
					base.OnPropertyChangedWithValue(value, "Size");
				}
			}
		}

		// Token: 0x17000247 RID: 583
		// (get) Token: 0x060007B7 RID: 1975 RVA: 0x0001AEA9 File Offset: 0x000190A9
		// (set) Token: 0x060007B8 RID: 1976 RVA: 0x0001AEB1 File Offset: 0x000190B1
		[DataSourceProperty]
		public int WSign
		{
			get
			{
				return this._wSign;
			}
			set
			{
				if (this._wSign != value)
				{
					this._wSign = value;
					base.OnPropertyChangedWithValue(value, "WSign");
				}
			}
		}

		// Token: 0x17000248 RID: 584
		// (get) Token: 0x060007B9 RID: 1977 RVA: 0x0001AECF File Offset: 0x000190CF
		// (set) Token: 0x060007BA RID: 1978 RVA: 0x0001AED7 File Offset: 0x000190D7
		[DataSourceProperty]
		public float FarAlphaTarget
		{
			get
			{
				return this._farAlphaTarget;
			}
			set
			{
				if (this._farAlphaTarget != value)
				{
					this._farAlphaTarget = value;
					base.OnPropertyChangedWithValue(value, "FarAlphaTarget");
				}
			}
		}

		// Token: 0x17000249 RID: 585
		// (get) Token: 0x060007BB RID: 1979 RVA: 0x0001AEF5 File Offset: 0x000190F5
		// (set) Token: 0x060007BC RID: 1980 RVA: 0x0001AEFD File Offset: 0x000190FD
		[DataSourceProperty]
		public float FarDistanceCutoff
		{
			get
			{
				return this._farDistanceCutoff;
			}
			set
			{
				if (this._farDistanceCutoff != value)
				{
					this._farDistanceCutoff = value;
					base.OnPropertyChangedWithValue(value, "FarDistanceCutoff");
				}
			}
		}

		// Token: 0x1700024A RID: 586
		// (get) Token: 0x060007BD RID: 1981 RVA: 0x0001AF1B File Offset: 0x0001911B
		// (set) Token: 0x060007BE RID: 1982 RVA: 0x0001AF23 File Offset: 0x00019123
		[DataSourceProperty]
		public float CloseDistanceCutoff
		{
			get
			{
				return this._closeDistanceCutoff;
			}
			set
			{
				if (this._closeDistanceCutoff != value)
				{
					this._closeDistanceCutoff = value;
					base.OnPropertyChangedWithValue(value, "CloseDistanceCutoff");
				}
			}
		}

		// Token: 0x1700024B RID: 587
		// (get) Token: 0x060007BF RID: 1983 RVA: 0x0001AF41 File Offset: 0x00019141
		// (set) Token: 0x060007C0 RID: 1984 RVA: 0x0001AF49 File Offset: 0x00019149
		[DataSourceProperty]
		public float ClosestFadeoutRange
		{
			get
			{
				return this._closestFadeoutRange;
			}
			set
			{
				if (this._closestFadeoutRange != value)
				{
					this._closestFadeoutRange = value;
					base.OnPropertyChangedWithValue(value, "ClosestFadeoutRange");
				}
			}
		}

		// Token: 0x04000365 RID: 869
		private Vec2 _screenPosition;

		// Token: 0x04000366 RID: 870
		private float _distance;

		// Token: 0x04000367 RID: 871
		private string _distanceText;

		// Token: 0x04000368 RID: 872
		private bool _isEnabled;

		// Token: 0x04000369 RID: 873
		private bool _isCenterOfFocus;

		// Token: 0x0400036A RID: 874
		private bool _isFormationTargetRelevant;

		// Token: 0x0400036B RID: 875
		private bool _isTargetingAFormation;

		// Token: 0x0400036C RID: 876
		private bool _showDistanceTexts;

		// Token: 0x0400036D RID: 877
		private int _teamType;

		// Token: 0x0400036E RID: 878
		private int _size;

		// Token: 0x0400036F RID: 879
		private int _wSign;

		// Token: 0x04000370 RID: 880
		private string _formationType;

		// Token: 0x04000371 RID: 881
		private float _farAlphaTarget = 0.7f;

		// Token: 0x04000372 RID: 882
		private float _farDistanceCutoff = 500f;

		// Token: 0x04000373 RID: 883
		private float _closeDistanceCutoff = 10f;

		// Token: 0x04000374 RID: 884
		private float _closestFadeoutRange = 5f;

		// Token: 0x020000F1 RID: 241
		public enum TeamTypes
		{
			// Token: 0x04000685 RID: 1669
			PlayerTeam,
			// Token: 0x04000686 RID: 1670
			PlayerAllyTeam,
			// Token: 0x04000687 RID: 1671
			EnemyTeam
		}
	}
}
