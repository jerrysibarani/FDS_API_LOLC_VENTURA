using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Timers;

namespace API.Data.Entities
{
    [Table("FIDUSIA_ROYA", Schema = "public")]
    public class FIDUSIA_ROYA
    {
        [Key]
        public int ID { get; set; }
        public string? CLIENT_CODE { get; set; }
        public string? CUSTOMER_CODE { get; set; }
        public string? NOMOR_SERTIFIKAT { get; set; } 
        public DateTime? TANGGAL_SERTIFIKAT { get; set; }
        public string? NOTARIS_CODE { get; set; }
        public string? NOTARIS_NAME { get; set; }
        public string? KEDUDUKAN_NOTARIS { get; set; }
        public DateTime? TANGGAL_LUNAS_UTANG { get; set; }
        public bool ISAHU { get; set; } = false;
        public bool ISCERTIFICATE { get; set; } = false;
        public string? URL_DOWNLOAD { get; set; }
        public string? NO_REGISTRASI { get; set; }
        public string? STATUS { get; set; }
        public string? CREATED_BY { get; set; }
        public DateTime? CREATED_DATE { get; set; }
        public string? MODIFIED_BY { get; set; }
        public DateTime? MODIFIED_DATE { get; set; }


    }
}
