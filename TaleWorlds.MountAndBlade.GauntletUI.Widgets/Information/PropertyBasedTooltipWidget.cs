using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.GauntletUI.ExtraWidgets;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Information
{
	// Token: 0x02000147 RID: 327
	public class PropertyBasedTooltipWidget : TooltipWidget
	{
		// Token: 0x17000616 RID: 1558
		// (get) Token: 0x06001147 RID: 4423 RVA: 0x0002FA20 File Offset: 0x0002DC20
		// (set) Token: 0x06001148 RID: 4424 RVA: 0x0002FA28 File Offset: 0x0002DC28
		public Color AllyColor { get; set; }

		// Token: 0x17000617 RID: 1559
		// (get) Token: 0x06001149 RID: 4425 RVA: 0x0002FA31 File Offset: 0x0002DC31
		// (set) Token: 0x0600114A RID: 4426 RVA: 0x0002FA39 File Offset: 0x0002DC39
		public Color EnemyColor { get; set; }

		// Token: 0x17000618 RID: 1560
		// (get) Token: 0x0600114B RID: 4427 RVA: 0x0002FA42 File Offset: 0x0002DC42
		// (set) Token: 0x0600114C RID: 4428 RVA: 0x0002FA4A File Offset: 0x0002DC4A
		public Color NeutralColor { get; set; }

		// Token: 0x17000619 RID: 1561
		// (get) Token: 0x0600114D RID: 4429 RVA: 0x0002FA53 File Offset: 0x0002DC53
		// (set) Token: 0x0600114E RID: 4430 RVA: 0x0002FA5B File Offset: 0x0002DC5B
		public Widget PropertyListBackground { get; set; }

		// Token: 0x1700061A RID: 1562
		// (get) Token: 0x0600114F RID: 4431 RVA: 0x0002FA64 File Offset: 0x0002DC64
		// (set) Token: 0x06001150 RID: 4432 RVA: 0x0002FA6C File Offset: 0x0002DC6C
		public ListPanel PropertyList { get; set; }

		// Token: 0x06001151 RID: 4433 RVA: 0x0002FA75 File Offset: 0x0002DC75
		public PropertyBasedTooltipWidget(UIContext context) : base(context)
		{
			this._animationDelayInFrames = 2;
		}

		// Token: 0x06001152 RID: 4434 RVA: 0x0002FA8C File Offset: 0x0002DC8C
		protected override void OnUpdate(float dt)
		{
			base.OnUpdate(dt);
			this.UpdateBattleScopes();
		}

		// Token: 0x06001153 RID: 4435 RVA: 0x0002FA9C File Offset: 0x0002DC9C
		private void UpdateBattleScopes()
		{
			bool battleScope = false;
			foreach (TooltipPropertyWidget tooltipPropertyWidget in this.PropertyWidgets)
			{
				if (tooltipPropertyWidget.IsBattleMode)
				{
					battleScope = true;
				}
				else if (tooltipPropertyWidget.IsBattleModeOver)
				{
					battleScope = false;
				}
				tooltipPropertyWidget.SetBattleScope(battleScope);
			}
		}

		// Token: 0x06001154 RID: 4436 RVA: 0x0002FB04 File Offset: 0x0002DD04
		private float GetBattleScopeSize()
		{
			bool flag = false;
			float num = 0f;
			if (this.PropertyList != null)
			{
				for (int i = 0; i < this.PropertyList.ChildCount; i++)
				{
					TooltipPropertyWidget tooltipPropertyWidget;
					if ((tooltipPropertyWidget = (this.PropertyList.GetChild(i) as TooltipPropertyWidget)) != null)
					{
						if (tooltipPropertyWidget.IsBattleMode)
						{
							flag = true;
						}
						else if (tooltipPropertyWidget.IsBattleModeOver)
						{
							flag = false;
						}
						if (flag)
						{
							float num2 = (tooltipPropertyWidget.ValueLabel.Size.X > tooltipPropertyWidget.DefinitionLabel.Size.X) ? tooltipPropertyWidget.ValueLabel.Size.X : tooltipPropertyWidget.DefinitionLabel.Size.X;
							if (num2 > num)
							{
								num = num2;
							}
						}
					}
				}
			}
			return num;
		}

		// Token: 0x06001155 RID: 4437 RVA: 0x0002FBC0 File Offset: 0x0002DDC0
		private void UpdateRelationBrushes()
		{
			TooltipPropertyWidget tooltipPropertyWidget = this.PropertyWidgets.SingleOrDefault((TooltipPropertyWidget p) => p.IsRelation);
			if (tooltipPropertyWidget != null)
			{
				if ((tooltipPropertyWidget.PropertyModifierAsFlag & TooltipPropertyWidget.TooltipPropertyFlags.WarFirstAlly) == TooltipPropertyWidget.TooltipPropertyFlags.WarFirstAlly)
				{
					this._definitionRelationBrush = this.AllyTroopsTextBrush;
				}
				else if ((tooltipPropertyWidget.PropertyModifierAsFlag & TooltipPropertyWidget.TooltipPropertyFlags.WarFirstEnemy) == TooltipPropertyWidget.TooltipPropertyFlags.WarFirstEnemy)
				{
					this._definitionRelationBrush = this.EnemyTroopsTextBrush;
				}
				else
				{
					this._definitionRelationBrush = this.NeutralTroopsTextBrush;
				}
				if ((tooltipPropertyWidget.PropertyModifierAsFlag & TooltipPropertyWidget.TooltipPropertyFlags.WarSecondAlly) == TooltipPropertyWidget.TooltipPropertyFlags.WarSecondAlly)
				{
					this._valueRelationBrush = this.AllyTroopsTextBrush;
					return;
				}
				if ((tooltipPropertyWidget.PropertyModifierAsFlag & TooltipPropertyWidget.TooltipPropertyFlags.WarSecondEnemy) == TooltipPropertyWidget.TooltipPropertyFlags.WarSecondEnemy)
				{
					this._valueRelationBrush = this.EnemyTroopsTextBrush;
					return;
				}
				this._valueRelationBrush = this.NeutralTroopsTextBrush;
			}
		}

		// Token: 0x1700061B RID: 1563
		// (get) Token: 0x06001156 RID: 4438 RVA: 0x0002FC84 File Offset: 0x0002DE84
		private IEnumerable<TooltipPropertyWidget> PropertyWidgets
		{
			get
			{
				if (this.PropertyList != null)
				{
					int num;
					for (int i = 0; i < this.PropertyList.ChildCount; i = num + 1)
					{
						TooltipPropertyWidget tooltipPropertyWidget;
						if ((tooltipPropertyWidget = (this.PropertyList.GetChild(i) as TooltipPropertyWidget)) != null)
						{
							yield return tooltipPropertyWidget;
						}
						num = i;
					}
				}
				yield break;
			}
		}

		// Token: 0x06001157 RID: 4439 RVA: 0x0002FC94 File Offset: 0x0002DE94
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			bool flag = false;
			float battleScopeSize = this.GetBattleScopeSize();
			float num = -1f;
			float num2 = -1f;
			this._definitionRelationBrush = null;
			this._valueRelationBrush = null;
			if (this.PropertyList != null)
			{
				if (this._firstFrame)
				{
					this._firstFrame = false;
					return;
				}
				for (int i = 0; i < this.PropertyList.ChildCount; i++)
				{
					TooltipPropertyWidget tooltipPropertyWidget;
					if ((tooltipPropertyWidget = (this.PropertyList.GetChild(i) as TooltipPropertyWidget)) != null && tooltipPropertyWidget.IsTwoColumn && !tooltipPropertyWidget.IsMultiLine)
					{
						if (num < tooltipPropertyWidget.ValueLabelContainer.Size.X)
						{
							num = tooltipPropertyWidget.ValueLabelContainer.Size.X;
						}
						if (num2 < tooltipPropertyWidget.DefinitionLabelContainer.Size.X)
						{
							num2 = tooltipPropertyWidget.DefinitionLabelContainer.Size.X;
						}
					}
				}
				for (int j = 0; j < this.PropertyList.ChildCount; j++)
				{
					TooltipPropertyWidget tooltipPropertyWidget2;
					if ((tooltipPropertyWidget2 = (this.PropertyList.GetChild(j) as TooltipPropertyWidget)) != null)
					{
						if (tooltipPropertyWidget2.IsBattleMode)
						{
							flag = true;
						}
						else if (tooltipPropertyWidget2.IsBattleModeOver)
						{
							flag = false;
						}
						if (flag && (this._definitionRelationBrush == null || this._valueRelationBrush == null))
						{
							this.UpdateRelationBrushes();
						}
						tooltipPropertyWidget2.RefreshSize(flag, battleScopeSize, num, num2, this._definitionRelationBrush, this._valueRelationBrush);
					}
				}
			}
			else
			{
				this._firstFrame = true;
			}
			if (this.PropertyListBackground != null)
			{
				if (this.Mode == 2)
				{
					this.PropertyListBackground.Color = this.AllyColor;
					return;
				}
				if (this.Mode == 3)
				{
					this.PropertyListBackground.Color = this.EnemyColor;
					return;
				}
				this.PropertyListBackground.Color = this.NeutralColor;
			}
		}

		// Token: 0x1700061C RID: 1564
		// (get) Token: 0x06001158 RID: 4440 RVA: 0x0002FE49 File Offset: 0x0002E049
		// (set) Token: 0x06001159 RID: 4441 RVA: 0x0002FE51 File Offset: 0x0002E051
		[Editor(false)]
		public int Mode
		{
			get
			{
				return this._mode;
			}
			set
			{
				if (this._mode != value)
				{
					this._mode = value;
				}
			}
		}

		// Token: 0x1700061D RID: 1565
		// (get) Token: 0x0600115A RID: 4442 RVA: 0x0002FE63 File Offset: 0x0002E063
		// (set) Token: 0x0600115B RID: 4443 RVA: 0x0002FE6B File Offset: 0x0002E06B
		[Editor(false)]
		public Brush NeutralTroopsTextBrush
		{
			get
			{
				return this._neutralTroopsTextBrush;
			}
			set
			{
				if (this._neutralTroopsTextBrush != value)
				{
					this._neutralTroopsTextBrush = value;
					base.OnPropertyChanged<Brush>(value, "NeutralTroopsTextBrush");
				}
			}
		}

		// Token: 0x1700061E RID: 1566
		// (get) Token: 0x0600115C RID: 4444 RVA: 0x0002FE89 File Offset: 0x0002E089
		// (set) Token: 0x0600115D RID: 4445 RVA: 0x0002FE91 File Offset: 0x0002E091
		[Editor(false)]
		public Brush EnemyTroopsTextBrush
		{
			get
			{
				return this._enemyTroopsTextBrush;
			}
			set
			{
				if (this._enemyTroopsTextBrush != value)
				{
					this._enemyTroopsTextBrush = value;
					base.OnPropertyChanged<Brush>(value, "EnemyTroopsTextBrush");
				}
			}
		}

		// Token: 0x1700061F RID: 1567
		// (get) Token: 0x0600115E RID: 4446 RVA: 0x0002FEAF File Offset: 0x0002E0AF
		// (set) Token: 0x0600115F RID: 4447 RVA: 0x0002FEB7 File Offset: 0x0002E0B7
		[Editor(false)]
		public Brush AllyTroopsTextBrush
		{
			get
			{
				return this._allyTroopsTextBrush;
			}
			set
			{
				if (this._allyTroopsTextBrush != value)
				{
					this._allyTroopsTextBrush = value;
					base.OnPropertyChanged<Brush>(value, "AllyTroopsTextBrush");
				}
			}
		}

		// Token: 0x040007D9 RID: 2009
		private Brush _definitionRelationBrush;

		// Token: 0x040007DA RID: 2010
		private Brush _valueRelationBrush;

		// Token: 0x040007DB RID: 2011
		private bool _firstFrame = true;

		// Token: 0x040007DC RID: 2012
		private int _mode;

		// Token: 0x040007DD RID: 2013
		private Brush _neutralTroopsTextBrush;

		// Token: 0x040007DE RID: 2014
		private Brush _allyTroopsTextBrush;

		// Token: 0x040007DF RID: 2015
		private Brush _enemyTroopsTextBrush;
	}
}
