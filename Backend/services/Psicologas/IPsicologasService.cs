using Backend.dapper;
using Backend.models;
using Backend.models.dtos.Psicologas;

namespace Backend.services.Psicologas
{
    public interface IPsicologasService
    {
        Task<Psicologa?> GetById(int id);

        Task<LoginPsicologaDto?> GetLogin(
            string email);

        Task<DapperResponse> Update(
            UpdatePsicologaDto dto);

        Task<DapperResponse> Login(
            LoginRequestDto dto);
    }
}