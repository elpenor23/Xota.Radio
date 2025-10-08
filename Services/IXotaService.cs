using Xota.Radio.Models;

namespace Xota.Radio.Services;

public interface IXotaService
{
    public Task<XotaResponse[]> GetXotaItems();
}
