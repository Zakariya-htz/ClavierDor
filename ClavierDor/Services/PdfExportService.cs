using ClavierDor.Models;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;

namespace ClavierDor.Services;

public class PdfExportService
{
    public byte[] GenerateScorePdf(GameSession session)
    {
        using var ms = new MemoryStream();
        using var writer = new PdfWriter(ms);
        using var pdf = new PdfDocument(writer);
        using var doc = new Document(pdf);

        doc.Add(new Paragraph("Clavier d'Or - Resultats")
            .SetFontSize(22).SetBold()
            .SetTextAlignment(TextAlignment.CENTER)
            .SetMarginBottom(15));

        doc.Add(new Paragraph($"Joueur : {session.Player?.Name ?? "Inconnu"}").SetFontSize(14));
        doc.Add(new Paragraph($"Role : {session.Player?.Role}").SetFontSize(12));
        doc.Add(new Paragraph($"Score final : {session.Score} pts").SetFontSize(14).SetBold());
        doc.Add(new Paragraph($"Niveau atteint : {session.Level}").SetFontSize(12));
        doc.Add(new Paragraph($"Statut : {(session.Status == GameStatus.Completed ? "Termine" : "En cours")}").SetFontSize(12));
        doc.Add(new Paragraph($"Date : {session.StartedAt:dd/MM/yyyy HH:mm}").SetFontSize(11).SetMarginBottom(20));

        if (session.Scores.Any())
        {
            doc.Add(new Paragraph("Detail des reponses :").SetBold().SetFontSize(13).SetMarginBottom(5));

            var table = new Table(UnitValue.CreatePercentArray(new float[] { 55, 25, 20 }))
                .UseAllAvailableWidth();

            table.AddHeaderCell(new Cell().Add(new Paragraph("Question").SetBold()));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Resultat").SetBold()));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Points").SetBold()));

            foreach (var score in session.Scores)
            {
                table.AddCell(new Cell().Add(new Paragraph(score.Question?.Text ?? "-")));
                table.AddCell(new Cell().Add(new Paragraph(score.IsCorrect ? "Correct" : "Incorrect")));
                table.AddCell(new Cell().Add(new Paragraph($"{score.PointsEarned} pts")));
            }

            doc.Add(table);
        }

        doc.Close();
        return ms.ToArray();
    }
}