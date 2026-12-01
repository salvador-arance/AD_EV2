namespace GrsEF.Dtos
{
    public class BorrarAlbergueDTO
    {
        public string IdAlbergue { get; set; } = null!;
        public bool ForzarBorrado { get; set; } = false;
    }
}
