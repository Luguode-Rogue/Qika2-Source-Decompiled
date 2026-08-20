using System;
using TaleWorlds.Library;

namespace TaleWorlds.CampaignSystem.Map
{
	// Token: 0x0200022C RID: 556
	internal class LocatorGrid<T> where T : ILocatable<T>
	{
		// Token: 0x06002173 RID: 8563 RVA: 0x00094629 File Offset: 0x00092829
		internal LocatorGrid(float gridNodeSize = 5f, int gridWidth = 32, int gridHeight = 32)
		{
			this._width = gridWidth;
			this._height = gridHeight;
			this._gridNodeSize = gridNodeSize;
			this._nodes = new T[this._width * this._height];
		}

		// Token: 0x06002174 RID: 8564 RVA: 0x0009465E File Offset: 0x0009285E
		private int MapCoordinates(int x, int y)
		{
			x %= this._width;
			if (x < 0)
			{
				x += this._width;
			}
			y %= this._height;
			if (y < 0)
			{
				y += this._height;
			}
			return y * this._width + x;
		}

		// Token: 0x06002175 RID: 8565 RVA: 0x0009469C File Offset: 0x0009289C
		internal bool CheckWhetherPositionsAreInSameNode(Vec2 pos1, ILocatable<T> locatable)
		{
			int num = this.Pos2NodeIndex(pos1);
			int locatorNodeIndex = locatable.LocatorNodeIndex;
			return num == locatorNodeIndex;
		}

		// Token: 0x06002176 RID: 8566 RVA: 0x000946BC File Offset: 0x000928BC
		internal bool UpdateLocator(T locatable)
		{
			ILocatable<T> locatable2 = locatable;
			Vec2 getPosition2D = locatable2.GetPosition2D;
			int num = this.Pos2NodeIndex(getPosition2D);
			if (num != locatable2.LocatorNodeIndex)
			{
				if (locatable2.LocatorNodeIndex >= 0)
				{
					this.RemoveFromList(locatable2);
				}
				this.AddToList(num, locatable);
				locatable2.LocatorNodeIndex = num;
				return true;
			}
			return false;
		}

		// Token: 0x06002177 RID: 8567 RVA: 0x0009470C File Offset: 0x0009290C
		private void RemoveFromList(ILocatable<T> locatable)
		{
			if (this._nodes[locatable.LocatorNodeIndex] == locatable)
			{
				this._nodes[locatable.LocatorNodeIndex] = locatable.NextLocatable;
				locatable.NextLocatable = default(T);
				return;
			}
			ILocatable<T> locatable2;
			if ((locatable2 = this._nodes[locatable.LocatorNodeIndex]) != null)
			{
				while (locatable2.NextLocatable != null)
				{
					if (locatable2.NextLocatable == locatable)
					{
						locatable2.NextLocatable = locatable.NextLocatable;
						locatable.NextLocatable = default(T);
						return;
					}
					locatable2 = locatable2.NextLocatable;
				}
				Debug.FailedAssert("cannot remove party from MapLocator: " + locatable.ToString(), "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.CampaignSystem\\Map\\LocatorGrid.cs", "RemoveFromList", 134);
			}
		}

		// Token: 0x06002178 RID: 8568 RVA: 0x000947DC File Offset: 0x000929DC
		private void AddToList(int nodeIndex, T locator)
		{
			T nextLocatable = this._nodes[nodeIndex];
			this._nodes[nodeIndex] = locator;
			locator.NextLocatable = nextLocatable;
		}

		// Token: 0x06002179 RID: 8569 RVA: 0x00094810 File Offset: 0x00092A10
		private T FindLocatableOnNextNode(ref LocatableSearchData<T> data)
		{
			T t = default(T);
			do
			{
				data.CurrentY++;
				if (data.CurrentY > data.MaxYInclusive)
				{
					data.CurrentY = data.MinY;
					data.CurrentX++;
				}
				if (data.CurrentX <= data.MaxXInclusive)
				{
					int num = this.MapCoordinates(data.CurrentX, data.CurrentY);
					t = this._nodes[num];
				}
			}
			while (t == null && data.CurrentX <= data.MaxXInclusive);
			return t;
		}

