using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Library;
using TaleWorlds.SaveSystem.Definition;

namespace TaleWorlds.SaveSystem.Save
{
	// Token: 0x0200002A RID: 42
	public class LegacySaveContext : ISaveContext
	{
		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000187 RID: 391 RVA: 0x00007EF5 File Offset: 0x000060F5
		// (set) Token: 0x06000188 RID: 392 RVA: 0x00007EFD File Offset: 0x000060FD
		public object RootObject { get; private set; }

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000189 RID: 393 RVA: 0x00007F06 File Offset: 0x00006106
		// (set) Token: 0x0600018A RID: 394 RVA: 0x00007F0E File Offset: 0x0000610E
		public GameData SaveData { get; private set; }

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x0600018B RID: 395 RVA: 0x00007F17 File Offset: 0x00006117
		// (set) Token: 0x0600018C RID: 396 RVA: 0x00007F1F File Offset: 0x0000611F
		public DefinitionContext DefinitionContext { get; private set; }

		// Token: 0x0600018D RID: 397 RVA: 0x00007F28 File Offset: 0x00006128
		public static LegacySaveContext.SaveStatistics GetStatistics()
		{
			return new LegacySaveContext.SaveStatistics(LegacySaveContext._typeStatistics, LegacySaveContext._containerStatistics);
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x0600018E RID: 398 RVA: 0x00007F39 File Offset: 0x00006139
		public static bool EnableSaveStatistics
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600018F RID: 399 RVA: 0x00007F3C File Offset: 0x0000613C
		public LegacySaveContext(DefinitionContext definitionContext)
		{
			this.DefinitionContext = definitionContext;
			this._childObjects = new List<object>(131072);
			this._idsOfChildObjects = new Dictionary<object, int>(131072);
			this._strings = new List<string>(131072);
			this._idsOfStrings = new Dictionary<string, int>(131072);
			this._childContainers = new List<object>(131072);
			this._idsOfChildContainers = new Dictionary<object, int>(131072);
			this._temporaryCollectedObjects = new List<object>(4096);
			this._locker = new object();
		}

		// Token: 0x06000190 RID: 400 RVA: 0x00007FD4 File Offset: 0x000061D4
		private void CollectObjects()
		{
			using (new PerformanceTestBlock("SaveContext::CollectObjects"))
			{
				this._objectsToIterate = new Queue<object>(1024);
				this._objectsToIterate.Enqueue(this.RootObject);
				while (this._objectsToIterate.Count > 0)
				{
					object obj = this._objectsToIterate.Dequeue();
					ContainerType containerType;
					if (obj.GetType().IsContainer(out containerType))
					{
						this.CollectContainerObjects(containerType, obj);
					}
					else
					{
						this.CollectObjects(obj);
					}
				}
			}
		}

		// Token: 0x06000191 RID: 401 RVA: 0x00008068 File Offset: 0x00006268
		private void CollectContainerObjects(ContainerType containerType, object parent)
		{
			if (!this._idsOfChildContainers.ContainsKey(parent))
			{
				int count = this._childContainers.Count;
				this._childContainers.Add(parent);
				this._idsOfChildContainers.Add(parent, count);
				Type type = parent.GetType();
				ContainerDefinition containerDefinition = this.DefinitionContext.GetContainerDefinition(type);
				if (containerDefinition == null)
				{
					string message = "Cant find definition for " + type.FullName;
					Debug.Print(message, 0, Debug.DebugColor.Red, 17592186044416UL);
					Debug.FailedAssert(message, "C:\\BuildAgent\\work\\mb3\\TaleWorlds.Shared\\Source\\Base\\TaleWorlds.SaveSystem\\Save\\LegacySaveContext.cs", "CollectContainerObjects", 151);
				}
				ContainerSaveData.GetChildObjects(this, containerDefinition, containerType, parent, this._temporaryCollectedObjects);
				for (int i = 0; i < this._temporaryCollectedObjects.Count; i++)
				{
					object obj = this._temporaryCollectedObjects[i];
					if (obj != null)
					{
						this._objectsToIterate.Enqueue(obj);
					}
				}
				this._temporaryCollectedObjects.Clear();
			}
		}

		// Token: 0x06000192 RID: 402 RVA: 0x00008148 File Offset: 0x00006348
		private void CollectObjects(object parent)
		{
			if (!this._idsOfChildObjects.ContainsKey(parent))
			{
				int count = this._childObjects.Count;
				this._childObjects.Add(parent);
				this._idsOfChildObjects.Add(parent, count);
				Type type = parent.GetType();
				TypeDefinition classDefinition = this.DefinitionContext.GetClassDefinition(type);
				if (classDefinition == null)
				{
					throw new Exception("Could not find type definition of type: " + type);
				}
				ObjectSaveData.GetChildObjects(this, classDefinition, parent, this._temporaryCollectedObjects);
				for (int i = 0; i < this._temporaryCollectedObjects.Count; i++)
				{
					object obj = this._temporaryCollectedObjects[i];
					if (obj != null)
					{
						this._objectsToIterate.Enqueue(obj);
					}
				}
				this._temporaryCollectedObjects.Clear();
			}
		}

		// Token: 0x06000193 RID: 403 RVA: 0x00008204 File Offset: 0x00006404
		public void AddStrings(List<string> texts)
		{
			object locker = this._locker;
			lock (locker)
			{
				for (int i = 0; i < texts.Count; i++)
				{
					string text = texts[i];
					if (text != null && !this._idsOfStrings.ContainsKey(text))
					{
						int count = this._strings.Count;
						this._idsOfStrings.Add(text, count);
						this._strings.Add(text);
					}
				}
			}
		}

		// Token: 0x06000194 RID: 404 RVA: 0x00008290 File Offset: 0x00006490
		public int AddOrGetStringId(string text)
		{
			int num = -1;
			if (text == null)
			{
				num = -1;
			}
			else
			{
				object locker = this._locker;
				lock (locker)
				{
					int num2;
					if (this._idsOfStrings.TryGetValue(text, out num2))
					{
						num = num2;
					}
					else
					{
						num = this._strings.Count;
						this._idsOfStrings.Add(text, num);
						this._strings.Add(text);
					}
				}
			}
			return num;
		}

		// Token: 0x06000195 RID: 405 RVA: 0x00008310 File Offset: 0x00006510
		public int GetObjectId(object target)
		{
			int result;
			if (!this._idsOfChildObjects.TryGetValue(target, out result))
			{
				Debug.Print(string.Format("SAVE ERROR. Cant find {0} with type {1}", target, target.GetType()), 0, Debug.DebugColor.White, 17592186044416UL);
				Debug.FailedAssert("SAVE ERROR. Cant find target object on save", "C:\\BuildAgent\\work\\mb3\\TaleWorlds.Shared\\Source\\Base\\TaleWorlds.SaveSystem\\Save\\LegacySaveContext.cs", "GetObjectId", 258);
			}
			return result;
		}

		// Token: 0x06000196 RID: 406 RVA: 0x00008369 File Offset: 0x00006569
		public int GetContainerId(object target)
		{
			return this._idsOfChildContainers[target];
		}

		// Token: 0x06000197 RID: 407 RVA: 0x00008378 File Offset: 0x00006578
		public int GetStringId(string target)
		{
			if (target == null)
			{
				return -1;
			}
			int result = -1;
			object locker = this._locker;
			lock (locker)
			{
				result = this._idsOfStrings[target];
			}
			return result;
		}

		// Token: 0x06000198 RID: 408 RVA: 0x000083C8 File Offset: 0x000065C8
		private static void SaveStringTo(SaveEntryFolder stringsFolder, int id, string value)
		{
			BinaryWriter binaryWriter = BinaryWriterFactory.GetBinaryWriter();
			binaryWriter.WriteString(value);
			stringsFolder.CreateEntry(new EntryId(id, SaveEntryExtension.Txt)).FillFrom(binaryWriter);
			BinaryWriterFactory.ReleaseBinaryWriter(binaryWriter);
		}

		// Token: 0x06000199 RID: 409 RVA: 0x000083FC File Offset: 0x000065FC
		public bool Save(object target, MetaData metaData, out string errorMessage)
		{
			errorMessage = "";
			bool result = false;
			if (LegacySaveContext.EnableSaveStatistics)
			{
				LegacySaveContext._typeStatistics = new Dictionary<string, ValueTuple<int, int, int, long>>();
				LegacySaveContext._containerStatistics = new Dictionary<string, ValueTuple<int, int, int, int, long>>();
			}
			try
			{
				this.RootObject = target;
				using (new PerformanceTestBlock("SaveContext::Save"))
				{
					BinaryWriterFactory.Initialize();
					this.CollectObjects();
					ArchiveConcurrentSerializer headerSerializer = new ArchiveConcurrentSerializer();
					byte[][] objectData = new byte[this._childObjects.Count][];
					using (new PerformanceTestBlock("SaveContext::Saving Objects"))
					{
						if (!LegacySaveContext.EnableSaveStatistics)
						{
							TWParallel.ForWithoutRenderThread(0, this._childObjects.Count, delegate(int startInclusive, int endExclusive)
							{
								for (int l = startInclusive; l < endExclusive; l++)
								{
									this.SaveSingleObject(headerSerializer, objectData, l);
								}
							}, 16);
						}
						else
						{
							for (int i = 0; i < this._childObjects.Count; i++)
							{
								this.SaveSingleObject(headerSerializer, objectData, i);
							}
						}
					}
					byte[][] containerData = new byte[this._childContainers.Count][];
					using (new PerformanceTestBlock("SaveContext::Saving Containers"))
					{
						if (!LegacySaveContext.EnableSaveStatistics)
						{
							TWParallel.ForWithoutRenderThread(0, this._childContainers.Count, delegate(int startInclusive, int endExclusive)
							{
								for (int l = startInclusive; l < endExclusive; l++)
								{
									this.SaveSingleContainer(headerSerializer, containerData, l);
								}
							}, 16);
						}
						else
						{
							for (int j = 0; j < this._childContainers.Count; j++)
							{
								this.SaveSingleContainer(headerSerializer, containerData, j);
							}
						}
					}
					SaveEntryFolder saveEntryFolder = SaveEntryFolder.CreateRootFolder();
					BinaryWriter binaryWriter = BinaryWriterFactory.GetBinaryWriter();
					binaryWriter.WriteInt(this._idsOfChildObjects.Count);
					binaryWriter.WriteInt(this._strings.Count);
					binaryWriter.WriteInt(this._idsOfChildContainers.Count);
					saveEntryFolder.CreateEntry(new EntryId(-1, SaveEntryExtension.Config)).FillFrom(binaryWriter);
					headerSerializer.SerializeFolderConcurrent(saveEntryFolder);
					BinaryWriterFactory.ReleaseBinaryWriter(binaryWriter);
					ArchiveSerializer archiveSerializer = new ArchiveSerializer();
					SaveEntryFolder saveEntryFolder2 = SaveEntryFolder.CreateRootFolder();
					SaveEntryFolder stringsFolder = archiveSerializer.CreateFolder(saveEntryFolder2, new FolderId(-1, SaveFolderExtension.Strings), this._strings.Count);
					for (int k = 0; k < this._strings.Count; k++)
					{
						string value = this._strings[k];
						LegacySaveContext.SaveStringTo(stringsFolder, k, value);
					}
					archiveSerializer.SerializeFolder(saveEntryFolder2);
					byte[] header = headerSerializer.FinalizeAndGetBinaryDataConcurrent();
					byte[] strings = archiveSerializer.FinalizeAndGetBinaryData();
					this.SaveData = new GameData(header, strings, objectData, containerData);
					BinaryWriterFactory.Release();
				}
				result = true;
			}
			catch (Exception ex)
			{
				errorMessage = "SaveContext Error\n";
				errorMessage += ex.Message;
				result = false;
			}
			return result;
		}

		// Token: 0x0600019A RID: 410 RVA: 0x00008710 File Offset: 0x00006910
		private void SaveSingleObject(ArchiveConcurrentSerializer headerSerializer, byte[][] objectData, int id)
		{
			object target = this._childObjects[id];
			ArchiveSerializer archiveSerializer = new ArchiveSerializer();
			SaveEntryFolder saveEntryFolder = SaveEntryFolder.CreateRootFolder();
			SaveEntryFolder saveEntryFolder2 = SaveEntryFolder.CreateRootFolder();
			ObjectSaveData objectSaveData = new ObjectSaveData(this, id, target, true);
			objectSaveData.CollectStructs();
			objectSaveData.CollectMembers();
			objectSaveData.CollectStrings();
			objectSaveData.SaveHeaderTo(saveEntryFolder2, headerSerializer);
			objectSaveData.SaveTo(saveEntryFolder, archiveSerializer);
			headerSerializer.SerializeFolderConcurrent(saveEntryFolder2);
			archiveSerializer.SerializeFolder(saveEntryFolder);
			byte[] array = archiveSerializer.FinalizeAndGetBinaryData();
			objectData[id] = array;
			if (LegacySaveContext.EnableSaveStatistics)
			{
				string name = objectSaveData.Type.Name;
				int num = array.Length;
				ValueTuple<int, int, int, long> valueTuple;
				if (LegacySaveContext._typeStatistics.TryGetValue(name, out valueTuple))
				{
					LegacySaveContext._typeStatistics[name] = new ValueTuple<int, int, int, long>(valueTuple.Item1 + 1, valueTuple.Item2, valueTuple.Item3, valueTuple.Item4 + (long)num);
					return;
				}
				LegacySaveContext._typeStatistics[name] = new ValueTuple<int, int, int, long>(1, objectSaveData.FieldCount, objectSaveData.PropertyCount, (long)num);
			}
		}

		// Token: 0x0600019B RID: 411 RVA: 0x0000880C File Offset: 0x00006A0C
		private void SaveSingleContainer(ArchiveConcurrentSerializer headerSerializer, byte[][] containerData, int id)
		{
			object obj = this._childContainers[id];
			ArchiveSerializer archiveSerializer = new ArchiveSerializer();
			SaveEntryFolder saveEntryFolder = SaveEntryFolder.CreateRootFolder();
			SaveEntryFolder saveEntryFolder2 = SaveEntryFolder.CreateRootFolder();
			ContainerType containerType;
			obj.GetType().IsContainer(out containerType);
			ContainerSaveData containerSaveData = new ContainerSaveData(this, id, obj, containerType);
			containerSaveData.CollectChildren();
			containerSaveData.CollectStructs();
			containerSaveData.CollectMembers();
			containerSaveData.CollectStrings();
			containerSaveData.SaveHeaderTo(saveEntryFolder2, headerSerializer);
			containerSaveData.SaveTo(saveEntryFolder, archiveSerializer);
			headerSerializer.SerializeFolderConcurrent(saveEntryFolder2);
			archiveSerializer.SerializeFolder(saveEntryFolder);
			byte[] array = archiveSerializer.FinalizeAndGetBinaryData();
			containerData[id] = array;
			if (LegacySaveContext.EnableSaveStatistics)
			{
				string containerName = this.GetContainerName(containerSaveData.Type);
				long num = (long)array.Length;
				ValueTuple<int, int, int, int, long> valueTuple;
				if (LegacySaveContext._containerStatistics.TryGetValue(containerName, out valueTuple))
				{
					LegacySaveContext._containerStatistics[containerName] = new ValueTuple<int, int, int, int, long>(valueTuple.Item1 + 1, valueTuple.Item2 + containerSaveData.GetElementCount(), valueTuple.Item3, valueTuple.Item4, LegacySaveContext._containerStatistics[containerName].Item5 + num);
					return;
				}
				LegacySaveContext._containerStatistics[containerName] = new ValueTuple<int, int, int, int, long>(1, containerSaveData.GetElementCount(), containerSaveData.ElementFieldCount, containerSaveData.ElementPropertyCount, num);
			}
		}

		// Token: 0x0600019C RID: 412 RVA: 0x00008940 File Offset: 0x00006B40
		private string GetContainerName(Type t)
		{
			string text = t.Name;
			foreach (Type type in t.GetGenericArguments())
			{
				if (t.IsContainer())
				{
					text += this.GetContainerName(type);
				}
				else
				{
					text = text + type.Name + ".";
				}
			}
			return text.TrimEnd(new char[]
			{
				'.'
			});
		}

		// Token: 0x04000063 RID: 99
		private List<object> _childObjects;

		// Token: 0x04000064 RID: 100
		private Dictionary<object, int> _idsOfChildObjects;

		// Token: 0x04000065 RID: 101
		private List<object> _childContainers;

		// Token: 0x04000066 RID: 102
		private Dictionary<object, int> _idsOfChildContainers;

		// Token: 0x04000067 RID: 103
		private List<string> _strings;

		// Token: 0x04000068 RID: 104
		private Dictionary<string, int> _idsOfStrings;

		// Token: 0x04000069 RID: 105
		private List<object> _temporaryCollectedObjects;

		// Token: 0x0400006B RID: 107
		private object _locker;

		// Token: 0x0400006D RID: 109
		private static Dictionary<string, ValueTuple<int, int, int, long>> _typeStatistics;

		// Token: 0x0400006E RID: 110
		private static Dictionary<string, ValueTuple<int, int, int, int, long>> _containerStatistics;

		// Token: 0x0400006F RID: 111
		private Queue<object> _objectsToIterate;

		// Token: 0x02000075 RID: 117
		public struct SaveStatistics
		{
			// Token: 0x060003F1 RID: 1009 RVA: 0x00011CE3 File Offset: 0x0000FEE3
			public SaveStatistics(Dictionary<string, ValueTuple<int, int, int, long>> typeStatistics, Dictionary<string, ValueTuple<int, int, int, int, long>> containerStatistics)
			{
				this._typeStatistics = typeStatistics;
				this._containerStatistics = containerStatistics;
			}

			// Token: 0x060003F2 RID: 1010 RVA: 0x00011CF4 File Offset: 0x0000FEF4
			public ValueTuple<int, int, int, long> GetObjectCounts(string key)
			{
				if (this._typeStatistics.ContainsKey(key))
				{
					return this._typeStatistics[key];
				}
				return default(ValueTuple<int, int, int, long>);
			}

			// Token: 0x060003F3 RID: 1011 RVA: 0x00011D25 File Offset: 0x0000FF25
			public ValueTuple<int, int, int, int, long> GetContainerCounts(string key)
			{
				return this._containerStatistics[key];
			}

			// Token: 0x060003F4 RID: 1012 RVA: 0x00011D33 File Offset: 0x0000FF33
			public long GetContainerSize(string key)
			{
				return this._containerStatistics[key].Item5;
			}

			// Token: 0x060003F5 RID: 1013 RVA: 0x00011D46 File Offset: 0x0000FF46
			public List<string> GetTypeKeys()
			{
				return this._typeStatistics.Keys.ToList<string>();
			}

			// Token: 0x060003F6 RID: 1014 RVA: 0x00011D58 File Offset: 0x0000FF58
			public List<string> GetContainerKeys()
			{
				return this._containerStatistics.Keys.ToList<string>();
			}

			// Token: 0x04000148 RID: 328
			private Dictionary<string, ValueTuple<int, int, int, long>> _typeStatistics;

			// Token: 0x04000149 RID: 329
			private Dictionary<string, ValueTuple<int, int, int, int, long>> _containerStatistics;
		}
	}
}
