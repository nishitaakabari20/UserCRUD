namespace Student_CRUD.Common
{
    public class Paggination
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }

        public Paggination() { 
            PageNumber = 1;
            PageSize = 10;
        }
        public Paggination(int pageNumber, int pageSize) { 
            this .PageNumber = pageNumber<1?1:pageNumber;
            this .PageSize = pageSize>10?10:PageSize;
        }
    }
}
