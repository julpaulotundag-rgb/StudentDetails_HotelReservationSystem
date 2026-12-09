using StudentDetails_HotelReservationSystem.Services;

namespace StudentDetails_HotelReservationSystem.Tests;

// Unit tests for password hashing (SRS 5.3: passwords are not stored as plain text).
public class PasswordHelperTests
{
    [Test]
    public void Hash_IsNotThePlainPassword()
    {
        Assert.That(PasswordHelper.Hash("Admin@123"), Is.Not.EqualTo("Admin@123"));
    }

    [Test]
    public void Hash_SamePasswordGivesSameHash()
    {
        Assert.That(PasswordHelper.Hash("Admin@123"), Is.EqualTo(PasswordHelper.Hash("Admin@123")));
    }

    [Test]
    public void Hash_DifferentPasswordsGiveDifferentHashes()
    {
        Assert.That(PasswordHelper.Hash("Admin@123"), Is.Not.EqualTo(PasswordHelper.Hash("admin@123")));
    }

    [Test]
    public void Hash_Is64HexCharacters()
    {
        Assert.That(PasswordHelper.Hash("anything"), Has.Length.EqualTo(64));
    }

    [Test]
    public void Hash_MatchesKnownSha256Value()
    {
        // SHA-256 of "abc" - the same value MySQL SHA2('abc',256) returns
        Assert.That(PasswordHelper.Hash("abc"), Is.EqualTo("ba7816bf8f01cfea414140de5dae2223b00361a396177a9cb410ff61f20015ad"));
    }
}
