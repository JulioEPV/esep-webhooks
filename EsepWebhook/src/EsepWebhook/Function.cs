// Import libraries
using Amazon.Lambda.Core;
using Amazon.Lambda.APIGatewayEvents;
using Newtonsoft.Json.Linq;
using System;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

// JSON into .NET types
[assembly: LambdaSerializer(typeof(Amazon.Lambda.Serialization.SystemTextJson.DefaultLambdaJsonSerializer))]

namespace EsepWebhook {
    public class Function {
        // POST request to Slack
        private static readonly HttpClient httpClient = new HttpClient();

        // Handle the function
        public async Task<APIGatewayProxyResponse> FunctionHandler(APIGatewayProxyRequest request, ILambdaContext context) {
            try {
                context.Logger.LogLine("Request has been received");
                string body = request.Body ?? "";
                context.Logger.LogLine("Body: " + body);
                
                // Parsing
                var json = JObject.Parse(body);    
                var issueUrl = json.SelectToken("issue.html_url")?.ToString();

                // Handle error
                if (string.IsNullOrEmpty(issueUrl)) {
                    context.Logger.LogLine("URL not found");
                    return new APIGatewayProxyResponse { StatusCode = 400, Body = "No problem found" };
                }

                // Slack
                var slackUrl = Environment.GetEnvironmentVariable("SLACK_URL");
                if (string.IsNullOrEmpty(slackUrl)) {
                    context.Logger.LogLine("SLACK  was not set able to set");
                    return new APIGatewayProxyResponse { StatusCode = 500, Body = "Slack was not configured" };
                }

                //POST    
                var slackPayload = new { text = $"New GitHub issue created: {issueUrl}" };
                var payloadString = Newtonsoft.Json.JsonConvert.SerializeObject(slackPayload);

                var httpContent = new StringContent(payloadString, Encoding.UTF8, "application/json");
                var resp = await httpClient.PostAsync(slackUrl, httpContent);

                context.Logger.LogLine($"Slack response: {resp.StatusCode}");
                //Return Response
                return new APIGatewayProxyResponse { StatusCode = 200, Body = "All was set up correctly" };
            }
            // Handle error
            catch (Exception ex){
                context.Logger.LogLine("Error: " + ex.ToString());
                return new APIGatewayProxyResponse { StatusCode = 500, Body = "Error: " + ex.Message };
            }
        }
    }
}