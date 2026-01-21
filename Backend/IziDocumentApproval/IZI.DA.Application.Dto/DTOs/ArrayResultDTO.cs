namespace IZI.DA.Application.Dto.DTOs;

public class ArrayResultDTO
{
    public ArrayResultDTO()
    {
        Data = new object { };
        Count = 0;
    }
    public int Count { get; set; }
    public object Data { get; set; }
}

