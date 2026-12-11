using Application.DTOs;
using Domain.Entities;

namespace Application.Mappings
{
    public static class ClientMapping
    {
        public static ClientDto MapToDto(this Client client) => new ClientDto
        {
            Id = client.Id,
            Name = client.Name,
            Phone = client.Phone
        };

        public static Client MapToEntity(this ClientRequest request) => new Client
        {
            Name = request.Name,
            Phone = request.Phone
        };

        public static void UpdateFromRequest(this ClientRequest request, Client client)
        {
            client.Name = request.Name;
            client.Phone = request.Phone;
        }
    }
}
