namespace ENC.API.DTOs.Common
{
    public record MaterialListItem(int MaterialID, string MaterialName);
    public record UnitListItem(int UnitID, string UnitName, string UnitSymbol);
    public record VendorListItem(int VendorID, string VendorName);
}