using Ticketak.Domain.Common.Abstractions;

namespace Ticketak.Domain.CinemaManagement.Halls.Templates;

public sealed class HallLayoutTemplateSeat : Entity
{
    public Guid TemplateId { get; private set; }

    public string RowLabel { get; private set; } = string.Empty;
    public int ColumnNumber { get; private set; }

    public decimal PositionX { get; private set; }
    public decimal PositionY { get; private set; }

    private HallLayoutTemplateSeat()
    {
    }

    private HallLayoutTemplateSeat(
        Guid templateId,
        string rowLabel,
        int columnNumber,
        decimal positionX,
        decimal positionY)
    {
        TemplateId = templateId;
        RowLabel = rowLabel;
        ColumnNumber = columnNumber;
        PositionX = positionX;
        PositionY = positionY;
    }

    internal static HallLayoutTemplateSeat Create(
        Guid templateId,
        string rowLabel,
        int columnNumber,
        decimal positionX,
        decimal positionY)
    {
        return new HallLayoutTemplateSeat(
            templateId,
            rowLabel.Trim(),
            columnNumber,
            positionX,
            positionY);
    }
}