using System;

public class MovementViewDto
{
    public int ID { get; set; }

    public string Product { get; set; }

    public string Warehouse { get; set; }

    public string Type { get; set; }

    public decimal Quantity { get; set; }

    public string ReferenceType { get; set; }

    public int ReferenceID { get; set; }
    public int AffectDirection { get; set; }

    public string User { get; set; }

    public DateTime Date { get; set; }

    public string Notes { get; set; }
}