using Bona.WebApi.Entities;

namespace Bona.WebApi.Management
{
    public class SayHelloStorage : IStorage<SayHelloDataModel>
    {
        private Dictionary<string, SayHelloDataModel> _storage = new Dictionary<string, SayHelloDataModel>();

        public async Task<IEnumerable<string>> GetAllIds()
        {
            var task = await Task.Run(() => { return _storage.Keys; });
            return task;
        }

        public async Task<SayHelloDataModel> GetEntityById(string id)
        {
            var task = await Task.Run(() => {
                if (!_storage.TryGetValue(id, out var result))
                {
                    throw new Exception("No hello found");
                }

                return result;
            });
            return task;
        }

        public async Task Store(SayHelloDataModel item)
        {
            await Task.Run(() => { _storage.Add(Guid.NewGuid().ToString(), item); });
        }
    }

    public interface IStorage<T>
    {
        Task Store(T item);
        Task<IEnumerable<string>> GetAllIds();
        Task<T> GetEntityById(string id);
    }
}
