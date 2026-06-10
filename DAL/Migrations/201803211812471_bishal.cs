namespace DAL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class bishal : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Submissions", "IsProcessing", c => c.Boolean(nullable: false));
            AddColumn("dbo.Submissions", "ProcessingComment", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Submissions", "ProcessingComment");
            DropColumn("dbo.Submissions", "IsProcessing");
        }
    }
}
