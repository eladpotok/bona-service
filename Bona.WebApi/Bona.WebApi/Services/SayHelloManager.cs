using Bona.WebApi.Entities;
using Bona.WebApi.Management;

namespace Bona.WebApi.Services
{
    public class SayHelloManager(IStorage<SayHelloDataModel> sayHelloStorage) : ISayHelloManager
    {
        public async Task SayHello(SayHelloModelApi sayHelloModelApi)
        {
            var sayHelloDataModel = new SayHelloDataModel(sayHelloModelApi.SayName, sayHelloModelApi.SayToName, sayHelloModelApi.Text);
            await sayHelloStorage.Store(sayHelloDataModel);
        } 

        public async Task<IEnumerable<string>> GetAllHellos()
        {
            return await sayHelloStorage.GetAllIds();
        }

        public async Task<GetHelloModelResponseApi> GetHelloById(string helloId)
        {
            try
            {
                var hello = await sayHelloStorage.GetEntityById(helloId);
                return new GetHelloModelResponseApi(hello.Text);
            }
            catch (Exception e)
            {
                throw e;
            }
        }
    }

    public interface ISayHelloManager
    {
        Task SayHello(SayHelloModelApi sayHelloModelApi);

        Task<IEnumerable<string>> GetAllHellos();

        Task<GetHelloModelResponseApi> GetHelloById(string id);
    }
}
