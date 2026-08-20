using System;
using System.Collections.Generic;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.GauntletUI.ExtraWidgets;
using TaleWorlds.Library;
using TaleWorlds.TwoDimension;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Mission
{
	// Token: 0x020000D5 RID: 213
	public class AgentHealthWidget : Widget
	{
		// Token: 0x06000AEB RID: 2795 RVA: 0x0001EB77 File Offset: 0x0001CD77
		public AgentHealthWidget(UIContext context) : base(context)
		{
			this._healthDrops = new List<AgentHealthWidget.HealthDropData>();
			this.CheckVisibility();
		}

		// Token: 0x06000AEC RID: 2796 RVA: 0x0001EBA8 File Offset: 0x0001CDA8
		private void CreateHealthDrop(Widget container, float previousHealthRatio, float currentHealthRatio)
		{
			float num = container.Size.X / base._scaleToUse;
			float suggestedWidth = Mathf.Ceil(num * (previousHealthRatio - currentHealthRatio));
			float positionXOffset = Mathf.Floor(num * currentHealthRatio);
			BrushWidget brushWidget = new BrushWidget(base.Context);
			brushWidget.WidthSizePolicy = SizePolicy.Fixed;
			brushWidget.HeightSizePolicy = SizePolicy.Fixed;
			brushWidget.Brush = this.HealthDropBrush;
			brushWidget.SuggestedWidth = suggestedWidth;
			brushWidget.SuggestedHeight = (float)brushWidget.ReadOnlyBrush.Sprite.Height;
			brushWidget.HorizontalAlignment = HorizontalAlignment.Left;
			brushWidget.VerticalAlignment = VerticalAlignment.Center;
			brushWidget.PositionXOffset = positionXOffset;
			brushWidget.ParentWidget = container;
			this._healthDrops.Add(new AgentHealthWidget.HealthDropData(brushWidget, this.AnimationDelay + this.AnimationDuration));
		}

		// Token: 0x06000AED RID: 2797 RVA: 0x0001EC58 File Offset: 0x0001CE58
		protected override void OnUpdate(float dt)
		{
			base.OnUpdate(dt);
			if (this.HealthBar != null)
			{
				this.HealthBar.MaxAmount = this.MaxHealth;
				this.HealthBar.InitialAmount = this.Health;
			}
			if (this.HealthDropContainer != null)
			{
				this.HandleHealthDrops(dt);
			}
			this.CheckVisibility();
		}

		// Token: 0x06000AEE RID: 2798 RVA: 0x0001ECAC File Offset: 0x0001CEAC
		private void HandleHealthDrops(float dt)
		{
			for (int i = this._healthDrops.Count - 1; i >= 0; i--)
			{
				AgentHealthWidget.HealthDropData healthDropData = this._healthDrops[i];
				healthDropData.LifeTime -= dt;
				if (healthDropData.LifeTime <= 0f)
				{
					this.HealthDropContainer.RemoveChild(healthDropData.Widget);
					this._healthDrops.RemoveAt(i);
				}
				else
				{
					float alphaFactor = Mathf.Min(1f, healthDropData.LifeTime / this.AnimationDuration);
					healthDropData.Widget.Brush.AlphaFactor = alphaFactor;
				}
			}
			float num = (this.MaxHealth != 0) ? ((float)this.Health / (float)this.MaxHealth) : 0f;
			num = MathF.Clamp(num, 0f, 1f);
			if (num != this._previousHealthRatio)
			{
				if (num > this._previousHealthRatio)
				{
					for (int j = this._healthDrops.Count - 1; j >= 0; j--)
					{
						this.HealthDropContainer.RemoveChild(this._healthDrops[j].Widget);
						this._healthDrops.RemoveAt(j);
					}
				}
				else if (base.IsVisible)
				{
					this.CreateHealthDrop(this.HealthDropContainer, this._previousHealthRatio, num);
				}
				this._previousHealthRatio = num;
			}
		}

		// Token: 0x06000AEF RID: 2799 RVA: 0x0001EDF0 File Offset: 0x0001CFF0
		private void CheckVisibility()
		{
			bool flag = this.ShowHealthBar;
			if (flag)
			{
				flag = ((float)this._health > 0f || this._healthDrops.Count > 0);
			}
			base.IsVisible = flag;
		}

		// Token: 0x170003CB RID: 971
		// (get) Token: 0x06000AF0 RID: 2800 RVA: 0x0001EE2E File Offset: 0x0001D02E
		// (set) Token: 0x06000AF1 RID: 2801 RVA: 0x0001EE36 File Offset: 0x0001D036
		[Editor(false)]
		public int Health
		{
			get
			{
				return this._health;
			}
			set
			{
				if (this._health != value)
				{
					this._health = value;
					base.OnPropertyChanged(value, "Health");
				}
			}
		}

		// Token: 0x170003CC RID: 972
		// (get) Token: 0x06000AF2 RID: 2802 RVA: 0x0001EE54 File Offset: 0x0001D054
		// (set) Token: 0x06000AF3 RID: 2803 RVA: 0x0001EE5C File Offset: 0x0001D05C
		[Editor(false)]
		public int MaxHealth
		{
			get
			{
				return this._maxHealth;
			}
			set
			{
				if (this._maxHealth != value)
				{
					this._maxHealth = value;
					base.OnPropertyChanged(value, "MaxHealth");
				}
			}
		}

		// Token: 0x170003CD RID: 973
		// (get) Token: 0x06000AF4 RID: 2804 RVA: 0x0001EE7A File Offset: 0x0001D07A
		// (set) Token: 0x06000AF5 RID: 2805 RVA: 0x0001EE82 File Offset: 0x0001D082
		[Editor(false)]
		public FillBarWidget HealthBar
		{
			get
			{
				return this._healthBar;
			}
			set
			{
				if (this._healthBar != value)
				{
					this._healthBar = value;
					base.OnPropertyChanged<FillBarWidget>(value, "HealthBar");
				}
			}
		}

		// Token: 0x170003CE RID: 974
		// (get) Token: 0x06000AF6 RID: 2806 RVA: 0x0001EEA0 File Offset: 0x0001D0A0
		// (set) Token: 0x06000AF7 RID: 2807 RVA: 0x0001EEA8 File Offset: 0x0001D0A8
		[Editor(false)]
		public Widget HealthDropContainer
		{
			get
			{
				return this._healthDropContainer;
			}
			set
			{
				if (this._healthDropContainer != value)
				{
					this._healthDropContainer = value;
					base.OnPropertyChanged<Widget>(value, "HealthDropContainer");
				}
			}
		}

		// Token: 0x170003CF RID: 975
		// (get) Token: 0x06000AF8 RID: 2808 RVA: 0x0001EEC6 File Offset: 0x0001D0C6
		// (set) Token: 0x06000AF9 RID: 2809 RVA: 0x0001EECE File Offset: 0x0001D0CE
		[Editor(false)]
		public Brush HealthDropBrush
		{
			get
			{
				return this._healthDropBrush;
			}
			set
			{
				if (this._healthDropBrush != value)
				{
					this._healthDropBrush = value;
					base.OnPropertyChanged<Brush>(value, "HealthDropBrush");
				}
			}
		}

		// Token: 0x170003D0 RID: 976
		// (get) Token: 0x06000AFA RID: 2810 RVA: 0x0001EEEC File Offset: 0x0001D0EC
		// (set) Token: 0x06000AFB RID: 2811 RVA: 0x0001EEF4 File Offset: 0x0001D0F4
		[Editor(false)]
		public bool ShowHealthBar
		{
			get
			{
				return this._showHealthBar;
			}
			set
			{
				if (this._showHealthBar != value)
				{
					this._showHealthBar = value;
					base.OnPropertyChanged(value, "ShowHealthBar");
				}
			}
		}

		// Token: 0x040004F1 RID: 1265
		private float AnimationDelay = 0.2f;

		// Token: 0x040004F2 RID: 1266
		private float AnimationDuration = 0.8f;

		// Token: 0x040004F3 RID: 1267
		private float _previousHealthRatio;

		// Token: 0x040004F4 RID: 1268
		private List<AgentHealthWidget.HealthDropData> _healthDrops;

		// Token: 0x040004F5 RID: 1269
		private int _health;

		// Token: 0x040004F6 RID: 1270
		private int _maxHealth;

		// Token: 0x040004F7 RID: 1271
		private bool _showHealthBar;

		// Token: 0x040004F8 RID: 1272
		private FillBarWidget _healthBar;

		// Token: 0x040004F9 RID: 1273
		private Widget _healthDropContainer;

		// Token: 0x040004FA RID: 1274
		private Brush _healthDropBrush;

		// Token: 0x020001BD RID: 445
		public class HealthDropData
		{
			// Token: 0x06001550 RID: 5456 RVA: 0x00039EFE File Offset: 0x000380FE
			public HealthDropData(BrushWidget widget, float lifeTime)
			{
				this.Widget = widget;
				this.LifeTime = lifeTime;
			}

			// Token: 0x04000A10 RID: 2576
			public BrushWidget Widget;

			// Token: 0x04000A11 RID: 2577
			public float LifeTime;
		}
	}
}
