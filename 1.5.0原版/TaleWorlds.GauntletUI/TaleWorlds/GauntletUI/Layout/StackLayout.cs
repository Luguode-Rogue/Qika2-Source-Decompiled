using System;
using System.Collections.Generic;
using System.Numerics;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;
using TaleWorlds.TwoDimension;

namespace TaleWorlds.GauntletUI.Layout
{
	// Token: 0x02000047 RID: 71
	public class StackLayout : ILayout
	{
		// Token: 0x17000142 RID: 322
		// (get) Token: 0x0600043C RID: 1084 RVA: 0x00010EF1 File Offset: 0x0000F0F1
		// (set) Token: 0x0600043D RID: 1085 RVA: 0x00010EF9 File Offset: 0x0000F0F9
		public ContainerItemDescription DefaultItemDescription { get; private set; }

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x0600043E RID: 1086 RVA: 0x00010F02 File Offset: 0x0000F102
		// (set) Token: 0x0600043F RID: 1087 RVA: 0x00010F0A File Offset: 0x0000F10A
		public LayoutMethod LayoutMethod { get; set; }

		// Token: 0x06000440 RID: 1088 RVA: 0x00010F13 File Offset: 0x0000F113
		public StackLayout()
		{
			this.DefaultItemDescription = new ContainerItemDescription();
			this._layoutBoxes = new Dictionary<int, LayoutBox>(64);
			this._parallelMeasureBasicChildDelegate = new TWParallel.ParallelForAuxPredicate(this.ParallelMeasureBasicChild);
		}

		// Token: 0x06000441 RID: 1089 RVA: 0x00010F48 File Offset: 0x0000F148
		public ContainerItemDescription GetItemDescription(Widget owner, Widget child, int childIndex)
		{
			Container container;
			if ((container = (owner as Container)) != null)
			{
				return container.GetItemDescription(child.Id, childIndex);
			}
			return this.DefaultItemDescription;
		}

		// Token: 0x06000442 RID: 1090 RVA: 0x00010F74 File Offset: 0x0000F174
		public Vector2 MeasureChildren(Widget widget, Vector2 measureSpec, SpriteData spriteData, float renderScale)
		{
			Container container = widget as Container;
			Vector2 result = default(Vector2);
			if (widget.ChildCount > 0)
			{
				if (this.LayoutMethod == LayoutMethod.HorizontalLeftToRight || this.LayoutMethod == LayoutMethod.HorizontalRightToLeft || this.LayoutMethod == LayoutMethod.HorizontalCentered || this.LayoutMethod == LayoutMethod.HorizontalSpaced)
				{
					result = this.MeasureLinear(widget, measureSpec, AlignmentAxis.Horizontal);
					if (container != null && container.IsDragHovering)
					{
						result.X += 20f;
					}
				}
				else if (this.LayoutMethod == LayoutMethod.VerticalTopToBottom || this.LayoutMethod == LayoutMethod.VerticalBottomToTop || this.LayoutMethod == LayoutMethod.VerticalCentered || this.LayoutMethod == LayoutMethod.VerticalSpaced)
				{
					result = this.MeasureLinear(widget, measureSpec, AlignmentAxis.Vertical);
					if (container != null && container.IsDragHovering)
					{
						result.Y += 20f;
					}
				}
			}
			return result;
		}

		// Token: 0x06000443 RID: 1091 RVA: 0x00011030 File Offset: 0x0000F230
		public void OnLayout(Widget widget, float left, float bottom, float right, float top)
		{
			if (this.LayoutMethod == LayoutMethod.HorizontalLeftToRight || this.LayoutMethod == LayoutMethod.HorizontalRightToLeft || this.LayoutMethod == LayoutMethod.HorizontalCentered || this.LayoutMethod == LayoutMethod.HorizontalSpaced)
			{
				this.LayoutLinearHorizontal(widget, left, bottom, right, top);
				return;
			}
			if (this.LayoutMethod == LayoutMethod.VerticalTopToBottom || this.LayoutMethod == LayoutMethod.VerticalBottomToTop || this.LayoutMethod == LayoutMethod.VerticalCentered || this.LayoutMethod == LayoutMethod.VerticalSpaced)
			{
				this.LayoutLinearVertical(widget, left, bottom, right, top);
			}
		}

