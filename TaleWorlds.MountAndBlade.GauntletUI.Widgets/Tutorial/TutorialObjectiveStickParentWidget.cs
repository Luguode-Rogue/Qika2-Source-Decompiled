using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Tutorial
{
	// Token: 0x0200004E RID: 78
	public class TutorialObjectiveStickParentWidget : TextWidget
	{
		// Token: 0x1700017F RID: 383
		// (get) Token: 0x06000448 RID: 1096 RVA: 0x0000D7F1 File Offset: 0x0000B9F1
		// (set) Token: 0x06000449 RID: 1097 RVA: 0x0000D7F9 File Offset: 0x0000B9F9
		public Widget StickMiddle { get; set; }

		// Token: 0x0600044A RID: 1098 RVA: 0x0000D804 File Offset: 0x0000BA04
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (this._animQueue.Count > 0)
			{
				base.ParentWidget.ParentWidget.AlphaFactor = 0.5f;
				this._animQueue.Peek().ForEach(delegate(TutorialObjectiveStickParentWidget.StickAnimStage a)
				{
					a.Tick(dt);
				});
				if (this._animQueue.Peek().All((TutorialObjectiveStickParentWidget.StickAnimStage a) => a.IsCompleted))
				{
					this._animQueue.Dequeue();
					return;
				}
			}
			else
			{
				this.UpdateAnimQueue();
			}
		}

		// Token: 0x0600044B RID: 1099 RVA: 0x0000D8AD File Offset: 0x0000BAAD
		public TutorialObjectiveStickParentWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x0600044C RID: 1100 RVA: 0x0000D8C1 File Offset: 0x0000BAC1
		private void ResetAnim()
		{
			base.PositionXOffset = 0f;
			base.PositionYOffset = 0f;
			this.SetGlobalAlphaRecursively(0f);
		}

		// Token: 0x0600044D RID: 1101 RVA: 0x0000D8E4 File Offset: 0x0000BAE4
		private void UpdateAnimQueue()
		{
			this.ResetAnim();
			switch (this.MovementType)
			{
			case 1:
				this._animQueue.Enqueue(new List<TutorialObjectiveStickParentWidget.StickAnimStage>
				{
					TutorialObjectiveStickParentWidget.StickAnimStage.CreateFadeInStage(0.15f, this, true),
					TutorialObjectiveStickParentWidget.StickAnimStage.CreateFadeInStage(0.15f, this.StickMiddle, false)
				});
				this._animQueue.Enqueue(new List<TutorialObjectiveStickParentWidget.StickAnimStage>
				{
					TutorialObjectiveStickParentWidget.StickAnimStage.CreateMovementStage(0.15f, new Vec2(-20f, 0f), this.StickMiddle),
					TutorialObjectiveStickParentWidget.StickAnimStage.CreateFadeInStage(0.15f, this.StickMiddle, false)
				});
				this._animQueue.Enqueue(new List<TutorialObjectiveStickParentWidget.StickAnimStage>
				{
					TutorialObjectiveStickParentWidget.StickAnimStage.CreateStayStage(1f)
				});
				return;
			case 2:
				this._animQueue.Enqueue(new List<TutorialObjectiveStickParentWidget.StickAnimStage>
				{
					TutorialObjectiveStickParentWidget.StickAnimStage.CreateFadeInStage(0.15f, this, true),
					TutorialObjectiveStickParentWidget.StickAnimStage.CreateFadeInStage(0.15f, this.StickMiddle, false)
				});
				this._animQueue.Enqueue(new List<TutorialObjectiveStickParentWidget.StickAnimStage>
				{
					TutorialObjectiveStickParentWidget.StickAnimStage.CreateMovementStage(0.15f, new Vec2(20f, 0f), this.StickMiddle),
					TutorialObjectiveStickParentWidget.StickAnimStage.CreateFadeInStage(0.15f, this.StickMiddle, false)
				});
				this._animQueue.Enqueue(new List<TutorialObjectiveStickParentWidget.StickAnimStage>
				{
					TutorialObjectiveStickParentWidget.StickAnimStage.CreateStayStage(1f)
				});
				return;
			case 3:
				this._animQueue.Enqueue(new List<TutorialObjectiveStickParentWidget.StickAnimStage>
				{
					TutorialObjectiveStickParentWidget.StickAnimStage.CreateFadeInStage(0.15f, this, true),
					TutorialObjectiveStickParentWidget.StickAnimStage.CreateFadeInStage(0.15f, this.StickMiddle, false)
				});
				this._animQueue.Enqueue(new List<TutorialObjectiveStickParentWidget.StickAnimStage>
				{
					TutorialObjectiveStickParentWidget.StickAnimStage.CreateMovementStage(0.15f, new Vec2(0f, -20f), this.StickMiddle),
					TutorialObjectiveStickParentWidget.StickAnimStage.CreateFadeInStage(0.15f, this.StickMiddle, false)
				});
				this._animQueue.Enqueue(new List<TutorialObjectiveStickParentWidget.StickAnimStage>
				{
					TutorialObjectiveStickParentWidget.StickAnimStage.CreateStayStage(1f)
				});
				return;
			case 4:
				this._animQueue.Enqueue(new List<TutorialObjectiveStickParentWidget.StickAnimStage>
				{
					TutorialObjectiveStickParentWidget.StickAnimStage.CreateFadeInStage(0.15f, this, true),
					TutorialObjectiveStickParentWidget.StickAnimStage.CreateFadeInStage(0.15f, this.StickMiddle, false)
				});
				this._animQueue.Enqueue(new List<TutorialObjectiveStickParentWidget.StickAnimStage>
				{
					TutorialObjectiveStickParentWidget.StickAnimStage.CreateMovementStage(0.15f, new Vec2(0f, 20f), this.StickMiddle),
					TutorialObjectiveStickParentWidget.StickAnimStage.CreateFadeInStage(0.15f, this.StickMiddle, false)
				});
				this._animQueue.Enqueue(new List<TutorialObjectiveStickParentWidget.StickAnimStage>
				{
					TutorialObjectiveStickParentWidget.StickAnimStage.CreateStayStage(1f)
				});
				return;
			case 5:
				this._animQueue.Enqueue(new List<TutorialObjectiveStickParentWidget.StickAnimStage>
				{
					TutorialObjectiveStickParentWidget.StickAnimStage.CreateFadeInStage(0.15f, this, true),
					TutorialObjectiveStickParentWidget.StickAnimStage.CreateFadeInStage(0.15f, this.StickMiddle, false)
				});
				this._animQueue.Enqueue(new List<TutorialObjectiveStickParentWidget.StickAnimStage>
				{
					TutorialObjectiveStickParentWidget.StickAnimStage.CreateMovementStage(0.15f, new Vec2(-20f, 0f), this.StickMiddle),
					TutorialObjectiveStickParentWidget.StickAnimStage.CreateFadeInStage(0.15f, this.StickMiddle, false)
				});
				this._animQueue.Enqueue(new List<TutorialObjectiveStickParentWidget.StickAnimStage>
				{
					TutorialObjectiveStickParentWidget.StickAnimStage.CreateStayStage(2f)
				});
				return;
			case 6:
				this._animQueue.Enqueue(new List<TutorialObjectiveStickParentWidget.StickAnimStage>
				{
					TutorialObjectiveStickParentWidget.StickAnimStage.CreateFadeInStage(0.15f, this, true),
					TutorialObjectiveStickParentWidget.StickAnimStage.CreateFadeInStage(0.15f, this.StickMiddle, false)
				});
				this._animQueue.Enqueue(new List<TutorialObjectiveStickParentWidget.StickAnimStage>
				{
					TutorialObjectiveStickParentWidget.StickAnimStage.CreateMovementStage(0.15f, new Vec2(20f, 0f), this.StickMiddle),
					TutorialObjectiveStickParentWidget.StickAnimStage.CreateFadeInStage(0.15f, this.StickMiddle, false)
				});
				this._animQueue.Enqueue(new List<TutorialObjectiveStickParentWidget.StickAnimStage>
				{
					TutorialObjectiveStickParentWidget.StickAnimStage.CreateStayStage(2f)
				});
				return;
			case 7:
				this._animQueue.Enqueue(new List<TutorialObjectiveStickParentWidget.StickAnimStage>
				{
					TutorialObjectiveStickParentWidget.StickAnimStage.CreateFadeInStage(0.15f, this, true),
					TutorialObjectiveStickParentWidget.StickAnimStage.CreateFadeInStage(0.15f, this.StickMiddle, false)
				});
				this._animQueue.Enqueue(new List<TutorialObjectiveStickParentWidget.StickAnimStage>
				{
					TutorialObjectiveStickParentWidget.StickAnimStage.CreateMovementStage(0.15f, new Vec2(0f, -20f), this.StickMiddle),
					TutorialObjectiveStickParentWidget.StickAnimStage.CreateFadeInStage(0.15f, this.StickMiddle, false)
				});
				this._animQueue.Enqueue(new List<TutorialObjectiveStickParentWidget.StickAnimStage>
				{
					TutorialObjectiveStickParentWidget.StickAnimStage.CreateStayStage(2f)
				});
				return;
			case 8:
				this._animQueue.Enqueue(new List<TutorialObjectiveStickParentWidget.StickAnimStage>
				{
					TutorialObjectiveStickParentWidget.StickAnimStage.CreateFadeInStage(0.15f, this, true),
					TutorialObjectiveStickParentWidget.StickAnimStage.CreateFadeInStage(0.15f, this.StickMiddle, false)
				});
				this._animQueue.Enqueue(new List<TutorialObjectiveStickParentWidget.StickAnimStage>
				{
					TutorialObjectiveStickParentWidget.StickAnimStage.CreateMovementStage(0.15f, new Vec2(0f, 20f), this.StickMiddle),
					TutorialObjectiveStickParentWidget.StickAnimStage.CreateFadeInStage(0.15f, this.StickMiddle, false)
				});
				this._animQueue.Enqueue(new List<TutorialObjectiveStickParentWidget.StickAnimStage>
				{
					TutorialObjectiveStickParentWidget.StickAnimStage.CreateStayStage(2f)
				});
				return;
			default:
				return;
			}
		}

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x0600044E RID: 1102 RVA: 0x0000DE56 File Offset: 0x0000C056
		// (set) Token: 0x0600044F RID: 1103 RVA: 0x0000DE5E File Offset: 0x0000C05E
		[Editor(false)]
		public int MovementType
		{
			get
			{
				return this._movementType;
			}
			set
			{
				if (value != this._movementType)
				{
					this._movementType = value;
					base.OnPropertyChanged(value, "MovementType");
				}
			}
		}

		// Token: 0x040001CA RID: 458
		private const float LongStayTime = 1f;

		// Token: 0x040001CB RID: 459
		private const float ShortStayTime = 0.1f;

		// Token: 0x040001CC RID: 460
		private const float FadeInTime = 0.15f;

		// Token: 0x040001CD RID: 461
		private const float FadeOutTime = 0.15f;

		// Token: 0x040001CE RID: 462
		private const float SingleMovementDirection = 20f;

		// Token: 0x040001CF RID: 463
		private const float MovementTime = 0.15f;

		// Token: 0x040001D0 RID: 464
		private const float ParentActiveAlpha = 0.5f;

		// Token: 0x040001D2 RID: 466
		private Queue<List<TutorialObjectiveStickParentWidget.StickAnimStage>> _animQueue = new Queue<List<TutorialObjectiveStickParentWidget.StickAnimStage>>();

		// Token: 0x040001D3 RID: 467
		private int _movementType;

		// Token: 0x020001AA RID: 426
		public class StickAnimStage
		{
			// Token: 0x17000765 RID: 1893
			// (get) Token: 0x06001510 RID: 5392 RVA: 0x00039984 File Offset: 0x00037B84
			// (set) Token: 0x06001511 RID: 5393 RVA: 0x0003998C File Offset: 0x00037B8C
			public bool IsCompleted { get; private set; }

			// Token: 0x17000766 RID: 1894
			// (get) Token: 0x06001512 RID: 5394 RVA: 0x00039995 File Offset: 0x00037B95
			// (set) Token: 0x06001513 RID: 5395 RVA: 0x0003999D File Offset: 0x00037B9D
			public float AnimTime { get; private set; }

			// Token: 0x17000767 RID: 1895
			// (get) Token: 0x06001514 RID: 5396 RVA: 0x000399A6 File Offset: 0x00037BA6
			// (set) Token: 0x06001515 RID: 5397 RVA: 0x000399AE File Offset: 0x00037BAE
			public Vec2 Direction { get; private set; }

			// Token: 0x17000768 RID: 1896
			// (get) Token: 0x06001516 RID: 5398 RVA: 0x000399B7 File Offset: 0x00037BB7
			// (set) Token: 0x06001517 RID: 5399 RVA: 0x000399BF File Offset: 0x00037BBF
			public TutorialObjectiveStickParentWidget.StickAnimStage.AnimTypes AnimType { get; private set; }

			// Token: 0x17000769 RID: 1897
			// (get) Token: 0x06001518 RID: 5400 RVA: 0x000399C8 File Offset: 0x00037BC8
			// (set) Token: 0x06001519 RID: 5401 RVA: 0x000399D0 File Offset: 0x00037BD0
			public Widget WidgetToManipulate { get; private set; }

			// Token: 0x0600151A RID: 5402 RVA: 0x000399D9 File Offset: 0x00037BD9
			private StickAnimStage()
			{
			}

			// Token: 0x0600151B RID: 5403 RVA: 0x000399E1 File Offset: 0x00037BE1
			internal static TutorialObjectiveStickParentWidget.StickAnimStage CreateMovementStage(float movementTime, Vec2 direction, Widget widgetToManipulate)
			{
				return new TutorialObjectiveStickParentWidget.StickAnimStage
				{
					AnimTime = movementTime,
					Direction = direction,
					AnimType = TutorialObjectiveStickParentWidget.StickAnimStage.AnimTypes.Movement,
					WidgetToManipulate = widgetToManipulate
				};
			}

			// Token: 0x0600151C RID: 5404 RVA: 0x00039A04 File Offset: 0x00037C04
			internal static TutorialObjectiveStickParentWidget.StickAnimStage CreateFadeInStage(float fadeInTime, Widget widgetToManipulate, bool isGlobal)
			{
				return new TutorialObjectiveStickParentWidget.StickAnimStage
				{
					AnimTime = fadeInTime,
					AnimType = (isGlobal ? TutorialObjectiveStickParentWidget.StickAnimStage.AnimTypes.FadeInGlobal : TutorialObjectiveStickParentWidget.StickAnimStage.AnimTypes.FadeInLocal),
					WidgetToManipulate = widgetToManipulate
				};
			}

			// Token: 0x0600151D RID: 5405 RVA: 0x00039A26 File Offset: 0x00037C26
			internal static TutorialObjectiveStickParentWidget.StickAnimStage CreateStayStage(float stayTime)
			{
				return new TutorialObjectiveStickParentWidget.StickAnimStage
				{
					AnimTime = stayTime,
					AnimType = TutorialObjectiveStickParentWidget.StickAnimStage.AnimTypes.Stay,
					WidgetToManipulate = null
				};
			}

			// Token: 0x0600151E RID: 5406 RVA: 0x00039A44 File Offset: 0x00037C44
			public void Tick(float dt)
			{
				float num = MathF.Clamp(this._totalTime / this.AnimTime, 0f, 1f);
				switch (this.AnimType)
				{
				case TutorialObjectiveStickParentWidget.StickAnimStage.AnimTypes.Movement:
					this.WidgetToManipulate.PositionXOffset = ((this.Direction.X != 0f) ? MathF.Lerp(0f, this.Direction.X, num, 1E-05f) : 0f);
					this.WidgetToManipulate.PositionYOffset = ((this.Direction.Y != 0f) ? MathF.Lerp(0f, this.Direction.Y, num, 1E-05f) : 0f);
					this.IsCompleted = (this._totalTime > this.AnimTime);
					break;
				case TutorialObjectiveStickParentWidget.StickAnimStage.AnimTypes.FadeInLocal:
					this.WidgetToManipulate.AlphaFactor = num;
					this.IsCompleted = (this.WidgetToManipulate.AlphaFactor > 0.98f);
					break;
				case TutorialObjectiveStickParentWidget.StickAnimStage.AnimTypes.FadeOutLocal:
					this.WidgetToManipulate.AlphaFactor = 1f - num;
					this.IsCompleted = (this.WidgetToManipulate.AlphaFactor < 0.02f);
					break;
				case TutorialObjectiveStickParentWidget.StickAnimStage.AnimTypes.FadeInGlobal:
					this.WidgetToManipulate.SetGlobalAlphaRecursively(num);
					this.IsCompleted = (this.WidgetToManipulate.AlphaFactor > 0.98f);
					break;
				case TutorialObjectiveStickParentWidget.StickAnimStage.AnimTypes.FadeOutGlobal:
					this.WidgetToManipulate.SetGlobalAlphaRecursively(1f - num);
					this.IsCompleted = (this.WidgetToManipulate.AlphaFactor < 0.02f);
					break;
				case TutorialObjectiveStickParentWidget.StickAnimStage.AnimTypes.Stay:
					this.IsCompleted = (this._totalTime > this.AnimTime);
					break;
				}
				this._totalTime += dt;
			}

			// Token: 0x040009DB RID: 2523
			private float _totalTime;

			// Token: 0x020001D9 RID: 473
			public enum AnimTypes
			{
				// Token: 0x04000A70 RID: 2672
				Movement,
				// Token: 0x04000A71 RID: 2673
				FadeInLocal,
				// Token: 0x04000A72 RID: 2674
				FadeOutLocal,
				// Token: 0x04000A73 RID: 2675
				FadeInGlobal,
				// Token: 0x04000A74 RID: 2676
				FadeOutGlobal,
				// Token: 0x04000A75 RID: 2677
				Stay
			}
		}
	}
}
