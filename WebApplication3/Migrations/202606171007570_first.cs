namespace WebApplication3.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class first : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.packages",
                c => new
                    {
                        pack_ID = c.Int(nullable: false, identity: true),
                        pack_name = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.pack_ID);
            
            CreateTable(
                "dbo.subscribers",
                c => new
                    {
                        sub_ID = c.String(nullable: false, maxLength: 13),
                        sub_name = c.String(nullable: false, maxLength: 50),
                        sub_email = c.String(nullable: false),
                        sub_month = c.Int(nullable: false),
                        sub_fee = c.Double(nullable: false),
                        pack_ID = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.sub_ID)
                .ForeignKey("dbo.packages", t => t.pack_ID, cascadeDelete: true)
                .Index(t => t.pack_ID);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.subscribers", "pack_ID", "dbo.packages");
            DropIndex("dbo.subscribers", new[] { "pack_ID" });
            DropTable("dbo.subscribers");
            DropTable("dbo.packages");
        }
    }
}
