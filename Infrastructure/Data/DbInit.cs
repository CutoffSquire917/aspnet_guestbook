using aspnet_guestbook.Domain.Entities;

namespace aspnet_guestbook.Infrastructure.Data
{
    public class DbInit
    {
        public void Init(ApplicationContext context)
        {
			context.Database.EnsureDeleted();
			context.Database.EnsureCreated();

			if(!context.Accounts.Any())
			{
				var accounts = new List<Account>
				{
					new() {
						Username = "CutoffSquire917",
						PasswordHash = "5Up1V/aU0vpmdVaf4kTiCpm4kwxrf+lXAg9P/zovoW35Av6E55OsBbaWiwXuM5Em",
						Email = "pushkin080109@gmail.com",
						AvatarPath = "a1303660-c507-402d-8871-7847a3484525.jpg",
					},
					new()
					{
						Username = "PixelStorm",
						PasswordHash = "BGModhPe24gk01m2Dfmi0PgDqJpNk3Ypuk6u1VMMd6oV2NCVZauUQpNkpo/I6hV0",
						Email = "pixelstorm@gmail.com",
					},
					new()
					{
						Username = "LunaFox",
						PasswordHash = "QUtrcFa2nVqamnQQZvAN9IwkJNKOz6SvAHi6hw6ytrw6rvNP3La/NufuNZUBlqaJ",
						Email = "lunafox@gmail.com",
					},
					new()
					{
						Username = "CodeMaster",
						PasswordHash = "jhvgRdXcewOJwdb3suv86V3NqR2bVdTKhx9wRQkCqCYsMQBMVv3YURP1VkbaMXkv",
						Email = "codemaster@gmail.com",
					},
					new()
					{
						Username = "NightWolf",
						PasswordHash = "aQ46TYH2bh/1ZqS2SlaWAchm052Agsytopod6/YSgW4zFxOtI7sH+fwg4BhqNq6Q",
						Email = "nightwolf@gmail.com",
					},
					new()
					{
						Username = "SunnyBee",
						PasswordHash = "tR0SCmjr1p6fDqa6M1erQJ1M/s2wYdFCp/1566ni9vGGkO4rwiPT4q9+mutNM/5y",
						Email = "sunnybee@gmail.com",
					}
				};

				context.Accounts.AddRange(accounts);
				context.SaveChanges();
			}

			if(!context.Messages.Any())
			{
				var messages = new List<Message>
				{
					new() {
						Text = "Всем привет!",
						Account = context.Accounts.FirstOrDefault(e => e.Username == "PixelStorm")
					},
					new() {
						Text = "Привет! Как дела?",
						Account = context.Accounts.FirstOrDefault(e => e.Username == "LunaFox")
					},
					new() {
						Text = "Отлично, пишу новый проект.",
						Account = context.Accounts.FirstOrDefault(e => e.Username == "CodeMaster")
					},
					new() {
						Text = "О, на каком языке?",
						Account = context.Accounts.FirstOrDefault(e => e.Username == "SunnyBee")
					},
					new() {
						Text = "На C#, конечно 🙂",
						Account = context.Accounts.FirstOrDefault(e => e.Username == "CodeMaster")
					},
					new() {
						Text = "Круто! Это веб или десктоп?",
						Account = context.Accounts.FirstOrDefault(e => e.Username == "NightWolf")
					},
					new() {
						Text = "Пока что веб-приложение.",
						Account = context.Accounts.FirstOrDefault(e => e.Username == "CodeMaster")
					},
					new() {
						Text = "С использованием ASP.NET?",
						Account = context.Accounts.FirstOrDefault(e => e.Username == "PixelStorm")
					},
					new() {
						Text = "Да, именно его.",
						Account = context.Accounts.FirstOrDefault(e => e.Username == "CodeMaster")
					},
					new() {
						Text = "Нужна помощь с фронтом?",
						Account = context.Accounts.FirstOrDefault(e => e.Username == "LunaFox")
					},
					new() {
						Text = "Было бы здорово!",
						Account = context.Accounts.FirstOrDefault(e => e.Username == "CodeMaster")
					},
					new() {
						Text = "Я могу помочь с дизайном 😊",
						Account = context.Accounts.FirstOrDefault(e => e.Username == "SunnyBee")
					},
					new() {
						Text = "Тогда собираемся вечером в Discord?",
						Account = context.Accounts.FirstOrDefault(e => e.Username == "NightWolf")
					},
					new() {
						Text = "Давайте в 19:00.",
						Account = context.Accounts.FirstOrDefault(e => e.Username == "PixelStorm")
					},
					new() {
						Text = "Отлично, договорились!",
						Account = context.Accounts.FirstOrDefault(e => e.Username == "LunaFox")
					},
					new() {
						Text = "Переписку генерировал наш любимый чатик",
						Account = context.Accounts.FirstOrDefault(e => e.Username == "CutoffSquire917")
					},
				};

				context.Messages.AddRange(messages);
				context.SaveChanges();
			}
		}

	}
}
