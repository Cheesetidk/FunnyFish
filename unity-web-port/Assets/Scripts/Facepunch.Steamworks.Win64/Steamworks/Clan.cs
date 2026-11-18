using System.Collections.Generic;
using System.Threading.Tasks;
using Steamworks.Data;

namespace Steamworks
{
	public struct Clan
	{
		public SteamId Id;

		public string Name => SteamFriends.Internal.GetClanName(Id);

		public string Tag => SteamFriends.Internal.GetClanTag(Id);

		public int ChatMemberCount => SteamFriends.Internal.GetClanChatMemberCount(Id);

		public Friend Owner => new Friend(SteamFriends.Internal.GetClanOwner(Id));

		public bool Public => SteamFriends.Internal.IsClanPublic(Id);

		public bool Official => SteamFriends.Internal.IsClanOfficialGameGroup(Id);

		public Clan(SteamId id)
		{
			Id = id;
		}

		public async Task<bool> RequestOfficerList()
		{
#if UNITY_WEBGL
			await Task.CompletedTask;
			return false;
#else
			ClanOfficerListResponse_t? clanOfficerListResponse_t = await SteamFriends.Internal.RequestClanOfficerList(Id);
			return clanOfficerListResponse_t.HasValue && clanOfficerListResponse_t.Value.Success != 0;
#endif
		}

		public IEnumerable<Friend> GetOfficers()
		{
			for (int i = 0; i < SteamFriends.Internal.GetClanOfficerCount(Id); i++)
			{
				yield return new Friend(SteamFriends.Internal.GetClanOfficerByIndex(Id, i));
			}
		}
	}
}
