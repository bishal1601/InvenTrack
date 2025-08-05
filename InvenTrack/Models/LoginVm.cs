using System.ComponentModel.DataAnnotations;

namespace InvenTrack.Models;

public class LoginVm
{
    [Required]
    public string Username { get; set; }

    [Required, DataType(DataType.Password)]
    public string Password { get; set; }

}