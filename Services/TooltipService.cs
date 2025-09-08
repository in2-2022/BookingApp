using System;

public class TooltipService
{
    private static readonly TooltipService _instance = new TooltipService();
    public static TooltipService Instance => _instance;

    private bool _areTooltipsEnabled;
    public bool AreTooltipsEnabled
    {
        get => _areTooltipsEnabled;
        set
        {
            _areTooltipsEnabled = value;
            ShowTooltips?.Invoke();
        }
    }

    public event Action ShowTooltips;

    private TooltipService() { }
}