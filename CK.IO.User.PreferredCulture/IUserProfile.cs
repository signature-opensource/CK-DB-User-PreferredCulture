namespace CK.IO.User.PreferredCulture;

public partial interface IUserProfile : Actor.IUserProfile
{
    public int ExtendedCultureId { get; set; }
}