		// Token: 0x06000444 RID: 1092 RVA: 0x0001109F File Offset: 0x0000F29F
		private static float GetData(Vector2 vector2, int row)
		{
			if (row == 0)
			{
				return vector2.X;
			}
			return vector2.Y;
		}

		// Token: 0x06000445 RID: 1093 RVA: 0x000110B1 File Offset: 0x0000F2B1
		private static void SetData(ref Vector2 vector2, int row, float data)
		{
			if (row == 0)
			{
				vector2.X = data;
			}
			vector2.Y = data;
		}

		// Token: 0x06000446 RID: 1094 RVA: 0x000110C4 File Offset: 0x0000F2C4
		public int GetIndexForDrop(Container widget, Vector2 draggedWidgetPosition)
		{
			int row = 0;
			if (this.LayoutMethod == LayoutMethod.VerticalTopToBottom || this.LayoutMethod == LayoutMethod.VerticalBottomToTop || this.LayoutMethod == LayoutMethod.VerticalCentered || this.LayoutMethod == LayoutMethod.VerticalSpaced)
			{
				row = 1;
			}
			bool flag = this.LayoutMethod == LayoutMethod.HorizontalRightToLeft || this.LayoutMethod == LayoutMethod.VerticalBottomToTop;
			float data = StackLayout.GetData(draggedWidgetPosition, row);
			int result = 0;
			bool flag2 = false;
			int num = 0;
			while (num != widget.ChildCount && !flag2)
			{
				Widget child = widget.GetChild(num);
				if (child != null)
				{
					float data2 = StackLayout.GetData(child.GlobalPosition * child.Context.CustomScale, row);
					float num2 = data2 + StackLayout.GetData(child.Size, row);
					float num3 = (data2 + num2) / 2f;
					if (!flag)
					{
						if (data < num3)
						{
							result = num;
							flag2 = true;
						}
					}
					else if (data > num3)
					{
						result = num;
						flag2 = true;
					}
				}
				num++;
			}
			if (!flag2)
			{
				result = widget.ChildCount;
			}
			return result;
		}

		// Token: 0x06000447 RID: 1095 RVA: 0x000111A4 File Offset: 0x0000F3A4
		private void ParallelMeasureBasicChild(int startInclusive, int endExclusive)
		{
			for (int i = startInclusive; i < endExclusive; i++)
			{
				Widget child = this._parallelMeasureBasicChildWidget.GetChild(i);
				if (child == null)
				{
					Debug.FailedAssert("Trying to measure a null child for parent" + this._parallelMeasureBasicChildWidget.GetFullIDPath(), "C:\\BuildAgent\\work\\mb3\\TaleWorlds.Shared\\Source\\GauntletUI\\TaleWorlds.GauntletUI\\Layout\\StackLayout.cs", "ParallelMeasureBasicChild", 185);
				}
				else if (child.IsVisible)
				{
					AlignmentAxis parallelMeasureBasicChildAlignmentAxis = this._parallelMeasureBasicChildAlignmentAxis;
					if (parallelMeasureBasicChildAlignmentAxis != AlignmentAxis.Horizontal)
					{
						if (parallelMeasureBasicChildAlignmentAxis == AlignmentAxis.Vertical)
						{
							if (child.HeightSizePolicy != SizePolicy.StretchToParent)
							{
								child.Measure(this._parallelMeasureBasicChildMeasureSpec);
							}
						}
					}
					else if (child.WidthSizePolicy != SizePolicy.StretchToParent)
					{
						child.Measure(this._parallelMeasureBasicChildMeasureSpec);
					}
				}
			}
		}

