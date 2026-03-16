using Microsoft.EntityFrameworkCore;
using SoGiaoCa.Domain.Entities;

namespace SoGiaoCa.Infrastructure.Data
{
    public class SGCDbContext : DbContext
    {// Cần có constructor này để truyền chuỗi kết nối (hoặc các options)
        public SGCDbContext(DbContextOptions<SGCDbContext> options)
            : base(options)
        {
        }

     
        // ===================================
        // SGCs SCHEMA SETS
        // ===================================
        public DbSet<CauHinhCa> CauHinhCas { get; set; }
        public DbSet<LoaiCong> LoaiCongs { get; set; }
        public DbSet<VaiTro> VaiTros { get; set; }
        public DbSet<CapQuanLy> CapQuanLys { get; set; }
        public DbSet<PersonViTriCongTacKipTrucVaiTro> PersonViTriCongTacKipTrucVaiTros { get; set; }
        public DbSet<ViTriCongTac> ViTriCongTacs { get; set; }
        public DbSet<LichTrucMacDinh> LichTrucMacDinhs { get; set; }
        public DbSet<LichTrucThucTe> LichTrucThucTes { get; set; }
        public DbSet<DuLieuChamCong> DuLieuChamCongs { get; set; }
        public DbSet<DuLieuRavaoCongTy> DuLieuRavaoCongTys { get; set; }
        public DbSet<GiaoCa> GiaoCas { get; set; }
        public DbSet<LichSuGiaoCa> LichSuGiaoCas { get; set; }
        public DbSet<GiaoCaHoatDongTrongCa> GiaoCaHoatDongTrongCas { get; set; }
        public DbSet<GiaoViec> GiaoViecs { get; set; }
        public DbSet<CongViecChuanHoa> CongViecChuanHoas { get; set; }
        public DbSet<CongViecChuanHoaViTriCongTac> CongViecChuanHoaViTriCongTacs { get; set; }
        public DbSet<FileDinhKem> FileDinhKems { get; set; }
        public DbSet<DinhKemGiaoViec> DinhKemGiaoViecs { get; set; }
        //public DbSet<LienKetGiaoCaGiaoViec> LienKetGiaoCaGiaoViecs { get; set; }
        public DbSet<GiaoCaVanDeTonDong> GiaoCaVanDeTonDongs { get; set; }
        public DbSet<DinhKemVanDeTonDong> DinhKemVanDeTonDongs { get; set; }
        public DbSet<PhieuXinNghiPhep> PhieuXinNghiPheps { get; set; }
        public DbSet<NhaAnCa> NhaAnCas { get; set; }
        public DbSet<ViTriCongTacNhaAnCa> ViTriCongTacNhaAnCas { get; set; }
        public DbSet<DangKyAnCaChiTiet> DangKyAnCaChiTiets { get; set; }
        public DbSet<DanhMucVatTuDocHai> DanhMucVatTuDocHais { get; set; }
        public DbSet<DinhMucDocHaiNhanSu> DinhMucDocHaiNhanSus { get; set; }
        public DbSet<LinhDocHai> LinhDocHais { get; set; }
        public DbSet<ChiTietLinhDocHai> ChiTietLinhDocHais { get; set; }

        public DbSet<KipTruc> KipTrucs { get; set; }
        public DbSet<QuyTacXoayCa> QuyTacXoayCas { get; set; }
        public DbSet<BuocXoayCa> BuocXoayCas { get; set; }

        // Dùng để cấu hình quan hệ phức tạp, khóa ngoại và khóa chính
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


            // 5. Cấu hình quan hệ GiaoCa - CauHinhCa
            modelBuilder.Entity<GiaoCa>()
                .HasOne(gc => gc.CaGiao)
                .WithMany(cc => cc.GiaoCaGivers)
                .HasForeignKey(gc => gc.CaGiaoId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<GiaoCa>()
                .HasOne(gc => gc.CaNhan)
                .WithMany(cc => cc.GiaoCaReceivers)
                .HasForeignKey(gc => gc.CaNhanId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<PersonViTriCongTacKipTrucVaiTro>().ToTable("PersonViTriCongTacKipTrucVaiTro", "SGCs");
            modelBuilder.Entity<GiaoCaVanDeTonDong>(entity =>
            {
                // Quan hệ với GiaoCa hiện tại (Many-to-One)
                entity.HasOne(d => d.GiaoCa)
                    .WithMany(p => p.GiaoCaVanDeTonDongs)
                    .HasForeignKey(d => d.GiaoCaId)
                    .OnDelete(DeleteBehavior.ClientSetNull); // Tránh xóa dây chuyền gây lỗi SQL

                // Quan hệ với GiaoCa gốc (Many-to-One)
                entity.HasOne(d => d.GiaoCaGoc)
                    .WithMany(p => p.TonDongGoc)
                    .HasForeignKey(d => d.GiaoCaGocId)
                    .OnDelete(DeleteBehavior.ClientSetNull);
            });

        }
    }
}
