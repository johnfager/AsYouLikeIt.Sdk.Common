using AsYouLikeIt.Sdk.Common.Hashing;

namespace AsYouLikeIt.Sdk.UnitTests
{
    public class Test_Hashing
    {
        [Fact]
        public void HasherRfc2898_RoundTrips()
        {
            var hash = HasherRfc2898.HashValue("correct horse");

            Assert.True(HasherRfc2898.VerifyHashedValues(hash, "correct horse"));
            Assert.False(HasherRfc2898.VerifyHashedValues(hash, "wrong"));
        }

        [Fact]
        public void HasherRfc2898_VerifiesHashMadeBeforeTheObsoleteConstructorWasReplaced()
        {
            // The 4.x format: version byte 0, a 16-byte salt (here 0x01..0x10), then PBKDF2-HMAC-SHA1 of "password"
            // with 10,000 iterations, 32 bytes. Computed independently with Python's hashlib.pbkdf2_hmac.
            const string stored = "AAECAwQFBgcICQoLDA0ODxBc2odCIXJfso6m9VG8B+vvkitjiQHuOmdSA/6eaoTTFA==";

            Assert.True(HasherRfc2898.VerifyHashedValues(stored, "password"));
        }

        [Fact]
        public void BasicHasher_KnownDigests()
        {
            Assert.Equal("900150983cd24fb0d6963f7d28e17f72", BasicHasher.GetMd5Hash("abc"));
            Assert.Equal("a9993e364706816aba3e25717850c26c9cd0d89d", BasicHasher.GetSha1Hash("abc"));
            Assert.Equal("ba7816bf8f01cfea414140de5dae2223b00361a396177a9cb410ff61f20015ad", BasicHasher.GetSha256Hash("abc"));
        }

        [Fact]
        public void ChecksumHash_KnownDigests()
        {
            Assert.Equal("900150983cd24fb0d6963f7d28e17f72", ChecksumHash.GetMD5Hash("abc"));
            Assert.Equal("a9993e364706816aba3e25717850c26c9cd0d89d", ChecksumHash.GetSHA1Hash("abc"));
        }
    }
}
