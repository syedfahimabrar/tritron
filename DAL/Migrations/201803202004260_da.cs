namespace DAL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class da : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.ParticipantContests", "Participant_Id", "dbo.Participants");
            DropForeignKey("dbo.Submissions", "Participant_Id", "dbo.Participants");
            DropIndex("dbo.Submissions", new[] { "Participant_Id" });
            DropIndex("dbo.ParticipantContests", new[] { "Participant_Id" });
            DropPrimaryKey("dbo.Participants");
            DropPrimaryKey("dbo.ParticipantContests");
            AlterColumn("dbo.Participants", "Id", c => c.String(nullable: false, maxLength: 128));
            AlterColumn("dbo.Submissions", "Participant_Id", c => c.String(maxLength: 128));
            AlterColumn("dbo.ParticipantContests", "Participant_Id", c => c.String(nullable: false, maxLength: 128));
            AddPrimaryKey("dbo.Participants", "Id");
            AddPrimaryKey("dbo.ParticipantContests", new[] { "Participant_Id", "Contest_Id" });
            CreateIndex("dbo.Submissions", "Participant_Id");
            CreateIndex("dbo.ParticipantContests", "Participant_Id");
            AddForeignKey("dbo.ParticipantContests", "Participant_Id", "dbo.Participants", "Id", cascadeDelete: true);
            AddForeignKey("dbo.Submissions", "Participant_Id", "dbo.Participants", "Id");
            DropColumn("dbo.Participants", "UserName");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Participants", "UserName", c => c.String());
            DropForeignKey("dbo.Submissions", "Participant_Id", "dbo.Participants");
            DropForeignKey("dbo.ParticipantContests", "Participant_Id", "dbo.Participants");
            DropIndex("dbo.ParticipantContests", new[] { "Participant_Id" });
            DropIndex("dbo.Submissions", new[] { "Participant_Id" });
            DropPrimaryKey("dbo.ParticipantContests");
            DropPrimaryKey("dbo.Participants");
            AlterColumn("dbo.ParticipantContests", "Participant_Id", c => c.Guid(nullable: false));
            AlterColumn("dbo.Submissions", "Participant_Id", c => c.Guid());
            AlterColumn("dbo.Participants", "Id", c => c.Guid(nullable: false));
            AddPrimaryKey("dbo.ParticipantContests", new[] { "Participant_Id", "Contest_Id" });
            AddPrimaryKey("dbo.Participants", "Id");
            CreateIndex("dbo.ParticipantContests", "Participant_Id");
            CreateIndex("dbo.Submissions", "Participant_Id");
            AddForeignKey("dbo.Submissions", "Participant_Id", "dbo.Participants", "Id");
            AddForeignKey("dbo.ParticipantContests", "Participant_Id", "dbo.Participants", "Id", cascadeDelete: true);
        }
    }
}
