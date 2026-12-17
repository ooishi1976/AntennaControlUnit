using System.Collections.ObjectModel;
using AntennaControlUnit.Enums;
using AntennaControlUnit.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MwCommonTools.Controls.Enums;
using MwCommonTools.Services;

namespace AntennaControlUnit.ViewModels.Main.Rev;

/// <summary>
/// REV結果読込のViewModel。右のファイル選択と、中央の素子マップ・グラフの両方で同じインスタンスを使う。
/// </summary>
public partial class RevResultPanelViewModel : RevViewViewModelBase
{
    /// <summary>
    /// フォルダ内のファイル一覧(新しい順)。
    /// モックのため見本を入れている。本実装では指定フォルダから作る。
    /// </summary>
    public ObservableCollection<RevResultFile> Files { get; } =
    [
        CreateSampleFile(new DateTime(2026, 12, 8, 14, 20, 0), "20261208_1420_29000MHz.csv", ModuleGroups.Group1, 1456),
        CreateSampleFile(new DateTime(2026, 12, 7, 10, 5, 0), "20261207_1005_29000MHz.csv", ModuleGroups.Group1, 1456),
        CreateSampleFile(new DateTime(2026, 12, 4, 16, 42, 0), "20261204_1642_29000MHz_中断.csv", ModuleGroups.Group1, 312),
        CreateSampleFile(new DateTime(2026, 12, 2, 9, 15, 0), "20261202_0915_29000MHz.csv", ModuleGroups.Group2, 1456),
    ];

