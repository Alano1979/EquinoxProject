using System.Text.Json.Serialization;

namespace Equinox.Application.ViewModels
{
    // API update payload: "active" must be sent, otherwise the default (true) would silently reactivate the customer
    public class UpdateCustomerViewModel : CustomerViewModel
    {
        [JsonRequired]
        public override bool Active { get; set; }
    }
}
