using System.Collections.Concurrent;
using UserManagementAPI.Models;

namespace UserManagementAPI.Data;

public sealed class UserStore
{
    private int _nextId;
    private readonly ConcurrentDictionary<int, User> _users = new();

    public User[] All() => _users.Values.OrderBy(user => user.Id).ToArray();

    public User? Find(int id) => _users.TryGetValue(id, out var user) ? user : null;

    public User Create(UserRequest request)
    {
        var user = new User(Interlocked.Increment(ref _nextId), request.Name.Trim(), request.Email.Trim());
        if (!_users.TryAdd(user.Id, user)) throw new InvalidOperationException("Unable to create user.");
        return user;
    }

    public bool Update(int id, UserRequest request)
    {
        while (_users.TryGetValue(id, out var old))
        {
            if (_users.TryUpdate(id, new User(id, request.Name.Trim(), request.Email.Trim()), old))
                return true;
        }
        return false;
    }

    public bool Delete(int id) => _users.TryRemove(id, out _);
}
