namespace Hostpanel.Sdk.Plugins.Enums;

/// <summary>What is being scored. The values are explicit and new ones are appended; zero is not a value.</summary>
public enum FraudScoringEvent
{
    /// <summary>A new client account is about to be registered.</summary>
    Registration = 1,

    /// <summary>An order is about to be placed.</summary>
    Order = 2,
}
