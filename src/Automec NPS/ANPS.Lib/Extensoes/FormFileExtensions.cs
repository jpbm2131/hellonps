namespace ANPS.Lib.Extensoes
{
    using System.IO;
    using System.Text;
    using System.Threading.Tasks;
    using Microsoft.AspNetCore.Http;

    public static class FormFileExtensions
    {
        /// <summary>
        /// Lê o conteúdo do IFormFile como string.
        /// </summary>
        public static async Task<string> ObterStringAsync(this IFormFile File, Encoding Encoding = null)
        {
            if (File == null || File.Length == 0) return string.Empty;
            Encoding ??= Encoding.UTF8;

            using var Reader = new StreamReader(File.OpenReadStream(), Encoding);
            return await Reader.ReadToEndAsync();
        }

        /// <summary>
        /// Converte o conteúdo do IFormFile em MemoryStream.
        /// </summary>
        public static async Task<MemoryStream> ObterMemoryStreamAsync(this IFormFile File)
        {
            if (File == null || File.Length == 0) return null;

            var MemoryStream = new MemoryStream();
            await File.CopyToAsync(MemoryStream);
            MemoryStream.Position = 0;
            return MemoryStream;
        }

        /// <summary>
        /// Salva o IFormFile no caminho especificado.
        /// </summary>
        public static async Task SalvarArquivoAsync(this IFormFile File, string CaminhoDestino)
        {
            if (File == null || File.Length == 0) return;

            var Pasta = Path.GetDirectoryName(CaminhoDestino);
            if (!Directory.Exists(Pasta))
                Directory.CreateDirectory(Pasta);

            await using var Stream = new FileStream(CaminhoDestino, FileMode.Create);
            await File.CopyToAsync(Stream);
        }
    }
}
