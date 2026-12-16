// Copyright (c) Files Community
// Licensed under the MIT License.

using Windows.Storage;

namespace Files.App.Actions
{
	[GeneratedRichCommand]
	internal sealed partial class CopyToFolderAction : TransferToFolderAction, IAction
	{
		public string Label => Strings.CopyToFolder.GetLocalizedResource();

		public string Description => Strings.CopyToFolderDescription.GetLocalizedResource();

		public RichGlyph Glyph => new(themedIconStyle: "App.ThemedIcons.Copy");

		public Task ExecuteAsync(object? parameter = null) => TransferAsync(move: false);
	}

	[GeneratedRichCommand]
	internal sealed partial class MoveToFolderAction : TransferToFolderAction, IAction
	{
		public string Label => Strings.MoveToFolder.GetLocalizedResource();

		public string Description => Strings.MoveToFolderDescription.GetLocalizedResource();

		public RichGlyph Glyph => new(themedIconStyle: "App.ThemedIcons.Cut");

		public Task ExecuteAsync(object? parameter = null) => TransferAsync(move: true);
	}

	internal abstract class TransferToFolderAction : BaseUIAction
	{
		private readonly IContentPageContext context = Ioc.Default.GetRequiredService<IContentPageContext>();

		public ActionCategory Category => ActionCategory.FileSystem;

		public override bool IsExecutable =>
			base.IsExecutable && context.ShellPage is not null && context.HasSelection &&
			context.PageType is ContentPageTypes.Folder or ContentPageTypes.Library or ContentPageTypes.CloudDrive or ContentPageTypes.SearchResults;

		protected TransferToFolderAction()
		{
			context.PropertyChanged += (_, e) =>
			{
				if (e.PropertyName is nameof(IContentPageContext.HasSelection) or nameof(IContentPageContext.PageType) or nameof(IContentPageContext.ShellPage))
					OnPropertyChanged(nameof(IsExecutable));
			};
		}

		protected async Task TransferAsync(bool move)
		{
			if (!IsExecutable || context.ShellPage is not { } page)
				return;

			var items = context.SelectedItems.Select(item => StorageHelpers.FromPathAndType(
				item.GetRequiredPath(),
				item.PrimaryItemAttribute == StorageItemTypes.Folder && !item.IsShortcut && !item.IsArchive
					? FilesystemItemType.Directory : FilesystemItemType.File)).ToList();

			var dialog = Ioc.Default.GetRequiredService<ICommonDialogService>();
			if (!dialog.Open_FileOpenDialog(MainWindow.Instance.WindowHandle, true, [], Environment.SpecialFolder.MyDocuments, out var folder) ||
				string.IsNullOrEmpty(folder))
				return;

			if (move)
				items.RemoveAll(item => string.Equals(item.Path, PathNormalization.Combine(folder, item.Name), StringComparison.OrdinalIgnoreCase));

			if (items.Count == 0)
				return;

			var destinations = items.Select(item => PathNormalization.Combine(folder, item.Name)).ToList();
			if (move)
				await page.FilesystemHelpers.MoveItemsAsync(items, destinations, true, true);
			else
				await page.FilesystemHelpers.CopyItemsAsync(items, destinations, true, true);

			await page.RefreshIfNoWatcherExistsAsync();
		}
	}
}
