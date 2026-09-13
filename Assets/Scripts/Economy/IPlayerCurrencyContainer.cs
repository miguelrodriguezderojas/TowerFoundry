using System;

/// <summary>
/// A physical currency source which only contributes while registered as player-owned.
/// </summary>
public interface IPlayerCurrencyContainer : IScrewStorage
{
    event Action OnCurrencyChanged;
}
