// Copyright (c) Files Community
// Licensed under the MIT License.

namespace Files.App.Actions
{
	[GeneratedRichCommand]
	internal sealed partial class UndoAction : ObservableObject, IAction
	{
		private readonly IContentPageContext context;
		private readonly StorageHistoryWrapper history = Ioc.Default.GetRequiredService<StorageHistoryWrapper>();

		public string Label
			=> StorageHistoryHelpers.GetOperationLabel(history.UndoOperation) is { } operation
				? Strings.UndoOperation.GetLocalizedFormatResource(operation)
				: Strings.Undo.GetLocalizedResource();

		public string Description
			=> Strings.UndoDescription.GetLocalizedResource();

		public ActionCategory Category
			=> ActionCategory.FileSystem;

		public HotKey HotKey
			=> new(Keys.Z, KeyModifiers.Ctrl);

		public bool IsExecutable =>
			context.ShellPage is not null &&
			context.PageType is not ContentPageTypes.SearchResults;

		public UndoAction()
		{
			context = Ioc.Default.GetRequiredService<IContentPageContext>();

			context.PropertyChanged += Context_PropertyChanged;
			history.HistoryChanged += (_, _) => OnPropertyChanged(nameof(Label));
		}

		public Task ExecuteAsync(object? parameter = null)
		{
			return context.ShellPage?.StorageHistoryHelpers.TryUndo() ?? Task.CompletedTask;
		}

		private void Context_PropertyChanged(object? sender, PropertyChangedEventArgs e)
		{
			switch (e.PropertyName)
			{
				case nameof(IContentPageContext.ShellPage):
				case nameof(IContentPageContext.PageType):
					OnPropertyChanged(nameof(IsExecutable));
					break;
			}
		}
	}
}
