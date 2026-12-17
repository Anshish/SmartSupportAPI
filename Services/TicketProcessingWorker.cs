using Azure;
using Azure.AI.TextAnalytics;
using Microsoft.OpenApi;
using SmartSupportAPI.Data;
using SmartSupportAPI.Models;

namespace SmartSupportAPI.Services
{
    public class TicketProcessingWorker : BackgroundService
    {
        public readonly IServiceProvider _serviceProvider;
        public readonly TextAnalyticsClient _aiClient;
        public TicketProcessingWorker(IServiceProvider serviceProvider, IConfiguration configuration)
        {
            _serviceProvider = serviceProvider;
            
            string endpoint=configuration["AzureAI:Endpoint"]??string.Empty;
            string apiKey=configuration["AzureAI:ApiKey"]??string.Empty;
            _aiClient=new TextAnalyticsClient(new Uri(endpoint),new AzureKeyCredential(apiKey));
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                using(var scope = _serviceProvider.CreateScope())
                {
                    var context=scope.ServiceProvider.GetRequiredService<AppDbContext>();
                    var pendingTickets=context.Tickets.Where(t=>t.Status=="Pending_Analysis").Take(5).ToList();

                    foreach(var ticket in pendingTickets)
                    {
                        try
                        {
                            DocumentSentiment sentiment=await _aiClient.AnalyzeSentimentAsync(ticket.Description);
                            ticket.Sentiment=sentiment.Sentiment.ToString();
                            ticket.Status="Processed";
                        }
                        catch(Exception ex)
                        {
                            ticket.Status="Failed_Analysis";
                        }
                    }

                    if (pendingTickets.Any())
                    {
                        await context.SaveChangesAsync(stoppingToken);
                    }
                }
                await Task.Delay(TimeSpan.FromSeconds(10),stoppingToken);
            }
        }
    }
}