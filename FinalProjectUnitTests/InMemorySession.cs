using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Http;

namespace FinalProjectUnitTests;

/*
 * Class for in memory session mocking. This should be in the aspnet core package by default tbh.
 */
internal class InMemorySession : ISession
{
    private readonly Dictionary<string, byte[]> _store = new Dictionary<string, byte[]>();
    
    private bool _isAvailable = true;
    private string _id => "in-memory-session";
    private IEnumerable<string> _keys => _store.Keys;

    public Task LoadAsync(CancellationToken cancellationToken = new CancellationToken())
    {
        return Task.CompletedTask;
    }

    public Task CommitAsync(CancellationToken cancellationToken = new CancellationToken())
    {
        return Task.CompletedTask;
    }

    public bool TryGetValue(string key, [NotNullWhen(true)] out byte[]? value)
    {
        return _store.TryGetValue(key, out value);
    }

    public void Set(string key, byte[] value)
    {
        _store[key] = value;
    }

    public void Remove(string key)
    {
        _store.Remove(key);
    }

    public void Clear()
    {
        _store.Clear();
    }

    public bool IsAvailable => _isAvailable;

    public string Id => _id;

    public IEnumerable<string> Keys => _keys;
}