		// Token: 0x06000448 RID: 1096 RVA: 0x00011244 File Offset: 0x0000F444
		private Vector2 MeasureLinear(Widget widget, Vector2 measureSpec, AlignmentAxis alignmentAxis)
		{
			this._parallelMeasureBasicChildWidget = widget;
			this._parallelMeasureBasicChildMeasureSpec = measureSpec;
			this._parallelMeasureBasicChildAlignmentAxis = alignmentAxis;
			TWParallel.ForWithoutRenderThread(0, widget.ChildCount, this._parallelMeasureBasicChildDelegate, 64);
			this._parallelMeasureBasicChildWidget = null;
			float num = 0f;
			float num2 = 0f;
			float num3 = 0f;
			int num4 = 0;
			for (int i = 0; i < widget.ChildCount; i++)
			{
				Widget child = widget.GetChild(i);
				if (child == null)
				{
					Debug.FailedAssert("Trying to measure a null child for parent" + widget.GetFullIDPath(), "C:\\BuildAgent\\work\\mb3\\TaleWorlds.Shared\\Source\\GauntletUI\\TaleWorlds.GauntletUI\\Layout\\StackLayout.cs", "MeasureLinear", 235);
				}
				else if (child.IsVisible)
				{
					ContainerItemDescription itemDescription = this.GetItemDescription(widget, child, i);
					if (alignmentAxis == AlignmentAxis.Horizontal)
					{
						if (child.WidthSizePolicy == SizePolicy.StretchToParent)
						{
							num4++;
							num3 += itemDescription.WidthStretchRatio;
						}
						else
						{
							num2 += child.MeasuredSize.X + child.ScaledMarginLeft + child.ScaledMarginRight;
						}
						num = MathF.Max(num, child.MeasuredSize.Y + child.ScaledMarginTop + child.ScaledMarginBottom);
					}
					else if (alignmentAxis == AlignmentAxis.Vertical)
					{
						if (child.HeightSizePolicy == SizePolicy.StretchToParent)
						{
							num4++;
							num3 += itemDescription.HeightStretchRatio;
						}
						else
						{
							num += child.MeasuredSize.Y + child.ScaledMarginTop + child.ScaledMarginBottom;
						}
						num2 = MathF.Max(num2, child.MeasuredSize.X + child.ScaledMarginLeft + child.ScaledMarginRight);
					}
				}
			}
			if (num4 > 0)
			{
				float num5 = 0f;
				if (alignmentAxis == AlignmentAxis.Horizontal)
				{
					num5 = measureSpec.X - num2;
				}
				else if (alignmentAxis == AlignmentAxis.Vertical)
				{
					num5 = measureSpec.Y - num;
				}
				float num6 = num5;
				int num7 = num4;
				for (int j = 0; j < widget.ChildCount; j++)
				{
					Widget child2 = widget.GetChild(j);
					if (child2 == null)
					{
						Debug.FailedAssert("Trying to measure a null child for parent" + widget.GetFullIDPath(), "C:\\BuildAgent\\work\\mb3\\TaleWorlds.Shared\\Source\\GauntletUI\\TaleWorlds.GauntletUI\\Layout\\StackLayout.cs", "MeasureLinear", 297);
					}
					else if (child2.IsVisible && ((alignmentAxis == AlignmentAxis.Horizontal && child2.WidthSizePolicy == SizePolicy.StretchToParent) || (alignmentAxis == AlignmentAxis.Vertical && child2.HeightSizePolicy == SizePolicy.StretchToParent)))
					{
						ContainerItemDescription itemDescription2 = this.GetItemDescription(widget, child2, j);
						Vector2 measureSpec2 = new Vector2(0f, 0f);
						if (num6 <= 0f)
						{
							if (alignmentAxis == AlignmentAxis.Horizontal)
							{
								measureSpec2 = new Vector2(0f, measureSpec.Y);
							}
							else if (alignmentAxis == AlignmentAxis.Vertical)
							{
								measureSpec2 = new Vector2(measureSpec.X, 0f);
							}
						}
						else if (alignmentAxis == AlignmentAxis.Horizontal)
						{
							float x = num5 * itemDescription2.WidthStretchRatio / num3;
							if (num7 == 1)
							{
								x = num6;
							}
							measureSpec2 = new Vector2(x, measureSpec.Y);
						}
						else if (alignmentAxis == AlignmentAxis.Vertical)
						{
							float y = num5 * itemDescription2.HeightStretchRatio / num3;
							if (num7 == 1)
							{
								y = num6;
							}
							measureSpec2 = new Vector2(measureSpec.X, y);
						}
						child2.Measure(measureSpec2);
						num7--;
						Vector2 measuredSize = child2.MeasuredSize;
						measuredSize.X += child2.ScaledMarginLeft + child2.ScaledMarginRight;
						measuredSize.Y += child2.ScaledMarginTop + child2.ScaledMarginBottom;
						if (alignmentAxis == AlignmentAxis.Horizontal)
						{
							num6 -= measuredSize.X;
							num2 += measuredSize.X;
							num = MathF.Max(num, measuredSize.Y);
						}
						else if (alignmentAxis == AlignmentAxis.Vertical)
						{
							num6 -= measuredSize.Y;
							num += measuredSize.Y;
							num2 = MathF.Max(num2, measuredSize.X);
						}
					}
				}
			}
			float x2 = num2;
			float y2 = num;
			return new Vector2(x2, y2);
		}

