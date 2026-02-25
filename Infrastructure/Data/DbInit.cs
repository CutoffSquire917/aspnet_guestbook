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
						Password = "pass1234",
						Email = "pushkin080109@gmail.com",
						AvatarPath = "a1303660-c507-402d-8871-7847a3484525.jpg",
					},
					new()
					{
						Username = "PixelStorm",
						Password = "storm2024",
						Email = "pixelstorm@gmail.com",
					},
					new()
					{
						Username = "LunaFox",
						Password = "lunaPass88",
						Email = "lunafox@gmail.com",
					},
					new()
					{
						Username = "CodeMaster",
						Password = "code12345",
						Email = "codemaster@gmail.com",
					},
					new()
					{
						Username = "NightWolf",
						Password = "wolfNight9",
						Email = "nightwolf@gmail.com",
					},
					new()
					{
						Username = "SunnyBee",
						Password = "sunnyBee77",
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
