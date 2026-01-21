namespace IZI.DA.Application.Dto.Enums
{
    [Flags]
    public enum PermEnum
    {
        None = 0,
        View = 1,
        Edit = 2,
        Delete = 4,
        Full = View | Edit | Delete
    }
}
