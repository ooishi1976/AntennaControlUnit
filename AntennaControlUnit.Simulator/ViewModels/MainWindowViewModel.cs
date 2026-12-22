namespace AntennaControlUnit.Simulator.ViewModels;

/// <summary>
/// シミュレータの画面全体。機器ごとのパネルを持つ
/// </summary>
public class MainWindowViewModel : IDisposable
{
    /// <summary>
    /// VNA(N5244B)のパネル
    /// </summary>
    public VnaPanelViewModel Vna { get; } = new();

    /// <summary>
    /// すべての機器の待ち受けを始める
    /// </summary>
    public void StartAll()
    {
        Vna.StartServer();
    }

    /// <inheritdoc/>
    public void Dispose()
    {
        Vna.Dispose();
    }
}
