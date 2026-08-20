using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Order
{
	// Token: 0x02000074 RID: 116
	public class OrderSiegeMachineItemButtonWidget : ButtonWidget
	{
		// Token: 0x0600063E RID: 1598 RVA: 0x000127EF File Offset: 0x000109EF
		public OrderSiegeMachineItemButtonWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x0600063F RID: 1599 RVA: 0x00012806 File Offset: 0x00010A06
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (this._isVisualsDirty)
			{
				this.MachineIconWidgetChanged();
				this.UpdateMachineIcon();
				this.UpdateRemainingCount();
				this._isVisualsDirty = false;
			}
		}

		// Token: 0x06000640 RID: 1600 RVA: 0x00012830 File Offset: 0x00010A30
		private void MachineIconWidgetChanged()
		{
			if (this.MachineIconWidget == null)
			{
				return;
			}
			this.MachineIconWidget.RegisterBrushStatesOfWidget();
		}

		// Token: 0x06000641 RID: 1601 RVA: 0x00012848 File Offset: 0x00010A48
		private void UpdateMachineIcon()
		{
			if (this.MachineIconWidget == null)
			{
				return;
			}
			this._isRemainingCountVisible = true;
			string machineClass = this.MachineClass;
			uint num = <PrivateImplementationDetails>.ComputeStringHash(machineClass);
			if (num <= 1056090379U)
			{
				if (num <= 390431385U)
				{
					if (num <= 6339497U)
					{
						if (num != 0U)
						{
							if (num == 6339497U)
							{
								if (machineClass == "ladder")
								{
									this.MachineIconWidget.SetState("Ladder");
									return;
								}
							}
						}
						else if (machineClass != null)
						{
						}
					}
					else if (num != 354578048U)
					{
						if (num == 390431385U)
						{
							if (machineClass == "bricole")
							{
								this.MachineIconWidget.SetState("Bricole");
								return;
							}
						}
					}
					else if (machineClass == "Mangonel")
					{
						this.MachineIconWidget.SetState("Mangonel");
						return;
					}
				}
				else if (num <= 729368230U)
				{
					if (num != 616782878U)
					{
						if (num == 729368230U)
						{
							if (machineClass == "siege_tower_level1")
							{
								this.MachineIconWidget.SetState("SiegeTower");
								return;
							}
						}
					}
					else if (machineClass == "improved_ram")
					{
						this.MachineIconWidget.SetState("ImprovedRam");
						return;
					}
				}
				else if (num != 808481256U)
				{
					if (num == 1056090379U)
					{
						if (machineClass == "preparations")
						{
							this.MachineIconWidget.SetState("Preparations");
							return;
						}
					}
				}
				else if (machineClass == "fire_ballista")
				{
					this.MachineIconWidget.SetState("FireBallista");
					return;
				}
			}
			else if (num <= 1839032341U)
			{
				if (num <= 1748194790U)
				{
					if (num != 1241455715U)
					{
						if (num == 1748194790U)
						{
							if (machineClass == "fire_catapult")
							{
								this.MachineIconWidget.SetState("FireCatapult");
								return;
							}
						}
					}
					else if (machineClass == "ram")
					{
						this.MachineIconWidget.SetState("Ram");
						return;
					}
				}
				else if (num != 1820818168U)
				{
					if (num == 1839032341U)
					{
						if (machineClass == "trebuchet")
						{
							this.MachineIconWidget.SetState("Trebuchet");
							return;
						}
					}
				}
				else if (machineClass == "fire_onager")
				{
					this.MachineIconWidget.SetState("FireOnager");
					return;
				}
			}
			else if (num <= 1898442385U)
			{
				if (num != 1844264380U)
				{
					if (num == 1898442385U)
					{
						if (machineClass == "catapult")
						{
							this.MachineIconWidget.SetState("Catapult");
							return;
						}
					}
				}
				else if (machineClass == "FireMangonel")
				{
					this.MachineIconWidget.SetState("FireMangonel");
					return;
				}
			}
			else if (num != 2166136261U)
			{
				if (num != 2806198843U)
				{
					if (num == 4036530155U)
					{
						if (machineClass == "ballista")
						{
							this.MachineIconWidget.SetState("Ballista");
							return;
						}
					}
				}
				else if (machineClass == "onager")
				{
					this.MachineIconWidget.SetState("Onager");
					return;
				}
			}
			else if (machineClass != null && machineClass.Length != 0)
			{
			}
			this.MachineIconWidget.SetState("None");
			this._isRemainingCountVisible = false;
		}

		// Token: 0x06000642 RID: 1602 RVA: 0x00012BF8 File Offset: 0x00010DF8
		private void UpdateRemainingCount()
		{
			if (this.RemainingCountWidget == null)
			{
				return;
			}
			base.IsDisabled = (this.RemainingCount == 0);
			this.RemainingCountWidget.IsVisible = this._isRemainingCountVisible;
		}

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x06000643 RID: 1603 RVA: 0x00012C23 File Offset: 0x00010E23
		// (set) Token: 0x06000644 RID: 1604 RVA: 0x00012C2B File Offset: 0x00010E2B
		[Editor(false)]
		public int RemainingCount
		{
			get
			{
				return this._remainingCount;
			}
			set
			{
				if (this._remainingCount != value)
				{
					this._remainingCount = value;
					base.OnPropertyChanged(value, "RemainingCount");
					this._isVisualsDirty = true;
				}
			}
		}

		// Token: 0x17000236 RID: 566
		// (get) Token: 0x06000645 RID: 1605 RVA: 0x00012C50 File Offset: 0x00010E50
		// (set) Token: 0x06000646 RID: 1606 RVA: 0x00012C58 File Offset: 0x00010E58
		[Editor(false)]
		public TextWidget RemainingCountWidget
		{
			get
			{
				return this._remainingCountWidget;
			}
			set
			{
				if (this._remainingCountWidget != value)
				{
					this._remainingCountWidget = value;
					base.OnPropertyChanged<TextWidget>(value, "RemainingCountWidget");
					this._isVisualsDirty = true;
				}
			}
		}

		// Token: 0x17000237 RID: 567
		// (get) Token: 0x06000647 RID: 1607 RVA: 0x00012C7D File Offset: 0x00010E7D
		// (set) Token: 0x06000648 RID: 1608 RVA: 0x00012C85 File Offset: 0x00010E85
		[Editor(false)]
		public string MachineClass
		{
			get
			{
				return this._machineClass;
			}
			set
			{
				if (this._machineClass != value)
				{
					this._machineClass = value;
					base.OnPropertyChanged<string>(value, "MachineClass");
					this._isVisualsDirty = true;
				}
			}
		}

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x06000649 RID: 1609 RVA: 0x00012CAF File Offset: 0x00010EAF
		// (set) Token: 0x0600064A RID: 1610 RVA: 0x00012CB7 File Offset: 0x00010EB7
		[Editor(false)]
		public Widget MachineIconWidget
		{
			get
			{
				return this._machineIconWidget;
			}
			set
			{
				if (this._machineIconWidget != value)
				{
					this._machineIconWidget = value;
					base.OnPropertyChanged<Widget>(value, "MachineIconWidget");
					this._isVisualsDirty = true;
				}
			}
		}

		// Token: 0x040002AC RID: 684
		private bool _isRemainingCountVisible = true;

		// Token: 0x040002AD RID: 685
		private bool _isVisualsDirty = true;

		// Token: 0x040002AE RID: 686
		private int _remainingCount;

		// Token: 0x040002AF RID: 687
		private TextWidget _remainingCountWidget;

		// Token: 0x040002B0 RID: 688
		private string _machineClass;

		// Token: 0x040002B1 RID: 689
		private Widget _machineIconWidget;
	}
}
