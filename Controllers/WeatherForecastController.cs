using Amazon;
using Amazon.SecretsManager;
using Amazon.SecretsManager.Model;
using Amazon.SimpleSystemsManagement;
using Amazon.SimpleSystemsManagement.Model;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace AWSParamStoreAndSecrets.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private static readonly string[] Summaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        private readonly ILogger<WeatherForecastController> _logger;

        public WeatherForecastController(ILogger<WeatherForecastController> logger)
        {
            _logger = logger;
        }

        //[HttpGet]
        //public IEnumerable<WeatherForecast> Get()
        //{
        //    return Enumerable.Range(1, 5).Select(index => new WeatherForecast
        //    {
        //        Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
        //        TemperatureC = Random.Shared.Next(-20, 55),
        //        Summary = Summaries[Random.Shared.Next(Summaries.Length)]
        //    })
        //    .ToArray();
        //}

        [HttpGet]
        public async Task<ActionResult<string>> Get()
        {

            //var client = new AmazonSimpleSystemsManagementClient();
            //var request = new GetParameterRequest
            //{
            //    Name = "/mat/user-name",
            //    WithDecryption = true
            //};

            //var response = await client.GetParameterAsync(request);




            //Console.WriteLine(response.Parameter.Value);

            //return (response.Parameter.Value);

            //var client = new AmazonSimpleSystemsManagementClient();
            //var request = new GetParameterRequest
            //{
            //    Name = "/mat/pass_code",
            //    WithDecryption = true
            //};

            //var response = await client.GetParameterAsync(request);




            //Console.WriteLine(response.Parameter.Value);

            //return (response.Parameter.Value);



            string secretName = "/mat/getsecretinfo";
            string region = "ap-south-1";

            IAmazonSecretsManager client = new AmazonSecretsManagerClient(RegionEndpoint.GetBySystemName(region));

            GetSecretValueRequest request = new GetSecretValueRequest
            {
                SecretId = secretName,
                VersionStage = "AWSCURRENT", // VersionStage defaults to AWSCURRENT if unspecified.
            };

            GetSecretValueResponse response;

            try
            {
                response = await client.GetSecretValueAsync(request);

                Console.WriteLine(response.SecretString);

                var responses =  Newtonsoft.Json.JsonConvert.DeserializeObject<MyResponse>(response.SecretString);

                Console.WriteLine(responses!.UserName);
                Console.WriteLine(responses!.Password);


                return Ok(response.SecretString);
            }
            catch (Exception e)
            {
                // For a list of the exceptions thrown, see
                // https://docs.aws.amazon.com/secretsmanager/latest/apireference/API_GetSecretValue.html
                throw e;
            }
        }
    }
}
