using System;
using System.Collections.Generic;
using TaleWorlds.Library;

namespace TaleWorlds.SaveSystem
{
	// Token: 0x02000016 RID: 22
	internal class ArchiveDeserializer
	{
		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600007E RID: 126 RVA: 0x000040BD File Offset: 0x000022BD
		// (set) Token: 0x0600007F RID: 127 RVA: 0x000040C5 File Offset: 0x000022C5
		public SaveEntryFolder RootFolder { get; private set; }

		// Token: 0x06000080 RID: 128 RVA: 0x000040CE File Offset: 0x000022CE
		public ArchiveDeserializer()
		{
			this.RootFolder = new SaveEntryFolder(-1, -1, new FolderId(-1, SaveFolderExtension.Root), 3);
		}

		// Token: 0x06000081 RID: 129 RVA: 0x000040EC File Offset: 0x000022EC
		public void LoadFrom(byte[] binaryArchive)
		{
			Dictionary<int, SaveEntryFolder> dictionary = new Dictionary<int, SaveEntryFolder>();
			List<SaveEntry> list = new List<SaveEntry>();
			BinaryReader binaryReader = new BinaryReader(binaryArchive);
			int num = binaryReader.ReadInt();
			for (int i = 0; i < num; i++)
			{
				int parentGlobalId = binaryReader.Read3ByteInt();
				int globalId = binaryReader.Read3ByteInt();
				int localId = binaryReader.Read3ByteInt();
				SaveFolderExtension extension = (SaveFolderExtension)binaryReader.ReadByte();
				FolderId folderId = new FolderId(localId, extension);
				SaveEntryFolder saveEntryFolder = new SaveEntryFolder(parentGlobalId, globalId, folderId, 3);
				dictionary.Add(saveEntryFolder.GlobalId, saveEntryFolder);
			}
			int num2 = binaryReader.ReadInt();
			for (int j = 0; j < num2; j++)
			{
				int entryFolderId = binaryReader.Read3ByteInt();
				int id = binaryReader.Read3ByteInt();
				SaveEntryExtension extension2 = (SaveEntryExtension)binaryReader.ReadByte();
				short length = binaryReader.ReadShort();
				byte[] data = binaryReader.ReadBytes((int)length);
				SaveEntry item = SaveEntry.CreateFrom(entryFolderId, new EntryId(id, extension2), data);
				list.Add(item);
			}
			foreach (SaveEntryFolder saveEntryFolder2 in dictionary.Values)
			{
				if (saveEntryFolder2.ParentGlobalId != -1)
				{
					dictionary[saveEntryFolder2.ParentGlobalId].AddChildFolderEntry(saveEntryFolder2);
				}
				else
				{
					this.RootFolder.AddChildFolderEntry(saveEntryFolder2);
				}
			}
			foreach (SaveEntry saveEntry in list)
			{
				if (saveEntry.FolderId != -1)
				{
					dictionary[saveEntry.FolderId].AddEntry(saveEntry);
				}
				else
				{
					this.RootFolder.AddEntry(saveEntry);
				}
			}
		}
	}
}