		// Token: 0x06000449 RID: 1097 RVA: 0x000115C8 File Offset: 0x0000F7C8
		private void ParallelUpdateLayouts(Widget widget)
		{
			StackLayout.<>c__DisplayClass23_0 CS$<>8__locals1 = new StackLayout.<>c__DisplayClass23_0();
			CS$<>8__locals1.widget = widget;
			CS$<>8__locals1.<>4__this = this;
			TWParallel.ForWithoutRenderThread(0, CS$<>8__locals1.widget.ChildCount, new TWParallel.ParallelForAuxPredicate(CS$<>8__locals1.<ParallelUpdateLayouts>g__UpdateChildLayoutMT|0), 16);
		}

		// Token: 0x0600044A RID: 1098 RVA: 0x00011608 File Offset: 0x0000F808
		private void LayoutLinearHorizontal(Widget widget, float left, float bottom, float right, float top)
		{
			Container container = widget as Container;
			float num = 0f;
			float top2 = 0f;
			float num2 = right - left;
			float bottom2 = bottom - top;
			this._layoutBoxes.Clear();
			int num3 = 0;
			float num4 = 0f;
			for (int i = 0; i < widget.ChildCount; i++)
			{
				Widget child = widget.GetChild(i);
				if (child == null)
				{
					Debug.FailedAssert("Trying to measure a null child for parent" + widget.GetFullIDPath(), "C:\\BuildAgent\\work\\mb3\\TaleWorlds.Shared\\Source\\GauntletUI\\TaleWorlds.GauntletUI\\Layout\\StackLayout.cs", "LayoutLinearHorizontal", 418);
				}
				else if (child.IsVisible)
				{
					num3++;
					num4 += child.MeasuredSize.X + child.ScaledMarginLeft + child.ScaledMarginRight;
				}
			}
			if (container != null && container.IsDragHovering)
			{
				num4 += 20f;
			}
			if (this.LayoutMethod == LayoutMethod.HorizontalCentered || (this.LayoutMethod == LayoutMethod.HorizontalSpaced && num3 == 1))
			{
				num = (right - left) / 2f - num4 / 2f;
			}
			if (num3 > 0)
			{
				float num5 = right - left - num4;
				float num6 = (num3 > 1) ? (num5 / (float)(num3 - 1)) : 0f;
				for (int j = 0; j < widget.ChildCount; j++)
				{
					Widget child2 = widget.GetChild(j);
					if (child2 == null)
					{
						Debug.FailedAssert("Trying to measure a null child for parent" + widget.GetFullIDPath(), "C:\\BuildAgent\\work\\mb3\\TaleWorlds.Shared\\Source\\GauntletUI\\TaleWorlds.GauntletUI\\Layout\\StackLayout.cs", "LayoutLinearHorizontal", 451);
					}
					else
					{
						if (container != null && container.IsDragHovering && j == container.DragHoverInsertionIndex)
						{
							if (this.LayoutMethod == LayoutMethod.HorizontalRightToLeft)
							{
								num2 -= 20f;
							}
							else
							{
								num += 20f;
							}
						}
						if (child2.IsVisible)
						{
							float num7 = child2.MeasuredSize.X + child2.ScaledMarginLeft + child2.ScaledMarginRight;
							if (this.LayoutMethod == LayoutMethod.HorizontalRightToLeft)
							{
								num = num2 - num7;
							}
							else
							{
								num2 = num + num7;
							}
							if (widget.ChildCount < 64)
							{
								child2.Layout(num, bottom2, num2, top2);
							}
							else
							{
								LayoutBox value = new LayoutBox
								{
									Left = num,
									Right = num2,
									Bottom = bottom2,
									Top = top2
								};
								this._layoutBoxes.Add(j, value);
							}
							if (this.LayoutMethod == LayoutMethod.HorizontalRightToLeft)
							{
								num2 = num;
							}
							else if (this.LayoutMethod == LayoutMethod.HorizontalSpaced)
							{
								num = num2 + num6;
							}
							else
							{
								num = num2;
							}
						}
						else
						{
							this._layoutBoxes.Add(j, default(LayoutBox));
						}
					}
				}
			}
			if (widget.ChildCount >= 64)
			{
				this.ParallelUpdateLayouts(widget);
			}
		}

