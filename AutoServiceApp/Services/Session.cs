using System;
using AutoServiceApp.Models;

namespace AutoServiceApp.Services
{
    /// <summary>Текущий сеанс и права доступа. Неавторизованный пользователь – гость.</summary>
    public static class Session
    {
        public static User CurrentUser { get; private set; }

        public static event EventHandler Changed;

        public static UserRole Role
        {
            get { return CurrentUser == null ? UserRole.Guest : CurrentUser.Role; }
        }

        public static bool IsAuthorized { get { return CurrentUser != null; } }

        // Права доступа по ролям
        public static bool CanCreateOrder { get { return Role != UserRole.Guest; } }
        public static bool CanViewOrders { get { return Role != UserRole.Guest; } }
        public static bool CanViewAllOrders { get { return Role == UserRole.Admin || Role == UserRole.Manager; } }
        public static bool CanEditOrders { get { return Role == UserRole.Admin || Role == UserRole.Manager; } }
        public static bool CanDeleteOrders { get { return Role == UserRole.Admin; } }
        public static bool CanManageUsers { get { return Role == UserRole.Admin; } }
        public static bool CanCancelOwnOrder { get { return Role == UserRole.Client; } }

        public static void SignIn(User user)
        {
            CurrentUser = user;
            OnChanged();
        }

        public static void SignOut()
        {
            CurrentUser = null;
            OnChanged();
        }

        private static void OnChanged()
        {
            var handler = Changed;
            if (handler != null) handler(null, EventArgs.Empty);
        }
    }
}