    /// <summary>
    /// 一覧で選んでいるファイル
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsContentVisible))]
    [NotifyCanExecuteChangedFor(nameof(WriteToDutCommand))]
    public partial RevResultFile? SelectedFile { get; set; }

    /// <inheritdoc/>
    public override bool IsContentVisible => SelectedFile is not null;

    /// <summary>
    /// 画面上部で選んでいるモジュール。書込先になる
    /// </summary>
    private readonly ModuleSelectionPanelViewModel moduleSelection;

    private readonly IContentService contentService;

    /// <summary>
    /// 書込先の表示
    /// </summary>
    public string WriteTargetText => $"{moduleSelection.SelectedKind.Name()}  {moduleSelection.SelectedGroup.Name()}";

    /// <summary>
    /// DUTへ書込み中か
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanSelectFile))]
    [NotifyCanExecuteChangedFor(nameof(WriteToDutCommand))]
    [NotifyCanExecuteChangedFor(nameof(CancelWriteCommand))]
    public partial bool IsWriting { get; private set; } = false;

    /// <summary>
    /// ファイルを選び直せるか。書込み中は変えられない
    /// </summary>
    public bool CanSelectFile => !IsWriting;

    /// <summary>
    /// 書き込むportの数
    /// </summary>
    [ObservableProperty]
    public partial int WritePortCount { get; private set; } = 0;

    /// <summary>
    /// 書き込み終えたportの数
    /// </summary>
    [ObservableProperty]
    public partial int WrittenPortCount { get; private set; } = 0;

    /// <summary>
    /// 書込み中のファイル名
    /// </summary>
    [ObservableProperty]
    public partial string WriteFileName { get; private set; } = string.Empty;

    /// <summary>
    /// 書込みの中断用
    /// </summary>
    private CancellationTokenSource? cancellation;

    /// <summary>
    /// アプリ全体の状態。実行中を知らせる。ダイアログのタイトルにも使う
    /// </summary>
    private readonly AppStatusModel appStatus;

    partial void OnIsWritingChanged(bool value)
    {
        appStatus.RunningKind = value ? RunningKinds.Write : RunningKinds.None;
    }

    /// <summary>
    /// コンストラクタ
    /// </summary>
    public RevResultPanelViewModel(
        ModuleSelectionPanelViewModel moduleSelection,
        IContentService contentService,
        AppStatusModel appStatus)
    {
        this.appStatus = appStatus;
        this.moduleSelection = moduleSelection;
        this.contentService = contentService;

        // 書込先のモジュールを替えたら、表示と、書込めるかを見直す
        moduleSelection.PropertyChanged += (_, _) =>
        {
            OnPropertyChanged(nameof(WriteTargetText));
            WriteToDutCommand.NotifyCanExecuteChanged();
        };

        // 保存した結果は増えないため、追いかけない。開いたときからグラフを並べる
        IsFollowing = false;
        RevTestViewType = RevTestViewTypes.MapAndGraph;

        // portを切り替えると素子マップの値が読み直されるため、そのたびにREV補正位相を入れ直す
        ElementMap.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(ElementMapPanelViewModel.DisplayPortType))
            {
                ShowCorrectionPhase();
            }
        };
    }

    partial void OnSelectedFileChanged(RevResultFile? value)
    {
        LoadResults(value);
    }

    /// <summary>
    /// ファイルの結果を読み込む。null のときは空にする。
    /// モックのため、仮の値を作る。本実装ではCSVを読み込む。
    /// </summary>
    private void LoadResults(RevResultFile? file)
    {
        var count = file?.MeasuredPortCount ?? 0;
        var day = file?.MeasuredAt.Day ?? 0;

        results.Clear();
        results.AddRange(Enumerable.Range(0, count).Select(i => CreateSampleMeasurement(i, day * 10000 + i)));
        ShowCorrectionPhase();
        Measurement = results.FirstOrDefault();
    }

    /// <summary>
    /// 素子マップの色と文字を、読み込んだ結果にする。結果がない素子は「データなし」にする
    /// </summary>
    private void ShowCorrectionPhase()
    {
        var measurements = results
            .Where(x => x.PortType == ElementMap.DisplayPortType)
            .ToDictionary(x => x.ElementNumber);

        foreach (var element in ElementMap.Elements)
        {
            var measurement = measurements.GetValueOrDefault(element.Number);
            element.ColorPhase = measurement?.CorrectionPhase;
            var stateText = measurement is null ? "データなし" : string.Empty;
            element.ShowRevResultText(measurement?.CorrectionPhase, measurement?.PeakToPeak, stateText);
        }
    }

    /// <summary>
    /// DUTへ書き込めるか。ファイルの対象が、書込先のモジュールと同じときだけ書き込める
    /// </summary>
    /// <returns></returns>
    private bool CanWriteToDut()
    {
        return !IsWriting
            && SelectedFile is RevResultFile file
            && file.Kind == moduleSelection.SelectedKind
            && file.Group == moduleSelection.SelectedGroup;
    }

    private bool CanCancelWrite() => IsWriting;

    /// <summary>
    /// 読み込んだREV補正位相をDUTへ書き込む。モックのため、進捗を進めるだけ
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanWriteToDut))]
    private async Task WriteToDutAsync()
    {
        if (SelectedFile is RevResultFile file && ConfirmWrite(file))
        {
            var tokenSource = new CancellationTokenSource();
            var token = tokenSource.Token;
            try
            {
                cancellation = tokenSource;
                WriteFileName = file.FileName;
                WritePortCount = file.MeasuredPortCount;
                WrittenPortCount = 0;
                IsWriting = true;

                while (WrittenPortCount < WritePortCount)
                {
                    await Task.Delay(100, token);
                    WrittenPortCount = Math.Min(WrittenPortCount + 16, WritePortCount);
                }
            }
            catch (OperationCanceledException)
            {
                // 処理なし
            }
            finally
            {
                tokenSource.Dispose();
                cancellation = null;
                IsWriting = false;
            }
        }
    }

    /// <summary>
    /// 全部のportのデータがないときは、書き込んでよいかを確かめる
    /// </summary>
    /// <param name="file">書き込むファイル</param>
    /// <returns>書き込むときはtrue</returns>
    private bool ConfirmWrite(RevResultFile file)
    {
        var isConfirmed = true;
        if (file.MeasuredPortCount < file.PortCount)
        {
            var message = $"このファイルは {file.PortCountText} port 分のREV位相補正データです。\nDUTへの書き込みを行いますか？";
            var result = contentService.ShowMessage(
                message, appStatus.WindowTitle, MessageDialogTypes.YesNo, MessageStatusTypes.Warning);
            isConfirmed = (result == DialogResults.Yes);
        }
        return isConfirmed;
    }

    /// <summary>
    /// 書込みを中断する
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanCancelWrite))]
    private void CancelWrite()
    {
        cancellation?.Cancel();
    }

    /// <summary>
    /// 見本のファイルを作る。
    /// </summary>
    private static RevResultFile CreateSampleFile(DateTime measuredAt, string fileName, ModuleGroups group, int measuredPortCount)
    {
        return new RevResultFile()
        {
            MeasuredAt = measuredAt,
            FileName = fileName,
            Kind = ModuleKinds.Kind1,
            Group = group,
            Frequency = 29000,
            OutputPower = -10,
            Method = RevMethodTypes.TraditionalRev,
            MeasuredPortCount = measuredPortCount,
            PortCount = 1456,
        };
    }
}