		// Token: 0x0600044B RID: 1099 RVA: 0x00011888 File Offset: 0x0000FA88
		private void LayoutLinearVertical(Widget widget, float left, float bottom, float right, float top)
		{
			Container container = widget as Container;
			float left2 = 0f;
			float num = 0f;
			float num2 = bottom - top;
			float right2 = right - left;
			this._layoutBoxes.Clear();
			int num3 = 0;
			float num4 = 0f;
			for (int i = 0; i < widget.ChildCount; i++)
			{
				Widget child = widget.GetChild(i);
				if (child == null)
				{
					Debug.FailedAssert("Trying to measure a null child for parent" + widget.GetFullIDPath(), "C:\\BuildAgent\\work\\mb3\\TaleWorlds.Shared\\Source\\GauntletUI\\TaleWorlds.GauntletUI\\Layout\\StackLayout.cs", "LayoutLinearVertical", 543);
				}
				else if (child.IsVisible)
				{
					num3++;
					num4 += child.MeasuredSize.Y + child.ScaledMarginTop + child.ScaledMarginBottom;
				}
			}
			if (container != null && container.IsDragHovering)
			{
				num4 += 20f;
			}
			if (this.LayoutMethod == LayoutMethod.VerticalCentered || (this.LayoutMethod == LayoutMethod.VerticalSpaced && num3 == 1))
			{
				num = (bottom - top) / 2f - num4 / 2f;
			}
			if (num3 > 0)
			{
				float num5 = bottom - top - num4;
				float num6 = (num3 > 1) ? (num5 / (float)(num3 - 1)) : 0f;
				for (int j = 0; j < widget.ChildCount; j++)
				{
					Widget child2 = widget.GetChild(j);
					if (child2 == null)
					{
						Debug.FailedAssert("Trying to measure a null child for parent" + widget.GetFullIDPath(), "C:\\BuildAgent\\work\\mb3\\TaleWorlds.Shared\\Source\\GauntletUI\\TaleWorlds.GauntletUI\\Layout\\StackLayout.cs", "LayoutLinearVertical", 576);
					}
					else
					{
						if (container != null && container.IsDragHovering && j == container.DragHoverInsertionIndex)
						{
							if (this.LayoutMethod == LayoutMethod.VerticalBottomToTop)
							{
								num2 -= 20f;
							}
							else
							{
								num += 20f;
							}
						}
						if (child2.IsVisible)
						{
							float num7 = child2.MeasuredSize.Y + child2.ScaledMarginTop + child2.ScaledMarginBottom;
							if (this.LayoutMethod == LayoutMethod.VerticalBottomToTop)
							{
								num = num2 - num7;
							}
							else
							{
								num2 = num + num7;
							}
							if (widget.ChildCount < 64)
							{
								child2.Layout(left2, num2, right2, num);
							}
							else
							{
								LayoutBox value = new LayoutBox
								{
									Left = left2,
									Right = right2,
									Bottom = num2,
									Top = num
								};
								this._layoutBoxes.Add(j, value);
							}
							if (this.LayoutMethod == LayoutMethod.VerticalBottomToTop)
							{
								num2 = num;
							}
							else if (this.LayoutMethod == LayoutMethod.VerticalSpaced)
							{
								num = num2 + num6;
							}
							else
							{
								num = num2;
							}
						}
						else
						{
							this._layoutBoxes.Add(j, default(LayoutBox));
						}
					}
				}
			}
			if (widget.ChildCount >= 64)
			{
				this.ParallelUpdateLayouts(widget);
			}
		}

