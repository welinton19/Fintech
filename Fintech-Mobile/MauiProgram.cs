using Fintech_Mobile.Service;
using Fintech_Mobile.ViewModels;
using Fintech_Mobile.Views;
using Microsoft.Extensions.Logging;

namespace Fintech_Mobile;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        builder.Services.AddSingleton<ApiService>();
        builder.Services.AddSingleton<AuthService>();

        builder.Services.AddTransient<LoginPage>();
        builder.Services.AddTransient<HomePage>();
        builder.Services.AddTransient<TransactionPage>();
        builder.Services.AddTransient<CryptoWalletPage>();
        builder.Services.AddTransient<AccountPage>();
        builder.Services.AddTransient<PixKeyPage>();
        builder.Services.AddTransient<UpdateProfilePage>();

        builder.Services.AddTransient<LoginViewModel>();
        builder.Services.AddTransient<HomeViewModel>();
        builder.Services.AddTransient<TransactionViewModel>();
        builder.Services.AddTransient<CryptoWalletViewModel>();
        builder.Services.AddTransient<AccountViewModel>();
        builder.Services.AddTransient<PixKeyViewModel>();
        builder.Services.AddTransient<UpdateProfileViewModel>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}