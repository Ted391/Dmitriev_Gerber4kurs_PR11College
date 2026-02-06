using Dmitriev_Gerber4kurs_PR11College.Model;

namespace Dmitriev_Gerber4kurs_PR11College.Services
{
    internal class DBHelper
    {
        private static Dmitriev_Gerber_PR11CollegeEntities _context;
        public static Dmitriev_Gerber_PR11CollegeEntities GetContext()
        {
            if (_context == null)
            {
                _context = new Dmitriev_Gerber_PR11CollegeEntities();
            }
            return _context;
        }
    }
}
