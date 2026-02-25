namespace aspnet_guestbook.Application.Common
{
	public class PagedResult<T>
	{
		public ICollection<T> Items { get; set; } = new List<T>();
		public int Page { get; set; }
		public int PageSize { get; set; }
		public int TotalCount { get; set; }
		public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
		public (int expectedPage, int pageSize) NextPage => (Page < TotalPages ? Page + 1 : TotalPages, PageSize);
		public (int expectedPage, int pageSize) PrevPage => (Page > 0 ? Page - 1 : 0, PageSize);
	}
}
