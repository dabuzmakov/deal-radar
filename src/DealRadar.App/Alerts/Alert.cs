using DealRadar.App.Domain;

namespace DealRadar.App.Alerts;

public record Alert(
    AlertType Type, 
    string ProductId, 
    string ProviderId, 
    Money Price);
