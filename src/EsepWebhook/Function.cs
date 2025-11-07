using System;
using System.IO;
using System.Net.Http;
using System.Text;
using Amazon.Lambda.Core;
using Newtonsoft.Json;

[assembly: LambdaSerializer(typeof(Amazon.Lambda.Serialization.SystemTextJson.DefaultLambdaJsonSerializer))]

namespace EsepWebhook
{
    public class Function
    {
        private static readonly HttpClient client = new HttpClient();

        public string FunctionHandler(object input, ILambdaContext context)
        {
            context.Logger.LogLine($"FunctionHandler received: {input}");

            dynamic json = JsonConvert.DeserializeObject<dynamic>(input.ToString());
            if (json.body != null)
                json = JsonConvert.DeserializeObject<dynamic>(json.body.ToString());

            string issueUrl = json.issue.html_url;
            string payload = $"{{\"text\":\"Issue Created: {issueUrl}\"}}";

            string slackUrl = Environment.GetEnvironmentVariable("SLACK_URL");

            var webRequest = new HttpRequestMessage(HttpMethod.Post, slackUrl)
            {
                Content = new StringContent(payload, Encoding.UTF8, "application/json")
            };

            var response = client.Send(webRequest);
            context.Logger.LogLine($"Slack response: {response.StatusCode}");

            using var reader = new StreamReader(response.Content.ReadAsStream());
            return reader.ReadToEnd();
        }
    }
}