namespace TodoMediatR.Models; 

public class PagedResult<T> 
{
    public int PageNumber {get;set;}
    public int PageSize {get;set;} 
    public int TotalPages
    {
        get
        {
           return (int)Math.Ceiling((double)TotalCount/PageSize); 
        }
      
    }
    public int TotalCount {get;set;}
    public  ICollection<T> Items {get;set;} =[];
    public bool HasPrevious => PageNumber > 1;
    public bool HasNext => PageNumber < TotalPages;

//     public bool HasPrevious
//     {
//         get
//         {
//             if(PageNumber > 1)
//             {
//                 return true; 
//             }
//             else
//             {
//                 return false;
//             }
//         }
//     }
//     public bool HasNext
//     {
//         get
//         {
//             if(PageNumber < TotalPages)
//             {
//                 return true;
//             }
//             else
//             {
//                 return false;
//             }
//         }
//     }
}