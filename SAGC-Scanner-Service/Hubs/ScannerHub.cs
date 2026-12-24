using Microsoft.AspNetCore.SignalR;

namespace SAGC_Scanner_Service.Hubs
{
    public class ScannerHub: Hub
    {
        public async Task JoinCheckout(string checkoutId)
        {
            if (string.IsNullOrWhiteSpace(checkoutId))
                throw new HubException("Checkout ID cannot be null or empty.");

            await Groups.AddToGroupAsync(
                Context.ConnectionId, $"checkout:{checkoutId}");
            Console.WriteLine($"checkout:{checkoutId}");

        }

        public async Task SendBarCode(string checkoutId, string barcode, string deviceId, string eventId)
        {
            if (string.IsNullOrWhiteSpace(checkoutId) ||
                string.IsNullOrWhiteSpace(barcode) ||
                string.IsNullOrWhiteSpace(deviceId) ||
                string.IsNullOrWhiteSpace(eventId))
                throw new HubException("Dados inválidos.");

            await Clients.Group($"checkout:{checkoutId}")
                .SendAsync("BarcodeScanned", new
                {
                    checkoutId,
                    barcode,
                    eventId,
                    scannedAt = DateTimeOffset.UtcNow
                });
        }
    }
}
