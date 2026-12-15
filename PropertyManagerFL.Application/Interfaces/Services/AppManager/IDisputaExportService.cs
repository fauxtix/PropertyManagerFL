namespace PropertyManagerFL.Application.Interfaces.Services.AppManager
{
    /// <summary>
    /// UI-only contract for exporting a litigation dossier as PDF through the API.
    /// Kept separate from <see cref="IDisputaService"/> so the Application/API service
    /// implementation does not depend on the PDF stack.
    /// </summary>
    public interface IDisputaExportService
    {
        /// <summary>
        /// Requests the complete dossier PDF for the given dispute. Returns the PDF bytes,
        /// or <c>null</c> when the API does not return a valid document.
        /// </summary>
        Task<byte[]?> ExportPdfAsync(int id);
    }
}
