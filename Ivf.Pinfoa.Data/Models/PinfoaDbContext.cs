using Ivf.Pinfoa.Data.Migrations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Ivf.Pinfoa.Data.Model
{
    public class PinfoaDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, string,
        ApplicationUserClaim, ApplicationUserRole, ApplicationUserLogin,
        ApplicationRoleClaim, ApplicationUserToken>
    {
        public PinfoaDbContext(DbContextOptions<PinfoaDbContext> options) : base(options)
        {
        }

        public DbSet<Allegati> Allegati { get; set; }
        public DbSet<AspnetUsersInfoLogin> AspnetUsersInfoLogin { get; set; }
        public DbSet<ComuniProvince> ComuniProvince { get; set; }
        public DbSet<DzClassification> DzClassification { get; set; }
        public DbSet<Indirizzi> Indirizzi { get; set; }
        public DbSet<DatiResidenza> DatiResidenza { get; set; }
        public DbSet<EntiFormatori> DatiEnteFormatore { get; set; }
        public DbSet<RacUserEntiFormatori> RacUserEntiFormatori { get; set; }
        public DbSet<EntiValidatori> DatiEntiValidatori { get; set; }
        public DbSet<RacUserEntiValidatori> RacUserEntiValidatori { get; set; }
        public DbSet<DzEndpoint> DzEndpoint { get; set; }
        
        public DbSet<Edizioni> Edizioni { get; set; }
        public DbSet<EdizioniStorico> EdizioniStorico { get; set; }
        public DbSet<EdizioneAreePertinenze> EdizioneAreePertinenze { get; set; }
        public DbSet<EdizioniDocenti> EdizioniDocenti { get; set; }
        public DbSet<NormeRiferimento> NormeRiferimento { get; set; }
        public DbSet<SoggettiFormati> SoggettiFormati { get; set; }
        public DbSet<ProgrammiFormativi> ProgrammiFormativi { get; set; }
        public DbSet<ProgrammiFormativiStorico> ProgrammiFormativiStorico { get; set; }
        public DbSet<ProgrammiFormativiDocenti> ProgrammiFormativiDocenti { get; set; }
        public DbSet<ProgrammiFormativiAreePertinenze> ProgrammiFormativiAreePertinenze { get; set; }
        public DbSet<ProgrammiFormativiGruppiAnimali> ProgrammiFormativiGruppiAnimali { get; set; }
        public DbSet<V_cfg_pf_gruppi_animali> v_cfg_pf_gruppi_animali { get; set; }
        
        public DbSet<V_Ricerca_Utenti> VRicercaUtenti { get; set; }
        public DbSet<SwitchInvioEmailDaValidare> SwitchInvioEmailDaValidare { get; set; }

        public DbSet<V_Soggetti_Formati> VSoggettiFormati { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ApplicationUser>().ToTable(tb => tb.HasTrigger("TRG_ASP_NET_USERS_STORICO"));
            modelBuilder.Entity<ApplicationRole>().ToTable(tb => tb.HasTrigger("TRG_ASP_NET_ROLES_STORICO"));
            modelBuilder.Entity<Indirizzi>().ToTable(tb => tb.HasTrigger("TRG_INDIRIZZI_STORICO"));
            modelBuilder.Entity<EntiFormatori>().ToTable(tb => tb.HasTrigger("TRG_ENTI_FORMATORI_STORICO"));
            modelBuilder.Entity<EntiValidatori>().ToTable(tb => tb.HasTrigger("TRG_ENTI_VALIDATORI_STORICO"));
            modelBuilder.Entity<RacUserEntiFormatori>().ToTable(tb => tb.HasTrigger("TRG_RAC_USER_ENTI_FORMATORI_STORICO"));
            modelBuilder.Entity<RacUserEntiValidatori>().ToTable(tb => tb.HasTrigger("TRG_RAC_USER_ENTI_VALIDATORI_STORICO"));
            modelBuilder.Entity<ProgrammiFormativi>().ToTable(tb => tb.HasTrigger("TRG_PROGRAMMI_FORMATIVI_STORICO"));
            modelBuilder.Entity<ProgrammiFormativiDocenti>().ToTable(tb => tb.HasTrigger("TRG_PF_DOCENTI_STORICO"));
            modelBuilder.Entity<ProgrammiFormativiAreePertinenze>().ToTable(tb => tb.HasTrigger("TRG_PF_AREE_PERTINENZE_STORICO"));
            modelBuilder.Entity<ProgrammiFormativiGruppiAnimali>().ToTable(tb => tb.HasTrigger("TRG_PF_GRUPPI_ANIMALI_STORICO"));
            modelBuilder.Entity<Edizioni>().ToTable(tb => tb.HasTrigger("TRG_EDIZIONI_STORICO"));
            modelBuilder.Entity<EdizioniDocenti>().ToTable(tb => tb.HasTrigger("TRG_EDIZIONI_DOCENTI_STORICO"));
            modelBuilder.Entity<EdizioneAreePertinenze>().ToTable(tb => tb.HasTrigger("TRG_EDIZIONI_AREE_PERTINENZE_STORICO"));
            modelBuilder.Entity<SoggettiFormati>().ToTable(tb => tb.HasTrigger("TRG_SOGGETTI_FORMATI_STORICO"));
            
            modelBuilder.Entity<ApplicationUser>(b =>
            {
                b.ToTable("ASP_NET_USERS");
                
                b.Property(p => p.CodiceFiscale)
                .HasColumnName("CODICE_FISCALE")
                .HasMaxLength(16)
                .IsFixedLength()
                .IsRequired();

                b.Property(p => p.Nome)
                .HasColumnName("NOME")
                .HasMaxLength(50)
                .IsRequired();

                b.Property(p => p.Cognome)
                .HasColumnName("COGNOME")
                .HasMaxLength(50)
                .IsRequired();

                b.Property(p => p.Email)
                .HasColumnName("EMAIL")
                .HasMaxLength(50)
                .IsRequired();

                b.Property(p => p.Pec)
                .HasColumnName("PEC")
                .HasMaxLength(50);

                b.Property(p => p.DataNascita)
                .HasColumnName("DT_NASCITA");

                b.Property(p => p.LuogoNascita)
                .HasColumnName("LUOGO_NASCITA")
                .HasMaxLength(50);

                b.Property(p => p.TipoRecapitoTelefonico)
                .HasColumnName("TP_RECAPITO_TEL")
                .HasMaxLength(3);

                b.Property(p => p.NumeroRecapitoTelefonico)
                .HasColumnName("NUM_RECAPITO_TEL")
                .HasMaxLength(20);

                b.Property(p => p.Cittadinanza)
                .HasColumnName("CITTADINANZA")
                .HasMaxLength(50)
                .IsRequired();

                b.Property(p => p.Nazionalita)
                .HasColumnName("NAZIONALITA")
                .HasMaxLength(50)
                .IsRequired();

                b.Property(p => p.CodiceStatoIscrizione)
                .HasColumnName("COD_STATO_ISCRIZIONE")
                .IsRequired();

                b.Property(p => p.DtAccettazionePrivacy)
                .HasColumnName("DT_ACCETTAZIONE_PRIVACY")
                .IsRequired();

                b.Property(p => p.Attivo)
                .HasColumnName("FLG_ATTIVO")
                .IsRequired();

                b.Property(p => p.DtInsertimento)
                .HasColumnName("DT_INSERIMENTO")
                .HasDefaultValueSql("GETDATE()")
                .IsRequired();

                b.Property(p => p.DtUltimoAggiornamento)
                .HasColumnName("DT_ULT_AGGIORNAMENTO")
                .HasDefaultValueSql("GETDATE()");

                b.Property(p => p.UtenteUltimoAggiornamento)
                .HasColumnName("ID_USER_ULT_AGGIORNAMENTO")
                .HasMaxLength(450)
                .IsUnicode(true);

                // Each User can have many UserClaims
                b.HasMany(e => e.Claims)
                    .WithOne(e => e.User)
                    .HasForeignKey(uc => uc.UserId)
                    .IsRequired();

                // Each User can have many UserLogins
                b.HasMany(e => e.Logins)
                    .WithOne(e => e.User)
                    .HasForeignKey(ul => ul.UserId)
                    .IsRequired();

                // Each User can have many UserTokens
                b.HasMany(e => e.Tokens)
                    .WithOne(e => e.User)
                    .HasForeignKey(ut => ut.UserId)
                    .IsRequired();

                // Each User can have many entries in the UserRole join table
                b.HasMany(e => e.UserRoles)
                    .WithOne(e => e.User)
                    .HasForeignKey(ur => ur.UserId)
                    .IsRequired();

                b.HasOne(p => p.DatiResidenza)
                .WithOne(p => p.ApplicationUser)
                .HasForeignKey<DatiResidenza>(p => p.IdUser)
                .OnDelete(DeleteBehavior.Cascade);

                b.HasOne(p => p.RacUserEntiFormatori)
                .WithOne(p => p.User)
                .HasForeignKey<RacUserEntiFormatori>(p => p.IdUser);
                
                b.HasOne(p => p.RacUserEntiValidatori)
                    .WithOne(p => p.User)
                    .HasForeignKey<RacUserEntiValidatori>(p => p.IdUser);
            });

            modelBuilder.Entity<ApplicationUserClaim>(b =>
            {
                b.ToTable("ASP_NET_USER_CLAIMS");
            });

            modelBuilder.Entity<ApplicationUserLogin>(b =>
            {
                b.ToTable("ASP_NET_USER_LOGINS");
            });

            modelBuilder.Entity<ApplicationUserToken>(b =>
            {
                b.ToTable("ASP_NET_USER_TOKENS");
            });

            modelBuilder.Entity<ApplicationRole>(b =>
            {
                b.ToTable("ASP_NET_ROLES");

                b.Property(p => p.Name)
                .HasColumnName("RUOLO");

                b.Property(p => p.NormalizedName)
                .HasColumnName("RUOLONORMALIZZATO");

                // Each Role can have many entries in the UserRole join table
                b.HasMany(e => e.UserRoles)
                    .WithOne(e => e.Role)
                    .HasForeignKey(ur => ur.RoleId)
                    .IsRequired();

                // Each Role can have many associated RoleClaims
                b.HasMany(e => e.RoleClaims)
                    .WithOne(e => e.Role)
                    .HasForeignKey(rc => rc.RoleId)
                    .IsRequired();
            });

            modelBuilder.Entity<ApplicationRoleClaim>(b =>
            {
                b.ToTable("ASP_NET_ROLE_CLAIMS");
            });

            modelBuilder.Entity<ApplicationUserRole>(b =>
            {
                b.ToTable("ASP_NET_USER_ROLES");
            });


            modelBuilder.Entity<Allegati>(b =>
            {
                b.ToTable("ALLEGATI");

                b.HasKey(p => p.IdAllegati);

                b.Property(p => p.IdAllegati)
                .HasColumnName("ID_INFO_LOGIN")
                .UseIdentityColumn();

                b.Property(p => p.NomeFile)
                .HasColumnName("NOME_FILE")
                .HasMaxLength(100)
                .IsUnicode(false);

                b.Property(p => p.Formato)
                .HasColumnName("FORMATO")
                .HasMaxLength(10)
                .IsUnicode(false);

                b.Property(p => p.CodiceTipoAllegato)
                .HasColumnName("COD_TIPO_ALLEGATO")
                .HasMaxLength(10)
                .IsUnicode(false);

                b.Property(p => p.Note)
                .HasColumnName("NOTE")
                .HasMaxLength(255)
                .IsUnicode(false);

                b.Property(p => p.Endpoint)
                .HasColumnName("ENDPOINT")
                .HasMaxLength(255)
                .IsUnicode(false);

                b.Property(p => p.CodiceEsternoAllegato)
                    .HasColumnName("COD_EXT_ALLEGATO")
                    .HasMaxLength(100)
                    .IsUnicode(false);

                b.Property(p => p.FlagDaRicevere)
                    .HasColumnName("FLG_DA_RICEVERE")
                    .IsUnicode(false);

                b.Property(p => p.CodiceDocumentale)
                .HasColumnName("COD_DOCUMENTALE")
                .HasMaxLength(50)
                .IsUnicode(false);

                b.Property(p => p.CodiceConservazione)
                .HasColumnName("COD_CONSERVAZIONE")
                .HasMaxLength(50)
                .IsUnicode(false);

                b.Property(p => p.Attivo)
                .HasColumnName("FLG_ATTIVO")
                .IsRequired();

                b.Property(p => p.DtInsertimento)
                .HasColumnName("DT_INSERIMENTO")
                .HasDefaultValueSql("GETDATE()")
                .IsRequired();

                b.Property(p => p.DtUltimoAggiornamento)
                .HasColumnName("DT_ULT_AGGIORNAMENTO")
                .HasDefaultValueSql("GETDATE()");

                b.Property(p => p.UtenteUltimoAggiornamento)
                .HasColumnName("ID_USER_ULT_AGGIORNAMENTO")
                .HasMaxLength(450)
                .IsUnicode(true);
            });

            modelBuilder.Entity<AspnetUsersInfoLogin>(b =>
            {
                b.ToTable("ASP_NET_USERS_INFO_LOGIN");

                b.HasKey(p => p.IdInfoLogin);

                b.Property(p => p.IdInfoLogin)
                .HasColumnName("ID_INFO_LOGIN")
                .UseIdentityColumn();

                b.Property(p => p.IdUser)
                .HasMaxLength(36)
                .IsUnicode(false)
                .HasColumnName("ID_USER");

                b.Property(p => p.SessionId)
                .HasColumnName("SESSION_ID")
                .HasMaxLength(255)
                .IsUnicode(false);

                b.Property(p => p.SessionNote)
                .HasColumnName("SESSION_NOTE")
                .HasMaxLength(255)
                .IsUnicode(false);

                b.Property(p => p.TipoLogin)
                .HasColumnName("TIPO_LOGIN")
                .HasMaxLength(1)
                .IsFixedLength()
                .IsUnicode(false);

                b.Property(p => p.CodiceUtenteLogin)
                .HasColumnName("COD_UTENTE_LOGIN")
                .HasMaxLength(50)
                .IsUnicode(false);

                b.Property(p => p.SessioneAttiva)
                .HasColumnName("FLG_SESSIONE_ATTIVA")
                .IsRequired();

                b.Property(p => p.Attivo)
                .HasColumnName("FLG_ATTIVO")
                .IsRequired();

                b.Property(p => p.DtInsertimento)
                .HasColumnName("DT_INSERIMENTO")
                .HasDefaultValueSql("GETDATE()")
                .IsRequired();

                b.Property(p => p.DtUltimoAggiornamento)
                .HasColumnName("DT_ULT_AGGIORNAMENTO")
                .HasDefaultValueSql("GETDATE()");

                b.Property(p => p.UtenteUltimoAggiornamento)
                .HasColumnName("ID_USER_ULT_AGGIORNAMENTO")
                .HasMaxLength(450)
                .IsUnicode(true);

            });


            modelBuilder.Entity<ComuniProvince>(b =>
            {
                b.ToTable("COMUNI_PROVINCE");

                b.HasKey(p => p.IdComuniProvince);

                b.Property(p => p.IdComuniProvince)
                .HasColumnName("ID_COMUNI_PROVINCE")
                .UseIdentityColumn();

                b.Property(p => p.CodiceProvincia)
                .HasColumnName("COD_PROVINCIA")
                .HasMaxLength(50)
                .IsUnicode(false);

                b.Property(p => p.Provincia)
                .HasColumnName("PROVINCIA")
                .HasMaxLength(50)
                .IsUnicode(false);

                b.Property(p => p.Comune)
                .HasColumnName("COMUNE")
                .HasMaxLength(50)
                .IsUnicode(false);

                b.Property(p => p.CodiceCatastale)
                .HasColumnName("COD_CATASTALE")
                .HasMaxLength(4)
                .IsUnicode(false)
                .IsFixedLength();

                b.Property(p => p.Nazione)
                .HasColumnName("NAZIONE")
                .HasMaxLength(50)
                .IsUnicode(false);

                b.Property(p => p.IsItalia)
                .HasColumnName("FLG_ITALIA");

                b.Property(p => p.Attivo)
                .HasColumnName("FLG_ATTIVO")
                .IsRequired();

                b.Property(p => p.DtInsertimento)
                .HasColumnName("DT_INSERIMENTO")
                .HasDefaultValueSql("GETDATE()")
                .IsRequired();

                b.Property(p => p.DtUltimoAggiornamento)
                .HasColumnName("DT_ULT_AGGIORNAMENTO")
                .HasDefaultValueSql("GETDATE()");

                b.Property(p => p.UtenteUltimoAggiornamento)
                .HasColumnName("ID_USER_ULT_AGGIORNAMENTO")
                .HasMaxLength(450)
                .IsUnicode(true);

                b.Property(p => p.CodiceRegione)
                .HasColumnName("COD_REGIONE")
                .HasMaxLength(10);
                
                b.Property(p => p.CodiceAreaPertinenza)
                .HasColumnName("COD_AREA_PERTINENZA")
                .HasMaxLength(10);

                b.Property(p => p.FlagEsitinto)
                .HasColumnName("FLG_ESITINTO");

            });

            modelBuilder.Entity<DzClassification>(b =>
            {
                b.ToTable("DZ_CLASSIFICATION");

                b.HasKey(p => p.IdClassification);

                b.Property(p => p.IdClassification)
                .HasColumnName("ID_CLASSIFICATION")
                .UseIdentityColumn();

                b.Property(p => p.Codice)
                .HasColumnName("CODICE")
                .HasMaxLength(10)
                .IsUnicode(false);

                b.Property(p => p.Val0)
                .HasColumnName("VLR0");

                b.Property(p => p.Val1)
                .HasColumnName("VLR1")
                .HasMaxLength(10)
                .IsUnicode(false);

                b.Property(p => p.Val2)
                .HasColumnName("VLR2")
                .HasMaxLength(255)
                .IsUnicode(true);

                b.Property(p => p.Val3)
                .HasColumnName("VLR3")
                .IsUnicode(true);

                b.Property(p => p.Attivo)
                .HasColumnName("FLG_ATTIVO")
                .IsRequired();

                b.Property(p => p.DtInsertimento)
                .HasColumnName("DT_INSERIMENTO")
                .HasDefaultValueSql("GETDATE()")
                .IsRequired();

                b.Property(p => p.DtUltimoAggiornamento)
                .HasColumnName("DT_ULT_AGGIORNAMENTO")
                .HasDefaultValueSql("GETDATE()");

                b.Property(p => p.UtenteUltimoAggiornamento)
                .HasColumnName("ID_USER_ULT_AGGIORNAMENTO")
                .HasMaxLength(450)
                .IsUnicode(true);

            });

            modelBuilder.Entity<Indirizzi>(b =>
            {
                b.ToTable("INDIRIZZI");

                b.HasKey(p => p.IdIndirizzo);

                b.Property(p => p.IdIndirizzo)
                .HasColumnName("ID_INDIRIZZO")
                .UseIdentityColumn();

                b.Property(p => p.Indirizzo)
                .HasColumnName("INDIRIZZO")
                .HasMaxLength(100)
                .IsUnicode(true);

                b.Property(p => p.Civico)
                .HasColumnName("CIVICO")
                .HasMaxLength(10)
                .IsUnicode(false);

                b.Property(p => p.Cap)
                .HasColumnName("CAP")
                .HasMaxLength(5)
                .IsUnicode(true);

                b.Property(p => p.CodiceProvincia)
                .HasColumnName("COD_PROVINCIA")
                .HasMaxLength(2)
                .IsFixedLength()
                .IsUnicode(false);

                b.Property(p => p.Comune)
                .HasColumnName("COMUNE")
                .HasMaxLength(50)
                .IsUnicode(true);

                b.Property(p => p.Nazione)
                .HasColumnName("NAZIONE")
                .HasMaxLength(50)
                .IsUnicode(true);

                b.Property(p => p.Attivo)
                .HasColumnName("FLG_ATTIVO")
                .IsRequired();

                b.Property(p => p.DtInsertimento)
                .HasColumnName("DT_INSERIMENTO")
                .HasDefaultValueSql("GETDATE()")
                .IsRequired();

                b.Property(p => p.DtUltimoAggiornamento)
                .HasColumnName("DT_ULT_AGGIORNAMENTO")
                .HasDefaultValueSql("GETDATE()");

                b.Property(p => p.UtenteUltimoAggiornamento)
                .HasColumnName("ID_USER_ULT_AGGIORNAMENTO")
                .HasMaxLength(450)
                .IsUnicode(true);

                b.HasOne(p => p.DatiResidenza)
                .WithOne(p => p.DatiIndirizzo)
                .HasForeignKey<DatiResidenza>(p => p.IdIndirizzo)
                .OnDelete(DeleteBehavior.SetNull);

            });

            modelBuilder.Entity<DatiResidenza>(b =>
            {
                b.ToTable("DATI_RESIDENZA");

                b.HasKey(p => p.IdResidenza);

                b.Property(p => p.IdResidenza)
                .HasColumnName("ID_RESIDENZA")
                .UseIdentityColumn();

                b.Property(p => p.IdUser)
                .HasColumnName("ID_USER")
                .HasMaxLength(450)
                .IsUnicode(true);

                b.Property(p => p.IdIndirizzo)
                .HasColumnName("ID_INDIRIZZO")
                .HasMaxLength(10);

                b.Property(p => p.Attivo)
                .HasColumnName("FLG_ATTIVO")
                .IsRequired();

                b.Property(p => p.DtInsertimento)
                .HasColumnName("DT_INSERIMENTO")
                .HasDefaultValueSql("GETDATE()")
                .IsRequired();

                b.Property(p => p.DtUltimoAggiornamento)
                .HasColumnName("DT_ULT_AGGIORNAMENTO")
                .HasDefaultValueSql("GETDATE()");

                b.Property(p => p.UtenteUltimoAggiornamento)
                .HasColumnName("ID_USER_ULT_AGGIORNAMENTO")
                .HasMaxLength(450)
                .IsUnicode(true);

                b.HasOne(p => p.DatiIndirizzo)
                .WithOne(p => p.DatiResidenza)
                .HasForeignKey<DatiResidenza>(p => p.IdIndirizzo)
                .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<EntiFormatori>(b =>
            {
                b.ToTable("ENTI_FORMATORI");

                b.HasKey(p => p.IdEnteFormatore);

                b.Property(p => p.IdEnteFormatore)
                .HasColumnName("ID_ENTE_FORMATORE")
                .UseIdentityColumn();

                b.Property(p => p.IdUserCreatore)
                .HasColumnName("ID_USER_CREATORE")
                .HasMaxLength(450)
                .IsUnicode(true);

                b.Property(p => p.CodiceTipologia)
                .HasColumnName("COD_TIPOLOGIA")
                .HasMaxLength(10)
                .IsUnicode(false);

                b.Property(p => p.RagioneSociale)
                .HasColumnName("RAGIONE_SOCIALE")
                .HasMaxLength(100)
                .IsUnicode(true);

                b.Property(p => p.CodiceFiscale)
                .HasColumnName("COD_FISCALE")
                .HasMaxLength(16)
                .IsUnicode(false);

                b.Property(p => p.PartitaIva)
                .HasColumnName("PARTITA_IVA")
                .HasMaxLength(11)
                .IsUnicode(false);

                b.Property(p => p.IdAllegatoDocDelega)
                .HasColumnName("ID_ALLEGATO_DOC_DELEGA");

                b.Property(p => p.IdIndirizzoSl)
                .HasColumnName("ID_INDIRIZZO_SL");

                b.Property(p => p.NumTelefonoSl)
                .HasColumnName("NUM_TELEFONO_SL")
                .HasMaxLength(20)
                .IsUnicode(false);

                b.Property(p => p.EmailSl)
                .HasColumnName("EMAIL_SL")
                .HasMaxLength(50)
                .IsUnicode(false);

                b.Property(p => p.PecSl)
                .HasColumnName("PEC_SL")
                .HasMaxLength(50)
                .IsUnicode(false);

                b.Property(p => p.CodiceListRegioniOperativo)
                .HasColumnName("COD_LIST_REGIONI_OPERATIVO")
                .HasMaxLength(255)
                .IsUnicode(false);

                b.Property(p => p.IdIndirizzoSop)
                .HasColumnName("ID_INDIRIZZO_SOP");

                b.Property(p => p.NumTelefonoSop)
                .HasColumnName("NUM_TELEFONO_SOP")
                .HasMaxLength(20)
                .IsUnicode(false);

                b.Property(p => p.EmailSop)
                .HasColumnName("EMAIL_SOP")
                .HasMaxLength(50)
                .IsUnicode(false);

                b.Property(p => p.PecSop)
                .HasColumnName("PEC_SOP")
                .HasMaxLength(50)
                .IsUnicode(false);

                b.Property(p => p.NomeRefSegr)
                .HasColumnName("NOME_REF_SEGR")
                .HasMaxLength(50)
                .IsUnicode(false);

                b.Property(p => p.CognomeRefSegr)
                .HasColumnName("COGNOME_REF_SEGR")
                .HasMaxLength(50)
                .IsUnicode(false);

                b.Property(p => p.NumTelefonoRefSegr)
                .HasColumnName("NUM_TELEFONO_REF_SEGR")
                .HasMaxLength(20)
                .IsUnicode(false);

                b.Property(p => p.EmailRefSegr)
                .HasColumnName("EMAIL_REF_SEGR")
                .HasMaxLength(50)
                .IsUnicode(false);

                b.Property(p => p.Attivo)
                .HasColumnName("FLG_ATTIVO")
                .IsRequired();

                b.Property(p => p.DtInsertimento)
                .HasColumnName("DT_INSERIMENTO")
                .HasDefaultValueSql("GETDATE()")
                .IsRequired();

                b.Property(p => p.DtUltimoAggiornamento)
                .HasColumnName("DT_ULT_AGGIORNAMENTO")
                .HasDefaultValueSql("GETDATE()");

                b.Property(p => p.UtenteUltimoAggiornamento)
                .HasColumnName("ID_USER_ULT_AGGIORNAMENTO")
                .HasMaxLength(450)
                .IsUnicode(true);

                b.HasOne(p => p.IndirizzoSedeLegale)
                .WithOne(p => p.DatiEnteFormatoreLegale)
                .HasForeignKey<EntiFormatori>(p => p.IdIndirizzoSl);

                b.HasOne(p => p.IndirizzoSedeOperativa)
                .WithOne(p => p.DatiEnteFormatoreOperativa)
                .HasForeignKey<EntiFormatori>(p => p.IdIndirizzoSop);

                b.HasOne(p => p.Allegati)
                .WithOne(p => p.DatiEnteFormatore)
                .HasForeignKey<EntiFormatori>(p => p.IdAllegatoDocDelega);


                b.HasMany(p => p.RacUserEntiFormatori)
                .WithOne(p => p.EntiFormatori)
                .HasForeignKey(p => p.IdEntiFormatori);

            });
            
            modelBuilder.Entity<EntiValidatori>(b =>
            {
                b.ToTable("ENTI_VALIDATORI");

                b.HasKey(p => p.IdEnteValidatore);

                b.Property(p => p.IdEnteValidatore)
                .HasColumnName("ID_ENTE_VALIDATORE")
                .UseIdentityColumn();

                b.Property(p => p.RagioneSociale)
                .HasColumnName("RAGIONE_SOCIALE")
                .HasMaxLength(100)
                .IsUnicode(true);

                b.Property(p => p.CodiceFiscale)
                .HasColumnName("COD_FISCALE")
                .HasMaxLength(16)
                .IsUnicode(false);

                b.Property(p => p.CodideListRegioniCompetenza)
                .HasColumnName("COD_LIST_REGIONI_COMPETENZA")
                .HasMaxLength(255)
                .IsUnicode(false);
                
                b.Property(p => p.Attivo)
                .HasColumnName("FLG_ATTIVO")
                .IsRequired();

                b.Property(p => p.DtInsertimento)
                .HasColumnName("DT_INSERIMENTO")
                .HasDefaultValueSql("GETDATE()")
                .IsRequired();

                b.Property(p => p.DtUltimoAggiornamento)
                .HasColumnName("DT_ULT_AGGIORNAMENTO")
                .HasDefaultValueSql("GETDATE()");

                b.Property(p => p.UtenteUltimoAggiornamento)
                .HasColumnName("ID_USER_ULT_AGGIORNAMENTO")
                .HasMaxLength(450)
                .IsUnicode(true);
                
                b.HasMany(p => p.RacUserEntiValidatori)
                .WithOne(p => p.EntiValidatori)
                .HasForeignKey(p => p.IdEntiValidatori);
            });

            modelBuilder.Entity<DzEndpoint>(b =>
            {
                b.ToTable("DZ_ENDPOINT");

                b.HasKey(p => p.IdEndpoint);

                b.Property(p => p.IdEndpoint)
                .HasColumnName("ID_ENDPOINT")
                .UseIdentityColumn();

                b.Property(p => p.Codice)
                .HasColumnName("COD_ENDPOINT")
                .HasMaxLength(10)
                .IsUnicode(false);

                b.Property(p => p.Endpoint)
                .HasColumnName("ENDPOINT")
                .HasMaxLength(100)
                .IsUnicode(false);

                b.Property(p => p.Tns)
                .HasColumnName("TNS")
                .HasMaxLength(100)
                .IsUnicode(false);

                b.Property(p => p.Username)
                .HasColumnName("USERNAME")
                .HasMaxLength(100)
                .IsUnicode(false);

                b.Property(p => p.Password)
                .HasColumnName("PASSWORD")
                .HasMaxLength(100)
                .IsUnicode(false);

                b.Property(p => p.Key)
                .HasColumnName("KEY")
                .HasMaxLength(255)
                .IsUnicode(false);

                b.Property(p => p.Note)
                .HasColumnName("NOTE")
                .HasMaxLength(255)
                .IsUnicode(false);

                b.Property(p => p.Attivo)
                .HasColumnName("FLG_ATTIVO")
                .IsRequired();

                b.Property(p => p.DtInsertimento)
                .HasColumnName("DT_INSERIMENTO")
                .HasDefaultValueSql("GETDATE()")
                .IsRequired();

                b.Property(p => p.DtUltimoAggiornamento)
                .HasColumnName("DT_ULT_AGGIORNAMENTO")
                .HasDefaultValueSql("GETDATE()");

                b.Property(p => p.UtenteUltimoAggiornamento)
                .HasColumnName("ID_USER_ULT_AGGIORNAMENTO")
                .HasMaxLength(450)
                .IsUnicode(true);
            });

            modelBuilder.Entity<RacUserEntiFormatori>(b =>
            {
                b.ToTable("RAC_USER_ENTI_FORMATORI");

                b.HasKey(p => p.IdUser);

                b.Property(p => p.IdUser)
                .HasColumnName("ID_USER")
                .HasMaxLength(450)
                .IsUnicode(true);

                b.Property(p => p.IdEntiFormatori)
                .HasColumnName("ID_ENTI_FORMATORI");

                b.Property(p => p.CodiceRuoloSoggetto)
                .HasColumnName("COD_RUOLO_SOGGETTO")
                .HasMaxLength(10)
                .IsUnicode(false);

            });
            
            modelBuilder.Entity<RacUserEntiValidatori>(b =>
            {
                b.ToTable("RAC_USER_ENTI_VALIDATORI");

                b.HasKey(p => p.IdUser);

                b.Property(p => p.IdUser)
                    .HasColumnName("ID_USER")
                    .HasMaxLength(450)
                    .IsUnicode(true);

                b.Property(p => p.IdEntiValidatori)
                    .HasColumnName("ID_ENTI_FORMATORI");
            });
            
            modelBuilder.Entity<NormeRiferimento>(b =>
            {
                b.ToTable("NORME_RIFERIMENTO");

                b.HasKey(p => p.IdNormaRiferimento);

                b.Property(p => p.IdNormaRiferimento)
                .HasColumnName("ID_NORMA_RIFERIMENTO")
                .UseIdentityColumn();

                b.Property(p => p.Nome)
                .HasColumnName("NOME")
                .HasMaxLength(255);
                
                b.Property(p => p.NomeBreve)
                    .HasColumnName("NOME_BREVE")
                    .HasMaxLength(50);
                
                b.Property(p => p.Descrizione)
                    .HasColumnName("DESCRIZIONE")
                    .HasMaxLength(255);
                
                b.Property(p => p.Note)
                    .HasColumnName("NOTE")
                    .HasMaxLength(255);
                
                b.Property(p => p.FlgSelezionabile)
                    .HasColumnName("FLG_SELEZIONABILE");

                b.Property(p => p.Attivo)
                .HasColumnName("FLG_ATTIVO")
                .IsRequired();

                b.Property(p => p.DtInsertimento)
                .HasColumnName("DT_INSERIMENTO")
                .HasDefaultValueSql("GETDATE()")
                .IsRequired();

                b.Property(p => p.DtUltimoAggiornamento)
                .HasColumnName("DT_ULT_AGGIORNAMENTO")
                .HasDefaultValueSql("GETDATE()");

                b.Property(p => p.UtenteUltimoAggiornamento)
                .HasColumnName("ID_USER_ULT_AGGIORNAMENTO")
                .HasMaxLength(450)
                .IsUnicode(true);
            });
            
            modelBuilder.Entity<SoggettiFormati>(b =>
            {
                b.ToTable("SOGGETTI_FORMATI");

                b.HasKey(p => p.IdSoggettoFormato);

                b.Property(p => p.IdSoggettoFormato)
                    .HasColumnName("ID_SOGGETTO_FORMATO")
                    .UseIdentityColumn();

                b.Property(p => p.IdEdizione)
                    .HasColumnName("ID_EDIZIONE");
                
                b.Property(p => p.Nome)
                    .HasColumnName("NOME")
                    .HasMaxLength(50);
                
                b.Property(p => p.Cognome)
                    .HasColumnName("COGNOME")
                    .HasMaxLength(50);
                
                b.Property(p => p.CodiceFiscale)
                    .HasColumnName("CODICE_FISCALE")
                    .HasMaxLength(100);
                
                b.Property(p => p.DataSuperamentoCorso)
                    .HasColumnName("DT_SUPERAMENTO_CORSO");
                
                b.Property(p => p.DataScadenzaFormazione)
                    .HasColumnName("DT_SCADENZA_FORMAZIONE");
                
                b.Property(p => p.Attivo)
                    .HasColumnName("FLG_ATTIVO")
                    .IsRequired();

                b.Property(p => p.DtInsertimento)
                    .HasColumnName("DT_INSERIMENTO")
                    .HasDefaultValueSql("GETDATE()")
                    .IsRequired();

                b.Property(p => p.DtUltimoAggiornamento)
                    .HasColumnName("DT_ULT_AGGIORNAMENTO")
                    .HasDefaultValueSql("GETDATE()");

                b.Property(p => p.UtenteUltimoAggiornamento)
                    .HasColumnName("ID_USER_ULT_AGGIORNAMENTO")
                    .HasMaxLength(450)
                    .IsUnicode(true);
                
                b.HasOne(p => p.Edizione)
                    .WithMany(p => p.SoggettoFormato)
                    .HasForeignKey(p => p.IdEdizione);
            });
            
            modelBuilder.Entity<ProgrammiFormativi>(b =>
            {
                b.ToTable("PROGRAMMI_FORMATIVI");

                b.HasKey(p => p.IdProgrammaFormativo);

                b.Property(p => p.IdProgrammaFormativo)
                    .HasColumnName("ID_PROGRAMMA_FORMATIVO")
                    .UseIdentityColumn();

                b.Property(p => p.Titolo)
                    .HasColumnName("TITOLO")
                    .HasMaxLength(255)
                    .IsRequired();
                
                b.Property(p => p.IdNormaRiferimento)
                    .HasColumnName("ID_NORMA_RIFERIMENTO");
                
                b.Property(p => p.IdEnteFormatore)
                    .HasColumnName("ID_ENTE_FORMATORE");
                
                b.Property(p => p.TipoProduzione)
                    .HasColumnName("TP_PRODUZIONE")
                    .HasMaxLength(100);
                
                b.Property(p => p.CodiceRuoloDestinazione)
                    .HasColumnName("COD_RUOLO_DESTINATARIO")
                    .HasMaxLength(10);
                
                b.Property(p => p.FlgRiduzioneOrario30)
                    .HasColumnName("FLG_RIDUZIONE_ORARIO_30");
                
                b.Property(p => p.FlgRiduzioneOrario20)
                    .HasColumnName("FLG_RIDUZIONE_ORARIO_20");
                
                b.Property(p => p.CodiceMetodologiaDidatica)
                    .HasColumnName("COD_METODOLOGIA_DIDATTICA")
                    .HasMaxLength(10);
                
                b.Property(p => p.CodiceTipoVerificaFinale)
                    .HasColumnName("COD_TP_VERIFICA_FINALE")
                    .HasMaxLength(10);

                b.Property(p => p.CodiceTipoCorso)
                    .HasColumnName("COD_TIPO_CORSO")
                    .HasMaxLength(2);
                
                b.Property(p => p.DataPresentazione)
                    .HasColumnName("DT_PRESENTAZIONE");
                
                b.Property(p => p.IdAllegatoProgrammaFormativo)
                    .HasColumnName("ID_ALLEGATO_PF");
                
                b.Property(p => p.IdStato)
                    .HasColumnName("ID_STATO");
                
                b.Property(p => p.NoteStato)
                    .HasColumnName("NOTE_STATO");
                
                b.Property(p => p.DataUltimoAggiornamentoStato)
                    .HasColumnName("DT_ULT_AGG_STATO");
                
                b.Property(p => p.IdUserUtimoAggiornamentoStato)
                    .HasColumnName("ID_USER_ULT_AGG_STATO")
                    .HasMaxLength(36);
                
                b.Property(p => p.Attivo)
                    .HasColumnName("FLG_ATTIVO")
                    .IsRequired();

                b.Property(p => p.FlagGestioneEsterna)
                    .HasColumnName("FLG_GEST_EXT")
                    .HasDefaultValue(false);

                b.Property(p => p.DtInsertimento)
                    .HasColumnName("DT_INSERIMENTO")
                    .HasDefaultValueSql("GETDATE()")
                    .IsRequired();

                b.Property(p => p.DtUltimoAggiornamento)
                    .HasColumnName("DT_ULT_AGGIORNAMENTO")
                    .HasDefaultValueSql("GETDATE()");

                b.Property(p => p.UtenteUltimoAggiornamento)
                    .HasColumnName("ID_USER_ULT_AGGIORNAMENTO")
                    .HasMaxLength(450)
                    .IsUnicode(true);
                
                b.HasOne(p => p.NormeRiferimento)
                    .WithMany(p => p.ProgrammaFormativo)
                    .HasForeignKey(p => p.IdNormaRiferimento);
                
                b.HasMany(p => p.VSoggettiFormati)
                    .WithOne(p => p.ProgrammaFormativo)
                    .HasForeignKey(p => p.Id_Programma_Formativo);
                
                b.HasOne(p => p.EnteFormatore)
                    .WithMany(p => p.ProgrammaFormativo)
                    .HasForeignKey(p => p.IdEnteFormatore);
                
                b.HasOne(p => p.AllegatoProgrammaFormativo)
                    .WithOne(p => p.ProgrammaFormativo)
                    .HasForeignKey<ProgrammiFormativi>(p => p.IdAllegatoProgrammaFormativo);
                
            });
            
            modelBuilder.Entity<ProgrammiFormativiStorico>(b =>
            {
                b.ToTable("PROGRAMMI_FORMATIVI_STORICO");

                b.HasKey(p => p.IdProgrammaFormativoStorico);

                b.Property(p => p.IdProgrammaFormativoStorico)
                    .HasColumnName("ID_PROGRAMMA_FORMATIVO_STORICO")
                    .UseIdentityColumn();
                
                b.Property(p => p.IdProgrammaFormativo)
                    .HasColumnName("ID_PROGRAMMA_FORMATIVO");

                b.Property(p => p.Titolo)
                    .HasColumnName("TITOLO")
                    .HasMaxLength(255)
                    .IsRequired();
                
                b.Property(p => p.IdNormaRiferimento)
                    .HasColumnName("ID_NORMA_RIFERIMENTO");
                
                b.Property(p => p.IdEnteFormatore)
                    .HasColumnName("ID_ENTE_FORMATORE");
                
                b.Property(p => p.TipoProduzione)
                    .HasColumnName("TP_PRODUZIONE")
                    .HasMaxLength(100);
                
                b.Property(p => p.CodiceRuoloDestinazione)
                    .HasColumnName("COD_RUOLO_DESTINATARIO")
                    .HasMaxLength(10);
                
                b.Property(p => p.FlgRiduzioneOrario30)
                    .HasColumnName("FLG_RIDUZIONE_ORARIO_30");
                
                b.Property(p => p.FlgRiduzioneOrario20)
                    .HasColumnName("FLG_RIDUZIONE_ORARIO_20");
                
                b.Property(p => p.CodiceMetodologiaDidatica)
                    .HasColumnName("COD_METODOLOGIA_DIDATTICA")
                    .HasMaxLength(10);
                
                b.Property(p => p.CodiceTipoVerificaFinale)
                    .HasColumnName("COD_TP_VERIFICA_FINALE")
                    .HasMaxLength(10);

                b.Property(p => p.CodiceTipoCorso)
                    .HasColumnName("COD_TIPO_CORSO")
                    .HasMaxLength(2);
                
                b.Property(p => p.DataPresentazione)
                    .HasColumnName("DT_PRESENTAZIONE");
                
                b.Property(p => p.IdAllegatoProgrammaFormativo)
                    .HasColumnName("ID_ALLEGATO_PF");
                
                b.Property(p => p.IdStato)
                    .HasColumnName("ID_STATO");
                
                b.Property(p => p.NoteStato)
                    .HasColumnName("NOTE_STATO");
                
                b.Property(p => p.DataUltimoAggiornamentoStato)
                    .HasColumnName("DT_ULT_AGG_STATO");
                
                b.Property(p => p.IdUserUtimoAggiornamentoStato)
                    .HasColumnName("ID_USER_ULT_AGG_STATO")
                    .HasMaxLength(36);

                b.Property(p => p.FlagGestioneEsterna)
                    .HasColumnName("FLG_GEST_EXT")
                    .HasDefaultValue(false);

                b.Property(p => p.Attivo)
                    .HasColumnName("FLG_ATTIVO")
                    .IsRequired();

                b.Property(p => p.DtInsertimento)
                    .HasColumnName("DT_INSERIMENTO")
                    .HasDefaultValueSql("GETDATE()")
                    .IsRequired();

                b.Property(p => p.DtUltimoAggiornamento)
                    .HasColumnName("DT_ULT_AGGIORNAMENTO")
                    .HasDefaultValueSql("GETDATE()");

                b.Property(p => p.DtStoricoInserimento)
                    .HasColumnName("DT_STORICO_INSERIMENTO")
                    .HasDefaultValueSql("GETDATE()");
                
                b.Property(p => p.UtenteUltimoAggiornamento)
                    .HasColumnName("ID_USER_ULT_AGGIORNAMENTO")
                    .HasMaxLength(450)
                    .IsUnicode(true);
                
                b.HasOne(p => p.ProgrammiFormativi)
                    .WithMany(p => p.ProgrammiFormativiStoricos)
                    .HasForeignKey(p => p.IdProgrammaFormativo);
                
            });
            
            modelBuilder.Entity<Edizioni>(b =>
            {
                b.ToTable("EDIZIONI");

                b.HasKey(p => p.IdEdizione);

                b.Property(p => p.IdEdizione)
                    .HasColumnName("ID_EDIZIONE")
                    .UseIdentityColumn();
                
                b.Property(p => p.IdEdizioneOriginario)
                    .HasColumnName("ID_EDIZIONE_ORIGINARIO");
                
                b.Property(p => p.CodiceFlagClonazione)
                    .HasColumnName("COD_FLAG_CLONAZIONE");

                b.Property(p => p.Titolo)
                    .HasColumnName("TITOLO")
                    .HasMaxLength(255)
                    .IsRequired();
                
                b.Property(p => p.IdProgrammaFormativo)
                    .HasColumnName("ID_PROGRAMMA_FORMATIVO");
                
                b.Property(p => p.NumeroMassimoPartedipanti)
                    .HasColumnName("NUM_MAX_PARTECIPANTI");
                
                b.Property(p => p.DataInizio)
                    .HasColumnName("DT_INIZIO");
                
                b.Property(p => p.IdStato)
                    .HasColumnName("ID_STATO_EDIZIONE");
                
                b.Property(p => p.NoteStato)
                    .HasColumnName("NOTE_STATO");
                
                b.Property(p => p.DataFine)
                    .HasColumnName("DT_FINE");
                
                b.Property(p => p.DtAssunzioneResponsabilita)
                    .HasColumnName("DT_ASS_RESP_RISP_DM");
                
                b.Property(p => p.SedeSvolgimento)
                    .HasColumnName("SEDE_SVOLGIMENTO")
                    .HasMaxLength(100);
                
                b.Property(p => p.IdIndirizzoSvolgimento)
                    .HasColumnName("ID_INDIRIZZO_SVOLGIMENTO");
                
                b.Property(p => p.EndpointFad)
                    .HasColumnName("ENDPOINT_FAD")
                    .HasMaxLength(255);
                
                b.Property(p => p.EmailSegretaria)
                    .HasColumnName("EMAIL_SEGRETERIA")
                    .HasMaxLength(50);
                
                b.Property(p => p.NumeroTelefonoSegreteria)
                    .HasColumnName("NUM_TEL_SEGRETERIA")
                    .HasMaxLength(20);
                
                b.Property(p => p.IdAllegatoEdizione)
                    .HasColumnName("ID_ALLEGATO_EDIZIONE");
                

                b.Property(p => p.Attivo)
                    .HasColumnName("FLG_ATTIVO")
                    .IsRequired();

                b.Property(p => p.DtInsertimento)
                    .HasColumnName("DT_INSERIMENTO")
                    .HasDefaultValueSql("GETDATE()")
                    .IsRequired();

                b.Property(p => p.DtUltimoAggiornamento)
                    .HasColumnName("DT_ULT_AGGIORNAMENTO")
                    .HasDefaultValueSql("GETDATE()");

                b.Property(p => p.UtenteUltimoAggiornamento)
                    .HasColumnName("ID_USER_ULT_AGGIORNAMENTO")
                    .HasMaxLength(450)
                    .IsUnicode(true);
                
                b.HasOne(p => p.AllegatoEdizione)
                    .WithOne(p => p.Edizione)
                    .HasForeignKey<Edizioni>(p => p.IdAllegatoEdizione);
                
                b.HasOne(p => p.IndirizzoSvolgimento)
                    .WithOne(p => p.Edizione)
                    .HasForeignKey<Edizioni>(p => p.IdIndirizzoSvolgimento);
                
                b.HasOne(p => p.ProgrammaFormativo)
                    .WithMany(p => p.Edizioni)
                    .HasForeignKey(p => p.IdProgrammaFormativo);
                
            });
            
            modelBuilder.Entity<EdizioniStorico>(b =>
            {
                b.ToTable("EDIZIONI_STORICO");

                b.HasKey(p => p.IdEdizioneStorico);

                b.Property(p => p.IdEdizioneStorico)
                    .HasColumnName("ID_EDIZIONE_STORICO")
                    .UseIdentityColumn();
                
                b.Property(p => p.IdEdizione)
                    .HasColumnName("ID_EDIZIONE");
                
                b.Property(p => p.IdEdizioneOriginario)
                    .HasColumnName("ID_EDIZIONE_ORIGINARIO");
                
                b.Property(p => p.CodiceFlagClonazione)
                    .HasColumnName("COD_FLAG_CLONAZIONE");

                b.Property(p => p.Titolo)
                    .HasColumnName("TITOLO")
                    .HasMaxLength(255);
                
                b.Property(p => p.IdProgrammaFormativo)
                    .HasColumnName("ID_PROGRAMMA_FORMATIVO");
                
                b.Property(p => p.NumeroMassimoPartedipanti)
                    .HasColumnName("NUM_MAX_PARTECIPANTI");
                
                b.Property(p => p.DataInizio)
                    .HasColumnName("DT_INIZIO");
                
                b.Property(p => p.IdStato)
                    .HasColumnName("ID_STATO_EDIZIONE");
                
                b.Property(p => p.NoteStato)
                    .HasColumnName("NOTE_STATO");
                
                b.Property(p => p.DataFine)
                    .HasColumnName("DT_FINE");
                
                b.Property(p => p.DtAssunzioneResponsabilita)
                    .HasColumnName("DT_ASS_RESP_RISP_DM");
                
                b.Property(p => p.SedeSvolgimento)
                    .HasColumnName("SEDE_SVOLGIMENTO")
                    .HasMaxLength(100);
                
                b.Property(p => p.IdIndirizzoSvolgimento)
                    .HasColumnName("ID_INDIRIZZO_SVOLGIMENTO");
                
                b.Property(p => p.EndpointFad)
                    .HasColumnName("ENDPOINT_FAD")
                    .HasMaxLength(255);
                
                b.Property(p => p.EmailSegretaria)
                    .HasColumnName("EMAIL_SEGRETERIA")
                    .HasMaxLength(50);
                
                b.Property(p => p.NumeroTelefonoSegreteria)
                    .HasColumnName("NUM_TEL_SEGRETERIA")
                    .HasMaxLength(20);
                
                b.Property(p => p.IdAllegatoEdizione)
                    .HasColumnName("ID_ALLEGATO_EDIZIONE");
                

                b.Property(p => p.Attivo)
                    .HasColumnName("FLG_ATTIVO")
                    .IsRequired();

                b.Property(p => p.DtInsertimento)
                    .HasColumnName("DT_INSERIMENTO")
                    .HasDefaultValueSql("GETDATE()")
                    .IsRequired();

                b.Property(p => p.DtUltimoAggiornamento)
                    .HasColumnName("DT_ULT_AGGIORNAMENTO")
                    .HasDefaultValueSql("GETDATE()");
                
                b.Property(p => p.DtStoricoInserimento)
                    .HasColumnName("DT_STORICO_INSERIMENTO")
                    .HasDefaultValueSql("GETDATE()");

                b.Property(p => p.UtenteUltimoAggiornamento)
                    .HasColumnName("ID_USER_ULT_AGGIORNAMENTO")
                    .HasMaxLength(450)
                    .IsUnicode(true);
                
                b.HasOne(p => p.Edizioni)
                    .WithMany(p => p.EdizioniStoricos)
                    .HasForeignKey(p => p.IdEdizione);
                
            });
            
            modelBuilder.Entity<EdizioniDocenti>(b =>
            {
                b.ToTable("EDIZIONI_DOCENTI");

                b.HasKey(p => p.IdEdizioneDocente);

                b.Property(p => p.IdEdizioneDocente)
                    .HasColumnName("ID_EDIZIONE_DOCENTE")
                    .UseIdentityColumn();

                b.Property(p => p.IdProgrammaFormativoDocente)
                    .HasColumnName("ID_PF_DOCENTE")
                    .IsRequired();

                b.Property(p => p.Attivo)
                    .HasColumnName("FLG_ATTIVO")
                    .IsRequired();
                
                b.Property(p => p.IdEdizione)
                    .HasColumnName("ID_EDIZIONE")
                    .IsRequired();
                
                b.Property(p => p.DtInsertimento)
                    .HasColumnName("DT_INSERIMENTO")
                    .HasDefaultValueSql("GETDATE()")
                    .IsRequired();

                b.Property(p => p.DtUltimoAggiornamento)
                    .HasColumnName("DT_ULT_AGGIORNAMENTO")
                    .HasDefaultValueSql("GETDATE()");

                b.Property(p => p.UtenteUltimoAggiornamento)
                    .HasColumnName("ID_USER_ULT_AGGIORNAMENTO")
                    .HasMaxLength(450)
                    .IsUnicode(true);
                
                b.HasOne(p => p.ProgrammaFormativoDocente)
                    .WithMany(p => p.EdizioneDocente)
                    .HasForeignKey(p => p.IdProgrammaFormativoDocente);
                
                b.HasOne(p => p.Edizione)
                    .WithMany(p => p.EdizioniDocenti)
                    .HasForeignKey(p => p.IdEdizione);
            });
            
            modelBuilder.Entity<ProgrammiFormativiGruppiAnimali>(b =>
            {
                b.ToTable("PF_GRUPPI_ANIMALI");

                b.HasKey(p => p.IdProgrammaFormativoGruppoAnimale);

                b.Property(p => p.IdProgrammaFormativoGruppoAnimale)
                    .HasColumnName("ID_PF_GRUPPO_ANIMALE")
                    .UseIdentityColumn();

                b.Property(p => p.CodiceGruppoAnimale)
                    .HasColumnName("COD_GRUPPO_ANIMALE")
                    .HasMaxLength(10)
                    .IsRequired();
                
                b.Property(p => p.IdProgrammaFormativo)
                    .HasColumnName("ID_PROGRAMMA_FORMATIVO")
                    .IsRequired();

                b.Property(p => p.Attivo)
                    .HasColumnName("FLG_ATTIVO")
                    .IsRequired();

                b.Property(p => p.DtInsertimento)
                    .HasColumnName("DT_INSERIMENTO")
                    .HasDefaultValueSql("GETDATE()")
                    .IsRequired();

                b.Property(p => p.DtUltimoAggiornamento)
                    .HasColumnName("DT_ULT_AGGIORNAMENTO")
                    .HasDefaultValueSql("GETDATE()");

                b.Property(p => p.UtenteUltimoAggiornamento)
                    .HasColumnName("ID_USER_ULT_AGGIORNAMENTO")
                    .HasMaxLength(450)
                    .IsUnicode(true);
                
                b.HasOne(p => p.ProgrammaFormativo)
                    .WithMany(p => p.ProgrammaFormativoGruppoAnimale)
                    .HasForeignKey(p => p.IdProgrammaFormativo);
            });
            
            modelBuilder.Entity<ProgrammiFormativiAreePertinenze>(b =>
            {
                b.ToTable("PF_AREE_PERTINENZE");

                b.HasKey(p => p.IdProgrammaFormativoAreaPertinenza);

                b.Property(p => p.IdProgrammaFormativoAreaPertinenza)
                    .HasColumnName("ID_PF_AREA_PERTINENZA")
                    .UseIdentityColumn();

                b.Property(p => p.CodRegione2)
                    .HasColumnName("COD_REGIONE_2")
                    .HasMaxLength(10)
                    .IsRequired();
                
                b.Property(p => p.IdProgrammaFormativo)
                    .HasColumnName("ID_PROGRAMMA_FORMATIVO")
                    .IsRequired();

                b.Property(p => p.Attivo)
                    .HasColumnName("FLG_ATTIVO")
                    .IsRequired();

                b.Property(p => p.DtInsertimento)
                    .HasColumnName("DT_INSERIMENTO")
                    .HasDefaultValueSql("GETDATE()")
                    .IsRequired();

                b.Property(p => p.DtUltimoAggiornamento)
                    .HasColumnName("DT_ULT_AGGIORNAMENTO")
                    .HasDefaultValueSql("GETDATE()");

                b.Property(p => p.UtenteUltimoAggiornamento)
                    .HasColumnName("ID_USER_ULT_AGGIORNAMENTO")
                    .HasMaxLength(450)
                    .IsUnicode(true);
                
                b.HasOne(p => p.ProgrammaFormativo)
                    .WithMany(p => p.ProgrammaFormativoAreaPertinenza)
                    .HasForeignKey(p => p.IdProgrammaFormativo);
            });
            
            modelBuilder.Entity<EdizioneAreePertinenze>(b =>
            {
                b.ToTable("EDIZIONI_AREE_PERTINENZE");

                b.HasKey(p => p.IdEdizioneAreaPertinenza);

                b.Property(p => p.IdEdizioneAreaPertinenza)
                    .HasColumnName("ID_EDIZIONE_AREA_PERTINENZA")
                    .UseIdentityColumn();

                b.Property(p => p.IdEdizione)
                    .HasColumnName("ID_EDIZIONE");
                
                b.Property(p => p.IdProgrammaFormativoAreaPertinenza)
                    .HasColumnName("ID_PF_AREA_PERTINENZA")
                    .IsRequired();

                b.Property(p => p.Attivo)
                    .HasColumnName("FLG_ATTIVO")
                    .IsRequired();

                b.Property(p => p.DtInsertimento)
                    .HasColumnName("DT_INSERIMENTO")
                    .HasDefaultValueSql("GETDATE()")
                    .IsRequired();

                b.Property(p => p.DtUltimoAggiornamento)
                    .HasColumnName("DT_ULT_AGGIORNAMENTO")
                    .HasDefaultValueSql("GETDATE()");

                b.Property(p => p.UtenteUltimoAggiornamento)
                    .HasColumnName("ID_USER_ULT_AGGIORNAMENTO")
                    .HasMaxLength(450)
                    .IsUnicode(true);
                
                b.HasOne(p => p.Edizione)
                    .WithMany(p => p.EdizioniAreePertinenze)
                    .HasForeignKey(p => p.IdEdizione);
                
                b.HasOne(p => p.ProgrammaFormativoAreaPertinenza)
                    .WithMany(p => p.EdizioniAreePertinenze)
                    .HasForeignKey(p => p.IdProgrammaFormativoAreaPertinenza);
            });
            
            modelBuilder.Entity<ProgrammiFormativiDocenti>(b =>
            {
                b.ToTable("PF_DOCENTI");

                b.HasKey(p => p.IdProgrammaFormativoDocente);

                b.Property(p => p.IdProgrammaFormativoDocente)
                    .HasColumnName("ID_PF_DOCENTE")
                    .UseIdentityColumn();

                b.Property(p => p.IdProgrammaFormativo)
                    .HasColumnName("ID_PROGRAMMA_FORMATIVO")
                    .IsRequired();
                
                b.Property(p => p.CodiceRuolo)
                    .HasColumnName("COD_RUOLO")
                    .HasMaxLength(10);
                
                b.Property(p => p.Nome)
                    .HasColumnName("NOME")
                    .HasMaxLength(50);
                
                b.Property(p => p.Cognome)
                    .HasColumnName("COGNOME")
                    .HasMaxLength(50);
                
                b.Property(p => p.CodiceFiscale)
                    .HasColumnName("CODICE_FISCALE")
                    .HasMaxLength(16);
                
                b.Property(p => p.TitoloStudio)
                    .HasColumnName("TITOLO_STUDIO")
                    .HasMaxLength(100);
                
                b.Property(p => p.IdAllegatoCV)
                    .HasColumnName("ID_ALLEGATO_CV");
                
                b.Property(p => p.DataAggiornamentoCV)
                    .HasColumnName("DT_AGGIORNAMENTO_CV");

                b.Property(p => p.Attivo)
                    .HasColumnName("FLG_ATTIVO")
                    .IsRequired();
                
                b.Property(p => p.FlgVisibilita)
                    .HasColumnName("FLG_VISIBILITA_PF");

                b.Property(p => p.DtInsertimento)
                    .HasColumnName("DT_INSERIMENTO")
                    .HasDefaultValueSql("GETDATE()")
                    .IsRequired();

                b.Property(p => p.DtUltimoAggiornamento)
                    .HasColumnName("DT_ULT_AGGIORNAMENTO")
                    .HasDefaultValueSql("GETDATE()");

                b.Property(p => p.UtenteUltimoAggiornamento)
                    .HasColumnName("ID_USER_ULT_AGGIORNAMENTO")
                    .HasMaxLength(450)
                    .IsUnicode(true);
                
                b.HasOne(p => p.ProgrammaFormativo)
                    .WithMany(p => p.ProgrammaFormativoDocente)
                    .HasForeignKey(p => p.IdProgrammaFormativo);
                
                b.HasOne(p => p.AllegatoCV)
                    .WithOne(p => p.ProgrammaFormativoDocente)
                    .HasForeignKey<ProgrammiFormativiDocenti>(p => p.IdAllegatoCV);
                
            });
            
            modelBuilder.Entity<SwitchInvioEmailDaValidare>(b =>
            {
                b.ToTable("SWITCH_INVIO_EMAIL_DA_VALIDARE");

                b.Ignore(p => p.Titolo);
                b.Ignore(p => p.Email);
                b.Ignore(p => p.DataValidazioneAutomatica);
                b.Ignore(p => p.DataValidazioneAutomaticaString);
                b.Ignore(p => p.Tabella);
                b.Ignore(p => p.NomeEnteFormatore);
                b.HasKey(p => p.IdSwitchInvioEmailDaValidare);

                b.Property(p => p.IdSwitchInvioEmailDaValidare)
                    .HasColumnName("ID_SWITCH_INVIO_EMAIL_DA_VALIDARE")
                    .UseIdentityColumn();

                b.Property(p => p.IdUser)
                    .HasColumnName("ID_USER");
                
                b.Property(p => p.DataInvio)
                    .HasColumnName("DATA_INVIO");
                
                b.Property(p => p.SIdEdizioni)
                    .HasColumnName("S_ID_EDIZIONI");
                
                b.Property(p => p.CodiceStatoElaborazione)
                    .HasColumnName("COD_STATO_ELABORAZIONE");
                
                b.Property(p => p.NoteElaborazione)
                    .HasColumnName("NOTE_ELABORAZIONE")
                    .HasMaxLength(16);
                

                b.Property(p => p.Attivo)
                    .HasColumnName("FLG_ATTIVO")
                    .IsRequired();

                b.Property(p => p.DtInsertimento)
                    .HasColumnName("DT_INSERIMENTO")
                    .HasDefaultValueSql("GETDATE()")
                    .IsRequired();

                b.Property(p => p.DtUltimoAggiornamento)
                    .HasColumnName("DT_ULT_AGGIORNAMENTO")
                    .HasDefaultValueSql("GETDATE()");

                b.Property(p => p.UtenteUltimoAggiornamento)
                    .HasColumnName("ID_USER_ULT_AGGIORNAMENTO")
                    .HasMaxLength(450)
                    .IsUnicode(true);
            });
            
            modelBuilder.Entity<V_cfg_pf_gruppi_animali>(b =>
            {
                b.HasKey(x => x.Codice);
                b.ToView("V_CFG_PF_GRUPPI_ANIMALI");
            });
            
            modelBuilder.Entity<V_Ricerca_Utenti>(b =>
            {
                b.HasKey(x => x.Id_User);
                b.ToView("V_RICERCA_UTENTI");
            });
            
            modelBuilder.Entity<V_Soggetti_Formati>(b =>
            {
                b.HasKey(x => x.Id_Soggetto_Formato);
                b.ToView("V_SOGGETTI_FORMATI");
            });
        }
    }
}