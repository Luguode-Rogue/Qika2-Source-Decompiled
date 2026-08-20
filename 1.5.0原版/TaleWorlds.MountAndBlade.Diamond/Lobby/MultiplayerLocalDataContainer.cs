using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Newtonsoft.Json;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.Diamond.Lobby
{
	// Token: 0x02000171 RID: 369
	public abstract class MultiplayerLocalDataContainer<T> where T : MultiplayerLocalData
	{
		// Token: 0x06000A31 RID: 2609 RVA: 0x00010623 File Offset: 0x0000E823
		public MultiplayerLocalDataContainer()
		{
			this._operationQueue = new List<MultiplayerLocalDataContainer<T>.ContainerOperation>();
			this._dataList = new List<T>();
			this._saveDirectoryName = this.GetSaveDirectoryName();
			this._saveFileName = this.GetSaveFileName();
			this._isCacheDirty = true;
		}

		// Token: 0x06000A32 RID: 2610
		protected abstract string GetSaveDirectoryName();

		// Token: 0x06000A33 RID: 2611
		protected abstract string GetSaveFileName();

		// Token: 0x06000A34 RID: 2612 RVA: 0x00010660 File Offset: 0x0000E860
		public void AddEntry(T item)
		{
			List<MultiplayerLocalDataContainer<T>.ContainerOperation> operationQueue = this._operationQueue;
			lock (operationQueue)
			{
				MultiplayerLocalDataContainer<T>.ContainerOperation item2 = MultiplayerLocalDataContainer<T>.ContainerOperation.CreateAsAdd(item);
				this._operationQueue.Add(item2);
			}
		}

		// Token: 0x06000A35 RID: 2613 RVA: 0x000106B0 File Offset: 0x0000E8B0
		public void InsertEntry(T item, int index)
		{
			List<MultiplayerLocalDataContainer<T>.ContainerOperation> operationQueue = this._operationQueue;
			lock (operationQueue)
			{
				MultiplayerLocalDataContainer<T>.ContainerOperation item2 = MultiplayerLocalDataContainer<T>.ContainerOperation.CreateAsInsert(item, index);
				this._operationQueue.Add(item2);
			}
		}

		// Token: 0x06000A36 RID: 2614 RVA: 0x00010700 File Offset: 0x0000E900
		public void RemoveEntry(T item)
		{
			List<MultiplayerLocalDataContainer<T>.ContainerOperation> operationQueue = this._operationQueue;
			lock (operationQueue)
			{
				MultiplayerLocalDataContainer<T>.ContainerOperation item2 = MultiplayerLocalDataContainer<T>.ContainerOperation.CreateAsRemove(item);
				this._operationQueue.Add(item2);
			}
		}

		// Token: 0x06000A37 RID: 2615 RVA: 0x00010750 File Offset: 0x0000E950
		public MBReadOnlyList<T> GetEntries()
		{
			return new MBReadOnlyList<T>(this._dataList);
		}

		// Token: 0x06000A38 RID: 2616 RVA: 0x00010760 File Offset: 0x0000E960
		internal async Task Tick(float dt)
		{
			if (this._isCacheDirty)
			{
				await this.LoadFileAux();
				this._isCacheDirty = false;
			}
			while (this._operationQueue.Count > 0)
			{
				this.HandleOperation(this._operationQueue[0]);
				this._operationQueue.RemoveAt(0);
			}
			if (this._isFileDirty)
			{
				await this.SaveFileAux();
				this._isFileDirty = false;
			}
		}

		// Token: 0x06000A39 RID: 2617 RVA: 0x000107A8 File Offset: 0x0000E9A8
		private void HandleOperation(MultiplayerLocalDataContainer<T>.ContainerOperation operation)
		{
			switch (operation.OperationType)
			{
			case MultiplayerLocalDataContainer<T>.OperationType.Add:
				this.AddEntryAux(operation.Item);
				return;
			case MultiplayerLocalDataContainer<T>.OperationType.Insert:
				this.InsertEntryAux(operation.Item, operation.Index);
				return;
			case MultiplayerLocalDataContainer<T>.OperationType.Remove:
				this.RemoveEntryAux(operation.Item);
				return;
			default:
				return;
			}
		}

		// Token: 0x06000A3A RID: 2618 RVA: 0x000107FC File Offset: 0x0000E9FC
		private void AddEntryAux(T item)
		{
			bool flag;
			this.OnBeforeAddEntry(item, out flag);
			if (!flag)
			{
				return;
			}
			bool flag2 = false;
			using (List<T>.Enumerator enumerator = this._dataList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.HasSameContentWith(item))
					{
						flag2 = true;
						break;
					}
				}
			}
			if (!flag2)
			{
				this._dataList.Add(item);
			}
			else
			{
				Debug.FailedAssert("Item is already in container: " + item, "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade.Diamond\\Lobby\\MultiplayerLocalDataManager.cs", "AddEntryAux", 234);
			}
			this._isFileDirty = true;
		}

		// Token: 0x06000A3B RID: 2619 RVA: 0x000108A8 File Offset: 0x0000EAA8
		private void InsertEntryAux(T item, int index)
		{
			bool flag;
			this.OnBeforeAddEntry(item, out flag);
			if (!flag)
			{
				return;
			}
			bool flag2 = false;
			using (List<T>.Enumerator enumerator = this._dataList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.HasSameContentWith(item))
					{
						flag2 = true;
						break;
					}
				}
			}
			if (!flag2)
			{
				if (index >= 0 && index < this._dataList.Count)
				{
					this._dataList.Insert(index, item);
				}
				else
				{
					this._dataList.Add(item);
				}
			}
			else
			{
				Debug.FailedAssert("Item is already in container: " + item, "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade.Diamond\\Lobby\\MultiplayerLocalDataManager.cs", "InsertEntryAux", 272);
			}
			this._isFileDirty = true;
		}

		// Token: 0x06000A3C RID: 2620 RVA: 0x00010978 File Offset: 0x0000EB78
		protected virtual void OnBeforeAddEntry(T item, out bool canAddEntry)
		{
			canAddEntry = true;
		}

		// Token: 0x06000A3D RID: 2621 RVA: 0x00010980 File Offset: 0x0000EB80
		private void RemoveEntryAux(T item)
		{
			bool flag;
			this.OnBeforeRemoveEntry(item, out flag);
			if (!flag)
			{
				return;
			}
			int count = this._dataList.Count;
			for (int i = this._dataList.Count - 1; i >= 0; i--)
			{
				if (this._dataList[i].HasSameContentWith(item))
				{
					this._dataList.Remove(item);
				}
			}
			if (count == this._dataList.Count)
			{
				Debug.FailedAssert("Item is not in container: " + item, "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade.Diamond\\Lobby\\MultiplayerLocalDataManager.cs", "RemoveEntryAux", 304);
			}
			this._isFileDirty = true;
		}

		// Token: 0x06000A3E RID: 2622 RVA: 0x00010A22 File Offset: 0x0000EC22
		protected virtual void OnBeforeRemoveEntry(T item, out bool canRemoveEntry)
		{
			canRemoveEntry = true;
		}

		// Token: 0x06000A3F RID: 2623 RVA: 0x00010A27 File Offset: 0x0000EC27
		private PlatformFilePath GetDataFilePath()
		{
			return new PlatformFilePath(new PlatformDirectoryPath(PlatformFileType.User, this._saveDirectoryName), this._saveFileName);
		}

		// Token: 0x06000A40 RID: 2624 RVA: 0x00010A40 File Offset: 0x0000EC40
		private async Task SaveFileAux()
		{
			try
			{
				await FileHelper.SaveFileAsync(this.GetDataFilePath(), Common.SerializeObjectAsJson(this._dataList));
			}
			catch (Exception ex)
			{
				Debug.FailedAssert("An exception occured while trying to save " + base.GetType().Name + " data: " + ex.Message, "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade.Diamond\\Lobby\\MultiplayerLocalDataManager.cs", "SaveFileAux", 331);
			}
		}

		// Token: 0x06000A41 RID: 2625 RVA: 0x00010A88 File Offset: 0x0000EC88
		private async Task LoadFileAux()
		{
			PlatformFilePath oldFilePath = this.GetCompatibilityFilePath();
			if (FileHelper.FileExists(oldFilePath))
			{
				string text = await FileHelper.GetFileContentStringAsync(oldFilePath);
				FileHelper.DeleteFile(oldFilePath);
				if (!string.IsNullOrEmpty(text))
				{
					this._dataList.Clear();
					List<T> list = null;
					try
					{
						list = JsonConvert.DeserializeObject<List<T>>(text);
					}
					catch
					{
						try
						{
							list = this.DeserializeInCompatibilityMode(text);
						}
						catch
						{
							Debug.FailedAssert("Failed to load old data in compatibility mode", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade.Diamond\\Lobby\\MultiplayerLocalDataManager.cs", "LoadFileAux", 362);
						}
					}
					if (list != null)
					{
						foreach (T item in list)
						{
							this._dataList.Add(item);
						}
					}
					this._isFileDirty = true;
					return;
				}
			}
			PlatformFilePath dataFilePath = this.GetDataFilePath();
			if (FileHelper.FileExists(dataFilePath))
			{
				string text2 = await FileHelper.GetFileContentStringAsync(dataFilePath);
				if (!string.IsNullOrEmpty(text2))
				{
					this._dataList.Clear();
					List<T> list2 = null;
					try
					{
						list2 = JsonConvert.DeserializeObject<List<T>>(text2);
					}
					catch
					{
						try
						{
							list2 = this.DeserializeInCompatibilityMode(text2);
							this._isFileDirty = true;
						}
						catch
						{
							Debug.FailedAssert("Failed to load file in compatibility mode", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade.Diamond\\Lobby\\MultiplayerLocalDataManager.cs", "LoadFileAux", 403);
						}
					}
					if (list2 != null)
					{
						foreach (T item2 in list2)
						{
							this._dataList.Add(item2);
						}
					}
				}
			}
		}

		// Token: 0x06000A42 RID: 2626 RVA: 0x00010ACD File Offset: 0x0000ECCD
		protected virtual PlatformFilePath GetCompatibilityFilePath()
		{
			return new PlatformFilePath(new PlatformDirectoryPath(PlatformFileType.User, "DataOld"), "TmpData");
		}

		// Token: 0x06000A43 RID: 2627 RVA: 0x00010AE4 File Offset: 0x0000ECE4
		protected virtual List<T> DeserializeInCompatibilityMode(string serializedJson)
		{
			return null;
		}

		// Token: 0x04000516 RID: 1302
		private readonly string _saveDirectoryName;

		// Token: 0x04000517 RID: 1303
		private readonly string _saveFileName;

		// Token: 0x04000518 RID: 1304
		private readonly List<MultiplayerLocalDataContainer<T>.ContainerOperation> _operationQueue;

		// Token: 0x04000519 RID: 1305
		private readonly List<T> _dataList;

		// Token: 0x0400051A RID: 1306
		private bool _isFileDirty;

		// Token: 0x0400051B RID: 1307
		private bool _isCacheDirty;

		// Token: 0x020001E0 RID: 480
		private enum OperationType
		{
			// Token: 0x0400071B RID: 1819
			Add,
			// Token: 0x0400071C RID: 1820
			Insert,
			// Token: 0x0400071D RID: 1821
			Remove
		}

		// Token: 0x020001E1 RID: 481
		private struct ContainerOperation
		{
			// Token: 0x06000B7D RID: 2941 RVA: 0x00017BBA File Offset: 0x00015DBA
			private ContainerOperation(MultiplayerLocalDataContainer<T>.OperationType type, T item, int index)
			{
				this.OperationType = type;
				this.Item = item;
				this.Index = index;
			}

			// Token: 0x06000B7E RID: 2942 RVA: 0x00017BD1 File Offset: 0x00015DD1
			public static MultiplayerLocalDataContainer<T>.ContainerOperation CreateAsAdd(T item)
			{
				return new MultiplayerLocalDataContainer<T>.ContainerOperation(MultiplayerLocalDataContainer<T>.OperationType.Add, item, -1);
			}

			// Token: 0x06000B7F RID: 2943 RVA: 0x00017BDB File Offset: 0x00015DDB
			public static MultiplayerLocalDataContainer<T>.ContainerOperation CreateAsRemove(T item)
			{
				return new MultiplayerLocalDataContainer<T>.ContainerOperation(MultiplayerLocalDataContainer<T>.OperationType.Remove, item, -1);
			}

			// Token: 0x06000B80 RID: 2944 RVA: 0x00017BE5 File Offset: 0x00015DE5
			public static MultiplayerLocalDataContainer<T>.ContainerOperation CreateAsInsert(T item, int index)
			{
				return new MultiplayerLocalDataContainer<T>.ContainerOperation(MultiplayerLocalDataContainer<T>.OperationType.Insert, item, index);
			}

			// Token: 0x0400071E RID: 1822
			public readonly MultiplayerLocalDataContainer<T>.OperationType OperationType;

			// Token: 0x0400071F RID: 1823
			public readonly T Item;

			// Token: 0x04000720 RID: 1824
			public readonly int Index;
		}

		// Token: 0x020001E2 RID: 482
		private class ContainerOperationComparer : IComparer<MultiplayerLocalDataContainer<T>.ContainerOperation>
		{
			// Token: 0x06000B81 RID: 2945 RVA: 0x00017BEF File Offset: 0x00015DEF
			public int Compare(MultiplayerLocalDataContainer<T>.ContainerOperation x, MultiplayerLocalDataContainer<T>.ContainerOperation y)
			{
				return x.OperationType.CompareTo(y.OperationType);
			}
		}
	}
}
