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

        public async Task<string> GetHelloById(string helloId)
        {
            var hello = await sayHelloStorage.GetEntityById(helloId);
            return hello.Text;
        }
    }

    public interface ISayHelloManager
    {
        Task SayHello(SayHelloModelApi sayHelloModelApi);

        Task<IEnumerable<string>> GetAllHellos();

        Task<string> GetHelloById(string id);
    }
}