		// Token: 0x0600217A RID: 8570 RVA: 0x0009489C File Offset: 0x00092A9C
		internal T FindNextLocatable(ref LocatableSearchData<T> data)
		{
			if (data.CurrentLocatable != null)
			{
				data.CurrentLocatable = data.CurrentLocatable.NextLocatable;
				while (data.CurrentLocatable != null)
				{
					if (data.CurrentLocatable.GetPosition2D.DistanceSquared(data.Position) < data.RadiusSquared)
					{
						break;
					}
					data.CurrentLocatable = data.CurrentLocatable.NextLocatable;
				}
			}
			while (data.CurrentLocatable == null && data.CurrentX <= data.MaxXInclusive)
			{
				data.CurrentLocatable = this.FindLocatableOnNextNode(ref data);
				while (data.CurrentLocatable != null && data.CurrentLocatable.GetPosition2D.DistanceSquared(data.Position) >= data.RadiusSquared)
				{
					data.CurrentLocatable = data.CurrentLocatable.NextLocatable;
				}
			}
			return (T)((object)data.CurrentLocatable);
		}

		// Token: 0x0600217B RID: 8571 RVA: 0x00094984 File Offset: 0x00092B84
		internal LocatableSearchData<T> StartFindingLocatablesAroundPosition(Vec2 position, float radius)
		{
			int minX;
			int minY;
			int maxX;
			int maxY;
			this.GetBoundaries(position, radius, out minX, out minY, out maxX, out maxY);
			return new LocatableSearchData<T>(position, radius, minX, minY, maxX, maxY);
		}

		// Token: 0x0600217C RID: 8572 RVA: 0x000949AC File Offset: 0x00092BAC
		internal void RemoveLocatable(T locatable)
		{
			ILocatable<T> locatable2 = locatable;
			if (locatable2.LocatorNodeIndex >= 0)
			{
				this.RemoveFromList(locatable2);
			}
		}

		// Token: 0x0600217D RID: 8573 RVA: 0x000949D0 File Offset: 0x00092BD0
		private void GetBoundaries(Vec2 position, float radius, out int minX, out int minY, out int maxX, out int maxY)
		{
			Vec2 v = new Vec2(radius, radius);
			this.GetGridIndices(position - v, out minX, out minY);
			this.GetGridIndices(position + v, out maxX, out maxY);
			int num = Math.Min(maxX - minX, this._width - 1);
			int num2 = Math.Min(maxY - minY, this._height - 1);
			minX %= this._width;
			minY %= this._height;
			maxX = minX + num;
			maxY = minY + num2;
		}

		// Token: 0x0600217E RID: 8574 RVA: 0x00094A57 File Offset: 0x00092C57
		private void GetGridIndices(Vec2 position, out int x, out int y)
		{
			x = MathF.Floor(position.x / this._gridNodeSize);
			y = MathF.Floor(position.y / this._gridNodeSize);
		}

		// Token: 0x0600217F RID: 8575 RVA: 0x00094A84 File Offset: 0x00092C84
		private int Pos2NodeIndex(Vec2 position)
		{
			int x;
			int y;
			this.GetGridIndices(position, out x, out y);
			return this.MapCoordinates(x, y);
		}

		// Token: 0x040009C3 RID: 2499
		private const float DefaultGridNodeSize = 5f;

		// Token: 0x040009C4 RID: 2500
		private const int DefaultGridWidth = 32;

		// Token: 0x040009C5 RID: 2501
		private const int DefaultGridHeight = 32;

		// Token: 0x040009C6 RID: 2502
		private readonly T[] _nodes;

		// Token: 0x040009C7 RID: 2503
		private readonly float _gridNodeSize;

		// Token: 0x040009C8 RID: 2504
		private readonly int _width;

		// Token: 0x040009C9 RID: 2505
		private readonly int _height;
	}
}
