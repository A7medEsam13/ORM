namespace ORM
{
    /*
     * what is ORM?
     *  => Object-Relational Mapper.
     *      maps C# objects to database table.
     *      
     *  entityFrameWork
     *  why EntityFrameWorkCore ?
     *      -- cross-platform.
     *      -- LINQ support for queries. 
     *      -- Automatic change tracking. 5
     *      -- migrations for schema management.
     *      -- support sql, sqlite, postgresql, mysql.
     *      -- built-in dependency injection support.
     *      -- actively maintained by microsoft.
     *      
     *      
     *  EF core architecture:
     *      -- Entity classes => tables.
     *      -- DB Context =>  manage entities & database session.
     *      -- DbSet<T> => represents a table as a collection.
     *      -- migrations => sync model changes to the database.
     *            
     */

    internal class Program
    {
        static void Main(string[] args)
        {

        }
    }
}
