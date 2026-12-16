// Copyright (c) Files Community
// Licensed under the MIT License.

namespace Files.App.Utils.Storage
{
	public sealed partial class StorageHistoryWrapper : IDisposable
	{
		private int index = -1;

		private List<IStorageHistory> histories = [];

		public event EventHandler? HistoryChanged;

		internal FileOperationType? UndoOperation => histories.ElementAtOrDefault(index)?.OperationType;

		internal FileOperationType? RedoOperation => histories.ElementAtOrDefault(index + 1)?.OperationType;

		public bool CanRedo() => index + 1 < histories.Count;
		public bool CanUndo() => index >= 0 && histories.Count > 0;

		public IStorageHistory GetCurrentHistory() => histories[index];

		public void AddHistory(IStorageHistory? history)
		{
			if (history is not null)
			{
				++index;
				histories.Insert(index, history);
				histories.RemoveRange(index + 1, histories.Count - index - 1);
				HistoryChanged?.Invoke(this, EventArgs.Empty);
			}
		}

		public void RemoveHistory(IStorageHistory history, bool decreaseIndex = true)
		{
			if (history is not null)
			{
				histories.RemoveRange(index + 1, histories.Count - index - 1);
				if (decreaseIndex)
				{
					--index;
				}
				histories.Remove(history);
				HistoryChanged?.Invoke(this, EventArgs.Empty);
			}
		}

		public void ModifyCurrentHistory(IStorageHistory newHistory)
		{
			histories[index].Modify(newHistory);
			HistoryChanged?.Invoke(this, EventArgs.Empty);
		}

		public void DecreaseIndex()
		{
			--index;
			HistoryChanged?.Invoke(this, EventArgs.Empty);
		}

		public void IncreaseIndex()
		{
			++index;
			HistoryChanged?.Invoke(this, EventArgs.Empty);
		}

		public void Dispose()
		{
			histories.Clear();
			index = -1;
		}
	}
}
