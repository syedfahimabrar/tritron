namespace DAL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class standingsadded : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Standings",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        score = c.Int(nullable: false),
                        Contest_Id = c.Guid(),
                        Participant_Id = c.String(maxLength: 128),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Contests", t => t.Contest_Id)
                .ForeignKey("dbo.Participants", t => t.Participant_Id)
                .Index(t => t.Contest_Id)
                .Index(t => t.Participant_Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Standings", "Participant_Id", "dbo.Participants");
            DropForeignKey("dbo.Standings", "Contest_Id", "dbo.Contests");
            DropIndex("dbo.Standings", new[] { "Participant_Id" });
            DropIndex("dbo.Standings", new[] { "Contest_Id" });
            DropTable("dbo.Standings");
        }
    }
}
