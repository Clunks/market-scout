using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MarketScout
{
    public static class Util
    {
        public static PermissionStatus PermissionLocation = Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>().Result;
        public static PermissionStatus PermissionPhone = Permissions.CheckStatusAsync<Permissions.Phone>().Result;
        public static PermissionStatus PermissionNotification = Permissions.CheckStatusAsync<Permissions.PostNotifications>().Result;

        public static Element GetNestedParent(Element child, Type elementType)
        {
            if (child.Parent == null) return null;

            if (child.Parent.GetType() == elementType) return child.Parent;

            else return GetNestedParent(child.Parent, elementType);
        }
    }
}
