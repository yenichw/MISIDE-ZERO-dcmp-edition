using System.Collections.Generic;

namespace MagicaCloth
{
	public class ReferenceDataBuilder<T> where T : struct
	{
		private int indexCount;

		private List<T> dataList = new List<T>();

		private List<List<int>> indexToDataIndexList = new List<List<int>>();

		private List<List<int>> dataIndexToIndexList = new List<List<int>>();

		public void Init(int indexCount)
		{
			this.indexCount = indexCount;
			for (int i = 0; i < indexCount; i++)
			{
				indexToDataIndexList.Add(new List<int>());
			}
		}

		public void AddData(T data, params int[] indexes)
		{
			int count = dataList.Count;
			dataList.Add(data);
			dataIndexToIndexList.Add(new List<int>());
			foreach (int num in indexes)
			{
				indexToDataIndexList[num].Add(count);
				dataIndexToIndexList[count].Add(num);
			}
		}

		public (List<ReferenceDataIndex>, List<T>) GetDirectReferenceData()
		{
			List<ReferenceDataIndex> list = new List<ReferenceDataIndex>();
			List<T> list2 = new List<T>();
			int num = 0;
			for (int i = 0; i < indexToDataIndexList.Count; i++)
			{
				List<int> list3 = indexToDataIndexList[i];
				list.Add(new ReferenceDataIndex
				{
					startIndex = num,
					count = list3.Count
				});
				foreach (int item in list3)
				{
					list2.Add(dataList[item]);
				}
				num += list3.Count;
			}
			return (list, list2);
		}

		public (List<ReferenceDataIndex>, List<int>, List<List<int>>) GetIndirectReferenceData()
		{
			List<ReferenceDataIndex> list = new List<ReferenceDataIndex>();
			int num = 0;
			for (int i = 0; i < indexToDataIndexList.Count; i++)
			{
				List<int> list2 = indexToDataIndexList[i];
				list.Add(new ReferenceDataIndex
				{
					startIndex = num,
					count = list2.Count
				});
				num += list2.Count;
			}
			List<int> list3 = new List<int>();
			foreach (List<int> indexToDataIndex in indexToDataIndexList)
			{
				foreach (int item in indexToDataIndex)
				{
					list3.Add(item);
				}
			}
			List<List<int>> list4 = new List<List<int>>();
			for (int j = 0; j < dataIndexToIndexList.Count; j++)
			{
				List<int> list5 = dataIndexToIndexList[j];
				List<int> list6 = new List<int>();
				foreach (int item2 in list5)
				{
					num = list[item2].startIndex;
					int num2 = indexToDataIndexList[item2].IndexOf(j);
					list6.Add(num + num2);
				}
				list4.Add(list6);
			}
			return (list, list3, list4);
		}
	}
}
