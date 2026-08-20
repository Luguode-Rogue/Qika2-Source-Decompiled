using System;
using System.Numerics;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;
using TaleWorlds.TwoDimension;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Mission
{
	// Token: 0x020000DF RID: 223
	public class FormationMarkerListPanel : ListPanel
	{
		// Token: 0x170003FE RID: 1022
		// (get) Token: 0x06000B77 RID: 2935 RVA: 0x0001FF89 File Offset: 0x0001E189
		// (set) Token: 0x06000B78 RID: 2936 RVA: 0x0001FF91 File Offset: 0x0001E191
		public float FarScaleTarget { get; set; } = 0.5f;

		// Token: 0x170003FF RID: 1023
		// (get) Token: 0x06000B79 RID: 2937 RVA: 0x0001FF9A File Offset: 0x0001E19A
		// (set) Token: 0x06000B7A RID: 2938 RVA: 0x0001FFA2 File Offset: 0x0001E1A2
		public float CloseScaleTarget { get; set; } = 1.4f;

		// Token: 0x06000B7B RID: 2939 RVA: 0x0001FFAC File Offset: 0x0001E1AC
		public FormationMarkerListPanel(UIContext context) : base(context)
		{
		}

		// Token: 0x06000B7C RID: 2940 RVA: 0x0002001C File Offset: 0x0001E21C
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			float amount = MathF.Clamp(dt * 12f, 0f, 1f);
			if (this._isMarkersDirty)
			{
				Sprite sprite = null;
				if (!string.IsNullOrEmpty(this.MarkerType) && this.IconBrush != null)
				{
					BrushLayer layer = this.IconBrush.GetLayer(this.MarkerType);
					sprite = ((layer != null) ? layer.Sprite : null);
				}
				if (sprite != null && this.FormationTypeMarker != null)
				{
					this.FormationTypeMarker.Sprite = sprite;
				}
				else
				{
					Debug.FailedAssert("Couldn't find formation marker type image", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade.GauntletUI.Widgets\\Mission\\FormationMarkerListPanel.cs", "OnLateUpdate", 47);
				}
				if (this.TeamTypeMarker != null)
				{
					this.TeamTypeMarker.RegisterBrushStatesOfWidget();
					if (this.TeamType == 0)
					{
						this.TeamTypeMarker.SetState("Player");
					}
					else if (this.TeamType == 1)
					{
						this.TeamTypeMarker.SetState("Ally");
					}
					else
					{
						this.TeamTypeMarker.SetState("Enemy");
					}
				}
				this._isMarkersDirty = false;
			}
			if (this.IsMarkerEnabled)
			{
				float num = this.GetDistanceRelatedAlphaTarget(this.Distance);
				if (!this.IsActive)
				{
					num *= 0.5f;
				}
				this.SetGlobalAlphaRecursively(num);
				if (!this._markerDefaultSize.IsValid)
				{
					this._markerDefaultSize = new Vec2(this.TeamTypeMarker.SuggestedWidth, this.TeamTypeMarker.SuggestedHeight);
				}
				float distanceRelatedScale = this.GetDistanceRelatedScale(this.Distance);
				this.TeamTypeMarker.SuggestedWidth = this._markerDefaultSize.X * distanceRelatedScale;
				this.TeamTypeMarker.SuggestedHeight = this._markerDefaultSize.Y * distanceRelatedScale;
			}
			else
			{
				float alphaFactor = MathF.Lerp(base.AlphaFactor, 0f, amount, 1E-05f);
				this.SetGlobalAlphaRecursively(alphaFactor);
			}
			if ((double)base.AlphaFactor > 0.05)
			{
				this.UpdateScreenPosition();
				return;
			}
			base.IsVisible = false;
		}

		// Token: 0x06000B7D RID: 2941 RVA: 0x000201F4 File Offset: 0x0001E3F4
		private void UpdateScreenPosition()
		{
			float num = this.Position.X - base.Size.X / 2f;
			float num2 = this.Position.X + base.Size.X / 2f;
			float num3 = this.Position.Y - base.Size.Y / 2f;
			float num4 = this.Position.Y + base.Size.Y / 2f;
			bool flag = this.WSign > 0 && num > 0f && num2 < base.Context.EventManager.PageSize.X && num3 > 0f && num4 < base.Context.EventManager.PageSize.Y;
			bool flag2 = this.WSign > 0 && (num2 > 0f || num < base.Context.EventManager.PageSize.X) && (num4 > 0f || num3 < base.Context.EventManager.PageSize.Y);
			if (!flag && this.IsTargetingAFormation)
			{
				base.IsVisible = true;
				Vec2 vec = new Vec2(num, num3);
				Vector2 vector = base.Context.EventManager.PageSize - base.Size;
				Vec2 vec2 = vector / 2f;
				vec -= vec2;
				if (this.WSign < 0)
				{
					vec *= -1f;
				}
				float radian = Mathf.Atan2(vec.y, vec.x) - 1.5707964f;
				float num5 = Mathf.Cos(radian);
				float num6 = Mathf.Sin(radian);
				float num7 = num5 / num6;
				Vec2 vec3 = vec2 * 1f;
				vec = ((num5 > 0f) ? new Vec2(-vec3.y / num7, vec2.y) : new Vec2(vec3.y / num7, -vec2.y));
				if (vec.x > vec3.x)
				{
					vec = new Vec2(vec3.x, -vec3.x * num7);
				}
				else if (vec.x < -vec3.x)
				{
					vec = new Vec2(-vec3.x, vec3.x * num7);
				}
				vec += vec2;
				base.ScaledPositionXOffset = Mathf.Clamp(vec.x, 0f, vector.X);
				base.ScaledPositionYOffset = Mathf.Clamp(vec.y, 0f, vector.Y);
				return;
			}
			if (flag || flag2)
			{
				base.IsVisible = true;
				base.ScaledPositionXOffset = num;
				base.ScaledPositionYOffset = num3;
				return;
			}
			base.IsVisible = false;
		}

		// Token: 0x06000B7E RID: 2942 RVA: 0x000204D8 File Offset: 0x0001E6D8
		private float GetDistanceRelatedScale(float distance)
		{
			if (this.ShowDistanceTexts)
			{
				return 1f;
			}
			if (distance > this.FarDistanceCutoff)
			{
				return this.FarScaleTarget;
			}
			if (distance <= this.FarDistanceCutoff && distance >= this.CloseDistanceCutoff)
			{
				float amount = (float)Math.Pow((double)((distance - this.CloseDistanceCutoff) / (this.FarDistanceCutoff - this.CloseDistanceCutoff)), 0.3333333333333333);
				return MathF.Clamp(MathF.Lerp(this.CloseScaleTarget, this.FarScaleTarget, amount, 1E-05f), this.FarScaleTarget, this.CloseScaleTarget);
			}
			return this.CloseScaleTarget;
		}

		// Token: 0x06000B7F RID: 2943 RVA: 0x0002056C File Offset: 0x0001E76C
		private float GetDistanceRelatedAlphaTarget(float distance)
		{
			if (distance > this.FarDistanceCutoff)
			{
				return this.FarAlphaTarget;
			}
			if (distance <= this.FarDistanceCutoff && distance >= this.CloseDistanceCutoff)
			{
				float amount = (float)Math.Pow((double)((distance - this.CloseDistanceCutoff) / (this.FarDistanceCutoff - this.CloseDistanceCutoff)), 0.3333333333333333);
				return MathF.Clamp(MathF.Lerp(1f, this.FarAlphaTarget, amount, 1E-05f), this.FarAlphaTarget, 1f);
			}
			if (distance < this.CloseDistanceCutoff && distance > this.CloseDistanceCutoff - this.ClosestFadeoutRange)
			{
				float amount2 = (distance - (this.CloseDistanceCutoff - this.ClosestFadeoutRange)) / this.ClosestFadeoutRange;
				return MathF.Lerp(0f, 1f, amount2, 1E-05f);
			}
			return 0f;
		}

		// Token: 0x17000400 RID: 1024
		// (get) Token: 0x06000B80 RID: 2944 RVA: 0x00020634 File Offset: 0x0001E834
		// (set) Token: 0x06000B81 RID: 2945 RVA: 0x0002063C File Offset: 0x0001E83C
		[DataSourceProperty]
		public bool IsMarkerEnabled
		{
			get
			{
				return this._isMarkerEnabled;
			}
			set
			{
				if (this._isMarkerEnabled != value)
				{
					this._isMarkerEnabled = value;
					base.OnPropertyChanged(value, "IsMarkerEnabled");
				}
			}
		}

		// Token: 0x17000401 RID: 1025
		// (get) Token: 0x06000B82 RID: 2946 RVA: 0x0002065A File Offset: 0x0001E85A
		// (set) Token: 0x06000B83 RID: 2947 RVA: 0x00020662 File Offset: 0x0001E862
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
					base.OnPropertyChanged(value, "IsTargetingAFormation");
				}
			}
		}

		// Token: 0x17000402 RID: 1026
		// (get) Token: 0x06000B84 RID: 2948 RVA: 0x00020680 File Offset: 0x0001E880
		// (set) Token: 0x06000B85 RID: 2949 RVA: 0x00020688 File Offset: 0x0001E888
		[DataSourceProperty]
		public bool IsActive
		{
			get
			{
				return this._isActive;
			}
			set
			{
				if (this._isActive != value)
				{
					this._isActive = value;
					base.OnPropertyChanged(value, "IsActive");
				}
			}
		}

		// Token: 0x17000403 RID: 1027
		// (get) Token: 0x06000B86 RID: 2950 RVA: 0x000206A6 File Offset: 0x0001E8A6
		// (set) Token: 0x06000B87 RID: 2951 RVA: 0x000206AE File Offset: 0x0001E8AE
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
					base.OnPropertyChanged(value, "ShowDistanceTexts");
				}
			}
		}

		// Token: 0x17000404 RID: 1028
		// (get) Token: 0x06000B88 RID: 2952 RVA: 0x000206CC File Offset: 0x0001E8CC
		// (set) Token: 0x06000B89 RID: 2953 RVA: 0x000206D4 File Offset: 0x0001E8D4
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
					base.OnPropertyChanged(value, "TeamType");
					this._isMarkersDirty = true;
				}
			}
		}

		// Token: 0x17000405 RID: 1029
		// (get) Token: 0x06000B8A RID: 2954 RVA: 0x000206F9 File Offset: 0x0001E8F9
		// (set) Token: 0x06000B8B RID: 2955 RVA: 0x00020701 File Offset: 0x0001E901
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
					base.OnPropertyChanged(value, "WSign");
				}
			}
		}

		// Token: 0x17000406 RID: 1030
		// (get) Token: 0x06000B8C RID: 2956 RVA: 0x0002071F File Offset: 0x0001E91F
		// (set) Token: 0x06000B8D RID: 2957 RVA: 0x00020727 File Offset: 0x0001E927
		[DataSourceProperty]
		public float Distance
		{
			get
			{
				return this._distance;
			}
			set
			{
				if (this._distance != value)
				{
					this._distance = value;
					base.OnPropertyChanged(value, "Distance");
				}
			}
		}

		// Token: 0x17000407 RID: 1031
		// (get) Token: 0x06000B8E RID: 2958 RVA: 0x00020745 File Offset: 0x0001E945
		// (set) Token: 0x06000B8F RID: 2959 RVA: 0x0002074D File Offset: 0x0001E94D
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
					base.OnPropertyChanged(value, "FarAlphaTarget");
				}
			}
		}

		// Token: 0x17000408 RID: 1032
		// (get) Token: 0x06000B90 RID: 2960 RVA: 0x0002076B File Offset: 0x0001E96B
		// (set) Token: 0x06000B91 RID: 2961 RVA: 0x00020773 File Offset: 0x0001E973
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
					base.OnPropertyChanged(value, "FarDistanceCutoff");
				}
			}
		}

		// Token: 0x17000409 RID: 1033
		// (get) Token: 0x06000B92 RID: 2962 RVA: 0x00020791 File Offset: 0x0001E991
		// (set) Token: 0x06000B93 RID: 2963 RVA: 0x00020799 File Offset: 0x0001E999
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
					base.OnPropertyChanged(value, "CloseDistanceCutoff");
				}
			}
		}

		// Token: 0x1700040A RID: 1034
		// (get) Token: 0x06000B94 RID: 2964 RVA: 0x000207B7 File Offset: 0x0001E9B7
		// (set) Token: 0x06000B95 RID: 2965 RVA: 0x000207BF File Offset: 0x0001E9BF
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
					base.OnPropertyChanged(value, "ClosestFadeoutRange");
				}
			}
		}

		// Token: 0x1700040B RID: 1035
		// (get) Token: 0x06000B96 RID: 2966 RVA: 0x000207DD File Offset: 0x0001E9DD
		// (set) Token: 0x06000B97 RID: 2967 RVA: 0x000207E5 File Offset: 0x0001E9E5
		[DataSourceProperty]
		public string MarkerType
		{
			get
			{
				return this._markerType;
			}
			set
			{
				if (this._markerType != value)
				{
					this._markerType = value;
					base.OnPropertyChanged<string>(value, "MarkerType");
					this._isMarkersDirty = true;
				}
			}
		}

		// Token: 0x1700040C RID: 1036
		// (get) Token: 0x06000B98 RID: 2968 RVA: 0x0002080F File Offset: 0x0001EA0F
		// (set) Token: 0x06000B99 RID: 2969 RVA: 0x00020817 File Offset: 0x0001EA17
		[DataSourceProperty]
		public Vec2 Position
		{
			get
			{
				return this._position;
			}
			set
			{
				if (this._position != value)
				{
					this._position = value;
					base.OnPropertyChanged(value, "Position");
				}
			}
		}

		// Token: 0x1700040D RID: 1037
		// (get) Token: 0x06000B9A RID: 2970 RVA: 0x0002083A File Offset: 0x0001EA3A
		// (set) Token: 0x06000B9B RID: 2971 RVA: 0x00020842 File Offset: 0x0001EA42
		[DataSourceProperty]
		public Brush IconBrush
		{
			get
			{
				return this._iconBrush;
			}
			set
			{
				if (this._iconBrush != value)
				{
					this._iconBrush = value;
					base.OnPropertyChanged<Brush>(value, "IconBrush");
				}
			}
		}

		// Token: 0x1700040E RID: 1038
		// (get) Token: 0x06000B9C RID: 2972 RVA: 0x00020860 File Offset: 0x0001EA60
		// (set) Token: 0x06000B9D RID: 2973 RVA: 0x00020868 File Offset: 0x0001EA68
		[DataSourceProperty]
		public Widget FormationTypeMarker
		{
			get
			{
				return this._formationTypeMarker;
			}
			set
			{
				if (this._formationTypeMarker != value)
				{
					this._formationTypeMarker = value;
					base.OnPropertyChanged<Widget>(value, "FormationTypeMarker");
					this._isMarkersDirty = true;
				}
			}
		}

		// Token: 0x1700040F RID: 1039
		// (get) Token: 0x06000B9E RID: 2974 RVA: 0x0002088D File Offset: 0x0001EA8D
		// (set) Token: 0x06000B9F RID: 2975 RVA: 0x00020895 File Offset: 0x0001EA95
		[DataSourceProperty]
		public Widget TeamTypeMarker
		{
			get
			{
				return this._teamTypeMarker;
			}
			set
			{
				if (this._teamTypeMarker != value)
				{
					this._teamTypeMarker = value;
					base.OnPropertyChanged<Widget>(value, "TeamTypeMarker");
					this._isMarkersDirty = true;
				}
			}
		}

		// Token: 0x17000410 RID: 1040
		// (get) Token: 0x06000BA0 RID: 2976 RVA: 0x000208BA File Offset: 0x0001EABA
		// (set) Token: 0x06000BA1 RID: 2977 RVA: 0x000208C2 File Offset: 0x0001EAC2
		[DataSourceProperty]
		public TextWidget NameTextWidget
		{
			get
			{
				return this._nameTextWidget;
			}
			set
			{
				if (this._nameTextWidget != value)
				{
					this._nameTextWidget = value;
					base.OnPropertyChanged<TextWidget>(value, "NameTextWidget");
				}
			}
		}

		// Token: 0x0400052C RID: 1324
		private bool _isMarkersDirty = true;

		// Token: 0x0400052D RID: 1325
		private Vec2 _markerDefaultSize = Vec2.Invalid;

		// Token: 0x0400052E RID: 1326
		private bool _isMarkerEnabled;

		// Token: 0x0400052F RID: 1327
		private bool _isTargetingAFormation;

		// Token: 0x04000530 RID: 1328
		public bool _showDistanceTexts;

		// Token: 0x04000531 RID: 1329
		private bool _isActive = true;

		// Token: 0x04000532 RID: 1330
		private int _teamType;

		// Token: 0x04000533 RID: 1331
		private int _wSign;

		// Token: 0x04000534 RID: 1332
		private float _distance;

		// Token: 0x04000535 RID: 1333
		private float _farAlphaTarget = 0.2f;

		// Token: 0x04000536 RID: 1334
		private float _farDistanceCutoff = 50f;

		// Token: 0x04000537 RID: 1335
		private float _closeDistanceCutoff = 25f;

		// Token: 0x04000538 RID: 1336
		private float _closestFadeoutRange = 3f;

		// Token: 0x04000539 RID: 1337
		private string _markerType;

		// Token: 0x0400053A RID: 1338
		private Vec2 _position;

		// Token: 0x0400053B RID: 1339
		private Brush _iconBrush;

		// Token: 0x0400053C RID: 1340
		private Widget _formationTypeMarker;

		// Token: 0x0400053D RID: 1341
		private Widget _teamTypeMarker;

		// Token: 0x0400053E RID: 1342
		private TextWidget _nameTextWidget;
	}
}
