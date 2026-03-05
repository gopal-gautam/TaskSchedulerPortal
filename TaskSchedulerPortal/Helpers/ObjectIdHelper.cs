using LiteDB;

namespace TaskSchedulerPortal.Helpers
{
    public static class ObjectIdHelper
    {
        public static bool TryObjectId(string id, out ObjectId oid)
        {
            try
            {
                oid = new ObjectId(id);
                return true;
            }
            catch
            {
                oid = ObjectId.Empty;
                return false;
            }
        }
    }
}