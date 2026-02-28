using aspnet_guestbook.Infrastructure.Security.Interfaces;
using Konscious.Security.Cryptography;
using System.Security.Cryptography;
using System.Text;

namespace aspnet_guestbook.Infrastructure.Security.Implementations
{
	public class Argon2PasswordHasher : IPasswordHasher
	{
		private const int SaltSize = 16; // 128 bits
		private const int HashSize = 32; // 256 bits
		private const int DegreeOfParallelism = 8; // Number of threads to use
		private const int Iterations = 4; // Number of iterations
		private const int MemorySize = 1024 * 1024; // 1 GB

		public string HashPassword ( string password )
		{
			byte[] salt = new byte[SaltSize];
			using(var rng = RandomNumberGenerator.Create())
			{
				rng.GetBytes(salt);
			}

			byte[] hash = HashPassword(password, salt);

			var combinedBytes = new byte[salt.Length + hash.Length];
			Array.Copy(salt, 0, combinedBytes, 0, salt.Length);
			Array.Copy(hash, 0, combinedBytes, salt.Length, hash.Length);

			return Convert.ToBase64String(combinedBytes);
		}

		private byte[] HashPassword ( string password, byte[] salt )
		{
			var argon2 = new Argon2id(Encoding.UTF8.GetBytes(password))
			{
				Salt = salt,
				DegreeOfParallelism = DegreeOfParallelism,
				Iterations = Iterations,
				MemorySize = MemorySize
			};

			return argon2.GetBytes(HashSize);
		}

		public bool VerifyPassword ( string password, string hashedPassword )
		{
			byte[] combinedBytes = Convert.FromBase64String(hashedPassword);

			byte[] salt = new byte[SaltSize];
			byte[] hash = new byte[HashSize];
			Array.Copy(combinedBytes, 0, salt, 0, SaltSize);
			Array.Copy(combinedBytes, SaltSize, hash, 0, HashSize);

			byte[] newHash = HashPassword(password, salt);

			return CryptographicOperations.FixedTimeEquals(hash, newHash);
		}
	}
}
