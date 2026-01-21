namespace IZI.DA.Application.Dto.DTOs
{
    public class ResultDTO
    {
        public bool IsSuccess => !ErrorCodes.Any();
        public List<int> ErrorCodes { get; set; } = new List<int>();
        public List<string> Messages { get; set; } = new List<string>();
        public object Object { get; set; }
    }

}
