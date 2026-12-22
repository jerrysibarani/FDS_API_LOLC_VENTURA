using System.ComponentModel.DataAnnotations;

namespace API.Models.Params
{
    public class ParamRoya
    {
        [Required(ErrorMessage = "ID is required")]
        [Display(Name = "ID")]
        public int ID { get; set; }
        public string? URL_DOWNLOAD { get; set; }
        public string? NO_REGISTRASI { get; set; }
        public string? MESSAGES { get; set; }
    }
}
