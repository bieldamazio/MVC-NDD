namespace MVC_NDD.Models
{
    public class DocumentoDefinitivo    
    {
        public int Id { get; set; }
        public DateTime DataCriacao { get; set; }
        public DateTime DataUpload { get; set; }
        public string NomeArquivo { get; set; }
        public string CaminhoArquivo { get; set; }
        public string Tipo { get; set; }
        public string Responsavel { get; set; }
        public string TempoArmazenamento { get; set; }
    }
}
