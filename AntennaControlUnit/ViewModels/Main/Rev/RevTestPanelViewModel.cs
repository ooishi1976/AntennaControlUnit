using AntennaControlUnit.Enums;
using AntennaControlUnit.Models;
using AntennaControlUnit.ViewModels.Preference;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Win32;

namespace AntennaControlUnit.ViewModels.Main.Rev;

/// <summary>
/// REV試験のViewModel。右の操作パネルと、中央のグラフの両方で同じインスタンスを使う。
/// </summary>
public partial class RevTestPanelViewModel : RevViewViewModelBase
{
    /// <summary>
    /// 試験を実行中か
    /// </summary>
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(StartRevCommand))]
    [NotifyCanExecuteChangedFor(nameof(CancelRevCommand))]
    [NotifyPropertyChangedFor(nameof(CanEditInput))]
    public partial bool IsRunning { get; private set; } = false;

    /// <summary>
    /// 入力欄を変えられるか。実行中は、中断だけ押せる
    /// </summary>
    public bool CanEditInput => !IsRunning;

    /// <summary>
    /// 測定中のport
    /// </summary>
    [ObservableProperty]
    public partial string CurrentPortText { get; private set; } = "未実行";

    /// <summary>
    /// 測定を終えたportの数
    /// </summary>
    [ObservableProperty]
    public partial int CompletedCount { get; private set; } = 0;

    /// <summary>
    /// 測定中の位相状態
    /// </summary>
    [ObservableProperty]
    public partial int PhaseState { get; private set; } = 0;

    /// <inheritdoc/>
    public override bool IsFollowLatestVisible => true;

    /// <summary>
    /// 一度でも実行したか。終了や中断の後も、結果を出したままにする
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsContentVisible))]
    public partial bool HasStarted { get; private set; } = false;

    /// <inheritdoc/>
    public override bool IsContentVisible => HasStarted || RevTestType == RevTestTypes.Check;

    /// <summary>
    /// REV試験タイプリスト
    /// </summary>
    public Dictionary<RevTestTypes, string> RevTestTypeItems { get; private set; } = new ()
    {
        { RevTestTypes.All, RevTestTypes.All.Name() },
        { RevTestTypes.Part, RevTestTypes.Part.Name() },
        { RevTestTypes.Check, RevTestTypes.Check.Name() },
    };

    /// <summary>
    /// REV試験タイプ
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsContentVisible))]
    [NotifyCanExecuteChangedFor(nameof(StartRevCommand))]
    public partial RevTestTypes RevTestType { get; set; } = RevTestTypes.All;

    partial void OnRevTestTypeChanged(RevTestTypes value)
    {
        // まだ結果がないときは、すぐに対象を選べるようにする。結果があるときは、結果を見る操作を優先する
        ElementMap.IsTargetSelecting = value == RevTestTypes.Check && results.Count == 0;
        if (!IsRunning)
        {
            ShowProgressStates();
        }
        ShowTargets();
    }

    /// <summary>
    /// 対象portの指定の区切り
    /// </summary>
    private static readonly char[] TargetSeparators = [',', '、', ' ', '　'];

    /// <summary>
    /// REV_checkの対象port。port Aをすべて測ってから、port Bを測る順に並ぶ
    /// </summary>
    private readonly SortedSet<(ElementPortTypes PortType, int ElementNumber)> targets = [];

    /// <summary>
    /// REV_checkの対象portの指定(例: 012A,030B)。書き方は仮
    /// </summary>
    [ObservableProperty]
    public partial string TargetText { get; set; } = string.Empty;

    partial void OnTargetTextChanged(string value)
    {
        targets.Clear();
        var hasInvalid = false;
        foreach (var token in value.Split(TargetSeparators, StringSplitOptions.RemoveEmptyEntries))
        {
            var portName = char.ToUpperInvariant(token[^1]);
            var isNumber = int.TryParse(token[..^1], out var number);
            if (isNumber && 1 <= number && number <= ElementCount && portName is 'A' or 'B')
            {
                var portType = portName == 'A' ? ElementPortTypes.PortA : ElementPortTypes.PortB;
                targets.Add((portType, number));
            }
            else
            {
                hasInvalid = true;
            }
        }

        var message = hasInvalid ? $"素子番号(1～{ElementCount})とAかBを、012A,030B の形で入力してください" : string.Empty;
        SetInputError(nameof(TargetText), message);
        ShowTargets();
        StartRevCommand.NotifyCanExecuteChanged();
    }

    /// <summary>
    /// 素子マップでクリックした素子を、出しているportの対象に入れる、または外す
    /// </summary>
    [RelayCommand]
    private void ToggleTarget(ElementMapItem element)
    {
        var target = (ElementMap.DisplayPortType, element.Number);
        if (!targets.Remove(target))
        {
            targets.Add(target);
        }
        UpdateTargetText();
    }

    /// <summary>
    /// 対象をすべて外す
    /// </summary>
    [RelayCommand]
    private void ClearTargets()
    {
        targets.Clear();
        UpdateTargetText();
    }

    /// <summary>
    /// 素子マップで変えた対象を、指定の欄に反映する
    /// </summary>
    private void UpdateTargetText()
    {
        var names = targets.Select(x => $"{x.ElementNumber:000}{(x.PortType == ElementPortTypes.PortA ? "A" : "B")}");
        TargetText = string.Join(",", names);
    }

    /// <summary>
    /// 素子マップに、対象の印を付ける。REV_checkを選んでいないときは、印を出さない
    /// </summary>
    private void ShowTargets()
    {
        foreach (var element in ElementMap.Elements)
        {
            element.IsTarget = RevTestType == RevTestTypes.Check
                && targets.Contains((ElementMap.DisplayPortType, element.Number));
        }
    }

    /// <summary>
    /// REV法リスト
    /// </summary>
    public Dictionary<RevMethodTypes, string> RevMethodTypeItems { get; private set; } = new ()
    {
        { RevMethodTypes.TraditionalRev, RevMethodTypes.TraditionalRev.Name() },
        { RevMethodTypes.Development, RevMethodTypes.Development.Name() },
    };

    /// <summary>
    /// REV法選択
    /// </summary>
    [ObservableProperty]
    public partial RevMethodTypes RevMethodType { get; set; } = RevMethodTypes.TraditionalRev;

    /// <summary>
    /// 実行処理用のCTS
    /// </summary>
    private CancellationTokenSource? cancellation;


    /// <summary>
    /// アプリ全体の状態。実行中を知らせる
    /// </summary>
    private readonly AppStatusModel appStatus;

    partial void OnIsRunningChanged(bool value)
    {
        appStatus.RunningKind = value ? RunningKinds.Test : RunningKinds.None;
        ElementMap.CanSelectTarget = !value;
    }

    /// <summary>
    /// 今回の実行で測るportの数
    /// </summary>
    [ObservableProperty]
    public partial int MeasureCount { get; private set; } = ElementCount * 2;

    /// <summary>
    /// 環境設定のファイルの置き場所。ファイル選択で最初に開くフォルダに使う
    /// </summary>
    private readonly FileSettingsViewModel fileSettings;

    /// <summary>
    /// コンストラクタ
    /// </summary>
    public RevTestPanelViewModel(AppStatusModel appStatus, FileSettingsViewModel fileSettings)
    {
        this.appStatus = appStatus;
        this.fileSettings = fileSettings;

        // 素子マップは片方のportだけを出すため、portを切り替えるたびに進み具合と対象の印を入れ直す
        ElementMap.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(ElementMapPanelViewModel.DisplayPortType))
            {
                ShowProgressStates();
                ShowTargets();
            }
        };

        // 対象の指定は、REVの試験だけで使う
        ElementMap.ToggleTargetCommand = ToggleTargetCommand;
    }

    /// <summary>
    /// 異常とみなすPeak-to-Peak[dB]。判定の基準は仕様にないため、見た目を確かめるための仮の値
    /// </summary>
    private const double ErrorPeakToPeak = 1.1;

    /// <summary>
    /// 測定中のport。測定していないときはnull
    /// </summary>
    private RevMeasurement? measuringTarget;

    /// <summary>
    /// REV試験を実行できるか
    /// </summary>
    /// <returns></returns>
    private bool CanStartRev() => !IsRunning
        && (RevTestType != RevTestTypes.Check || (0 < targets.Count && !HasErrors));

    /// <summary>
    /// REV試験を中断できるか
    /// </summary>
    /// <returns></returns>
    private bool CanCancelRev() => IsRunning;

    /// <summary>
    /// 初期位相のファイル(要求機能 2-1)
    /// </summary>
    [ObservableProperty]
    public partial string InitialPhaseFile { get; set; } = string.Empty;

    /// <summary>
    /// 初期位相のファイルを、ファイル選択ダイアログで指定する
    /// </summary>
    [RelayCommand]
    private void SelectInitialPhaseFile()
    {
        var dialog = new OpenFileDialog()
        {
            Filter = "初期位相ファイル (*.csv)|*.csv|すべてのファイル (*.*)|*.*",
            InitialDirectory = fileSettings.InitialPhaseFolder,
        };
        if (dialog.ShowDialog() == true)
        {
            InitialPhaseFile = dialog.FileName;
        }
    }

    /// <summary>
    /// REV試験を実行する。モックのため、仮の値を作りながらportを順に進める。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanStartRev))]
    private async Task StartRevAsync()
    {
        var tokenSource = new CancellationTokenSource();
        var token = tokenSource.Token;
        try
        {
            cancellation = tokenSource;
            // REV_checkは対象のportだけ、ほかは全部のportを測る(範囲指定の絞り込みは、モックでは未対応)
            var allIndices = Enumerable.Range(0, PortCount).ToList();
            var targetIndices = targets
                .Select(x => x.ElementNumber - 1 + (x.PortType == ElementPortTypes.PortA ? 0 : ElementCount))
                .ToList();
            var indices = RevTestType == RevTestTypes.Check ? targetIndices : allIndices;
            MeasureCount = indices.Count;
            ElementMap.IsTargetSelecting = false;
            IsRunning = true;
            HasStarted = true;
            results.Clear();
            IsFollowing = true;
            Measurement = null;
            CompletedCount = 0;
            ShowProgressStates();
            if (RevTestViewType == RevTestViewTypes.Map)
            {
                // グラフが見える表示にする
                RevTestViewType = RevTestViewTypes.MapAndGraph;
            }

            for (var i = 0; i < indices.Count; i++)
            {
                token.ThrowIfCancellationRequested();

                var measurement = CreateSampleMeasurement(indices[i], indices[i]);
                CurrentPortText = ToPortText(measurement.ElementNumber, measurement.PortType);
                measuringTarget = measurement;
                // 測定を追いかけているときは、素子マップも測っているportにする
                if (IsFollowing)
                {
                    ShowPortOnMap(measurement.PortType);
                }
                UpdateProgressState(measurement);
                for (var state = 1; state <= PhaseStateCount; state++)
                {
                    PhaseState = state;
                    // 中断は、測定中のportを終えてから止める
                    await Task.Delay(30, CancellationToken.None);
                }

                measuringTarget = null;
                AddResult(measurement);
                UpdateProgressState(measurement);
                CompletedCount = i + 1;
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
            IsRunning = false;
        }
    }

    /// <summary>
    /// REV試験を中断する
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanCancelRev))]
    private void CancelRev()
    {
        cancellation?.Cancel();
    }

    /// <summary>
    /// 測り終えた結果を追加する。測定に合わせた表示をしているときは、グラフもその結果に切り替える
    /// </summary>
    /// <param name="measurement">測り終えたportの結果</param>
    private void AddResult(RevMeasurement measurement)
    {
        results.Add(measurement);
        if (IsFollowing)
        {
            Measurement = measurement;
        }
        // 表示を変えていなくても、次のportができると「次」を押せるようになる
        ShowNextCommand.NotifyCanExecuteChanged();
        // 測定が進むと、素子マップから開ける素子が増える
        OpenGraphCommand.NotifyCanExecuteChanged();
    }

    /// <summary>
    /// 素子の色と文字を、進み具合と測定結果にする。
    /// REV補正位相は、モックではportを測り終えたところで出す
    /// </summary>
    /// <param name="element">素子</param>
    /// <param name="measurement">測り終えた結果。まだのときはnull</param>
    private void ShowProgress(ElementMapItem element, RevMeasurement? measurement)
    {
        var state = GetProgressState(element.Number, measurement);
        element.MeasureState = state;
        element.ShowRevResultText(measurement?.CorrectionPhase, measurement?.PeakToPeak, state.Name());
    }

    /// <summary>
    /// 素子マップの全部の素子に、出しているportの進み具合を入れる
    /// </summary>
    private void ShowProgressStates()
    {
        var measurements = results
            .Where(x => x.PortType == ElementMap.DisplayPortType)
            .ToDictionary(x => x.ElementNumber);

        foreach (var element in ElementMap.Elements)
        {
            ShowProgress(element, measurements.GetValueOrDefault(element.Number));
        }
    }

    /// <summary>
    /// 1つのportの進み具合を、素子マップに入れる。出していないportのときは何もしない
    /// </summary>
    /// <param name="target">進み具合が変わったport</param>
    private void UpdateProgressState(RevMeasurement target)
    {
        if (target.PortType == ElementMap.DisplayPortType)
        {
            var element = ElementMap.Elements[target.ElementNumber - 1];
            ShowProgress(element, FindMeasurement(element.Number, target.PortType));
        }
    }

    /// <summary>
    /// 出しているportの、素子の進み具合
    /// </summary>
    /// <param name="elementNumber">素子番号</param>
    /// <param name="measurement">測り終えた結果。まだのときはnull</param>
    private RevElementStates GetProgressState(int elementNumber, RevMeasurement? measurement)
    {
        RevElementStates state;
        if (measuringTarget is not null
            && measuringTarget.ElementNumber == elementNumber
            && measuringTarget.PortType == ElementMap.DisplayPortType)
        {
            state = RevElementStates.Measuring;
        }
        else if (measurement is null)
        {
            state = RevElementStates.NotMeasured;
        }
        else if (measurement.PeakToPeak < ErrorPeakToPeak)
        {
            state = RevElementStates.Error;
        }
        else
        {
            state = RevElementStates.Measured;
        }
        return state;
    }
}
