using Microsoft.AspNetCore.Identity;

public class EfUserStore(SignInManager<User> signInManager) : IUserStore
{
    public async Task LoguitAsync()
    {
        await signInManager.SignOutAsync();
    }
}