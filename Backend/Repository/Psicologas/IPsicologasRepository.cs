using Backend.dapper;
using Backend.models.dtos.Psicologas;

namespace Backend.Repository.Psicologas
{
    public interface IPsicologasRepository
    {
        Task<DapperResponse> GetById(int id);

        Task<DapperResponse> GetLogin(string email);

        Task<DapperResponse> Update(UpdatePsicologaDto dto);
    }
}