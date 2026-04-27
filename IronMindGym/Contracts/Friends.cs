namespace IronMindGym.Contracts;

public sealed record FriendCard
{
    public bool IsFriend { get; init; }
    public bool RequestSent { get; init; }
    public bool RequestReceived { get; init; }
    public int UserId { get; init; }
    public string Username { get; init; } = string.Empty;
}

public sealed record FriendsOverview
{
    public List<FriendCard> Friends { get; init; } = [];
}

public enum FriendRequestResult { Sent, AlreadyRequested, Connected, AlreadyConnected }

public sealed record FriendRequestResponse(FriendRequestResult Result);
