using System.ComponentModel.DataAnnotations;

namespace BookStoreApi.BLL.DTO;


public class UpdatingCustomerDto
{
    [Required, MaxLength(150)] public string FullName { get; set; } = string.Empty;
    [MaxLength(20)] public string Phone { get; set; } = string.Empty;
    [MaxLength(150), EmailAddress] public string Email { get; set; } = string.Empty;
    [MaxLength(250)] public string Address { get; set; } = string.Empty;
}
