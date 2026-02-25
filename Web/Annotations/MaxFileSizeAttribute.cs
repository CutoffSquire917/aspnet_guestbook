using System.ComponentModel.DataAnnotations;

namespace aspnet_guestbook.Web.Annotations
{
	public class MaxFileSizeAttribute : ValidationAttribute
	{
		private readonly int _maxFileSize;
		public MaxFileSizeAttribute ( int maxFileSize )
		{
			_maxFileSize = maxFileSize;
		}

		public override bool IsValid ( object? value )
		{
			if (value == null)
			{
				return true;
			}
			if(value is IFormFile file)
			{
				return file.Length <= _maxFileSize;
			}
			return false;
		}

		public override string FormatErrorMessage ( string name )
		{
			return base.FormatErrorMessage(_maxFileSize.ToString());
		}
	}
}