		// Token: 0x0600044C RID: 1100 RVA: 0x00011B08 File Offset: 0x0000FD08
		public Vector2 GetDropGizmoPosition(Container widget, Vector2 draggedWidgetPosition)
		{
			int row = 0;
			if (this.LayoutMethod == LayoutMethod.VerticalTopToBottom || this.LayoutMethod == LayoutMethod.VerticalBottomToTop || this.LayoutMethod == LayoutMethod.VerticalCentered || this.LayoutMethod == LayoutMethod.VerticalSpaced)
			{
				row = 1;
			}
			bool flag = this.LayoutMethod == LayoutMethod.HorizontalRightToLeft || this.LayoutMethod == LayoutMethod.VerticalBottomToTop;
			int indexForDrop = this.GetIndexForDrop(widget, draggedWidgetPosition);
			int num = indexForDrop - 1;
			Vector2 globalPosition = widget.GlobalPosition;
			Vector2 globalPosition2 = widget.GlobalPosition;
			if (!flag)
			{
				if (num >= 0 && num < widget.ChildCount)
				{
					Widget child = widget.GetChild(num);
					StackLayout.SetData(ref globalPosition, row, StackLayout.GetData(child.GlobalPosition, row) + StackLayout.GetData(child.Size, row));
				}
				if (indexForDrop >= 0 && indexForDrop < widget.ChildCount)
				{
					StackLayout.SetData(ref globalPosition2, row, StackLayout.GetData(widget.GetChild(indexForDrop).GlobalPosition, row));
				}
				else if (indexForDrop >= widget.ChildCount && widget.ChildCount > 0)
				{
					StackLayout.SetData(ref globalPosition2, row, StackLayout.GetData(globalPosition, row) + 20f);
				}
			}
			else
			{
				StackLayout.SetData(ref globalPosition, row, StackLayout.GetData(globalPosition, row) + StackLayout.GetData(widget.Size, row));
				StackLayout.SetData(ref globalPosition2, row, StackLayout.GetData(globalPosition2, row) + StackLayout.GetData(widget.Size, row));
				if (num >= 0 && num < widget.ChildCount)
				{
					Widget child2 = widget.GetChild(num);
					StackLayout.SetData(ref globalPosition, row, StackLayout.GetData(child2.GlobalPosition, row));
				}
				if (indexForDrop >= 0 && indexForDrop < widget.ChildCount)
				{
					Widget child3 = widget.GetChild(indexForDrop);
					StackLayout.SetData(ref globalPosition2, row, StackLayout.GetData(child3.GlobalPosition, row) + StackLayout.GetData(child3.Size, row));
				}
				else if (indexForDrop >= widget.ChildCount && widget.ChildCount > 0)
				{
					StackLayout.SetData(ref globalPosition2, row, StackLayout.GetData(globalPosition, row) - 20f);
				}
			}
			return new Vector2((globalPosition.X + globalPosition2.X) / 2f, (globalPosition.Y + globalPosition2.Y) / 2f);
		}

		// Token: 0x04000220 RID: 544
		private const int DragHoverAperture = 20;

		// Token: 0x04000221 RID: 545
		private readonly Dictionary<int, LayoutBox> _layoutBoxes;

		// Token: 0x04000222 RID: 546
		private Widget _parallelMeasureBasicChildWidget;

		// Token: 0x04000223 RID: 547
		private Vector2 _parallelMeasureBasicChildMeasureSpec;

		// Token: 0x04000224 RID: 548
		private AlignmentAxis _parallelMeasureBasicChildAlignmentAxis;

		// Token: 0x04000225 RID: 549
		private TWParallel.ParallelForAuxPredicate _parallelMeasureBasicChildDelegate;
	}
}
